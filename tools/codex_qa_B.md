# Encargo Codex B — correcciones QA (presentación/interacción/escenas)

Raíz: esta carpeta. Lee `CLAUDE.md`. NO ejecutes Unity ni los tests. Conserva SOLID y la arquitectura (GameBootstrapper único composition root, sin singletons nuevos ni `FindObjectOfType` como dependencia, la UI lee snapshots y emite comandos). Conserva UTF-8. Cambios mínimos, sin refactor general, sin tocar apartados visuales aprobados (UiTheme, estilos, escenas, materiales).

Archivos permitidos: `Assets/_Game/Scripts/Presentation/**`, `Assets/_Game/Scripts/Editor/**` (excepto `Editor/Art/**` salvo lo indicado en 3), `Assets/_Art/Layouts/hospital_layout.json` (solo lo indicado), `Assets/_Game/Tests/PlayMode/**` y su asmdef. NO toques `Domain/**`, `Application/**`, `case.json` ni `Tests/EditMode/**` (otro agente trabaja en ello en paralelo y expone este contrato; compila contra él aunque aún no exista):
```csharp
namespace TrabajoSocial.Application {
  public enum ActionAccess { Unknown, Waiting, Completed, Available }
  // ActionService (disponible como Services.Actions):
  public ActionAccess GetAccess(ActionDef action, CaseSnapshot snapshot);   // ignora ubicación
  public IReadOnlyList<ActionAvailability> GetUnlockedActions(CaseSnapshot snapshot, CaseDefinition definition); // Available, sin filtrar por ubicación
  // ActionAvailability.LocationId ; PendingEvent.Title (string, puede ser vacío)
}
```
Además el agente A cambia: el expediente muestra acciones desbloqueadas sin importar la ubicación; el diálogo devuelve en hojas la respuesta + los temas restantes (la opción «Volver a los temas.» desaparece en hojas); temas completados se retiran.

## 1. Interactuables: conocimiento, tiempo y ubicación (`Interaction/*`)
Causas: (a) `ActionInteractable.GetEntries` usa `GetAvailableActions` (filtra por ubicación actual); (b) el indicador (`Prompt`) se muestra siempre aunque la acción no sea conocida (p. ej. «Reunirse con la hija» a las 08:10); (c) la ubicación solo cambia al pisar una `LocationZone`, por lo que un anclaje junto a un pasillo/zona vecina puede quedar "fuera de ubicación".
Implementa, sin romper `IInteractable` existente (añade una interfaz opcional pequeña p. ej. `IRevealable { bool IsRevealed { get; } }` que `Interactor` consulta para ignorar candidatos no revelados):
- Para `ActionInteractable` (y derivadas) con `actionIds`: estado = mejor `GetAccess` entre sus acciones. Unknown en todas ⇒ NO revelado (sin indicador, no se puede apuntar). Waiting ⇒ revelado pero no ejecutable: al interactuar muestra una notificación clara («Todavía no es posible: <título>. Más tarde.» o similar; no inventes narrativa) y no abre menú. Available ⇒ menú solo con las acciones Available (ignora ubicación). Completed ⇒ comportamiento actual (revelado, «Nada que hacer aquí ahora»).
- Excepciones de revelado (objetos físicos obvios que se muestran siempre aunque no haya acciones): el teléfono (`ToolInteractable` Phone, mantiene su mensaje «Aún no tienes a quién llamar…»), los documentos (`DocumentInteractable`: Expediente, Interconsulta, Informe) y el escritorio/WAIT. Define esto con una propiedad virtual sobreescrita en las clases (no por ids ni etiquetas). Las puertas, reuniones, observaciones y personajes SÍ se ocultan mientras sus acciones son Unknown.
- Ubicación: antes de ejecutar una acción desde un interactuable, si `CurrentLocationId != action.locationId` y esa ubicación es local de la escena (`Bootstrapper.IsLocalLocation` o equivalente ya usado por `LocationZone`), ejecuta `SetLocationCommand(action.locationId)` y luego `PerformActionCommand`. Así un anclaje físicamente alcanzable nunca falla por ubicación. Aplica también a `SceneTransitionInteractable` si procede. Haz el cambio en un único lugar reutilizable.
- No permitir ejecutar acciones antes de cumplir requisitos: la ejecución sigue validada por `CaseSession`; muestra el error por notificación como hoy.

