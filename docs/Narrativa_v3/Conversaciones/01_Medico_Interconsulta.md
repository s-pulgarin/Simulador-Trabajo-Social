# 01 — Medico Interconsulta

Guion aprobado; recuperación adicional del rol médico y filtrado de preguntas visitadas.

- ID: `D_DOCTOR`; personaje: `doctor`.
- Entrada: `MED_001`; reencuentro: `MED_009`.
- Acción original: `INV02`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    MED_001["MED_001 — Buenos días, ¿en qué le puedo ayudar?"]
    MED_002["MED_002 — Ah, sí, Elena. Ha evolucionado bastante bien y tenemos previsto darle el alta hoy, pero nos preocupa su recuperación en casa."]
    MED_003["MED_003 — Clínicamente está en condiciones de salir, aunque todavía necesita ayuda para algunas actividades cotidianas."]
    MED_004["MED_004 — Necesita ayuda para levantarse, desplazarse y preparar sus comidas. También alguien que la acompañe al control de la próxima semana."]
    MED_005["MED_005 — Hemos intentado comunicarnos con sus hijos tres veces, pero no hemos recibido respuesta. Los números están en la carpeta."]
    MED_006["MED_006 — Necesitamos conocer con qué apoyos cuenta Elena, quién podría cuidarla y si tiene condiciones adecuadas para recuperarse en casa."]
    MED_007["MED_007 — En ese caso, venga y lo revisamos juntos. No queremos que regrese a casa sin contar con el apoyo que necesita."]
    MED_009["MED_009 — Dígame, ¿necesita algo más?"]
    BYE["BYE — Perfecto, quedo pendiente."]
    FIN["FIN — cerrar y notificar"]
    MED_001 -->|"MED_001_R01 · Buenos días, doctor. Vengo de Trabajo Social por la interconsulta de Elena."| MED_002
    MED_002 -->|"MED_002_R01 · ¿Cómo se encuentra actualmente?"| MED_003
    MED_002 -->|"MED_002_R02 · ¿Qué les preocupa de su regreso a casa?"| MED_004
    MED_002 -->|"MED_002_R03 · Entiendo. Voy a conversar con ella y revisar su situación."| BYE
    MED_003 -->|"MED_003_R01 · ¿En qué actividades necesita ayuda?"| MED_004
    MED_003 -->|"MED_003_R02 · ¿Qué necesitan específicamente de Trabajo Social?"| MED_006
    MED_003 -->|"MED_003_R03 · De acuerdo, doctor. Voy a hablar con ella."| BYE
    MED_004 -->|"MED_004_R01 · ¿Han podido comunicarse con algún familiar?"| MED_005
    MED_004 -->|"MED_004_R02 · ¿Qué alternativas tenemos si no encontramos a alguien que pueda cuidarla?"| MED_007
    MED_004 -->|"MED_004_R03 · Entiendo. Revisaré con qué apoyos cuenta."| BYE
    MED_005 -->|"MED_005_R01 · ¿Qué esperan exactamente de mi intervención?"| MED_006
    MED_005 -->|"MED_005_R02 · ¿Podríamos revisar el alta si no conseguimos garantizar esos cuidados?"| MED_007
    MED_005 -->|"MED_005_R03 · Bien, intentaré comunicarme con ellos. Muchas gracias."| BYE
    MED_006 -->|"MED_006_R01 · ¿Y si encontramos que no es seguro que regrese a casa?"| MED_007
    MED_006 -->|"MED_006_R02 · Perfecto, comenzaré con la valoración."| BYE
    MED_007 -->|"MED_007_R01 · De acuerdo, doctor. Le informaré cuando tenga más información."| BYE
    MED_009 -->|"MED_009_R01 · Quería aclarar los cuidados que necesitará Elena."| MED_004
    MED_009 -->|"MED_009_R02 · Quería preguntarle por el contacto con sus familiares."| MED_005
    MED_009 -->|"MED_009_R03 · Tengo una duda sobre el plan de alta."| MED_007
    MED_009 -->|"MED_009_R04 · Quisiera aclarar qué necesitan de Trabajo Social."| MED_006
    MED_009 -->|"MED_009_R05 · Nada más, doctor. Gracias."| BYE
    BYE --> FIN
```

## Especificación de nodos

### MED_001

Buenos días, ¿en qué le puedo ayudar?

**MED_001_R01** — Buenos días, doctor. Vengo de Trabajo Social por la interconsulta de Elena.
- Repetición: `onceSession`.
- Destino `MED_002` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MED_002

Ah, sí, Elena. Ha evolucionado bastante bien y tenemos previsto darle el alta hoy, pero nos preocupa su recuperación en casa.

**MED_002_R01** — ¿Cómo se encuentra actualmente?
- Repetición: `onceSession`.
- Destino `MED_003` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_DOCTOR_Q001"]`.

**MED_002_R02** — ¿Qué les preocupa de su regreso a casa?
- Repetición: `onceSession`.
- Destino `MED_004` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_001"},{"op":"addFact","targetId":"F_002"},{"op":"addFact","targetId":"F_003"}]` · claves únicas `["D_DOCTOR_Q002_ONCE"]` · guard `ninguno` · origen `["D_DOCTOR_Q002"]`.

