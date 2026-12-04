# Encargo Codex A — correcciones QA (dominio/aplicación/contenido)

Raíz: esta carpeta. Lee `CLAUDE.md` (SOLID, arquitectura, "no inventar guion/rúbrica"). Alcance: SOLO los archivos permitidos. NO ejecutes Unity ni los tests (lo hace el director técnico); asegura por inspección que compila. Conserva UTF-8 de `case.json` (tildes/ñ/«»); NO reformatees el JSON entero (edita solo lo necesario, preservando el resto byte a byte si puedes).

Archivos permitidos: `Assets/_Game/Scripts/Domain/**`, `Assets/_Game/Scripts/Application/**`, `Assets/_Game/Content/Case01/case.json`, `Assets/_Game/Tests/EditMode/**` (pruebas nuevas en `QaCorrectionsFixtureTests.cs` con prefijo `Fixture`; solo modifica pruebas existentes cuando el cambio de comportamiento sea intencional y lista cuáles y por qué). NO toques `Presentation/**`, `Editor/**`, escenas ni PlayMode (lo hace otro agente en paralelo).

## Contrato público que otro agente (Presentation) consumirá — respétalo exactamente
```csharp
namespace TrabajoSocial.Application {
  public enum ActionAccess { Unknown, Waiting, Completed, Available }
  // en ActionService:
  public ActionAccess GetAccess(ActionDef action, CaseSnapshot snapshot);          // ignora ubicación y diálogo activo
  public IReadOnlyList<ActionAvailability> GetUnlockedActions(CaseSnapshot snapshot, CaseDefinition definition); // acceso Available, SIN filtrar por ubicación
  // ActionAvailability: nueva propiedad string LocationId (action.locationId)
  // PendingEvent (Domain/State) y su vista: nueva propiedad string Title
}
```
`IsUnlocked` y `GetAvailableActions` se mantienen tal cual (con ubicación): la ejecución (`PerformActionCommand`) sigue exigiendo la ubicación.

## 1. Disponibilidad lógica de acciones (bug: el expediente solo las muestra al acercarse a su zona)
Causa: `DossierService` usa `GetAvailableActions`, que filtra por `CurrentLocationId`; la ubicación solo cambia al pisar una `LocationZone`.
- `GetAccess`: Unknown = alguna condición NO temporal sin cumplir (o estado distinto de Active); Waiting = todas las condiciones cumplidas salvo operaciones `timeAtLeast` (evalúa también dentro de `anyOf`/`negate` con cuidado: si no es trivial, trata como Waiting solo cuando TODAS las condiciones que fallan son `timeAtLeast` de nivel superior) o falta tiempo restante para su coste; Completed = acción no repetible ya hecha; Available = el resto.
- `DossierService`: `UnlockedActions` usa `GetUnlockedActions`. Mantén `UnavailableReason="InsufficientTime"` cuando el coste excede el tiempo restante.

## 2. Compromisos prematuros en el expediente
Causa: `DossierService` lista todo compromiso presente en `snapshot.Commitments`; el estado inicial contiene todos (status inicial `pending`) aunque el jugador no los conozca.
- Regla: un compromiso es visible solo si su estado actual difiere de su `initialStatus` (el contenido nunca vuelve a "pending", así que "discutido" = su estado cambió). Mantén estados y comportamiento actuales para conditional/confirmed/rejected.
- Las órdenes que seleccionan compromisos para el informe (`DossierCommands`) deben rechazar (CommandResult fallido, mismo estilo de errores) compromisos desconocidos (no visibles). Documenta la regla en un comentario breve.
- La UI ya muestra «Sin compromisos registrados.» cuando la lista está vacía (no la toques).

## 3. Seguimientos del informe prematuros
- `FollowUpDef`: nuevo campo `public List<ConditionDef> unlockConditions` (vacío = siempre visible), validado por `ContentValidation` como las `unlockConditions` de riesgos.
- `DossierService.FollowUps`: solo los que cumplan sus condiciones (`evaluator.AreAllMet`). `SetFollowUpCommand`: rechazar ids no visibles.
- No cambies recomendaciones, riesgos ni recursos. No cambies la rúbrica.
- En `case.json` añade `unlockConditions` a los 5 followUps con exactamente estas reglas (todas `anyOf` de `hasFact`):
  - S_ELENA: F_001, F_J_LIMIT_E, F_J_LIMIT, F_E_FEAR, F_ABUSE, F_N_SHOUTS, F_J_DAUGHTER, F_DISTRESS
  - S_JOAQUIN: F_J_MOB, F_J_MOB_SELF, F_J_FOOD, F_N_FOOD, F_OBS_FRIDGE, F_J_FOOD_MIN
  - S_CONTACT: F_E_CONTACT, F_E_NEAR, F_J_NEAR
  - S_PROTECTION: F_E_FEAR, F_ABUSE, F_N_SHOUTS, F_J_DAUGHTER
  - S_BUDGET: F_PENSION, F_D_WORK, F_S1_COST, F_D_WORK_E, F_E_MONEY, F_E_PRIVACY
  (equivalen a los desbloqueos de los riesgos R_E_CARE/R_ABUSE/R_J_CARE/R_ECON/R_AUTONOMY ya existentes; decisión de contenido pendiente de validar por el usuario → déjalo anotado en un comentario del test).
