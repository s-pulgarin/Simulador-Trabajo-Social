# estado.md — Seguimiento compartido (Claude / Codex / usuario)

_Actualizar al cerrar cada tarea. Última actualización: 2026-12-03 (jueves). Entrega: viernes 2026-12-04._

## Estado actual
- Fase: **desarrollo autorizado**. Git local inicializado.
- Entorno verificado: Unity 6000.6.11f1 + URP; Unity MCP conectado (HTTP `127.0.0.1:8080`, instancia `Simulador Trabajo Social@896b1a3b1e96722e`); flujo Codex CLI 0.164 → compilación → MCP probado. Escena única `SampleScene` (sin modificar). Sin git.
- Paquetes útiles ya presentes: Input System 1.20.1 (handler nuevo únicamente), ugui 2.6 (TMP), Test Framework 1.4.6 y Newtonsoft 3.0.2 (transitivos).

## Orden de implementación (propuesto, pendiente de aprobación)
Principio: ruta vertical jugable cuanto antes; decorado al final.
| # | Bloque | Responsable | Estado |
|---|--------|-------------|--------|
| 0 | Estructura `Assets/_Game/*`, asmdefs, namespaces | Codex | **hecho** (commit B0+B1) |
| 1 | P0-a: DTOs, `ICaseRepository`/`JsonCaseRepository`, `ContentValidator`, fixture mínimo | Codex | **hecho**: 53 tests EditMode OK (Unity 6000.6) |
| 2 | P0-b: `CaseState`, `CaseSession`, comandos, `ConditionEvaluator`, `EffectApplier`, `CaseClock`, `ActionService` | Codex | **hecho**: 69 tests OK |
| 3 | P0-c: `DialogueService`, `ActionService` (confianza, onceKey, costes) | Codex | **hecho**: 88 tests OK |
| 4 | P0-d: `DossierService`, compromisos/recursos, cierre, `EvaluationService`, reinicio | Codex | **hecho** (B3+B4) |
| 5 | Tests EditMode de P0 (carga, tiempo, deduplicación, 3 rutas con fixture) | Codex → Claude ejecuta | **hecho**: 97/97 OK, consola sin errores |
| 6 | P1-a: `GameBootstrapper`, `SceneFlowController`, jugador 1ª persona, `Interactor`/interactuables | Codex | **hecho** (C1) |
| 7 | P1-b: UI por código: diálogo+confianza, HUD+reloj, menú de acciones, expediente, informe, resultados, menú, pausa, advertencia, ajustes | Codex | **hecho** (C2, C3); 150 tests EditMode OK |
| 8 | P1-c: escenas MainMenu, Hospital, Home (primitivas) vía `Tools/Trabajo Social/Build Provisional Scenes` | Codex (herramienta) + MCP (ejecución) | **hecho** (C4, C5); ver bug conocido |
| 9 | Integrar guion JSON real (`case.json`) y probar desenlaces | Todos | **en curso** |
| 10 | P2: ambientación low poly, audio discreto, build Windows | MCP/usuario | pendiente |
Alcance fijo: no recortar escenas ni mecánicas sin consultar.

## Decisiones de diseño adicionales (guion real, 2026-12-03)
1. Se elimina el computador de la oficina: interconsulta, expediente médico, expediente social e informe final son **documentos físicos interactivos**. El teléfono contacta familiares e instituciones.
2. La hija tiene una llamada inicial para coordinar una reunión presencial en la oficina (disponible desde las 12:00 p. m.).
3. Joaquín se entrevista por teléfono o en visita domiciliaria opcional; los otros dos hijos, por teléfono.
4. El mensaje de la hija pidiendo el taxi llega a las 11:00 a. m.
5. La interconsulta se presenta al comenzar la partida en una interfaz de contexto. Texto: Paciente Elena, 76 años; servicio solicitante Medicina interna; motivo: complicación respiratoria; alta médica prevista para hoy; requiere apoyo para movilidad, alimentación y controles posteriores; tres intentos de contacto con familiares sin respuesta; solicitud: valoración sociofamiliar e identificar condiciones de cuidado y apoyo para el regreso al domicilio.
6. `Assets/_Game/Content/Case01/case.json` es contenido ajeno: no modificar narrativa, condiciones, compromisos ni rúbrica sin consultar. Si una prueba falla por contenido, reportar el problema exacto antes de tocar el JSON.

