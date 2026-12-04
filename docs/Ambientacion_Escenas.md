# Ambientación de escenas

## P1: acabado, apoyos y orientación (2026-12-03)

Decisiones autónomas: todos los paños de vivienda, incluida fachada, usan geometría plana
con material URP propio sin ningún mapa y smoothness 0.12; crema #EADFC8, baño beige
#D8C7A5. Se evita también el relieve del módulo BrickWall, que no desaparece retirando
solo el atlas. Fachada lisa con rodapié de madera; techo plano blanco hueso a 2.6 m.
Se conservan perímetro, vanos, distribución, paleta y espesores del layout.

Cocina: conjunto continuo en la pared este, de sur a norte: horno, fregadero, módulo bajo,
nevera y despensa. Encimera y horno terminan a 0.90 m; el compositor mide el plano horizontal
del fregadero y ajusta solo la altura de su visual a 0.90 m, conservando el grifo.
Se amplían módulo y encimera para cerrar el hueco hasta la nevera, sin mover OBS_KITCHEN
ni OBS_FRIDGE. Horno independiente junto al fregadero, sin quedar dentro del módulo bajo;
muebles crema, encimera de madera y electrodomésticos de la familia cerámica existente.
Libros y los mismos tres víveres pasan a la superficie superior real de sus estanterías,
mediante supportId; no se exceptúan intersecciones de la auditoría por tratarse de estantes.
La papelera de oficina pasa a z=3.55, separada del escritorio y fuera del carril.

Los detalles de encimera, sofá, taza y pantalla se agrupan en Props/Details: dejan de
incrementar los bounds del soporte después de colocar la placa. Esto evita interpretar
la altura del cuenco/tabla como superficie de encimera y el falso enterramiento de la placa.
HospitalArtAudit conserva todas sus tolerancias y excepciones; no se silencian hallazgos P1.

Armario: los tiradores de la malla fuente están en -Z local (x aproximadamente ±0.06 m,
y=0.91..1.13 m). Se registra offset 180° en HospitalArtOrientation; faceTarget hacia el oeste
expresa yaw funcional 270° y conserva yaw físico 90°, que ya abría hacia la habitación.
El test mide los tiradores importados, la separación lateral de más de 0.70 m y el carril.
Vecina: faceTarget apunta al spawn real de llegada (2.5, 1.3 en X/Z), dirección inversa
del vector spawn→vecina; yaw aproximado 330.95°. El test mide su frente facial real (<20°).

Elena: HospitalArtFootMesh selecciona vértices por influencia de los huesos Foot y sus
descendientes (peso acumulado ≥0.25), hornea la malla posada y mide cada suela en mundo.
La búsqueda incluye ese mínimo en altura y puntuación, con objetivo colchón +0.001 m
y tolerancia numérica existente de 0.0001 m. Se amplían candidatos de muslo/tobillo sin
relajar límites de pelvis, apoyos, margen, rodilla, manos o cabeza de K6/M1/N3.
No se cambian reglas de Domain/Application ni se añaden objetos funcionales o evidencias.

ArtP1FixtureTests añade siete casos EditMode: superficies lisas, auditoría real de ambas
escenas, continuidad/alturas de cocina, tiradores/acceso del armario, cara de vecina y
vértices reales de ambos zapatos. Los 406 tests previos permanecen sin modificar.
Verificación estática: layouts, rutas, inventario y referencias C# con Roslyn sin diagnósticos.
No se ejecutó Unity: compilación del editor, tests existentes/nuevos, auditoría real y revisión
visual quedan pendientes de regenerar ambas escenas. No se certifican resultados de malla
ni ausencia de avisos hasta ejecutar esas pruebas; no hay excepciones inevitables añadidas.

## Vivienda: layout L1 y conexión funcional