- Verifica con las pruebas existentes de evaluación/rúbrica (RealCase) que ninguna ruta que antes era satisfactoria deja de poder seleccionar los seguimientos que necesita; si alguna prueba selecciona un seguimiento sin conocer sus hechos, ajusta la prueba para descubrir antes el hecho (no debilites aserciones de resultado) y lístalo.

## 4. Fluidez de las conversaciones (cambios en `DialogueService`/`DialogueCommands`/view model)
Estructura del contenido: nodos "menú de temas" (p. ej. D_ELENA_TOPICS) con temas; nodos intermedios; y nodos HOJA cuyas opciones son solo `Volver a los temas.` (choice sin efectos/condiciones/onceKey, no endDialogue, nextNodeId=menú) y `Finalizar conversación.` (endDialogue). No te bases en el texto del botón: detecta estructuralmente.
Dominio existente (comandos, historial, pruebas por comandos explícitos) NO debe romperse: todas las secuencias actuales de `SelectChoiceCommand` incluyendo la opción explícita de "volver" deben seguir siendo válidas.
a) **Retorno automático**: define "nodo hoja de retorno" = todas sus opciones son (retorno puro | endDialogue), con ≥1 retorno puro y un único destino. `DialogueService.GetView` para un nodo hoja de retorno devuelve `Text` = texto de la hoja (la última respuesta del interlocutor) y `Options` = opciones del nodo destino (filtradas por condiciones y por "temas completados", ver b); si el destino no ofrece ninguna opción endDialogue, añade las endDialogue de la hoja. `SelectChoiceCommand`: si la opción no está en el nodo activo pero el nodo activo es hoja de retorno y la opción pertenece al nodo destino, se acepta (el retorno es implícito: pasa al destino y aplica la opción, `Visit` incluido; en el historial basta la opción elegida). Las rutas con la opción de retorno explícita siguen funcionando igual.
b) **Temas completados**: en la vista, retira una opción X (no endDialogue, no retorno puro) cuando su rama está completa: todos los nodos alcanzables desde `X.nextNodeId` siguiendo opciones actualmente disponibles (condiciones cumplidas), excluyendo retornos puros y endDialogue y sin recorrer ciclos, figuran en `snapshot.DialogueProgress[dialogueId]`. Es dinámico (si se desbloquea una pregunta posterior, el tema reaparece). Persiste durante la partida porque `DialogueProgress` ya vive en el estado; no se marca completado si no se llegó a la hoja (Visit ocurre al entrar). 
c) **Excepciones**: NO retires (mantén siempre accesible) un tema cuya rama (nodos alcanzables) contenga efectos `setCommitmentStatus`, `setResourceStatus` o `setPreference`, ni opciones con `onceKey` propia, ni el nodo raíz de entrada. Antes de implementar, revisa las 22 conversaciones de `case.json` y escribe en el informe final una lista de qué temas se retiran y cuáles se mantienen por esta excepción, para validar que no se bloquea ninguna renegociación/gestión legítima. Si encuentras un caso donde retirar bloquearía una gestión necesaria, aplica excepción general (regla estructural, sin ids específicos).
d) **Cierre**: si tras filtrar solo queda la opción endDialogue, esa es la opción visible («Finalizar conversación.»). Nunca devuelvas un conjunto de opciones vacío en un nodo con endDialogue.
e) `DialogueViewModel` conserva sus propiedades actuales (no rompas la UI); si necesitas añadir algo, hazlo de forma aditiva.

## 5. Evento "mensaje de la hija"
- `EventDef`: campo opcional `title` (string). `PendingEvent` y el view model que usa la UI lo exponen como `Title` (vacío si no hay).
- En `case.json`, `EV_TAXI`: `"title": "Mensaje recibido por el hospital"`, `text`: `La hija de Elena dejó este mensaje en el hospital: «Hoy trabajo todo el día. ¿No pueden mandar a mi mamá en un taxi? Mi papá está en casa y puede recibirla».`
  `EV_TAXI_MEET`: mismo title, `text`: `La hija de Elena dejó este mensaje en el hospital: «Iré a mediodía como acordamos. Pero si el alta es antes, ¿la pueden mandar en taxi? Mi papá está en casa».`
  No cambies efectos, condiciones ni EV_DISCHARGE.

## 6. Pruebas nuevas (EditMode, `QaCorrectionsFixtureTests`)
Usa el caso real (`case.json` vía los helpers de RealCase) y/o fixtures. Cubre: acciones desbloqueadas visibles en el expediente sin cambiar de ubicación (y `PerformActionCommand` falla fuera de su ubicación); `GetAccess` Unknown/Waiting/Completed/Available (INV05_MEET: Unknown al inicio; Waiting con daughter_meeting=yes antes del minuto 240; Available después); compromisos vacíos al inicio, aparecen al discutir; seguimientos ocultos al inicio, aparecen con sus hechos, y selección de uno oculto falla; retorno automático (vista de hoja = texto de hoja + temas del destino; seleccionar un tema desde la hoja funciona; la opción explícita antigua sigue funcionando); tema completado se retira, persiste tras `EndDialogueCommand` y reapertura, no se retira si se abandonó antes de la hoja; temas con efectos de compromiso/recurso/preferencia no se retiran; solo queda «Finalizar conversación» cuando se agotan los temas; título del evento.
Al terminar responde: archivos tocados, lista de pruebas existentes modificadas y por qué, lista de temas retirados/mantenidos (punto 4c), decisiones y límites.
