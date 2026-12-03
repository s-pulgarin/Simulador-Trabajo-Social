# Contrato JSON v1.1

Ampliación compatible con v1: `schemaVersion` sigue siendo `1`.

Un archivo `case.json`, UTF-8, contiene un caso. El ejemplo ejecutable es
`Assets/_Game/Content/Case01/case_EJEMPLO_CONTRATO.json`: es un FIXTURE ficticio,
no guion ni rúbrica definitivos. IDs sensibles a mayúsculas y únicos dentro de cada catálogo.

## Estructura y campos

`string` significa texto; `int`, entero de 32 bits; `bool`, `true` o `false`.
Las listas omitidas o `null` se normalizan a `[]`; los textos omitidos o `null`, a `""`.
Los campos opcionales numéricos y booleanos valen 0 y false. Escribir siempre schemaVersion explícitamente.
Los elementos de listas de objetos no pueden ser null. No hay objetos polimórficos.

| Objeto | Campos obligatorios | Campos opcionales |
|---|---|---|
| Raíz | schemaVersion:int=1; id:string; durationMinutes:int>0; startLocationId:string; locations:lista; rubric:lista | title:string; startMinuteOfDay:int 0–1439 (0); characters, facts, actions, dialogues, commitments, resources, events, risks, followUps, criticalRules, recommendations: listas vacías |
| locations[] | id:string | name:string |
| characters[] | id:string | name:string; role:string; initialTrust:int 0–100 (0) |
| facts[] | id:string; kind:string (`testimony`, `observation`, `record`); sourceId:string de personaje | text:string; sourceId puede omitirse o ser `record` cuando kind=`record` |
| actions[] | id:string; locationId:string | title:string; costMinutes:int>=0 (0); repeatable:bool; conditions:lista; dialogueId:string; effects:lista; moveToLocationId:string |
| dialogues[] | id:string; characterId:string; entryNodeId:string; nodes:lista | — |
| nodes[] | id:string; choices:lista | text:string |
| choices[] | id:string; exactamente nextNodeId:string o endDialogue:true | text:string; conditions:lista; effects:lista; onceKey:string; endDialogue:bool (false) |
| commitments[] | id:string; actorId:string; initialStatus:string | task:string; requirements:lista de condiciones; beneficiaryIds:lista de IDs de personajes |
| resources[] | id:string; initialStatus:string | name:string; requirements:lista de condiciones |
| events[] | id:string | atElapsedMinute:int>=0 (0); conditions:lista; effects:lista; text:string |
| risks[] | id:string | label:string; unlockConditions:lista de condiciones |
| followUps[], recommendations[] | id:string | label:string |
| rubric[] | dimensionId:string; rules:lista no vacía | — |
| rules[] | result:string | conditions:lista; feedback:string |
| criticalRules[] | id:string | conditions:lista; feedback:string |

Los estados permitidos son `pending`, `conditional`, `confirmed`, `rejected`.
Las cinco dimensiones obligatorias son `safety`, `care`, `autonomy`, `analysis`, `intervention`.
Los resultados permitidos son `satisfactory`, `partial`, `insufficient`.
La última regla de cada dimensión debe tener conditions vacías (fallback).
Gana la primera regla cumplida, en orden de escritura. Toda crítica cumplida se registra.
Una crítica determina Outcome `Insufficient`; cinco satisfactory sin críticas, `Favorable`;
los demás casos, `Partial`. No hay nota numérica ni recompensa por cantidad de acciones o confianza.

## Condiciones y efectos

Cada condición simple tiene `op:string`, `targetId:string`, `valueInt:int`,
`valueString:string`, `negate:bool` y `anyOf:lista`. Solo se exigen los argumentos
indicados abajo. Cada efecto tiene op, targetId, valueInt, valueString y onceKey:string opcional.
La tabla corresponde a `OperationRegistry.All` (Target y Value); `—` significa sin requisito.

