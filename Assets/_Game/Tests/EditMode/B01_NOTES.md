# B0 + B1: contrato y carga

Todo el contenido de `Fixtures` y `FixtureCaseFactory` es FIXTURE; no es guion ni rubrica final.

- Domain y Application no dependen de Unity. Los DTO se mantienen mutables para serializacion; quien los consuma debe tratarlos como contenido de solo lectura durante una partida.
- `JsonCaseRepository` recibe `ICaseTextSource` y `ContentValidator` por constructor. `TextAssetCaseTextSource` usa un `CaseCatalog` creado y enlazado por el integrador en Unity; no se crean assets ni rutas de disco.
- Se mantiene `JsonUtility` para deserializar. Newtonsoft, ya instalado en el proyecto, inspecciona previamente la forma JSON: detecta enteros obligatorios ausentes, tipos incorrectos, propiedades duplicadas y contenido posterior al objeto. No se instalan paquetes. El registro de operaciones es la unica fuente de requisitos de targets y valores.
- `JsonUtilityDeserializesThreeNestedAnyOfGroups` verifica directamente JsonUtility y despues el repositorio con tres grupos OR anidados. Esta prueba requiere Unity y queda pendiente de ejecucion por Claude. No se afirma compatibilidad comprobada del serializador hasta ejecutarla.
- Las listas y strings ausentes o null se normalizan recursivamente. Las entradas null en listas de objetos se rechazan con diagnostico. Un `valueInt` requerido debe estar presente en JSON incluso cuando es cero; los DTO construidos en C# ya tienen enteros tipados.
- IDs sensibles a mayusculas. Nodos unicos por dialogo; elecciones unicas dentro del dialogo. Los espacios de IDs de catalogos diferentes son independientes.
- Una salida garantizada es un camino desde la entrada formado exclusivamente por elecciones con condiciones vacias. Se admiten ciclos con salida; una salida aislada o tras una condicion no satisface la regla.
- El contrato menciona `followUp` en `reportContains`, pero no define un catalogo de seguimientos. Se aceptan IDs existentes en facts, risks, commitments o resources sin exigir prefijo. No se inventa un catalogo adicional; integrar seguimientos requiere aclarar el contrato.
- Validaciones de reloj: startMinuteOfDay en 0..1439 y durationMinutes positivo, coherentes con el reloj del caso.
- La infraestructura referencia la biblioteca precompilada `Newtonsoft.Json.dll`, y presentacion referencia los nombres reales de ensamblado instalados. No hay bootstrap ni contenido final en este encargo.

## Verificacion pendiente en Unity

Claude debe dejar que Unity genere los .meta, esperar la importacion, comprobar los ensamblados y ejecutar `TrabajoSocial.Tests.EditMode` desde Test Runner. No se ha ejecutado Unity durante este encargo.