Fuente: `Assets/_Art/Layouts/home_layout.json`, esquema 1 compartido con el hospital.
Metros, X este, Z norte, suelo y=0, módulos Dollhouse de 1 m y techo interior de 2,6 m.
Las habitaciones son `open_plan` (x=0..9, z=0..6), `bedroom` (0..4, 6..10),
`bath` (4..6, 6..9) y `exterior` (0..9, -3..0). El exterior no lleva techo.
Las subzonas decorativas `living` (5×4), `kitchen_dining` (4×4) y `hall` (9×2)
son rectángulos dentro de `open_plan`: no generan muros ni zonas funcionales adicionales.
Solo dormitorio y baño tienen cerramientos interiores. Fachada con dos ventanas;
porche/acera de 9×3 m, cierre bajo y dos fragmentos de fachadas vecinas como fondo.

Campos opcionales nuevos: `scene`, `zones`, `subzones`, `routes`; en elementos,
`openingWidth/Height`, `interactionSize/Offset` (bounds mundiales, sin aplicar yaw),
`pose`, `seatId` y `lightRange/Intensity/Temperature`. Los elementos siguen usando
centro horizontal y base vertical, `assetSize` real del inventario y `scale` por eje.
Los valores ausentes conservan el comportamiento del hospital. Home declara 89 elementos.
Puerta de entrada: marco de 1,6 m, vano libre de 1,4×2,15 m; dormitorio y baño:
marcos de 1,4 m, vanos libres de 1,2×2,15 m, sin hojas interiores para accesibilidad.
El compositor L2 debe ajustar los módulos por bounds, rellenar antepechos/dinteles de ventanas
y aplicar crema/beige en materiales propios; las referencias BrickWall no implican ladrillo visto.

Decisión del director técnico aplicada: la entrada permanece ABIERTA. La hoja de retorno
se sitúa a 90° junto a la jamba exterior, fuera del carril central de 1 m.
`Door_MOVE_RETURN` corresponde a esa hoja, no al hueco. Spawn: (2,5; 0,05; 1,3), yaw=0.
Una sola `LocationZone home`, centro (4,5; 1,3; 3,5), tamaño (9,4; 2,6; 13,4),
cubre interior, porche, acera y vecina. El raycast del Interactor mantiene la línea de visión.

Correspondencias del plan real (nombres bajo `Interactables/home`):

| Anclaje funcional | Clave del layout | Soporte |
|---|---|---|
| Anchor_Character_INV09_TALK | Npc_joaquin | Hodaart 08 sentado en joaquin_chair |
| Anchor_Character_INV08_HOME | Npc_neighbor | Hodaart 07 exterior; agrupa también INT03_HOME |
| Anchor_Door_MOVE_RETURN | Door_MOVE_RETURN | Hoja exterior abierta |
| Anchor_Observation_OBS_FRIDGE | Observation_OBS_FRIDGE | Nevera |
| Anchor_Observation_OBS_KITCHEN | Observation_OBS_KITCHEN | Encimera/placa vacía |
| Anchor_Observation_OBS_CANE | Observation_OBS_CANE | procedural_cane junto al sillón |
| Anchor_Observation_OBS_BATH | Observation_OBS_BATH | Lavamanos; sin adaptaciones |
| Anchor_Observation_OBS_BED | Observation_OBS_BED | Cama doble; paso lateral de unos 0,73 m |

No hay hija ni otros NPC. La alacena solo contiene tres víveres; pan y café en la mesa,
sin comidas preparadas en la encimera. L2 crea el bastón y el pan procedurales,
la pose de Joaquín sobre su sillón y las luces según los puntos declarados.
Los muebles bajos/decorativos pequeños carecen de collider artístico; los anclajes
mantienen sus BoxCollider independientes, dimensionados en el layout y fuera de los carriles.

Regeneración: **Build Provisional Scenes → Build Home Art → guardar**.
L2 elimina la dependencia inicial de `_ArtMode` en el constructor funcional: Home usa siempre
su layout, también con geometría provisional. El compositor crea `[ART] Persistent/_ArtMode`
y aporta suelo/arquitectura con colisiones antes de caminar. No hace falta una segunda
regeneración funcional inicial. Abrir Home en modo edición para ejecutar su menú de arte.
GENERATED y ART siguen separados; el constructor nunca edita el arte persistente.

