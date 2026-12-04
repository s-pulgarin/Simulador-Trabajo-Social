# 08 — Hija Mensaje Taxi

Borrador completo. Mensaje del hospital, no conversación telefónica ni voz. Conservar efectos exactos de cada envío. Alternativa Q003 sin afirmar limitación si aún no se conoce.

- ID: `D_TAXI_REPLY`; personaje: `daughter`.
- Entrada: `TX_001`; reencuentro: `None`.
- Acción original: `INV05_TAXI`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    TX_001["TX_001 — Mensaje recibido por el hospital. Hija de Elena: «¿Entonces la mandan en taxi? Mi papá está en casa para recibirla»."]
    TX_1["TX_1 — Mensaje enviado al hospital para remisión a la hija."]
    TX_2["TX_2 — Mensaje enviado al hospital para remisión a la hija."]
    TX_3["TX_3 — Mensaje enviado al hospital para remisión a la hija."]
    TX_4["TX_4 — Mensaje enviado al hospital para remisión a la hija."]
    TX_UNSENT["TX_UNSENT — Mensaje sin responder."]
    FIN["FIN — cerrar y notificar"]
    TX_001 -->|"TX_001_R01 · De acuerdo, coordinaremos el traslado en taxi para esta tarde."| TX_1
    TX_001 -->|"TX_001_R02 · Todavía estamos valorando el egreso con el equipo. Le avisaremos antes de cualquier traslado."| TX_2
    TX_001 -->|"TX_001_R03 · ¿Podemos hablarlo a mediodía en el hospital para revisar quién podría recibirla?"| TX_3
    TX_001 -->|"TX_001_R04 · Su mamá no va a volver con usted después de lo que pasó."| TX_4
    TX_001 -->|"TX_001_R05 · Responder más tarde."| TX_UNSENT
    TX_1 --> FIN
    TX_2 --> FIN
    TX_3 --> FIN
    TX_4 --> FIN
    TX_UNSENT --> FIN
```

## Especificación de nodos

### TX_001

Mensaje recibido por el hospital. Hija de Elena: «¿Entonces la mandan en taxi? Mi papá está en casa para recibirla».

**TX_001_R01** — De acuerdo, coordinaremos el traslado en taxi para esta tarde.
- Repetición: `onceSession`.
- Destino `TX_1` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"taxi_accepted","valueString":"yes"}]` · claves únicas `["D_TAXI_REPLY_Q001_ONCE"]` · guard `ninguno` · origen `["D_TAXI_REPLY_Q001"]`.

**TX_001_R02** — Todavía estamos valorando el egreso con el equipo. Le avisaremos antes de cualquier traslado.
- Repetición: `onceSession`.
- Destino `TX_2` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"taxi_replied","valueString":"yes"}]` · claves únicas `["D_TAXI_REPLY_Q002_ONCE"]` · guard `ninguno` · origen `["D_TAXI_REPLY_Q002"]`.

**TX_001_R03** — ¿Podemos hablarlo a mediodía en el hospital para revisar quién podría recibirla?
- Repetición: `onceSession`.
- Variante de opción: Su papá no puede levantarla solo. ¿Podemos hablarlo a mediodía en el hospital? — `{"conditions":[{"anyOf":[{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"}]}]}`
- Destino `TX_3` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"taxi_replied","valueString":"yes"},{"op":"setFlag","targetId":"daughter_meeting","valueString":"yes"},{"op":"addFact","targetId":"F_D_TIME"}]` · claves únicas `["D_TAXI_REPLY_Q003_ONCE"]` · guard `ninguno` · origen `["D_TAXI_REPLY_Q003"]`.

**TX_001_R04** — Su mamá no va a volver con usted después de lo que pasó.
- Repetición: `onceSession`.
- Destino `TX_4` · condiciones `[{"op":"hasFact","targetId":"F_ABUSE"}]` · efectos `[{"op":"setFlag","targetId":"unsafe_disclosure","valueString":"yes"},{"op":"setFlag","targetId":"taxi_replied","valueString":"yes"}]` · claves únicas `["D_TAXI_REPLY_Q004_ONCE"]` · guard `ninguno` · origen `["D_TAXI_REPLY_Q004"]`.

**TX_001_R05** — Responder más tarde.
- Repetición: `always`.
- Destino `TX_UNSENT` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### TX_1

Mensaje enviado al hospital para remisión a la hija.

**Transición automática al terminar el texto:** `FIN`.

### TX_2

Mensaje enviado al hospital para remisión a la hija.

**Transición automática al terminar el texto:** `FIN`.

### TX_3

Mensaje enviado al hospital para remisión a la hija.

**Transición automática al terminar el texto:** `FIN`.

### TX_4

Mensaje enviado al hospital para remisión a la hija.

**Transición automática al terminar el texto:** `FIN`.

### TX_UNSENT

Mensaje sin responder.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
