# 22 — Medico Seguimiento

Borrador completo. Seguimiento de ambos adultos mayores, con evidencia para Joaquín. No confundir derivación con ejecución de servicios.

- ID: `D_FOLLOW`; personaje: `doctor`.
- Entrada: `FO_001`; reencuentro: `FO_100`.
- Acción original: `INT08`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    FO_001["FO_001 — Antes de cerrar el caso, ¿qué continuidad de atención considera necesaria para ambos adultos mayores?"]
    FO_100["FO_100 — Dígame, ¿qué seguimiento quedó por coordinar?"]
    ELENA["ELENA — De acuerdo. Registraremos el seguimiento y la coordinación con Trabajo Social."]
    JOAQUIN["JOAQUIN — De acuerdo. Enviaremos la derivación para que lo sigan desde su centro de salud."]
    BYE["BYE — Perfecto. Lo dejamos registrado y coordinamos el seguimiento."]
    FIN["FIN — cerrar y notificar"]
    FO_001 -->|"FO_001_R01 · Propongo seguimiento de Elena: seguridad, cuidados, control médico y acompañamiento emocional, revisado con el equipo."| ELENA
    FO_001 -->|"FO_001_R02 · Propongo seguimiento de Joaquín por atención primaria y servicios municipales: alimentación, movilidad y apoyos."| JOAQUIN
    FO_001 -->|"FO_001_R03 · Gracias, doctor. Continuaré con el informe."| BYE
    FO_100 -->|"FO_100_R01 · Propongo seguimiento de Elena: seguridad, cuidados, control médico y acompañamiento emocional, revisado con el equipo."| ELENA
    FO_100 -->|"FO_100_R02 · Propongo seguimiento de Joaquín por atención primaria y servicios municipales: alimentación, movilidad y apoyos."| JOAQUIN
    FO_100 -->|"FO_100_R03 · Gracias, doctor. Continuaré con el informe."| BYE
    ELENA -->|"ELENA_R01 · También me preocupa Joaquín. Propongo seguimiento por atención primaria y servicios municipales de su alimentación, movilidad y apoyos."| JOAQUIN
    ELENA -->|"ELENA_R02 · De acuerdo. Lo dejaré reflejado en el informe."| BYE
    JOAQUIN -->|"JOAQUIN_R01 · Y para Elena, propongo seguimiento de seguridad, cuidados, control médico y acompañamiento emocional."| ELENA
    JOAQUIN -->|"JOAQUIN_R02 · Gracias, doctor. Lo dejaré reflejado en el informe."| BYE
    BYE --> FIN
```

## Especificación de nodos

### FO_001

Antes de cerrar el caso, ¿qué continuidad de atención considera necesaria para ambos adultos mayores?

**FO_001_R01** — Propongo seguimiento de Elena: seguridad, cuidados, control médico y acompañamiento emocional, revisado con el equipo.
- Repetición: `onceSession`.
- Destino `ELENA` · condiciones `[{"op":"flagEquals","targetId":"follow_elena","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"follow_elena","valueString":"yes"}]` · claves únicas `["D_FOLLOW_Q001_ONCE"]` · guard `ninguno` · origen `["D_FOLLOW_Q001"]`.

**FO_001_R02** — Propongo seguimiento de Joaquín por atención primaria y servicios municipales: alimentación, movilidad y apoyos.
- Repetición: `onceSession`.
- Destino `JOAQUIN` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_J_MOB"},{"op":"hasFact","targetId":"F_J_MOB_SELF"},{"op":"hasFact","targetId":"F_J_FOOD"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_FOOD_MIN"}]},{"op":"flagEquals","targetId":"follow_joaquin","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"follow_joaquin","valueString":"yes"}]` · claves únicas `["D_FOLLOW_Q002_ONCE"]` · guard `ninguno` · origen `["D_FOLLOW_Q002"]`.

**FO_001_R03** — Gracias, doctor. Continuaré con el informe.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### FO_100

Dígame, ¿qué seguimiento quedó por coordinar?

**FO_100_R01** — Propongo seguimiento de Elena: seguridad, cuidados, control médico y acompañamiento emocional, revisado con el equipo.
- Repetición: `onceSession`.
- Destino `ELENA` · condiciones `[{"op":"flagEquals","targetId":"follow_elena","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"follow_elena","valueString":"yes"}]` · claves únicas `["D_FOLLOW_Q001_ONCE"]` · guard `ninguno` · origen `["D_FOLLOW_Q001"]`.

**FO_100_R02** — Propongo seguimiento de Joaquín por atención primaria y servicios municipales: alimentación, movilidad y apoyos.
- Repetición: `onceSession`.
- Destino `JOAQUIN` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_J_MOB"},{"op":"hasFact","targetId":"F_J_MOB_SELF"},{"op":"hasFact","targetId":"F_J_FOOD"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_FOOD_MIN"}]},{"op":"flagEquals","targetId":"follow_joaquin","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"follow_joaquin","valueString":"yes"}]` · claves únicas `["D_FOLLOW_Q002_ONCE"]` · guard `ninguno` · origen `["D_FOLLOW_Q002"]`.

**FO_100_R03** — Gracias, doctor. Continuaré con el informe.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### ELENA

De acuerdo. Registraremos el seguimiento y la coordinación con Trabajo Social.

**ELENA_R01** — También me preocupa Joaquín. Propongo seguimiento por atención primaria y servicios municipales de su alimentación, movilidad y apoyos.
- Repetición: `onceSession`.
- Destino `JOAQUIN` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_J_MOB"},{"op":"hasFact","targetId":"F_J_MOB_SELF"},{"op":"hasFact","targetId":"F_J_FOOD"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_FOOD_MIN"}]},{"op":"flagEquals","targetId":"follow_joaquin","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"follow_joaquin","valueString":"yes"}]` · claves únicas `["D_FOLLOW_Q002_ONCE"]` · guard `ninguno` · origen `["D_FOLLOW_Q002"]`.

**ELENA_R02** — De acuerdo. Lo dejaré reflejado en el informe.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JOAQUIN

De acuerdo. Enviaremos la derivación para que lo sigan desde su centro de salud.

**JOAQUIN_R01** — Y para Elena, propongo seguimiento de seguridad, cuidados, control médico y acompañamiento emocional.
- Repetición: `onceSession`.
- Destino `ELENA` · condiciones `[{"op":"flagEquals","targetId":"follow_elena","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"follow_elena","valueString":"yes"}]` · claves únicas `["D_FOLLOW_Q001_ONCE"]` · guard `ninguno` · origen `["D_FOLLOW_Q001"]`.

**JOAQUIN_R02** — Gracias, doctor. Lo dejaré reflejado en el informe.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Perfecto. Lo dejamos registrado y coordinamos el seguimiento.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