## 2. Salida del hospital hacia la vivienda
Diagnóstico: el anclaje `Door_Exit` está solo en la puerta secundaria de la oficina (door_11_6_0); la puerta del final del pasillo (door_0_1_90) —que un jugador toma como "la salida del hospital"— no es interactuable. Con el raycast real, la puerta de la oficina sí se detecta; el problema es de ubicación/accesibilidad del anclaje.
- En `hospital_layout.json` añade `"anchorKey": "Door_Exit_Alt"` a `door_0_1_90` (solo ese campo, formato del archivo intacto). En el constructor de mundo (`Editor/ProvisionalWorldBuilder.cs`, y si hace falta `HospitalLayoutClearance`/validaciones que iteran `anchorKey`), cuando exista un elemento con anclaje `<key>_Alt`, añade al GameObject interactuable de `<key>` un hijo `Anchor_Alt` con un `BoxCollider` en esa posición (tamaño según `HospitalLayoutClearance.InteractionBounds`, orientado correctamente; ajusta el ancho para cubrir la hoja de la puerta y ~1,1 m de fondo hacia el pasillo) SIN crear un segundo IInteractable (la etiqueta debe seguir siendo única en la escena). `Interactor` ya resuelve `GetComponentsInParent`.
- Valida que el nuevo anclaje no choque con el auditor (`HospitalArtAudit`/`HospitalLayoutClearance`): si el auditor de anclajes lo marca, ajusta lo mínimo.
- Indicador contextual: ya existe el indicador del HUD con la etiqueta de la acción; asegúrate de que, cuando INV09 pasa a Available por primera vez en la partida, se muestre UNA notificación «Visita domiciliaria autorizada: sal por la puerta del hospital.» (observa el snapshot en un presenter existente o en `GameFlow`; sin singletons ni polling costoso; una sola vez por partida/reinicio). Si en la vivienda MOVE_RETURN está disponible no hace falta aviso.
- Regreso desde la vivienda: verifica en código/escena que `Door_MOVE_RETURN` es detectable (lo comprobará la prueba física del punto 5).

## 3. Mensaje del evento (hija)
`EventMessagePresenter`: usa `PendingEvent.Title` como título del encabezado cuando no esté vacío (si está vacío mantén «Mensaje» / «Aviso del caso»). Nada más.

## 4. Conversación (cambios mínimos en `DialoguePresenter`)
El servicio ya devuelve en las hojas el texto de la respuesta más las opciones de los temas. Revisa `DialoguePresenter` para que: muestre `view.Text` siempre (la última respuesta del interlocutor queda visible sobre los temas), reinicie el scroll arriba al cambiar, y el texto «Elige tu respuesta» se mantenga. No cambies identidad visual.

## 5. Pruebas PlayMode con el controlador real (`Tests/PlayMode`)
- Actualiza `PlayModeDriver.ChooseDialogue` y lo que haga falta para el nuevo flujo de conversación (desde una hoja ya no existe «Volver a los temas.»; las opciones del destino aparecen directamente). No debilites aserciones de resultado.
- Nueva clase `PhysicalInteractionTests` (puede reutilizar el driver): con el jugador real (`PlayerController.Teleport`/`CharacterController.Move`, cámara orientada con rotación real, `Interactor` real) y pulsando la tecla de interacción mediante el Input System (usa un `Keyboard` de prueba o el mecanismo que ya use `PlayerInputReader`; si hace falta añade lo mínimo para inyectar entrada en pruebas, sin lógica de pruebas en producción más allá de un punto de extensión pequeño):
  1. Partida nueva: «Reunirse con la hija…» NO es detectable a las 08:10; el teléfono sí; el médico/Elena sí (si sus acciones están Available).
  2. Hablar con el médico y con Elena (sin llamar por teléfono) aparecen en el expediente («Acciones desbloqueadas») sin acercarse a esos objetos; tras desbloquear F_HOME aparecen las llamadas sin apuntar al teléfono.
  3. Desbloquear la visita (como ya hace `HomeVisitPreservesSessionAndReturnsToOffice`) y viajar a la vivienda: desde el pasillo (junto a la puerta del final) y desde la oficina (junto a la puerta norte), apuntando con el raycast real, comprobando `Interactor.CurrentTarget`/HUD, pulsando la tecla, eligiendo la acción en el menú con el botón, y comprobando carga de la escena Home. Luego regresar físicamente: caminar al anclaje `Door_MOVE_RETURN` (usa las rutas Home existentes), apuntar, pulsar, elegir «Regresar al hospital» y comprobar escena Hospital y ubicación.
  4. Antes de la autorización, la puerta de salida no es detectable; tras ella sí.
  Cada aserción con mensaje «BUG: …». Sin llamadas directas a `Interact()` en estas pruebas.
- Mantén las pruebas existentes pasando (ajusta solo lo estrictamente necesario por los cambios intencionales y lístalo).

Al terminar responde: archivos tocados, decisiones, límites y cómo verificar a mano.