**MED_002_R03** — Entiendo. Voy a conversar con ella y revisar su situación.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MED_003

Clínicamente está en condiciones de salir, aunque todavía necesita ayuda para algunas actividades cotidianas.

**MED_003_R01** — ¿En qué actividades necesita ayuda?
- Repetición: `onceSession`.
- Destino `MED_004` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_001"},{"op":"addFact","targetId":"F_002"},{"op":"addFact","targetId":"F_003"}]` · claves únicas `["D_DOCTOR_Q002_ONCE"]` · guard `ninguno` · origen `["D_DOCTOR_Q002"]`.

**MED_003_R02** — ¿Qué necesitan específicamente de Trabajo Social?
- Repetición: `onceSession`.
- Destino `MED_006` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"medical_context","valueString":"yes"}]` · claves únicas `["D_DOCTOR_Q004_ONCE"]` · guard `ninguno` · origen `["D_DOCTOR_Q004"]`.

**MED_003_R03** — De acuerdo, doctor. Voy a hablar con ella.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MED_004

Necesita ayuda para levantarse, desplazarse y preparar sus comidas. También alguien que la acompañe al control de la próxima semana.

**MED_004_R01** — ¿Han podido comunicarse con algún familiar?
- Repetición: `onceSession`.
- Destino `MED_005` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_004"}]` · claves únicas `["D_DOCTOR_Q003_ONCE"]` · guard `ninguno` · origen `["D_DOCTOR_Q003"]`.

**MED_004_R02** — ¿Qué alternativas tenemos si no encontramos a alguien que pueda cuidarla?
- Repetición: `onceSession`.
- Destino `MED_007` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"medical_context","valueString":"yes"}]` · claves únicas `["D_DOCTOR_Q005_ONCE"]` · guard `ninguno` · origen `["D_DOCTOR_Q005"]`.

**MED_004_R03** — Entiendo. Revisaré con qué apoyos cuenta.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MED_005

Hemos intentado comunicarnos con sus hijos tres veces, pero no hemos recibido respuesta. Los números están en la carpeta.

**MED_005_R01** — ¿Qué esperan exactamente de mi intervención?
- Repetición: `onceSession`.
- Destino `MED_006` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"medical_context","valueString":"yes"}]` · claves únicas `["D_DOCTOR_Q004_ONCE"]` · guard `ninguno` · origen `["D_DOCTOR_Q004"]`.

**MED_005_R02** — ¿Podríamos revisar el alta si no conseguimos garantizar esos cuidados?
- Repetición: `onceSession`.
- Destino `MED_007` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"medical_context","valueString":"yes"}]` · claves únicas `["D_DOCTOR_Q005_ONCE"]` · guard `ninguno` · origen `["D_DOCTOR_Q005"]`.

**MED_005_R03** — Bien, intentaré comunicarme con ellos. Muchas gracias.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MED_006

Necesitamos conocer con qué apoyos cuenta Elena, quién podría cuidarla y si tiene condiciones adecuadas para recuperarse en casa.

**MED_006_R01** — ¿Y si encontramos que no es seguro que regrese a casa?
- Repetición: `onceSession`.
- Destino `MED_007` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"medical_context","valueString":"yes"}]` · claves únicas `["D_DOCTOR_Q005_ONCE"]` · guard `ninguno` · origen `["D_DOCTOR_Q005"]`.

**MED_006_R02** — Perfecto, comenzaré con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MED_007

En ese caso, venga y lo revisamos juntos. No queremos que regrese a casa sin contar con el apoyo que necesita.

**MED_007_R01** — De acuerdo, doctor. Le informaré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MED_009

Dígame, ¿necesita algo más?

**MED_009_R01** — Quería aclarar los cuidados que necesitará Elena.
- Repetición: `onceSession`.
- Destino `MED_004` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_001"},{"op":"addFact","targetId":"F_002"},{"op":"addFact","targetId":"F_003"}]` · claves únicas `["D_DOCTOR_Q002_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_DOCTOR_Q002"]`.

**MED_009_R02** — Quería preguntarle por el contacto con sus familiares.
- Repetición: `onceSession`.
- Destino `MED_005` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_004"}]` · claves únicas `["D_DOCTOR_Q003_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_DOCTOR_Q003"]`.

**MED_009_R03** — Tengo una duda sobre el plan de alta.
- Repetición: `onceSession`.
- Destino `MED_007` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"medical_context","valueString":"yes"}]` · claves únicas `["D_DOCTOR_Q005_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_DOCTOR_Q005"]`.

**MED_009_R04** — Quisiera aclarar qué necesitan de Trabajo Social.
- Repetición: `onceSession`.
- Destino `MED_006` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"medical_context","valueString":"yes"}]` · claves únicas `["D_DOCTOR_Q004_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_DOCTOR_Q004"]`.

**MED_009_R05** — Nada más, doctor. Gracias.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Perfecto, quedo pendiente.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
