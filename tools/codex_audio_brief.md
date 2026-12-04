# Encargo Codex: sistema de audio (Simulador Trabajo Social)

Raíz: esta carpeta. Lee antes `CLAUDE.md` (reglas SOLID/arquitectura) y la sección de componentes de `docs/Arquitectura_Tecnica_Trabajo_Social_v1.0.md` solo si la necesitas. No toques dominio ni contenido JSON.

## Recursos ya generados (no los regeneres)
`Assets/_Game/Resources/Audio/*.wav` (cargar con `Resources.Load<AudioClip>("Audio/<nombre>")`):
`amb_hospital`, `amb_home` (bucles de ambiente), `step_1..step_4`, `ui_click`, `ui_confirm`, `doc_open`, `doc_close`, `notify`, `event`, `phone_ring`, `phone_pickup`, `interact`, `transition`.
Configura los .wav (importer) con `Assets/_Game/Scripts/Editor/Audio/AudioImportConfigurator.cs` o similar si hace falta (ambientes: Streaming/CompressedInMemory + loop; efectos: DecompressOnLoad). No hay música de menú (no existe recurso libre verificado): NO añadir música.

## Qué implementar (C# en `Assets/_Game/Scripts/Presentation/Audio/`, asmdef Presentation existente)
1. Un servicio pequeño `IAudioService` (ISP) con: `PlayEffect(AudioCueId cue)`, `SetAmbience(AudioAmbience ambience)` (None/Hospital/Home), y una implementación `AudioService : MonoBehaviour` creada por `GameBootstrapper` (el único composition root; NO singletons estáticos nuevos, NO FindObjectOfType). Enum `AudioCueId` para los efectos.
2. Fuentes: una `AudioSource` de ambiente (loop, volumen bajo ~0,35) y una o dos de efectos (PlayOneShot). El volumen global ya se controla con `AudioListener.volume` (GameBootstrapper/SettingsPresenter): NO añadas otro control; solo respeta lo existente.
3. Sin duplicados: el bootstrapper persiste entre escenas (revisa cómo); al cambiar de escena o reiniciar el caso debe haber una sola fuente de ambiente y un solo AudioService. El ambiente cambia según la escena (Hospital → `amb_hospital`, Home → `amb_home`, MainMenu → ninguno) con un fundido corto (≤0,6 s, sin corrutinas colgadas al destruir).
4. Enganches mínimos (por eventos/inyección, sin lógica de caso en botones):
   - Pasos del jugador: en `PlayerController`, al caminar en suelo, cadencia ~0,5 s a velocidad normal, variando `step_1..4` y pitch ±5 %. Silencio si está quieto, bloqueado por modal o en el aire.
   - Interacción con objetos: `interact` cuando `Interactor` ejecuta una interacción.
   - Documentos: `doc_open`/`doc_close` al abrir/cerrar Expediente, Informe e Interconsulta (en `ModalPresenterBase.Open/Close` solo para esos tres, p. ej. mediante una propiedad virtual `OpenCue/CloseCue`).
   - Botones de interfaz: `ui_click` en `UiButton` al pulsarse (OnPointerClick/Submit), sin acoplar UiButton a un singleton: usa un evento estático de presentación o inyección sencilla (elige lo más limpio y justifícalo en un comentario corto). `ui_confirm` para «Confirmar»/«Presentar informe»/«Comenzar intervención» si es trivial; si no, ui_click.
   - Notificaciones: `notify` en NotificationPresenter; `event` en EventMessagePresenter al abrirse.
   - Teléfono: `phone_ring` al iniciarse la interacción telefónica (la llamada/ acción de teléfono existente) y `phone_pickup` al descolgar/entrar en el diálogo; localiza dónde se ejecuta esa acción.
   - Transición entre escenarios: `transition` en `SceneFlowController` al iniciar la transición entre hospital y vivienda (no al ir al menú).
5. Seguridad ante ausencia: si falta un clip (Resources.Load null) o no hay AudioService (p. ej. en tests EditMode), todo debe seguir funcionando sin excepciones ni warnings (usar null-object).
6. Pruebas EditMode nuevas (`Assets/_Game/Tests/EditMode/AudioFixtureTests.cs`, nombres con `Fixture`): todos los clips existen y duran >0; ambientes son loop y dura ≥10 s; AudioService no lanza sin clips; cambiar ambiente dos veces deja una sola fuente de ambiente activa. No debilites ni cambies pruebas existentes.

## Reglas de trabajo
- Archivos que puedes tocar: `Assets/_Game/Scripts/Presentation/**` (incluida la carpeta Audio nueva), `Assets/_Game/Scripts/Editor/Audio/**`, `Assets/_Game/Tests/EditMode/AudioFixtureTests.cs`, las `.meta` generadas. NO tocar escenas, `Scripts/Editor/Art/**`, ni otros tests.
- No ejecutes Unity ni los tests (lo hace el director técnico por MCP). Asegura que el código compile por inspección cuidadosa (TMP en ugui 2.0: `textWrappingMode`).
- Cambios mínimos, SOLID, sin dependencias nuevas. Al terminar responde con: lista de archivos tocados, decisiones y cómo verificar a mano.
