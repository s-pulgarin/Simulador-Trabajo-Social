# Arquitectura técnica — Videojuego de Trabajo Social
Versión 1.0 | 3 de diciembre de 2026 | Especificación de implementación para Unity

## 1. Mandato y alcance
Implementar un prototipo Windows, offline, de un jugador, en C#, con cámara en primera persona y un caso de 15–30 minutos. Aplicar SOLID obligatoriamente, con separación de lógica, datos y presentación. Priorizar una versión funcional sobre abstracciones innecesarias. El GDD v1.0 y el Diseño del Caso 01 v1.0 son las fuentes funcionales; esta especificación propone las decisiones técnicas que faltaban. El guion definitivo y la rúbrica exacta aún no existen: no inventarlos ni presentar datos de prueba como contenido final.
Antes de modificar el proyecto, inspeccionar versión de Unity, paquetes, Input System, pipeline, escenas y convenciones existentes. Reutilizarlos; no actualizar Unity ni instalar dependencias sin necesidad. No implementar guardado intermedio, doblaje, backend, IA generativa en ejecución, multijugador, editor visual de diálogos ni sistemas generales de economía.

## 2. SOLID y dependencias
- S — Responsabilidad única: el reloj no evalúa resultados; el motor de diálogo no controla Canvas; el expediente no decide el desenlace.
- O — Abierto/cerrado: nuevos casos, nodos, personajes y reglas compuestas se incorporan mediante datos. Nuevas operaciones de condiciones/efectos se amplían con manejadores registrados, sin cambiar los controladores de UI.
- L — Sustitución: implementaciones de repositorios y servicios respetan sus contratos; una alternativa de prueba no modifica la semántica ni devuelve estados incompatibles.
- I — Segregación: interfaces pequeñas para carga de contenido, lectura de estado y efectos; no una interfaz universal de juego.
- D — Inversión: servicios de aplicación dependen de contratos de dominio, no de MonoBehaviour, escenas ni archivos. Inyección manual por constructor desde un único GameBootstrapper.
Usar composición, no jerarquías de NPC por personaje. No crear interfaces para cada clase sin motivo, contenedores DI, ECS ni un bus global genérico. Evitar GameManager monolítico, singletons múltiples, FindObjectOfType como mecanismo de dependencia y lógica de caso codificada en botones.

## 3. Capas y estructura
Flujo: UI / mundo Unity → servicios de aplicación → dominio C# puro. Infraestructura implementa contratos de carga; bootstrap conecta las capas. El dominio no referencia UnityEngine. La UI consulta snapshots de solo lectura y solicita comandos; nunca muta el estado directamente. Usar eventos C# tipados de actualización, con suscripción y desuscripción en OnEnable/OnDisable.
- Assets/_Game/Scripts/Domain: CaseState, FactRecord, Commitment, Assessment, reglas y contratos.
- Assets/_Game/Scripts/Application: CaseSession, DialogueService, ActionService, EvaluationService, ContentValidator.
- Assets/_Game/Scripts/Infrastructure: JsonCaseRepository y adaptadores Unity necesarios.
- Assets/_Game/Scripts/Presentation: controladores de interfaz, movimiento, interacción, escenas y audio.
- Assets/_Game/Content/Case01: JSON como TextAsset referenciado por un catálogo serializado; no depender de rutas de disco del editor. DTO serializables con listas; diccionarios y conjuntos se construyen en runtime. Preferir JsonUtility si cubre el esquema; reutilizar Newtonsoft únicamente si ya está instalado.
- Assets/_Game/Scenes, Prefabs, Art, Audio, Tests: recursos y pruebas. Mantener .meta y no reescribir escenas ajenas. Usar asmdef si no complica integración; como mínimo respetar namespaces y dirección de dependencias.