| Condición op | targetId requerido | valueInt requerido | valueString requerido |
|---|---|---|---|
| hasFact | hecho | — | — |
| hasFinding | riesgo identificado por estudiante | — | — |
| trustAtLeast | personaje | 0–100 | — |
| actionDone | acción | — | — |
| commitmentStatus | compromiso | — | estado |
| resourceStatus | recurso | — | estado |
| preferenceEquals | clave no vacía | — | texto no vacío |
| flagEquals | clave no vacía | — | texto no vacío |
| timeAtLeast | — | minutos >=0 | — |
| reportContains | hecho, riesgo, compromiso, recurso o seguimiento | — | — |
| reportRelates | hecho o riesgo A | — | ID de hecho o riesgo B, distinto de A |
| reportPriorityAtMost | hecho o riesgo X | rango N >=1 | — |
| recommendationEquals | — | — | ID recomendación |

| Efecto op | targetId requerido | valueInt requerido | valueString requerido |
|---|---|---|---|
| addFact | hecho | — | — |
| changeTrust | personaje | delta entero, positivo o negativo | — |
| setPreference | clave no vacía | — | texto no vacío |
| setFlag | clave no vacía | — | texto no vacío |
| setCommitmentStatus | compromiso | — | estado |
| setResourceStatus | recurso | — | estado |
| markActionDone | acción | — | — |

Un entero exigido debe aparecer explícitamente, incluso si vale cero; no se admite texto, decimal ni null.
Listas de condiciones son AND; vacías son verdaderas. Un OR tiene `op` vacío u omitido
y `anyOf` no vacío. Sus elementos solo tienen op, targetId, valueInt, valueString, negate:
**no pueden contener anyOf**. negate invierte el resultado de una hoja o del grupo entero.
Para lógica compuesta adicional se usan banderas `setFlag` y condiciones `flagEquals`.

`reportRelates` busca el par {A, B} en `FinalReport.Relations` sin importar su dirección:
(A → B) y (B → A) satisfacen la misma condición. Ambos extremos deben existir como hechos o riesgos
y deben ser distintos. `valueString` es obligatorio.
`reportPriorityAtMost` exige que X aparezca en `FinalReport.Priorities` en una posición <= N,
contando desde 1. Un ID ausente devuelve falso, incluso si N supera la longitud de la lista.
N debe ser un entero explícito >= 1. Ambas operaciones devuelven falso con `FinalReport == null`,
antes de aplicar `negate`, y admiten negación y grupos `anyOf` de un solo nivel como las demás condiciones.

```json
{"negate":true,"anyOf":[{"op":"hasFact","targetId":"F_A"},
                         {"op":"timeAtLeast","valueInt":60}]}
```

## Semántica de partida

Una acción cobra una vez por ejecución; leer temas y elegir opciones no cobra.
Reabrir una entrevista cobra de nuevo si es repeatable. Los desplazamientos usan
moveToLocationId y coste 30 por trayecto, ida y vuelta 60; el validador solo exige coste no negativo,
por lo que el autor debe respetar este balance. No se añade otro coste de visita.
No se inicia una acción que exceda el tiempo restante. Al límite se abre Closing.

onceKey de una opción protege el conjunto de sus efectos, permite releer y navegar.
onceKey de un efecto protege solo ese efecto. Las claves comparten el conjunto de la sesión:
usar claves diferentes para efectos independientes, especialmente confianza y acuerdos.
Los hechos no se duplican. La confianza se satura a 0–100, permanece oculta numéricamente
y la conversación la representa en cinco niveles; no equivale a consentimiento ni seguridad.
No se fijan umbrales de presentación en este contrato JSON.

Todo diálogo necesita una salida alcanzable mediante opciones incondicionales desde la entrada;
el autor debe asegurar también salida desde cada tema. nextNodeId y endDialogue son excluyentes.
Los eventos cruzados se procesan por minuto e ID en el intervalo (antes, después], una sola vez
si sus condiciones se cumplen; un evento no cumplido al cruzarlo no se reintenta después.
Un evento en minuto 0 no se cruza al iniciar: usar un minuto positivo para avisos ejecutables.