`HomeRoutes` en GENERATED contiene waypoints por nombre de anclaje, desde el spawn hasta
un punto de pie libre a ≤2 m. El driver PlayMode vuelve por la ruta anterior y recorre la siguiente,
falla ante bloqueo físico y verifica raycast al anclaje; la visita incluye el exterior de la vecina.
Las validaciones EditMode cubren referencias del caso real, cinco observaciones, dimensiones,
assets, personajes, carriles, espacio de pie, línea de visión, zona y ausencia de muro sala/hall.
Codex verificó JSON, existencia de assets, bounds y rutas mediante análisis estático;
compilación, EditMode, PlayMode y revisión visual quedan pendientes en Unity.

K6: recepción orientada al vano y decorada; oficina con repisa, documentos, placa y pizarra blanca mate; médico en (15.20, 0, 4.65), a 0.80 m del escritorio; Elena extiende las piernas en el eje de la cama y valida bounds completos/pies sobre colchón (margen mínimo 0.02 m, altura mínima +0.01 m), con valores reales registrados al regenerar; pruebas EditMode pendientes de ejecución en Unity.

## Compositor de arte de la vivienda

L2: `Tools/Trabajo Social/Art/Build Home Art`, con Home abierta en modo edición.
Sin diálogos ni guardado automático. El mismo compositor del hospital se parametriza
por escena/layout y selecciona arquitectura, materiales, detalles e iluminación domésticos.
El menú del hospital conserva su flujo y sus módulos. Orden: **Build Provisional Scenes →
Build Home Art → guardar**. Ejecutar dos veces para comprobar idempotencia.
Solo se sustituye `_Composed`, bajo `[ART] Persistent`, con Architecture, Props, Characters,
Lighting y Signage. Se conserva el resto de ART y se crea `_ArtMode`.
GENERATED conserva estructura, posiciones y componentes; únicamente se apagan sus
ProvisionalGeometry/ProvisionalVisual, como en el hospital. La direccional provisional
ART/Lighting/Directional Light se desactiva en Home; se conserva el sol nuevo de `_Composed`.

Paredes crema #EADFC8/beige #D8C7A5, zócalos de madera, techo blanco hueso a 2,6 m,
tablones de roble Dollhouse en baldosas de 1 m alineadas por bounds (cara superior y=0).
Baño con suelo continuo; acera diferenciada y calle sencilla de asfalto cálido.
Muros se ajustan por bounds reales; jambas y dinteles usan módulos estructurales Dollhouse,
con vanos libres explícitos de 1,4 m en entrada y 1,2 m en dormitorio/baño.
Las ventanas conservan su módulo Open_Window, con antepecho y dintel sólidos y dos postigos
Open_Shutter abiertos contra fachada. Los vanos llevan moldura Open_Frame sin collider adicional.
No hay hojas interiores; la hoja exterior queda abierta 90° en su posición L1.
Los colliders simples siguen el layout; ventanas y paños cierran el perímetro, suelos sostienen
al jugador, decoraciones y bastón carecen de collider artístico. El anclaje del bastón mantiene
su collider funcional independiente. No se añaden evidencias ni acciones.

Materiales URP/Lit propios en `Assets/_Art/Materials/Home/`: paleta nombrada y copias por
categoría/material de origen. Se retira el atlas frío de muebles y muros, conservando en el
suelo su textura de madera. Vidrio, fotos, plantas y etiquetas pequeñas conservan originales.
Joaquín y vecina conservan materiales y atlas íntegros. No se editan Imported ni importadores.
Los materiales se generan al ejecutar el menú; Codex no ha creado archivos .mat a mano.

