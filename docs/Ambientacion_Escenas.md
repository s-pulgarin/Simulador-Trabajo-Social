# Ambientación de escenas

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
