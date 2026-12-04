# 15 — Elena Cuidados

Borrador completo. Revisar actividades, límites y plan de no quedar a solas. La hija puede colaborar con tareas puntuales, no asumir cuidado personal de Elena. No confundir propuesta con plan confirmado.

- ID: `D_CARE_PLAN`; personaje: `elena`.
- Entrada: `CA_001`; reencuentro: `CA_100`.
- Acción original: `INT02`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    CA_001["CA_001 — ¿Cómo vamos a organizar los cuidados? No quiero que Joaquín se esfuerce más de lo que puede."]
    CA_100["CA_100 — ¿Pudieron organizar quién nos va a ayudar?"]
    PLAN["PLAN — Necesito ayuda para levantarme y bañarme. No quiero depender de mi hija para eso."]
    LIMIT["LIMIT — No puede ayudarme a levantarme; él también necesita ayuda."]
    DCTRL["DCTRL — Preferiría que no. No quiero estar a solas con ella, ni siquiera en un taxi."]
    SAFETY["SAFETY — Sí. Eso me daría más tranquilidad, aunque sé que no lo resuelve todo."]
    BYE["BYE — Gracias por tenernos en cuenta. Quedo pendiente."]
    FIN["FIN — cerrar y notificar"]
    CA_001 -->|"CA_001_R01 · Revisemos qué tareas puede asumir cada persona sin sobrecargar a Joaquín."| PLAN
    CA_001 -->|"CA_001_R02 · ¿Qué tareas no debería asumir Joaquín?"| LIMIT
    CA_001 -->|"CA_001_R03 · ¿Le parecería que su hija la acompañe a los controles?"| DCTRL
    CA_001 -->|"CA_001_R04 · Acordemos cómo evitar que quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos."| SAFETY
    CA_001 -->|"CA_001_R05 · Seguiré coordinando los apoyos y volveré a conversar con usted."| BYE
    CA_100 -->|"CA_100_R01 · Revisemos qué tareas puede asumir cada persona sin sobrecargar a Joaquín."| PLAN
    CA_100 -->|"CA_100_R02 · ¿Qué tareas no debería asumir Joaquín?"| LIMIT
    CA_100 -->|"CA_100_R03 · ¿Le parecería que su hija la acompañe a los controles?"| DCTRL
    CA_100 -->|"CA_100_R04 · Acordemos cómo evitar que quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos."| SAFETY
    CA_100 -->|"CA_100_R05 · Seguiré coordinando los apoyos y volveré a conversar con usted."| BYE
    PLAN -->|"PLAN_R01 · ¿Qué cosas sería mejor que Joaquín no tuviera que hacer?"| LIMIT
    PLAN -->|"PLAN_R02 · ¿Le parecería que su hija la acompañe a los controles?"| DCTRL
    PLAN -->|"PLAN_R03 · Acordemos un plan para que no quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos."| SAFETY
    PLAN -->|"PLAN_R04 · Entiendo. Necesitamos organizar apoyos que realmente cubran esas tareas."| BYE
    LIMIT -->|"LIMIT_R01 · Acordemos un plan para que no quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos."| SAFETY
    LIMIT -->|"LIMIT_R02 · ¿Qué otras tareas necesitan que alguien cubra?"| PLAN
    LIMIT -->|"LIMIT_R03 · Vamos a considerar también las necesidades de Joaquín."| BYE
    DCTRL -->|"DCTRL_R01 · Acordemos un plan para que no quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos."| SAFETY
    DCTRL -->|"DCTRL_R02 · Entiendo. Revisaremos una alternativa de acompañamiento que no la deje a solas con ella."| BYE
    SAFETY -->|"SAFETY_R01 · Lo tendremos registrado. Seguiremos coordinando con el equipo y con usted."| BYE
    BYE --> FIN
```

## Especificación de nodos

### CA_001

¿Cómo vamos a organizar los cuidados? No quiero que Joaquín se esfuerce más de lo que puede.

**CA_001_R01** — Revisemos qué tareas puede asumir cada persona sin sobrecargar a Joaquín.
- Repetición: `onceSession`.
- Destino `PLAN` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_CARE_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q001"]`.

**CA_001_R02** — ¿Qué tareas no debería asumir Joaquín?
- Repetición: `onceSession`.
- Destino `LIMIT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT_E"}]` · claves únicas `["D_CARE_PLAN_Q002_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q002"]`.

