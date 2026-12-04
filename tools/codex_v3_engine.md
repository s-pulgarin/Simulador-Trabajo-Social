# Encargo Codex — Motor de conversación Narrativa v3 (solo C#)

Contexto: `docs/Narrativa_v3/02_Contrato_Dialogos.md` (leer solo el párrafo del contrato) y `Datos/dialogos_v3.json` (autoría).
El importador `tools/import_narrativa_v3.py` volcará los diálogos a `case.json` con ESTE esquema (campos JsonUtility/Newtonsoft ya usados en el proyecto; usa el mismo mecanismo de deserialización que `CaseDefinition`):

DialogueDef: id, characterId, entryNodeId, **reentryNodeId** (puede ser "").
NodeDef: id, text, **auto** ("" o "FIN"), **textVariants**[{conditions[], text}], choices[].
ChoiceDef: id, text, **repeat** ("onceSession"|"always"|"stateChange"), **textVariants**[{conditions[],text}], **branches**[{to, conditions[], effects[], onceKeys[], guard}], **sourceChoices**[] (solo trazabilidad; ignorar en runtime). Los campos antiguos (nextNodeId, endDialogue, conditions, effects, onceKey) se conservan para los diálogos *legacy* (fixtures): si NINGÚN nodo del diálogo tiene ramas (`branches.Count==0` en todas las opciones) se usa exactamente la lógica actual (incluido DialogueNavigation). Si el diálogo usa ramas, se usa la lógica nueva.

## Semántica nueva (diálogos con ramas)
1. Entrada: al iniciar (`Start`), si el diálogo ya se inició antes en la partida (`DialogueSessions[dialogueId] > 0`) y `reentryNodeId != ""` → nodo de reencuentro; si no, `entryNodeId`. Incrementar `DialogueSessions`, reiniciar `SessionVisitedNodes` y `SessionTakenChoices` (nuevo estado por entrevista; se pierden al terminar).
2. Elegibilidad de una rama: `AreAllMet(branch.conditions)` Y guard cumplido (ver §3). Una opción es VISIBLE si pasa el filtro de repetición (§4) y existe ≥1 rama elegible. Las condiciones se evalúan con el estado actual (Before). Nunca exponer condiciones.
3. Guards (cadena en `branch.guard`; "" = ninguno; guard desconocido → `InvalidOperationException("UnknownGuard: x")`, y `ContentValidation` debe rechazarlo al validar):
 - destinationNotVisitedEver: `DialogueProgress[dialogue]` NO contiene `branch.to`.
 - destinationNotVisitedSession: `SessionVisitedNodes` NO contiene `branch.to`.
 - notAbuseKnown: no `hasFact F_ABUSE`.
 - priorElenaTrustLoss: existe pérdida previa de confianza de Elena provocada por una decisión: `TrustLossCharacters` contiene "elena" (añadir el personaje cuando se aplica un efecto `changeTrust` con valueInt<0 en una transición de diálogo; también cuando el efecto lo aplican otros comandos si es trivial, pero basta diálogo).
 - initialElenaTopicsPending / initialElenaTopicsComplete: los 5 asuntos iniciales de D_ELENA son los nodos {EL_010,EL_020,EL_030,EL_050,EL_PRIV}; Pending = al menos uno NO visitado nunca en `DialogueProgress["D_ELENA"]`; Complete = todos visitados. (Constante en una clase `DialogueGuards`, fácil de ajustar.)
 - earlyJoaquinVisit: `DialogueSessions["D_JOAQUIN"] <= 1` (primera entrevista telefónica); notEarlyJoaquinVisit: `> 1`.
 - joaquinAlreadyToldFear: `TakenChoices` contiene "D_JOAQUIN/JO_003_R03"; joaquinNotToldFear: lo contrario.
 Los guards viven en `Application/Dialogue/DialogueGuards.cs` (Application, no Domain si necesitan el evaluador; solo lectura de estado vía CaseSnapshot/CaseState).
4. Repetición:
 - `always`: nunca se oculta por haber sido elegida.
 - `onceSession`: oculta si ya se eligió en esta entrevista (`SessionTakenChoices`). Entre entrevistas: oculta si se eligió antes (`TakenChoices[dialogue/choice]` existe) Y la firma de elegibilidad no cambió (§5); si la firma cambió, vuelve a mostrarse (la información pasa a ser accesible o cambió el estado relevante).
 - `stateChange`: como onceSession entre entrevistas, y dentro de la misma entrevista también se puede repetir solo si la firma cambió desde la última vez que se eligió.