Detalles: fotos familiares discretas, reloj, cortinas claras, alfombra, libros y cojín;
televisor apagado sobre TVUnit; alacena con exactamente tres víveres; encimera con placa,
tabla, cuenco vacío y paño. Cesta con tres panes procedurales, taza con disco de café y
hervidor sobre la mesa del comedor. Nevera cerrada, baño sin adaptaciones, cama y armario
en posiciones L1 (paso lateral reducido). Se mantienen las dos fachadas vecinas parciales,
cierre bajo, felpudo y número de casa TMP 3D; la dirección del layout es utilería ambiental.

Bastón: cilindro de madera de 0,85 m, inclinación 9°, mango curvo de seis segmentos y contera
oscura apoyada en suelo. A unos 0,58 m del centro del sillón/Joaquín, sin atravesar el sillón
según bounds de inventario; auditoría de bounds reales al componer.
Joaquín 08: Idle muestreado, Animator retirado y pose sentada sobre superficie horizontal
medida del sillón; pelvis a +0,06 m, muslos casi horizontales, rodillas próximas a 90°,
plantas estimadas a suelo, columna erguida y manos al regazo mediante dos segmentos.
Vecina 07: Idle muestreado de pie en el exterior, mirando al acceso; sin Animator en runtime.
Solo dos personajes físicos cubren las tres conversaciones de Home.

Luz: sol suave cálido con sombras al 35%, cielo procedural luminoso, ambiente trilight cálido,
puntos del layout y rellenos interiores junto a ventanas/lámpara, todos sin sombras.
Los rellenos compensan la oclusión de techos y muros; no se realiza bake de iluminación.
Se limpian MonoBehaviours importados antes de añadir TMP y se registra la cuenta eliminada.
La auditoría M1 compartida informa orientación, bases, soportes, alturas y solapes;
incluye bastón y pan. La pose informa pelvis/asiento, pies/suelo, rodillas y manos/regazo,
y avisa si el centro de los muslos atraviesa el asiento. Se resumen objetos y materiales nuevos.

Decisiones L2: mismo orquestador y utilidades, sin duplicar el compositor; arquitectura de Home
separada por su escala, vanos y ventanas. `update_home_l2.py` reaplica solo supportId,
wallMounted y faceTarget; no mueve muebles ni rutas. Ajuste mínimo del constructor:
Home siempre usa su layout, por lo que el flujo pedido funciona desde la primera regeneración.

Verificación de Codex: referencias de assets, nueve acciones/cinco observaciones/tres diálogos,
dos personajes, paleta y geometría estática sin errores; referencia C# mediante Roslyn sin
diagnósticos, sin iniciar Unity. Tests EditMode nuevos prueban el plan de composición real,
paleta, bastón y rig sintético sentado; no se han ejecutado en Unity.
Limitaciones: el test puro de composición valida datos/dispatch, no instancia todas las mallas.
La pose utiliza radios de apoyo aproximados y la altura de asiento medida; revisar ropa, manos,
pies e interpenetración con el sillón real. Los bounds de ensamblajes (horno dentro del mueble,
objetos en estantes, panes en cesta) pueden producir avisos conservadores de solape.
Claude debe compilar y ejecutar EditMode/PlayMode, recorrer todos los anclajes, repetir el menú
y revisar colores, luz/cielo, orientación/poses, bastón, nevera, baño, cama y vano de entrada.

## Compositor de arte del hospital

Con Hospital abierta en modo edición, ejecutar
`Tools/Trabajo Social/Art/Build Hospital Art`. No abre diálogos ni guarda la escena.
Regenera únicamente `[ART] Persistent/_Composed`, con Architecture, Props, Characters,
Lighting y Signage. Conserva los demás hijos de ART. Crea `_ArtMode`, desactiva
ProvisionalGeometry/ProvisionalVisual bajo GENERATED y apaga las luces direccionales
de Hospital. El constructor funcional reconocerá `_ArtMode` al regenerarse.