**CA_001_R03** — ¿Le parecería que su hija la acompañe a los controles?
- Repetición: `onceSession`.
- Destino `DCTRL` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_CARE_PLAN_Q003"]`.

**CA_001_R04** — Acordemos cómo evitar que quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos.
- Repetición: `stateChange`.
- Destino `SAFETY` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · efectos `[{"op":"setFlag","targetId":"safety_plan","valueString":"yes"}]` · claves únicas `["D_CARE_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q004"]`.

**CA_001_R05** — Seguiré coordinando los apoyos y volveré a conversar con usted.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CA_100

¿Pudieron organizar quién nos va a ayudar?

- Variante de texto: Quedamos en que no estaría sola con mi hija. ¿Hay algún cambio en lo que hablamos? — `{"conditions":[{"op":"flagEquals","targetId":"safety_plan","valueString":"yes"}]}`
**CA_100_R01** — Revisemos qué tareas puede asumir cada persona sin sobrecargar a Joaquín.
- Repetición: `onceSession`.
- Destino `PLAN` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_CARE_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q001"]`.

**CA_100_R02** — ¿Qué tareas no debería asumir Joaquín?
- Repetición: `onceSession`.
- Destino `LIMIT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT_E"}]` · claves únicas `["D_CARE_PLAN_Q002_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q002"]`.

**CA_100_R03** — ¿Le parecería que su hija la acompañe a los controles?
- Repetición: `onceSession`.
- Destino `DCTRL` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_CARE_PLAN_Q003"]`.

**CA_100_R04** — Acordemos cómo evitar que quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos.
- Repetición: `stateChange`.
- Destino `SAFETY` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · efectos `[{"op":"setFlag","targetId":"safety_plan","valueString":"yes"}]` · claves únicas `["D_CARE_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q004"]`.

**CA_100_R05** — Seguiré coordinando los apoyos y volveré a conversar con usted.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PLAN

Necesito ayuda para levantarme y bañarme. No quiero depender de mi hija para eso.

**PLAN_R01** — ¿Qué cosas sería mejor que Joaquín no tuviera que hacer?
- Repetición: `onceSession`.
- Destino `LIMIT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT_E"}]` · claves únicas `["D_CARE_PLAN_Q002_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q002"]`.

**PLAN_R02** — ¿Le parecería que su hija la acompañe a los controles?
- Repetición: `onceSession`.
- Destino `DCTRL` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_CARE_PLAN_Q003"]`.

**PLAN_R03** — Acordemos un plan para que no quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos.
- Repetición: `stateChange`.
- Destino `SAFETY` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · efectos `[{"op":"setFlag","targetId":"safety_plan","valueString":"yes"}]` · claves únicas `["D_CARE_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q004"]`.

**PLAN_R04** — Entiendo. Necesitamos organizar apoyos que realmente cubran esas tareas.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### LIMIT

No puede ayudarme a levantarme; él también necesita ayuda.

**LIMIT_R01** — Acordemos un plan para que no quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos.
- Repetición: `stateChange`.
- Destino `SAFETY` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · efectos `[{"op":"setFlag","targetId":"safety_plan","valueString":"yes"}]` · claves únicas `["D_CARE_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q004"]`.

**LIMIT_R02** — ¿Qué otras tareas necesitan que alguien cubra?
- Repetición: `onceSession`.
- Destino `PLAN` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_CARE_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q001"]`.

**LIMIT_R03** — Vamos a considerar también las necesidades de Joaquín.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### DCTRL

Preferiría que no. No quiero estar a solas con ella, ni siquiera en un taxi.

**DCTRL_R01** — Acordemos un plan para que no quede a solas con su hija: la asistencia cubrirá su cuidado personal, tendrá a mano los teléfonos de protección y de su hijo, y su hija no asumirá sus cuidados directos.
- Repetición: `stateChange`.
- Destino `SAFETY` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · efectos `[{"op":"setFlag","targetId":"safety_plan","valueString":"yes"}]` · claves únicas `["D_CARE_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_CARE_PLAN_Q004"]`.

**DCTRL_R02** — Entiendo. Revisaremos una alternativa de acompañamiento que no la deje a solas con ella.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### SAFETY

Sí. Eso me daría más tranquilidad, aunque sé que no lo resuelve todo.

**SAFETY_R01** — Lo tendremos registrado. Seguiremos coordinando con el equipo y con usted.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Gracias por tenernos en cuenta. Quedo pendiente.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