## Bloqueos y problemas conocidos
- Guion completo, minuto/condiciones del evento taxi, rúbrica exacta y reglas críticas: pendientes del usuario/ChatGPT. Hasta entonces, solo fixtures `FIXTURE`.
- Unity MCP: tras recompilar hay que esperar `ready_for_tools`; al leer un `Rigidbody` el MCP registra un error inocuo de serialización (`TransformHandle`); si la sesión cae, `Window > MCP for Unity > Connect`. El servidor HTTP lo lanzó Claude con `uvx` (no persiste si se reinicia el PC).
- La escena `SampleScene` puede aparecer como modificada (sin guardar) tras pruebas; no guardar sin necesidad.

## Decisiones confirmadas por el usuario (2026-12-03)
1. Dimensiones de evaluación definitivas: **seguridad, cuidados, autonomía, análisis e intervención** (el GDD §9.2 queda superado en este punto).
2. `estado.md` vive en la raíz del proyecto (no en `docs/`).
3. Visita domiciliaria: 60 min de desplazamiento total = **30 min por trayecto**.
4. Confianza visible solo durante conversaciones, sin valores numéricos.
5. Hospital y vivienda son **escenas independientes**. No reducir alcance sin consultar.
6. El GDD válido es el PDF existente (`GDD_Trabajo_Social_v1.0.pdf`).
7. Git local (sin remoto); commit por bloque estable.

## Decisiones técnicas relevantes
- Se sigue íntegramente `Arquitectura_Tecnica_Trabajo_Social_v1.0.md`. Estado inicial de confianza 50 = provisional. `JsonUtility` por defecto; Newtonsoft solo si hace falta.
- Un `case.json` por caso, TextAsset referenciado desde catálogo serializado.

## Notas técnicas B0+B1
- JsonUtility deserializa `anyOf` recursivo (verificado con test). Newtonsoft solo inspecciona la forma del JSON antes de validar (enteros obligatorios, duplicados, tipos).
- `reportContains` acepta ids de hechos, riesgos, compromisos o recursos; los seguimientos (`followUpIds`) no tienen catálogo propio aún (pendiente de contrato).
- Codex limita sus ejecuciones a ~15 min: delegar bloques medianos.

## Contrato JSON (para el guion)
- Documentación: `docs/Contrato_JSON_v1.md`. Ejemplo válido ficticio: `Assets/_Game/Content/Case01/case_EJEMPLO_CONTRATO.json` (cargado y jugado de punta a punta en un test).
- Cambios respecto a la Arquitectura §6: `anyOf` de un solo nivel (`AnyOfItemDef`, sin anidar; Unity no admite DTO recursivos sin errores), `followUps` (catálogo), `risks[].unlockConditions`, `characters[].role`, `recommendations`, `criticalRules`, `commitments[].requirements`, `moveToLocationId`.

## Verificación P1 (2026-12-03)
- Play en Hospital (fallback): HUD con reloj 08:00, movimiento, prompt de interacción, aviso "Nada que hacer aquí ahora", menú de acciones con coste, diálogo con barra de confianza discreta (sin números), navegación de opciones, expediente: sin errores de consola.
- MainMenu renderiza (Jugar/Configuración/Créditos/Salir) sin errores.
- NO verificado en Play: viaje a Home, informe/cierre, resultados, pausa, ajustes, repetir caso (lógica cubierta por tests de dominio; UI pendiente de prueba manual).
- Bug conocido: el constructor de escenas deja `fallbackCatalog` (Hospital/Home) y `GameBootstrapper.catalog` (MainMenu) nulos. Las 3 escenas actuales fueron parcheadas a mano por MCP; **no volver a ejecutar el constructor** hasta corregirlo (reasignar el catálogo con `manage_components`).

