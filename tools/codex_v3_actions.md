# Encargo Codex — Acciones del expediente, descripciones y respiración (solo C#)

Lee `CLAUDE.md` (arquitectura). No puedes compilar: revisa tipos/usings con cuidado.

## 1. Datos nuevos en ActionDef (`Assets/_Game/Scripts/Domain/Content/ActionDef.cs`)
Añade `public string description = string.Empty;` y `public string channel = string.Empty;` ("" | "call" | "message" | "meeting"). Sin cambios de comportamiento de dominio. `ContentValidation` (Application/ContentValidation*.cs) valida que `channel` ∈ {"", "call", "message", "meeting"}.

## 2. Visibilidad de acciones de movimiento en el expediente
`Application/ActionService.cs` y `Application/Dossier/DossierService.cs`: una acción con `moveToLocationId != ""` solo se lista/ofrece (expediente, menú de acciones y `GetUnlockedActions` si lo usa el expediente) cuando `snapshot.CurrentLocationId == action.locationId`. Esto implica que «Regresar al hospital» (MOVE_RETURN, locationId=home) solo aparece estando en la vivienda, e «Ir a la vivienda familiar» (INV09) solo cuando el jugador está en la oficina y la acción está disponible. Mantén la separación existente entre conocimiento (`ActionAccess`), disponibilidad narrativa/temporal y ubicación física: el expediente sigue actualizándose sin raycast y sigue ocultando acciones desconocidas/bloqueadas. No reintroduzcas la necesidad de acercarse a un objeto. Los tests existentes de acceso no se debilitan; añade tests EditMode (`Assets/_Game/Scripts/Editor/Tests/DossierMovementVisibilityTests.cs`) con fixtures `FIXTURE_`.

## 3. Descripción y coste en la UI
`Presentation/Ui/DossierPresenter.cs` y `ActionMenuPresenter.cs` (y el servicio/view model que alimenta ambos, sin romper tests): si `ActionDef.description` no está vacía, muestra bajo el título una línea secundaria en texto pequeño (misma jerarquía visual existente, color secundario, sin rediseñar). El chip de coste real (`CostMinutes min`) ya existe: verifica que también aparece para WAIT en ambos y que el título ya no duplica el coste (el título actual de WAIT lleva «(30 min)»; el dato lo corrige Claude en case.json, tú no lo toques).

## 4. Respiración idle de Elena y Joaquín
Crear `Assets/_Game/Scripts/Presentation/Characters/BreathingIdle.cs` (MonoBehaviour, sin singletons): respiración sutil en columna/pecho/hombros del modelo (huesos humanoides por nombre como en `HospitalArtPose.FindBone`, o por `Animator.GetBoneTransform` si hay avatar humanoide válido; si falta un hueso, se omite sin errores).
- Math pura y testable en una clase estática `BreathingMath` (mismo archivo o aparte, sin UnityEngine salvo Mathf): `Offset01(float time, float phase, float periodSeconds)` → seno suave en [-1,1].
- Amplitudes: Spine ≈ 0.5°, Chest/UpperChest ≈ 0.9° (eje X local de inclinación del pecho), hombros ≈ 0.4° en contrafase; periodo configurable (Elena ≈ 4.8 s, Joaquín ≈ 4.0 s) y fase distinta por personaje. NO tocar manos, pies, cabeza, bastón ni puntos de contacto, ni posición de raíz/pelvis (sin desplazamiento ni clipping con cama/silla).
- Aplicar en `LateUpdate` como `bone.localRotation = baseLocal * Quaternion.Euler(offset)`, donde `baseLocal` se captura en `OnEnable` (pose bakeada de la escena). Si el modelo tiene Animator con controlador activo que reescribe los huesos, multiplicar sobre la rotación actual del frame en lugar de la base (documenta la rama en comentario). Respetar `Time.timeScale` no es necesario; usar `Time.time`.
- Integrar en los composers sin romper su flujo: Elena (hospital, `Editor/Art/HospitalArtCharacters.cs`, tras `SeatElena`/pose final) y Joaquín (sentado, vivienda: localiza en `Editor/Art/Home*.cs` dónde se crea y se sienta; si el composer del hogar comparte código con la vecina, adjunta solo a Joaquín). Añade el componente con `AddComponent` si no existe (idempotente en regeneraciones). Los demás personajes no cambian.
- Pruebas EditMode `BreathingMathTests.cs`: acotado en [-1,1], periodicidad, fases distintas dan valores distintos.

## Reglas
- Archivos permitidos: los citados arriba + `Application/ActionService.cs`, `Application/Dossier/*`, `Presentation/Ui/{DossierPresenter,ActionMenuPresenter}.cs`, `Presentation/Interaction/ActionInteractable.cs` (solo si imprescindible), `Presentation/Characters/BreathingIdle.cs`, `Editor/Art/HospitalArtCharacters.cs`, `Editor/Art/Home*.cs`, nuevos tests. NO tocar `Application/Dialogue/*`, `CaseState.cs`, `CaseSnapshot.cs`, `DialoguePresenter.cs`, `NotificationPresenter.cs`, `Presentation/Audio/*` (otro encargo en curso), case.json, escenas.
- Al terminar, lista archivos tocados y supuestos.