La transición de cualquier estado distinto de `confirmed` a `confirmed` exige cumplir requirements
(lista vacía significa sin requisitos), tanto para compromisos como recursos. Se compara el estado previo
a la transacción con el resultante. Los requisitos se evalúan sobre el estado resultante completo, después
de todos los efectos y eventos cruzados: otra confirmación de esa misma transacción puede satisfacerlos,
sin depender del orden de sus efectos. Una confirmación inválida revierte toda la transacción, incluido tiempo.
Un apoyo que ya estaba `confirmed` no revalida requisitos ni se invalida retroactivamente si baja la confianza
o cambia otro apoyo; tampoco bloquea transacciones ajenas. Asignarle de nuevo `confirmed` sin cambiar
el estado entre transacciones no obliga a revalidar. Si se degrada y después vuelve a confirmarse,
esa nueva transición sí exige los requisitos. Los estados e IDs válidos siguen siendo obligatorios.
Al crear o reiniciar la sesión se validan los requisitos de todos los apoyos inicialmente confirmados.
Es recomendable usar requisitos monotónicos para facilitar la autoría, pero no es obligatorio:
pueden usarse umbrales de confianza u otras condiciones que cambien durante la partida.
pending no cuenta como apoyo confirmado:
la rúbrica debe comprobar commitmentStatus/resourceStatus=`confirmed`, además de reportContains si exige selección.
Descubrir hechos no identifica automáticamente riesgos. unlockConditions controla disponibilidad
del riesgo en el expediente. El estudiante selecciona evidencias, riesgos, relaciones, prioridades,
recomendación, apoyos y seguimientos del catálogo; seleccionar un apoyo no modifica ni confirma su estado.

El cierre voluntario no cuesta tiempo ni es repetible. Se puede editar el expediente en Closing.
Presentar informe exige diálogo cerrado, admite un informe vacío y congela FinalReport;
reportContains, reportRelates, reportPriorityAtMost y recommendationEquals leen exclusivamente ese informe.
Finished rechaza comandos;
solo Restart inicia una sesión completamente nueva. Evaluar exige Finished y no cambia el snapshot.

## Validación y checklist de autor

Se rechazan IDs vacíos/duplicados, referencias inexistentes, tipos incorrectos, operaciones desconocidas,
estados/resultados no permitidos, destinos de diálogo inválidos, ausencia de salida o fallback,
dimensiones ausentes, confianza fuera de rango y tiempos negativos. Diagnósticos incluyen ruta/ID,
por ejemplo `actions[INV01].conditions[0].anyOf[1].op`.
Una acción con diálogo y efectos directos produce warning: preferir efectos en opciones.
Propiedades desconocidas en general no se validan: revisar ortografía; anyOf anidado se rechaza explícitamente.
El validador de contenido no simula todas las partidas: probar condiciones de confirmación y rutas.

- Usar prefijos sugeridos INV01–INV09, INT01–INT08, F_, R_, C_, RE_, EV_, D_, E_, Q_, S_, REC_.
- Mantener IDs exactos del diseño real; el ejemplo no sustituye el caso Elena y Joaquín.
- Declarar ubicación inicial, cinco dimensiones y fallback; comprobar todas las referencias.
- Diferenciar testimonio, observación y registro; escribir textos definitivos solo con aprobación del guion.
- Comprobar salidas, regreso de temas, onceKey y ausencia de OR anidados.
- Verificar ida/vuelta 30+30, evento cruzado y requisitos para confirmar apoyos.
- Incluir seguimiento de ambos adultos y críticas explícitas; revisar tres desenlaces y cierre vacío.
- Cargar con JsonCaseRepository y comprobar cero errores y warnings antes de integrar.

## Historial de cambios

- v1.1 (3 de diciembre de 2026): añade `reportRelates` (relaciones sin dirección) y
  `reportPriorityAtMost` (posiciones desde 1), con validación de referencias, extremos distintos y rango.
  Conserva `schemaVersion: 1` y los JSON v1. Valida requisitos de compromisos y recursos únicamente
  al pasar a `confirmed`, sobre el resultado completo de la transacción; conserva la validación inicial.
- v1: contrato base de contenido, condiciones, efectos, expediente y evaluación.