## Próxima tarea
Corregir asignación de catálogo en el constructor; prueba manual completa MainMenu → Hospital → Home → informe → resultados → repetir; con el guion real: regenerar escenas y cablear `actionIds`.

## Actualización 2026-12-03 (D1/D2)
- Commit b675ba5: documentos físicos (sin computador), teléfono, interconsulta al inicio, mensajes de evento, constructor corregido (catálogo case01 asignado, verificado en Play: sin errores), 214/214 tests EditMode (incluye 61 del caso real).
- Escenas reconstruidas con case.json. Verificado en Play (Hospital): arranque sin errores y panel de interconsulta visible.
- NO verificado aún en Play: recorrido completo MainMenu → Hospital → Home → informe → resultados, pausa, reinicio (requiere manejo manual/GUI).
- Próxima tarea: recorrido manual en Play Mode y corrección de lo que aparezca.

## Actualización 2026-12-03 (recorrido Play Mode)
- Tests: 219/219 EditMode + 4/4 PlayMode (`Assets/_Game/Tests/PlayMode`, escenas reales, case.json sin modificar).
- PlayMode cubre: MainMenu→advertencia→Hospital; interconsulta inicial (no se repite al viajar); documentos físicos; teléfono (vacío al inicio, llamadas tras F_HOME); desbloqueo dinámico; visita (INV09→Home, estado conservado, observaciones OBS_*, regreso, +60 min); reunión con la hija ≥12:00; taxi 11:00 una vez; expediente; informe; resultados; reinicio; pausa/ajustes/Cerrar caso; volver al menú; consola sin errores.
- Bug corregido: tras "Volver al menú" el SceneComposer del MainMenu quedaba ligado a un GameBootstrapper duplicado (sin servicios). Añadido BootstrapperResolver.
- Corregido: glifo ✓/• ausente en la fuente TMP (ahora ASCII); mensaje del teléfono sin acciones.
- Iconos azules "T" = gizmos de editor (desaparecen con Gizmos off).
- Pendiente: integrar docs/case_v2.json cuando el otro agente lo entregue (revalidar, regenerar escenas, repetir pruebas); recorrido visual manual completo (mover jugador con ratón) no hecho: la cobertura es automatizada.

## Actualización 2026-12-03 (integración case v2 + contrato v1.1)
- Contenido activo: `Assets/_Game/Content/Case01/case.json` = `docs/case_v2.json` + 5 reglas de rúbrica v1.1 (analysis +4, safety +1; insertadas con script; textos de feedback redactados por Claude, pendientes de revisión). La v1 sigue en Git (commit 7ed6f9a). Validación C#: Errors=0, Warnings=0.
- Contrato JSON v1.1 (`docs/Contrato_JSON_v1.md`): `reportRelates`, `reportPriorityAtMost`; `schemaVersion` sigue en 1. Confirmaciones: los requisitos se validan solo en la transición a `confirmed` (Opción A); un compromiso ya confirmado no se invalida ni bloquea transacciones ajenas.
- Constructor: escenas con `[GENERATED] Functional` (se regenera) y `[ART] Persistent` (nunca se toca); migración única desde el formato antiguo; anclajes `Anchor_<tipo>_<id>`; menú Toggle Provisional Geometry; documentación en `docs/Ambientacion_Escenas.md`. Verificado: un objeto en `[ART]/Props` sobrevivió a una re-ejecución sin duplicados.
- Acciones v2 accesibles: INV05_TAXI en el teléfono, WAIT en el escritorio, INV01 carpeta médica, reunión, puertas, 5 observaciones (resumen del constructor en consola; verificación sin huérfanas).
- Pruebas: 310/310 EditMode, 4/4 PlayMode (escenas reales con v2).
- Decisión pendiente del usuario: las reglas de relaciones siguen la auditoría literal (evidencias de R_J_CARE: F_J_FOOD, F_N_FOOD, F_J_FOOD_MIN); excluyen F_OBS_FRIDGE/F_J_MOB_SELF.
- Limitaciones: sin validación profesional externa de la rúbrica; `F_OBS_*` con sourceId joaquin; ocultar la geometría provisional elimina sus colisiones (el arte debe aportar suelo y paredes).
- Próxima tarea: ambientación (importar assets en `[ART] Persistent`; no importados todavía).