Los módulos se alinean por centro horizontal/base vertical usando bounds reales.
Muros: módulo inferior de 2 m y banda superior; passages abiertos con columnas y dintel.
Los door conservan el marco y reciben una hoja cerrada de 1.24 × 2.4 × 0.06 m,
BoxCollider sólido y tirador. La salida queda a z=5.95, del lado interior de oficina;
el compositor no mueve los anclajes funcionales. Material: Architecture/Door_Leaf.mat.
Suelo y techo continuos se derivan de los rectángulos del layout.
Las raíces de props y NPCs conservan las coordenadas del layout; solo se desplaza su visual.
Los prefabs de personajes se resuelven por characterIndex (9, 6, 4); las rutas y
assetSize originales siguen siendo las referencias de inventario conservadoras de K1.

K3 no llama OfficeMaterialConverter: conserva Imported y sus importadores.
El médico recibe materiales propios Characters/Character06_Doctor_*.mat y la copia
Assets/_Art/Textures/Characters/Character06_Doctor.png. Se lee el atlas mediante
RenderTexture/ReadPixels, sin habilitar lectura ni reimportar el original.
HSV: rojo/granate H<20° o H>340°, S>0.45, V>0.25 → blanco hueso con sombras;
azul claro H190–225°, S0.12–0.65, V>0.55 → verde sanitario.
La selección HSV se limita a regiones UV de triángulos entre pelvis y cuello,
con margen para las mangas; las piezas rígidas de cabeza conservan su material original.
El test conserva piel #D9935A y cambia chaqueta #9E2B25; comprobar visualmente
piel, pelo, gafas, pantalón y zapatos del atlas real al ejecutar el menú.
Whiteboard/Corkboard sin textura reciben marco gris y cara blanca mate/corcho,
con materiales propios en Props. No se editan sus prefabs.

Diagnóstico estático: Character 09 y 06 tienen animationType: 3 (Humanoid);
Character 09 contiene mixamorig:Hips, Spine/Spine1/Spine2, Head, Left/RightUpLeg,
Left/RightLeg, Foot, Arm, ForeArm y Hand. K2 sí encontraba el anclaje Npc_elena;
la causa visual exacta no puede confirmarse sin Unity. K3 retira Animator antes de
posar para evitar restauraciones; resuelve huesos por nombre con cualquier namespace,
falla ante cadenas incompletas y registra una jerarquía por personaje.
M1 sustituye la pose anterior de Elena: mira hacia los pies (+X), cerca del cabecero oeste,
tronco recostado 27.5°, caderas abiertas 8°, rodillas unos 5.7° y manos hacia el regazo.
La superficie del colchón se mide por área de triángulos horizontales superiores;
pelvis a +0.10 m. Se recalculan bounds con BakeMesh y se registran pelvis, colchón,
cabeza y Renderer.bounds.max.y; se exige margen de cabeza de 0.20 m a las paredes.
Médico/recepcionista conservan Idle muestreado y brazos relajados.

No se instancia overhead_light.fbx: paneles emisivos cálidos 1.2 × 0.05 × 0.3 m
a ras del techo, cada 3 m en el pasillo y dos centrados por habitación.
Se conservan los Point Lights por habitación, sin sombras.
El log final K3 cuenta objetos descendientes por grupo, personajes, nuevos materiales/
texturas y MonoBehaviours de terceros eliminados. En regeneraciones los assets se
reutilizan; los logs del médico identifican también las rutas actualizadas.
TMP se añade después de limpiar scripts de terceros.
Prueba K1 actualizada a 9/6/4. Pruebas K3: píxeles HSV/piel/alpha, búsqueda de huesos,
ángulos de piernas y medición del colchón. No ejecutadas por Codex.
Integración: ejecutar el menú dos veces, comprobar logs y revisar pose, ropa, paneles,
puertas, pizarra/corcho, colisiones y acceso a anclajes; guardar manualmente.

