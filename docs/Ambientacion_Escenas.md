# Ambientación de escenas

K6: recepción orientada al vano y decorada; oficina con repisa, documentos, placa y pizarra blanca mate; médico en (15.20, 0, 4.65), a 0.80 m del escritorio; Elena extiende las piernas en el eje de la cama y valida bounds completos/pies sobre colchón (margen mínimo 0.02 m, altura mínima +0.01 m), con valores reales registrados al regenerar; pruebas EditMode pendientes de ejecución en Unity.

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
Elena se sienta alineada con el eje largo de la cama, cerca del cabecero, espalda
inclinada 12°, muslos elevados 80°, rodillas 10° y manos hacia el regazo.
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