## Actualización 2026-12-03 (inicio de ambientación: importación e inventario)
- Decisiones del usuario: F_OBS_FRIDGE y F_J_MOB_SELF cuentan como evidencia de R_J_CARE en la regla de relaciones (analysis); hechos `observation` muestran «Observación directa en vivienda» como fuente (solo UI, contrato intacto); textos de feedback se revisarán en pruebas manuales; la rúbrica sigue SIN validación profesional externa (advertencia vigente).
- Arte importado en `Assets/_Art/Imported/` (fuera de `_Game`; el constructor nunca lo toca): HospitalAssets_LowPoly (17 fbx modulares 2 m), HospitalRoomPack (14 fbx), LowPolyHospitalPack (27 fbx, escala real), LowPolyOfficeEssentials (48 fbx + 102 prefabs), LowPolyInteriorsFree/Dollhouse (316 fbx, 317 prefabs, módulos 1 m), Hodaart/Low Poly Character Collection 3 (10 personajes, 8 animaciones + controller). Prefabs antiguos reserializados (Tools/Trabajo Social/Art/Reserialize Imported Assets).
- Inventario: `docs/Inventario_Assets.md` y `.json` (Tools/Trabajo Social/Art/Generate Inventory). Hallazgos: Office Essentials: 101 materiales Standard (requieren conversión URP); HospitalRoomPack con escalas inconsistentes (cama 6 m); HospitalAssets: camas pequeñas (~0.54 x 1.4 m) frente a módulos de 2 m; LowPolyHospitalPack consistente (metros, pivote base); Dollhouse y Hodaart en URP/Lit. Demo scenes y scripts de terceros incluidos (avisos CS0618 de terceros en consola).
- Tests: 342/342 EditMode, 4/4 PlayMode. NO se ha distribuido mobiliario ni construido habitaciones: pendiente definir con el usuario distribución espacial y dirección artística.

## Bloque: Hospital artístico (2026-12-03)
- Layout único `Assets/_Art/Layouts/hospital_layout.json` (habitaciones, vanos, props, personajes, anclajes) leído por el constructor funcional y por el compositor `Tools/Trabajo Social/Art/Build Hospital Art` (escribe en `[ART] Persistent/_Composed`; `_ArtMode` oculta geometría y visuales provisionales). Orden de regeneración: Build Provisional Scenes → Build Hospital Art → guardar.
- Asignación de personajes aprobada en `docs/Asignacion_Personajes.md` (Elena 09 sentada en cama, médico 06 con atlas recoloreado en copia, recepcionista 04; Joaquín 08, hija 10, hijos 03/01, vecina 07 pendientes de vivienda/UI). Captura: `docs/Personajes_Hodaart.png`.
- Materiales de oficina convertidos a URP (104). Interactor con SphereCast. Puertas cerradas con hoja, paneles de luz emisivos, carriles libres validados por test.
- Pruebas: 365 EditMode y 4 PlayMode (recorrido físico por pasillo y vanos) en verde.
- Pendiente/visual: pizarra de oficina se ve como losa gris; recepcionista mira hacia la pared (orientarla al acceso); pies de Elena asoman junto a las barandillas; iluminación y decoración básicas; sin Idle animado en runtime (poses horneadas). Vivienda NO construida.
- Próxima tarea: revisión visual del usuario del hospital; luego vivienda.