`Tools/Trabajo Social/Build Provisional Scenes` abre MainMenu, Hospital y Home existentes.
Reemplaza únicamente la raíz exacta `[GENERATED] Functional`. Crea `[ART] Persistent` si falta,
con Architecture, Props, Lighting, Characters y Audio; si ya existe, no cambia sus hijos.
Las demás raíces se conservan. La luz direccional inicial se crea en ART/Lighting solo al crear
una escena o migrar el formato antiguo. No se vuelve a ajustar su intensidad ni orientación.

La primera migración reconoce el SceneComposer antiguo sin la raíz GENERATED y registra
un mensaje. Solo reconstruye desde cero si todas las raíces pertenecen al constructor antiguo.
Si encuentra raíces desconocidas se detiene antes de borrar: moverlas a ART y respaldar el arte
antes de migrar. ART se conserva también en esta migración. Los nombres reservados identifican
propiedad, por lo que no deben usarse para arte.

## Contenido generado

### Orientación de modelos: convención yaw = frente, faceTarget, auditoría

En el hospital, `yaw` expresa el frente funcional: hacia dónde mira quien se sienta,
o desde dónde se utiliza un mueble. `faceTarget: {"x": ..., "z": ...}` es opcional;
el cargador calcula `atan2(dx,dz)` en grados y prevalece sobre yaw. Un objetivo coincidente
conserva el yaw declarado. La vivienda conserva su comportamiento y sus datos.

`HospitalArtOrientation` combina vértices de todos los MeshFilters en espacio local de la
raíz mediante MeshUtility, sin cambiar importadores. Sobre el 55% de la altura compara
masa alta ponderada por altura y distancia en ±Z y ±X; el desequilibrio dominante marca
el respaldo. El frente es el contrario y se compensa con un frontOffset cardinal.
Registra una detección por asset y regeneración. Una malla simétrica sin respaldo usa 0°
con aviso para revisión visual. Los demás muebles usan tabla por asset, por defecto 0°;
Corkboard tiene 90° porque su espesor local está sobre X.

`wallMounted` orienta hacia la normal interior del muro más cercano. La colocación final
usa bounds reales, cara interior del muro y holgura de 0.005 m; el JSON guarda la misma
colocación calculada por inventario. El médico conserva posición y apariencia.
El carro ECG se aparca al este, con ≥0.35 m de separación lateral de su silla por inventario.
`supportId` declara superficies de apoyo: después de instanciar se resuelven en orden,
incluidas pilas; se alinea la base con el máximo Y real del soporte y se rechazan ciclos.
El monitor reducido al 80% queda sobre la mesilla, mirando hacia la cama; se retira su planta.
La cama conserva su huella y reduce solo Y al 97% (altura de inventario 0.994 m),
dentro del rango de auditoría 0.5–1.0 m; la pose vuelve a medir la superficie del colchón.
Se eliminan sillón y silla de ruedas de la habitación, lavamanos de la estación médica
y suculenta flotante del pasillo. Quedan dos sillas de visita separadas 1.05 m entre centros,
con ≥0.6 m de separación a la cama por bounds de inventario.

La auditoría automática cubre todos los props, incluida recepción, y excluye arquitectura.
Informa base flotante/enterrada >0.02 m respecto a y o soporte, alturas por categoría y pares
con solape >0.05 m en los tres ejes tras retraer 0.02 m cada extremo Y.
Solo admite apoyo declarado a ≤0.02 m y silla orientada hacia mesa/escritorio con penetración
≤0.30 m. Informa IDs y total; también detecta monitor sin soporte y separación al muro.
Los bounds son conservadores: revisar los avisos con la geometría real antes de mover props.

Decisiones M1: modificaciones limitadas a Editor, hospital_layout.json y estas dos secciones
de documentación pedidas expresamente (esta página y Asignacion_Personajes.md).
`Editor/Art/update_hospital_m1.py` reaplica las correcciones del hospital de forma idempotente;
`Editor/Tests/verify_hospital_m1.py` verifica estáticamente inventario, assets, carriles,
spawns, rutas y espacio del médico. Resultado: 132 elementos, cuatro carriles, cero errores.
No se ejecutó Unity, ni compilación, ni EditMode, ni auditoría de mallas reales.
La pose mantiene pelvis objetivo +0.10 m (ajuste máximo ±0.04 m), margen de cama ≥0.02 m
y cuerpo/pies ≥0.01 m sobre colchón; valores reales y avisos de auditoría pendientes de Build Hospital Art.