## 4. Componentes mínimos
- GameBootstrapper (MonoBehaviour): raíz de composición persistente entre escenas, crea una sesión nueva al iniciar/repetir y elimina duplicados. Conserva configuración, no estado de partidas anteriores.
- CaseSession (C#): dueño de CaseState; ejecuta comandos validados, aplica transacciones, emite StateChanged y controla ciclo Active / Closing / Finished. Ningún otro componente escribe estado directamente.
- ICaseRepository / JsonCaseRepository: carga DTO y devuelve definición validada e inmutable durante la partida.
- ConditionEvaluator: interpreta condiciones puras sin modificar estado. EffectApplier: aplica operaciones tipadas sobre un borrador del estado. Rechaza operación desconocida.
- DialogueService: inicia sesión de conversación, muestra temas y opciones elegibles, procesa selección, permite salir y retomar temas sin duplicar efectos. Devuelve ViewModel con texto, opciones, interlocutor y confianza.
- ActionService: filtra acciones desbloqueadas por contexto, ubicación y condiciones; ejecuta acciones y cobra tiempo. CaseClock: calcula hora y eventos cruzados, sin Update ni tiempo real.
- DossierService: consulta hechos, registra selección de relevancia, relaciones, riesgos y prioridades elegidos por el estudiante. Separa observación, testimonio y valoración.
- EvaluationService: evalúa informe y snapshot final con reglas declarativas; genera resultados por dimensión y retroalimentación, sin modificar el caso.
- SceneFlowController: transición, puntos de aparición y bloqueo de input. PlayerController / Interactor: movimiento, raycast y acción de interacción. IInteractable ofrece prompt y solicitud de interacción; no contiene reglas del caso.
- Presenters: HUD, diálogo, teléfono, expediente, informe, resultados, pausa y menú. Reutilizar el mismo panel de diálogo para conversaciones presenciales y llamadas.

## 5. Estado y contratos
CaseDefinition es contenido estático; CaseState es una instancia nueva por partida. IDs estables, únicos en cada catálogo y sensibles a mayúsculas; usar prefijos consistentes. No guardar referencias a GameObject dentro del estado.
- CaseState: caseId, status, elapsedMinutes, currentLocation, trustByCharacter (0–100), facts por ID, playerFindings, relations, priorities, preferences, commitments por ID, resources por ID, completedActions, appliedOnceKeys, firedEvents, dialogueProgress, history, finalReport.
- FactRecord: id, text, sourceId, kind (testimony / observation / record), discoveredAt. Descubrir un hecho no implica que el jugador lo haya identificado como riesgo. Los registros se agregan por ID y no se duplican.
- Commitment / Resource: id, actorId, task, status (pending / conditional / confirmed / rejected), requirementIds y beneficiaryIds. Confirmado exige condiciones cumplidas; no sumar pendientes como apoyos. Un acuerdo de la hija no demuestra seguridad.
- HistoryEntry: actionId, nodeId, choiceId, elapsedMinutes, efectos aplicados; registrar decisiones relevantes sin texto sensible innecesario. Preferencias y consentimiento se registran explícitamente, no se infieren de confianza.
- FinalReport: selectedFactIds, identifiedRiskIds, relations, priorities, recommendationId, selectedCommitmentIds, selectedResourceIds, followUpIds. Mostrar solo evidencia descubierta y gestiones reales, permitir cierre incompleto. Congelar snapshot al finalizar.
Contratos sugeridos (firmas orientativas): ICaseRepository.Load(caseId); IConditionEvaluator.IsMet(condition, snapshot); ICaseReadModel.GetSnapshot(); CaseSession.Execute(command) → CommandResult { success, error, snapshot }; EvaluationService.Evaluate(snapshot, report, rubric) → EvaluationResult. Mantener operaciones síncronas salvo transiciones de Unity.

## 6. Contrato JSON v1
Un archivo case.json contiene configuración, personajes, hechos, acciones, diálogos, compromisos, recursos, eventos y rúbrica. Se puede dividir en varios TextAsset más adelante; para el plazo actual basta un archivo por caso. No usar polimorfismo de serialización: DTO con campos explícitos y listas. El siguiente ejemplo es un fragmento de prueba, NO el guion final ni un caso completo.
```json
{
  "schemaVersion": 1,
  "id": "case01",
  "startMinuteOfDay": 480,
  "durationMinutes": 480,
  "characters": [{"id":"elena","initialTrust":50}],
  "facts": [{"id":"F_HOME","text":"Vive con su esposo y una hija.","sourceId":"elena","kind":"testimony"}],
  "actions": [{"id":"INV03","locationId":"hospital_room","costMinutes":20,"repeatable":true,"conditions":[],"dialogueId":"D_ELENA","effects":[]}],
  "dialogues": [{"id":"D_ELENA","characterId":"elena","entryNodeId":"E_ROOT","nodes":[
    {"id":"E_ROOT","text":"¿En qué puedo ayudarle?","choices":[
      {"id":"Q_HOME","text":"¿Con quién vive?","conditions":[],"effects":[{"op":"addFact","targetId":"F_HOME"}],"nextNodeId":"E_HOME","onceKey":"E_HOME_FACT"}]},
    {"id":"E_HOME","text":"Con Joaquín y mi hija.","choices":[
      {"id":"Q_BACK","text":"Volver a los temas","conditions":[],"effects":[],"nextNodeId":"E_ROOT"},
      {"id":"Q_EXIT","text":"Terminar entrevista","conditions":[],"effects":[],"endDialogue":true}]}
  ]}],
  "commitments":[],"resources":[],"events":[],"rubric":[]
}
```
Campos complementarios: action.effects aplica efectos sin conversación (consultar expediente, observar); dialogue.choices puede incluir condiciones por tema, nextNodeId o endDialogue; ambos son mutuamente excluyentes. Eventos tienen id, atElapsedMinute, conditions, effects y texto. Evaluación contiene dimensionId, reglas ordenadas con conditions, result y feedback; cada dimensión exige fallback. Todas las referencias se validan al cargar. initialTrust=50 es un valor provisional, no acuerdo de diseño definitivo.

## 7. Operaciones y reglas de ejecución
Condiciones: lista AND por defecto; grupos OR explícitos con listas de condiciones, y negación mediante campo negate. Operaciones mínimas: hasFact, hasFinding, trustAtLeast, actionDone, commitmentStatus, resourceStatus, preferenceEquals, flagEquals, timeAtLeast, reportContains, recommendationEquals. Campos: op, targetId, valueInt, valueString, negate; los tipos se validan por operación. Una lista vacía es verdadera. Para OR usar un campo anyOf en el grupo, no mezclarlo implícitamente con AND.
Efectos mínimos: addFact, changeTrust (delta, saturar 0–100), setPreference, setFlag, setCommitmentStatus, setResourceStatus, markActionDone. Las acciones se desbloquean por condiciones derivadas, no por un segundo listado mutable. Riesgos y relaciones del jugador se registran con comandos del expediente, no por revelación automática.
Orden: verificar estado activo, contexto y condiciones → copiar estado → aplicar efectos válidos → cobrar tiempo cuando corresponda → procesar eventos cruzados en orden de minuto e ID → confirmar borrador → notificar UI. Si falla una validación, no cobrar tiempo ni aplicar efectos parciales. Bloquear doble clic y comandos durante transición. Una onceKey protege el conjunto de efectos de una elección repetida, no impide leerla otra vez; asignar claves también a cambios de confianza y acuerdos para evitar farming. Las decisiones de diálogo sin coste no avanzan reloj. Reabrir entrevista inicia una nueva sesión con su coste, pero cambiar tema o leer no cobra. Una conversación debe tener salida accesible aunque ninguna opción condicional se cumpla.

## 8. Integración del caso y flujo de escenas
Mapa funcional: MainMenu → Hospital (oficina, habitación, estación médica) ↔ Home (vivienda) → Results (panel o escena). Cuatro espacios, no cuatro escenas obligatorias. Hospital y vivienda conectados por transición; no modelar trayecto. Usar puntos de aparición y carga asíncrona de escena si procede. UI modal desactiva movimiento y libera cursor; cerrar devuelve control salvo pausa/cierre. No duplicar EventSystem ni audio persistente.
Inicialmente INV01 expediente, INV02 médico e INV03 Elena. Incorporar INV04–INV09 e INT01–INT08 con IDs exactos del documento funcional. Enlazar condiciones a hechos y preferencias; no crear una lista de objetivos ocultos visible. Llamadas y gestiones desde teléfono/computador; visita solo si se cumplen condiciones de acceso. La casa permite observación y entrevista a Joaquín. Los costos propuestos son 10 consulta, 20 entrevista, 15 llamada, 60 desplazamiento total de visita, 20 valoración, 30 gestión institucional. Decisión técnica provisional: cobrar 30 por cada trayecto (total 60); si se agota el tiempo fuera del hospital, abrir cierre desde una interfaz accesible sin viaje obligatorio. No cobrar dos veces el total. Evento taxi: definir minuto y condiciones en guion; disparar una vez incluso si el reloj salta por encima. No fuerza el alta.
A los 480 minutos bloquear nuevas acciones y abrir revisión/cierre; no interrumpir un efecto a medias. Si una acción supera el tiempo restante, no iniciarla, informar al jugador y ofrecer cierre. Cierre voluntario desde computador, con confirmación; resultados solo después de presentar informe. Reiniciar limpia toda la sesión, hechos, acuerdos, eventos y confianza.

## 9. Evaluación y presentación
Dimensiones: seguridad, cuidados, autonomía, análisis e intervención. Cada dimensión obtiene satisfactory / partial / insufficient mediante reglas ordenadas de mayor prioridad a fallback. La rúbrica verifica evidencia, valoración activa, apoyos confirmados, preferencias y seguimiento de ambos adultos; no número de interacciones ni confianza total. Los criterios específicos deben quedar en JSON, no en el código de UI.
Desenlace global provisional: insuficiente si se activa una regla crítica (riesgo grave omitido, egreso inseguro o vulneración relevante de autonomía); favorable si todas las dimensiones son satisfactorias y no hay regla crítica; parcial en los demás casos, salvo que una regla global explícita determine insuficiencia por ausencia de plan viable. Definir reglas críticas y casos de prueba junto al guion. No convertir la falta de recursos externos en culpa automática del jugador ni presentar un desenlace como alta decidida unilateralmente. Evaluación preliminar sin validación profesional externa.
HUD: reloj, interacción; confianza discreta sin número, solo en conversación. Expediente: hechos y fuente, hallazgos seleccionados, relaciones, prioridades, compromisos y recursos con estado. Informe: recomendación, evidencias, apoyos y seguimiento. Resultados: desenlace, cinco dimensiones, fortalezas y omisiones según reglas; repetir y menú. Menú: jugar, configuración, créditos, salir. Pausa, advertencia de contenido sensible, tamaño de texto y volumen. Usar TextMeshPro si ya disponible; asegurar que paneles tengan scroll y texto no recortado.

## 10. Orden de implementación y trabajo paralelo
P0 — motor funcional: inspección del proyecto y contratos; repositorio/validación, estado y comandos; diálogo y condiciones/efectos; expediente, reloj, compromisos; cierre/evaluación y reinicio. Probar con fixture pequeño que no se confunda con contenido final. No avanzar a decoración hasta completar una ruta vertical.
P1 — integración: controlador primera persona, interacción, prefabs de UI, escenas hospital/vivienda, teléfono y computador, transiciones. Conectar guion real y verificar tres desenlaces.
P2 — entrega: arte low poly, animaciones simples, ambientación, accesibilidad y build Windows. Reducir ornamentación si falta tiempo, no eliminar mecánicas esenciales sin registrar la decisión.
Claude Code: integrar Unity, revisar contratos y resolver bloqueos del proyecto. Codex: módulos C# puro, validación y pruebas en archivos asignados. ChatGPT: guion y datos JSON conforme al contrato. Usuario: montaje visual, revisión y build. No editar simultáneamente los mismos archivos o escenas. Registrar estado en docs/estado.md y decisiones en docs/arquitectura.md; commits pequeños, no sobrescribir cambios ajenos. Antes de cambios de contrato coordinar con quien escribe contenido. Claude debe informar archivos, pruebas ejecutadas y fallos reales, sin afirmar que compiló si no lo comprobó.

## 11. Pruebas y criterios de aceptación
- Carga: JSON inválido, ID duplicado, referencias faltantes, operación desconocida, nodo sin salida y destino inválido producen diagnóstico con ruta/ID; no iniciar partida con contenido inválido. Admitir ciclos intencionales con salida.
- Estado: acciones iniciales en cualquier orden, desbloqueos, confianza saturada, persistencia al cambiar escena, deduplicación de hechos/efectos, reinicio limpio.
- Tiempo: lectura/pausa no avanzan; entrevista cobra una vez por sesión; ida/vuelta suman 60; eventos cruzados una vez; cierre al límite y sin alta automática.
- Acuerdos: estados correctos, condiciones verificadas, pendientes no cuentan; alta confianza no compensa seguridad.
- Evaluación: probar ruta favorable, parcial e insuficiente, cierre temprano, omisión de Joaquín, riesgo grave con apoyo económico, falta de recursos pese a gestión pertinente, divulgación indebida; comprobar que UI refleja snapshot real.
- Unity: interacción y cursor correctos, textos legibles, regreso de vivienda, pausa, reinicio, sin errores de consola; prueba de build Windows fuera del editor. Usar tests EditMode si Unity Test Framework está disponible; si no, documentar pruebas manuales reproducibles. No declarar aceptación sin ejecución.

## 12. Entregables y pendientes
Entregar código compilable, escenas/prefabs conectados, fixture claramente marcado, catálogo JSON final cuando esté escrito, instrucciones de apertura/ejecución/build y checklist de pruebas. Pendientes: versión real de Unity y paquetes, guion completo, minuto del evento taxi, condiciones exactas de evaluación, balance y recursos artísticos. Las decisiones técnicas de este documento son propuestas para el MVP, no resultados de una inspección del proyecto. Fuentes: GDD_Trabajo_Social_v1.0.docx; Diseno_Caso_01_Elena_y_Joaquin_v1.0.docx; Casos.docx (pp. 3–4). No se dispone de validación profesional externa.