### Corrección visual breve del hospital (aprobada por el usuario)
- Estética, combinación de assets y paleta APROBADAS. Recepcionista orientada al jugador con decoración y cartel; Elena con pies sobre el colchón; oficina con repisa, cuadro/cartel, documentos y pizarra blanca (sin computador); médico con >=0,8 m libres.
- Pruebas: 370 EditMode y 4 PlayMode en verde. Animaciones, iluminación definitiva y pulido: tras construir ambos escenarios. Vivienda: NO construida (el usuario define distribución y ambientación).

### Correcciones de orientación del hospital (revisión del usuario en Play Mode)
- Sillas de oficina/reunión y banco del pasillo orientados por detección automática de respaldo (`HospitalArtOrientation`) y `faceTarget`; zona de visita de Elena reducida; monitor sobre soporte; lavamanos de pared de la estación médica eliminado; auditoría sistemática (`HospitalArtAudit`: flotantes, enterrados, intersecciones, escala). Cambios en `hospital_layout.json` y compositor, persisten al regenerar.
- Elena: mira hacia +X siguiendo el eje largo de la cama, tronco recostado 27.5°, manos al regazo (mejor aproximación con diagnósticos; diagnósticos informativos solo con `HospitalArtPose.VerboseDiagnostics`).
- Hodaart: sin blendshapes; solo huesos L/R Eye y L/R Eyebrow; animaciones solo corporales (informe, sin implementar).

## Bloque: Vivienda artística (2026-12-03)
- Layout único `Assets/_Art/Layouts/home_layout.json` (sala 5x4 + comedor-cocina abiertos, dormitorio 4x4 y baño 2x3 con puerta, techo 2.6 m; fachada/entrada/acera pequeñas). Compositor `Tools/Trabajo Social/Art/Build Home Art` (reutiliza el del hospital). Orden: Build Provisional Scenes → cargar Home → Build Home Art → guardar.
- Paleta crema/beige, madera natural, luz natural; hogar modesto y cuidado. Joaquín (Character 08) sentado con bastón procedural; vecina (07) fuera junto a la entrada; hija ausente.
- 5 observaciones (nevera, cocina, bastón, baño sin adaptaciones, dormitorio con poco espacio libre) accesibles; conversaciones y regreso al hospital (vano abierto con hoja abierta como anclaje) verificados en PlayMode.
- Pruebas: 406/406 EditMode, 4/4 PlayMode. Capturas en `docs/capturas/` (cada espacio y vistas aéreas).
- Pendiente menor: muros con patrón de ladrillo muestran moiré (opción: yeso liso, a decidir por el usuario); intersecciones menores en auditoría (base de la placa, estantería/libros, mesón/horno, despensa/frascos; hospital: escritorio/papelera). Animaciones, audio final y pulido: después.

### Correcciones menores P1 (2026-12-03)
- Muros interiores y fachada de la vivienda en yeso liso crema (sin texturas); cocina alineada; intersecciones de auditoría corregidas; armario y vecina orientados; zapatos de Elena apoyados sobre el colchón (radios reales de apoyo del rig: tobillo 0.135 m sobre la suela).
- Decisión del usuario: Codex suspendido por cuota; Claude Code puede programar C# directamente (autorización explícita, sustituye la delegación obligatoria). La fachada puede permanecer en yeso liso.
- Pruebas: 413/413 EditMode, 4/4 PlayMode. Siguiente: idle de personajes de pie.

### Animaciones de personajes (2026-12-03)
- Inspección Hodaart: 8 clips humanoides (Dance 1/2, Greeting, Happy Walk, Idle, Jump, Running, Walking); solo Idle (6 s, bucle) sirve para personajes de pie. Expresiones faciales: sin blendshapes; solo huesos de ojos y cejas; sin sincronía labial ni sistema facial (no implementado, por decisión).
- Médico (06), recepcionista (04) y vecina (07) usan Animator con `Assets/_Art/Animation/StandingIdle.controller` (Idle en bucle, sin root motion, culling CullUpdateTransforms) + `Presentation/Characters/IdlePhase` (fase distinta por personaje). Movimiento medido en ejecución: <3 cm, en el sitio, sin intersecciones nuevas. Elena (recostada) y Joaquín (sentado) conservan pose estática natural. Compositor: `HospitalArtIdle.cs`; tests `StandingIdleFixtureTests`.
- Pruebas: 416/416 EditMode, 4/4 PlayMode. Siguiente: interfaces, iluminación, audio y build final.