GENERATED contiene SceneComposer, presenters, jugador y cámara, bootstrapper en MainMenu,
zonas LocationZone, spawns y los anclajes de interacción. El bootstrapper se desprende de su
padre al arrancar para poder persistir entre escenas sin conservar la UI de MainMenu.
Las referencias de catálogo se reasignan y se leen para verificar antes y después de guardar.

`ProvisionalGeometry` contiene habitaciones, pasillos y rótulos provisionales.
`Interactables/<locationId>/Anchor_<tipo>_<id>` contiene los interactuables con collider independiente.
El ID es la primera acción agrupada o el DocumentKind para documentos sin acción.
Cada anclaje contiene `ProvisionalVisual`, con su malla y rótulo provisionales.
INV01 corresponde a la carpeta médica; INV05_TAXI al teléfono; INV05_MEET a reunión;
WAIT tiene un escritorio propio y conserva su condición repetible del JSON.

`Tools/Trabajo Social/Toggle Provisional Geometry` oculta o muestra ProvisionalGeometry y todos
los ProvisionalVisual de la escena activa. Admite Undo y no muestra diálogos. Los colliders de
anclajes y zonas siguen activos; los colliders del suelo y paredes provisionales se ocultan con
su geometría: añadir colisiones de arquitectura antes de caminar con las primitivas ocultas.

## Colocación de arte y límites

Colocar modelos bajo ART/Architecture, ART/Props y ART/Characters; luces y audio en sus categorías.
No hacerlos hijos de GENERATED ni dejar referencias persistentes a sus objetos: se sustituyen.
Usar los anclajes como referencia visual, conservando espacio para el raycast y sus colliders.
Los objetos ajenos a ambas raíces también se preservan.

El layout está definido en ProvisionalWorldBuilder: habitaciones consecutivas en X, profundidad
10 m (Z de -5 a 5), altura 3 m y ancho `max(10, (interacciones + 1) * 2.5)` m. El pasillo ocupa
Z de -9 a -5; la entrada mide 2 m de ancho y 2.4 m de alto. Los centros y anchos dependen del
número de interacciones: revisar el layout si cambia el catálogo. Mantener al jugador (1.8 m de
alto, radio 0.3 m) dentro de los límites de las zonas y dejar accesibles los spawns.
Mover anclajes, spawns o zonas a mano se pierde al regenerar; para recolocar, ajustar el plan
de layout en código. Ocultar primitivas no sustituye el trabajo de colisión o iluminación artística.

## Verificación de preservación

Las pruebas puras ProvisionalScenePartitionFixtureTests comprueban los nombres reservados,
la conservación de raíces ajenas y la detección de migración sin construir escenas.
RealCaseScenePlanTests comprueba las 31 acciones y sus destinos únicos.
En Unity: regenerar una vez para migrar; crear objetos de prueba bajo ART y una raíz ajena,
anotar transformaciones, componentes y referencias, guardar y regenerar dos veces. Confirmar
que conservan identidad, propiedades y jerarquía, mientras GENERATED se reemplaza; probar el
toggle, los viajes y WAIT repetido. Esta comprobación de escenas queda a cargo de integración.

EventMessagePresenter consulta NextEvent entre cierres: SessionPresentationState conserva por ID
los eventos mostrados y recorre los PendingEvents del snapshot. Dos eventos en una transacción
quedan disponibles sucesivamente. Esta revisión es estática; requiere confirmación en Play.
La confianza institucional se oculta por los roles existentes `Servicio externo simulado` y
`Medicina interna`, sin inferir a partir del ID. Si se renombran esos roles, revisar la presentación.