5. Firma de elegibilidad = cadena con el índice de la primera rama elegible (o -1) y, para cada rama, su bit de elegibilidad, calculada con el estado ANTES de elegir. Se guarda en `TakenChoices[dialogue/choice] = firma` al ejecutar la opción. NO incluir el tiempo ni los valores brutos de confianza salvo a través de condiciones de rama.
6. Ejecutar (`SelectChoiceCommand`): la opción debe ser visible (si no, `ChoiceUnavailable`). Rama = PRIMERA elegible. Efectos: si la rama tiene `onceKeys` y TODAS ya están en `AppliedOnceKeys`, no se aplican; si no, se aplican todos los efectos una vez y se añaden las claves. Registrar `TakenChoices`, `SessionTakenChoices`, trust loss, pasar a `branch.to` (debe existir, si no `UnknownDialogueNode`), `Visit`. `context.ChoiceId`, `NodeId`, `ActionId` como hoy.
7. Nodo con `auto == "FIN"`: se muestra su texto (el NPC se despide), sin opciones; `DialogueViewModel` expone `AutoClose = true` y `Options` vacío. La presentación emite `EndDialogueCommand` al continuar. (`EndDialogueCommand` ya es válido en cualquier nodo.) Un nodo sin opciones visibles que no sea auto FIN → `AutoClose = true` también (nunca dejar al jugador bloqueado), y `ContentValidation` avisa de nodos sin salida en autoría (solo warning/Diagnostic existente).
8. Texto: nodo y opción usan la PRIMERA `textVariants` cuyas condiciones se cumplan (AND, con `negate`/`anyOf` ya soportados por `IConditionEvaluator`), evaluadas contra el estado actual (después de efectos), si no, `text`. `DialogueViewModel.Text`, `DialogueOptionViewModel.Text` ya las resuelven. `DialogueOptionViewModel` gana `Index`.
9. `DialogueViewModel` además expone `DialogueId`, `NodeId`, `IsReentry` (bool) y `TrustLevel` (ya existe). Mantener `CanExit` (el jugador puede terminar cuando quiera).
10. Estado nuevo en `CaseState` (+ `Clone()` + `CaseSnapshot` solo lectura): `DialogueSessions` (Dictionary<string,int>), `SessionVisitedNodes` (HashSet<string>), `SessionTakenChoices` (HashSet<string>), `TakenChoices` (Dictionary<string,string>), `TrustLossCharacters` (HashSet<string>). Claves "dialogueId/choiceId". Exponer en snapshot `IReadOnlyDictionary/ISet` como el resto de campos.
11. `ContentValidation.Dialogue`: validar nodos, `reentryNodeId` (si no vacío existe), cada `branch.to` existe, `auto` ∈ {"", "FIN"}, `repeat` ∈ {onceSession, always, stateChange}, condiciones/efectos con operaciones registradas (reutilizar lo existente), guards conocidos, ids de opción únicos por diálogo, alcanzabilidad de nodos desde entry/reentry ignorando condiciones (los no alcanzables → warning si existe el mecanismo, si no, error de validación solo si el nodo no tiene ninguna entrada y no es entry/reentry).

## Pruebas
Crear `Assets/_Game/Scripts/Editor/Tests/DialogueV3EngineTests.cs` (EditMode, fixtures marcados `FIXTURE_`): primera rama elegible gana; opción oculta sin rama elegible; onceSession en sesión y entre sesiones con firma sin cambio/con cambio; stateChange; always; onceKeys evita reaplicar efectos pero sí navega; reentryNodeId; nodo auto FIN → AutoClose y fin con EndDialogueCommand; variantes de texto (primera coincide, después de efectos); cada guard (ver tabla); guard desconocido rechazado por validación; trust loss registrado; diálogo legacy sigue funcionando (los tests existentes de DialogueService/Navigation NO se tocan ni se debilitan).

## Reglas
- SOLO estos archivos: `Assets/_Game/Scripts/Domain/Content/{DialogueDef,NodeDef,ChoiceDef}.cs`, nuevos `BranchDef.cs`/`TextVariantDef.cs` en esa carpeta, `Domain/State/CaseState.cs`, `Domain/State/CaseSnapshot.cs`, `Application/Dialogue/*`, `Application/ContentValidation*.cs` (y el diálogo en `ContentValidation.Dialogue.cs`), el nuevo test. No tocar presentación, escenas, case.json ni otros tests. No `UnityEngine` en Domain. Sin singletons ni dependencias nuevas. Mantén el estilo de código existente.
- No puedes compilar: revisa con cuidado tipos y usings; no inventes APIs. Al terminar lista los archivos tocados y supuestos.