## Bloque: Renovación visual de interfaces (2026-12-03)
- Identidad editorial/institucional: paleta aprobada (Primary #243E47, Secondary #527C80, Paper #F5F2EB, Accent #D5A66C, Alert #A64D48) centralizada en `UiTheme`; tipografía Roboto (Apache 2.0, TTF en `Art/Fonts`, TMP dinámico en `Resources/UiFonts` generado con `Tools/Trabajo Social/Generar fuentes de interfaz`; cubre tildes, ñ, ¿ ¡ « »). Estilos reutilizables: `UiSprites`, `UiButton` (estados normal/hover/foco/seleccionado/deshabilitado), `UiBuilder`, `UiSkin` (Dark/Paper), `CaseUiStyle`.
- Pantallas: menú (fondo = captura del hospital en `Resources/Ui/MenuBackground.png`, canvas propio para verse bajo aviso/configuración; degradado oscuro; Iniciar caso/Configuración/Créditos/Salir), aviso de contenido, interconsulta como hoja clínica, HUD (reloj, mira, indicador contextual con tecla, accesos Tab/Esc), menú de acciones, diálogo (panel inferior ≤43 % de alto, hablante, barra de confianza sin cifras, opciones numeradas con scroll y teclado/ratón), expediente (carpeta con pestañas, tarjetas por tipo de evidencia/estado, relaciones en dos pasos con guía y prioridades con Subir/Bajar), informe final (documento por secciones numeradas con confirmación aparte), resultados (desenlace destacado + 5 dimensiones con texto, color e icono; sin cifras), pausa, configuración, créditos, notificaciones y eventos.
- Decisiones menores: botón «Jugar» renombrado «Iniciar caso» (pruebas actualizadas); opciones de diálogo etiquetadas «N\ntexto» (pruebas actualizadas); créditos del equipo marcados como pendientes; tipografía «Roboto» acreditada. Dominio, JSON narrativo y rúbrica NO modificados; la UI se construye en runtime, por lo que regenerar escenas no la afecta.
- Verificación: 419/419 EditMode (3 nuevas: paleta, glifos del español, estados de botón) y 4/4 PlayMode. Capturas reales en `capturas_ui/` (herramienta `Editor/Ui/UiCaptureTool.cs`; ambas resoluciones 16:9 comparten composición porque el lienzo escala 1920x1080).
- Próximo: iluminación definitiva, audio, pruebas manuales y build de Windows.

## Bloque: Correcciones de UI, iluminación definitiva y audio (2026-12-03)
- Codex vuelve a programar C# (cuota restablecida). Correcciones: aviso sin «[Texto provisional]», botón «Comenzar intervención», panel de diálogo ≤37 % de alto, menú de acciones con altura adaptada, botones de cabecera más estrechos.
- Iluminación: hospital en blanco neutro, ambiente uniforme y una luz suave por luminaria (sin sombras, sin zonas oscuras ni quemadas); vivienda cálida (ambiente y luces ~3400 K, luces bajadas del techo, sol de ventana algo más intenso). Todo en `HospitalArtComposer.BuildLighting` y `HomeArtLighting` (repetible). Capturas: `capturas_ui/luz_*_nueva.png`, `15_hospital_luz_final.png`; fondo del menú regenerado.
- Audio (`Presentation/Audio`: `IAudioService`, `AudioService` creado por `GameBootstrapper`, null-object; 3 fuentes: efectos, ambiente con fundido 0,5 s, pasos). Respeta `AudioListener.volume`. Sin música ni voces. Verificado: menú sin ambiente, hospital reproduce `amb_hospital` (vol 0,35).
- Procedencia/licencia del audio: todos los WAV son obra original generada proceduralmente con `tools/generate_audio.py` (ruido filtrado y tonos sintéticos, sin recursos de terceros, sin atribución necesaria). No hay música de menú (no se usó ningún recurso externo). Fuente Roboto: Apache 2.0.
- Pruebas: 439/439 EditMode, 4/4 PlayMode. Pendiente: partida manual completa, créditos del equipo y build final (no generado).

## Bloque: QA manual — correcciones previas a la entrega (2026-12-03)
- **P0 viaje a la vivienda**: causa raíz — el único anclaje `Door_Exit` estaba en la puerta secundaria de la oficina, detrás de la mesa con documentos (los anclajes de Expediente/Informe interceptaban el rayo con el radio de 0,25 m) y la puerta del pasillo (la que un jugador toma como «salida del hospital») no era interactuable. Corrección: `Interactor` da prioridad al rayo exacto (la esfera solo asiste); el mismo interactuable de la salida tiene un segundo collider (`Anchor_Alt`, vía `anchorKey: Door_Exit_Alt` en `hospital_layout.json`) en la puerta del pasillo; la ejecución fija la ubicación del anclaje si difiere (`LocalActionExecution`); aviso único «Visita domiciliaria autorizada: sal por la puerta del hospital.»
- **Acciones desbloqueadas**: causa — el expediente usaba `GetAvailableActions`, filtrado por ubicación actual (que solo cambia al pisar una `LocationZone`). Nuevo `ActionService.GetAccess` (Unknown/Waiting/Completed/Available) y `GetUnlockedActions` sin ubicación; la ejecución sigue exigiendo ubicación.
- **Compromisos prematuros**: causa — `Snapshot.Commitments` contiene todos desde el inicio. Visible solo si el estado difiere del inicial; selección en el informe rechaza desconocidos.
- **Seguimientos**: `FollowUpDef.unlockConditions` (datos en `case.json`, equivalentes a los desbloqueos de riesgos R_E_CARE/R_ABUSE/R_J_CARE/R_ECON/R_AUTONOMY; **decisión de contenido pendiente de validar por el usuario**); selección de seguimientos desconocidos rechazada. Rúbrica y criterios intactos.
- **Indicadores**: `IRevealable`; Unknown ⇒ sin indicador y no apuntable; Waiting ⇒ indicador y aviso «Todavía no es posible…»; Available ⇒ menú. Siempre visibles: teléfono, documentos, escritorio.
- **Conversaciones**: `DialogueNavigation` (Application). Retorno automático en hojas (respuesta visible + temas restantes; los comandos antiguos de retorno siguen válidos), temas completados retirados (dinámico, persistente), excepciones estructurales por ramas con compromisos/recursos/preferencias, y siempre queda «Finalizar conversación».
- **Mensaje de la hija**: `EventDef.title`; EV_TAXI/EV_TAXI_MEET con título «Mensaje recibido por el hospital» y cuerpo adaptado (condiciones y efectos intactos).
- **Audio**: pasos (4 variaciones, `footstep_carpet`) y apertura/cierre de expediente (`bookOpen`/`bookClose`) sustituidos por grabaciones reales de Kenney (CC0); ver `docs/Audio_Procedencia.md`. Ambientes y botones no se tocaron.
- Pruebas: 461/461 EditMode (22 nuevas de regresión), 7/7 PlayMode (3 nuevas con controlador real: teclado E vía Input System, rayo real, HUD).
- Pendiente: segunda sesión de QA manual desde partida nueva; validar reglas de seguimientos y el volumen de los pasos nuevos al oído (no auditable por herramientas).

## Bloque: Narrativa v3 y mejoras finales de experiencia (2026-12-04)
- **Contenido**: 22 conversaciones v3 (323 nodos, 905 opciones, 1098 ramas) importadas con `tools/import_narrativa_v3.py` (solo reemplaza `dialogues`). Detalle, guards y desviaciones: `docs/Narrativa_v3_Integracion.md`.
- **Motor**: diálogos ramificados con destinos explícitos, variantes de texto por confianza, reentrada, `auto: FIN`, `repeat` con firma de elegibilidad, `onceKeys`, guards traducidos (`DialogueGuards`). El esquema legacy se conserva para fixtures.
- **Experiencia**: máquina de escribir 35 car./s con tecla de salto independiente y opciones tras terminar; blips por personaje; llamadas con «Llamando a…», tono, conexión y desconexión (sin tiempo simulado extra); avisos de progreso agrupados y sin spoilers; «Nueva observación registrada»; expediente sin acciones desconocidas y «Regresar al hospital» solo en la vivienda; descripción y coste de WAIT; respiración idle de Elena y Joaquín.
- **Audio**: 7 WAV procedurales originales (`tools/generate_audio_v3.py`), sin terceros.
- **Pruebas**: EditMode 718/718, PlayMode 7/7 (+1 prueba PlayMode de presentación del médico: 8/8). Rutas del caso real reordenadas por la ausencia de menú de temas (sin debilitar aserciones).
- **Pendiente de QA manual (no verificable por herramientas)**: sensación de 35 cps; calidad/volumen de blips, tono de llamada y aviso; aspecto de panel de llamada y notificaciones; sutileza de la respiración (sin clipping); lectura narrativa de variantes por confianza; guards traducidos (decisión nuestra, validar).
- No se generó build. Próximo: sesión de QA manual del usuario y correcciones.

## Bloque: QA 3 — llamada a Joaquín bloqueada y llamadas agotadas (2026-12-04)
- **Causa raíz (Joaquín)**: `INV04` exige `F_HOME`, que solo otorga preguntar a Elena con quién vive (`EL_010`, vía `EL_002/003/PRIV` en la 1ª entrevista o `EL_110_R01` en reencuentros). La condición narrativa es correcta. El fallo era del motor: las opciones de navegación del reencuentro (`EL_AGAIN_R02/R03` → `EL_110`) quedaban ocultas para siempre al elegirse una vez (`TakenChoices` con firma sin cambios) aunque el destino aún tuviera temas pendientes; con una 1ª entrevista sin `EL_010` y una 2ª visita que entró a `EL_110` sin elegir `R01`, `F_HOME` era irrecuperable. Auditoría de todos los diálogos con reentrada: los demás efectos de la 1ª entrevista siguen alcanzables desde los hubs (solo `disclosure_minor`, `unsafe_disclosure` y `F_J_DAUGHTER` no, por ser penalizaciones/revelaciones intencionadas).
- **Corrección**: opción de navegación pura (rama sin efectos) ya elegida sigue ofrecida si su destino ofrece contenido pendiente (recursivo, sin ciclos, solo entre entrevistas); sin cultivo de confianza/hechos. `case.json`, narrativa y condiciones intactos.
- **Llamadas agotadas** (todas las `channel: call`): `DialogueBranches.HasPendingMatters` (entrevista nueva: nodo de reentrada con alguna opción visible no `always`); `ActionService.GetAccess/IsUnlocked(…, definition)` devuelve `Completed` si ya se hizo y no hay asuntos pendientes (oculta del expediente/indicador y rechazada sin coste). Sin booleano de llamada realizada: se rehabilita sola al cambiar el estado (cambia la elegibilidad de ramas).
- Pruebas: EditMode 735/735 (+17 nuevas en `DialogueReentryAndCallExhaustionTests`: F_HOME recuperable, sin cultivo, 10 llamadas reales, rehabilitación, rechazo sin minutos); PlayMode 8/8.
- Pendiente: QA manual (verificar en partida que Joaquín aparece y que las llamadas se retiran/reaparecen con sentido).
