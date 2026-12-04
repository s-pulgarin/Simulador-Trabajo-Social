# 17 — Servicios Municipales

Borrador completo. Antes de las 13:00, almuerzo desde mañana; después, lunes, sin cubrir fin de semana. No prometer comida hoy.

- ID: `D_MUNICIPAL`; personaje: `municipal`.
- Entrada: `MU_001`; reencuentro: `MU_100`.
- Acción original: `INT05`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    MU_001["MU_001 — Servicios sociales municipales, buenos días. ¿En qué podemos ayudarle?"]
    MU_CONTEXT["MU_CONTEXT — Dígame qué necesidades han identificado."]
    MU_100["MU_100 — Buenos días. ¿Hay alguna novedad sobre el apoyo para don Joaquín?"]
    FOOD["FOOD — Podemos inscribirlo para recibir almuerzo a domicilio desde mañana. Para hoy necesitarán otra alternativa."]
    FOOD_LATE["FOOD_LATE — Las inscripciones de hoy cerraron a la una. Quedaría desde el lunes; para el fin de semana necesitarán otra alternativa."]
    MU_CONFIRMED["MU_CONFIRMED — La inscripción ya está registrada. El apoyo empieza mañana; hoy necesitan otra alternativa."]
    BYE["BYE — Con gusto. Esperamos que puedan organizar el apoyo de hoy."]
    FIN["FIN — cerrar y notificar"]
    MU_001 -->|"MU_001_R01 · Buenos días. Soy de Trabajo Social del hospital. Estamos valorando la situación de dos adultos mayores."| MU_CONTEXT
    MU_CONTEXT -->|"MU_CONTEXT_R01 · Joaquín, de 80 años, está teniendo dificultades para alimentarse. ¿Hay apoyo alimentario disponible? · variante 1"| MU_CONFIRMED
    MU_CONTEXT -->|"MU_CONTEXT_R01 · Joaquín, de 80 años, está teniendo dificultades para alimentarse. ¿Hay apoyo alimentario disponible? · variante 2"| FOOD
    MU_CONTEXT -->|"MU_CONTEXT_R01 · Joaquín, de 80 años, está teniendo dificultades para alimentarse. ¿Hay apoyo alimentario disponible? · variante 3"| FOOD_LATE
    MU_CONTEXT -->|"MU_CONTEXT_R02 · Gracias. Continuaré con la valoración."| BYE
    MU_100 -->|"MU_100_R01 · Joaquín, de 80 años, está teniendo dificultades para alimentarse. ¿Hay apoyo alimentario disponible? · variante 1"| MU_CONFIRMED
    MU_100 -->|"MU_100_R01 · Joaquín, de 80 años, está teniendo dificultades para alimentarse. ¿Hay apoyo alimentario disponible? · variante 2"| FOOD
    MU_100 -->|"MU_100_R01 · Joaquín, de 80 años, está teniendo dificultades para alimentarse. ¿Hay apoyo alimentario disponible? · variante 3"| FOOD_LATE
    MU_100 -->|"MU_100_R02 · Gracias. Continuaré con la valoración."| BYE
    FOOD -->|"FOOD_R01 · Entendido. Buscaremos una alternativa para hoy. Gracias."| BYE
    FOOD_LATE -->|"FOOD_LATE_R01 · Entiendo. Entonces necesitamos cubrir también el fin de semana. Muchas gracias."| BYE
    MU_CONFIRMED -->|"MU_CONFIRMED_R01 · Perfecto, lo tendré en cuenta."| BYE
    BYE --> FIN
```

## Especificación de nodos

### MU_001

Servicios sociales municipales, buenos días. ¿En qué podemos ayudarle?

**MU_001_R01** — Buenos días. Soy de Trabajo Social del hospital. Estamos valorando la situación de dos adultos mayores.
- Repetición: `onceSession`.
- Destino `MU_CONTEXT` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MU_CONTEXT

Dígame qué necesidades han identificado.

**MU_CONTEXT_R01** — Joaquín, de 80 años, está teniendo dificultades para alimentarse. ¿Hay apoyo alimentario disponible?
- Repetición: `stateChange`.
- Destino `MU_CONFIRMED` · condiciones `[{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `FOOD` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_J_FOOD"},{"op":"hasFact","targetId":"F_N_FOOD"},{"op":"hasFact","targetId":"F_OBS_FRIDGE"}]},{"op":"timeAtLeast","valueInt":300,"negate":true},{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_FOOD","valueString":"confirmed"}]` · claves únicas `["D_MUNICIPAL_Q001_ONCE"]` · guard `ninguno` · origen `["D_MUNICIPAL_Q001"]`.
- Destino `FOOD_LATE` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_J_FOOD"},{"op":"hasFact","targetId":"F_N_FOOD"},{"op":"hasFact","targetId":"F_OBS_FRIDGE"}]},{"op":"timeAtLeast","valueInt":300},{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_FOOD","valueString":"conditional"}]` · claves únicas `["D_MUNICIPAL_Q002_ONCE"]` · guard `ninguno` · origen `["D_MUNICIPAL_Q002"]`.

**MU_CONTEXT_R02** — Gracias. Continuaré con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MU_100

Buenos días. ¿Hay alguna novedad sobre el apoyo para don Joaquín?

**MU_100_R01** — Joaquín, de 80 años, está teniendo dificultades para alimentarse. ¿Hay apoyo alimentario disponible?
- Repetición: `stateChange`.
- Destino `MU_CONFIRMED` · condiciones `[{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `FOOD` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_J_FOOD"},{"op":"hasFact","targetId":"F_N_FOOD"},{"op":"hasFact","targetId":"F_OBS_FRIDGE"}]},{"op":"timeAtLeast","valueInt":300,"negate":true},{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_FOOD","valueString":"confirmed"}]` · claves únicas `["D_MUNICIPAL_Q001_ONCE"]` · guard `ninguno` · origen `["D_MUNICIPAL_Q001"]`.
- Destino `FOOD_LATE` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_J_FOOD"},{"op":"hasFact","targetId":"F_N_FOOD"},{"op":"hasFact","targetId":"F_OBS_FRIDGE"}]},{"op":"timeAtLeast","valueInt":300},{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_FOOD","valueString":"conditional"}]` · claves únicas `["D_MUNICIPAL_Q002_ONCE"]` · guard `ninguno` · origen `["D_MUNICIPAL_Q002"]`.

**MU_100_R02** — Gracias. Continuaré con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### FOOD

Podemos inscribirlo para recibir almuerzo a domicilio desde mañana. Para hoy necesitarán otra alternativa.

**FOOD_R01** — Entendido. Buscaremos una alternativa para hoy. Gracias.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### FOOD_LATE

Las inscripciones de hoy cerraron a la una. Quedaría desde el lunes; para el fin de semana necesitarán otra alternativa.

**FOOD_LATE_R01** — Entiendo. Entonces necesitamos cubrir también el fin de semana. Muchas gracias.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MU_CONFIRMED

La inscripción ya está registrada. El apoyo empieza mañana; hoy necesitan otra alternativa.

**MU_CONFIRMED_R01** — Perfecto, lo tendré en cuenta.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Con gusto. Esperamos que puedan organizar el apoyo de hoy.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
