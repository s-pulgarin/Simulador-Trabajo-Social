# 13 — Vecina Apoyo Domicilio

Borrador completo. Distinguir disposición informativa de un compromiso real. C_N_FOOD compartido; confirmar antes de 15:00 solo con autorización. No convertir apoyo puntual en cuidado permanente.

- ID: `D_NEIGHBOR_SUPPORT_HOME`; personaje: `neighbor`.
- Entrada: `NS_001`; reencuentro: `NS_100`.
- Acción original: `INT03_HOME`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    NS_001["NS_001 — Don Joaquín me preocupa. ¿En qué le podría ayudar?"]
    NS_100["NS_100 — Dígame, ¿pudieron organizar algo para don Joaquín?"]
    YES["YES — Sí, hoy le llevo comida y paso a verlo. Eso sí, no puedo hacerlo todos los días."]
    LATE["LATE — Hoy ya no alcanzo, tengo que salir. Mañana temprano sí puedo pasar."]
    NOCONSENT["NOCONSENT — Con gusto, pero primero quisiera que don Joaquín esté de acuerdo. No quiero meterme."]
    PERMANENT["PERMANENT — Eso no lo puedo prometer; tengo mis cosas. Algo puntual, sí."]
    KNOWN["KNOWN — Sí, quedamos en que hoy le llevaría comida y pasaría a verlo. No puedo hacerlo todos los días."]
    BYE["BYE — Con mucho gusto. Espero que don Joaquín esté bien."]
    FIN["FIN — cerrar y notificar"]
    NS_001 -->|"NS_001_R01 · ¿Podría llevarle una comida hoy y pasar a ver cómo está? · variante 1"| KNOWN
    NS_001 -->|"NS_001_R01 · ¿Podría llevarle una comida hoy y pasar a ver cómo está? · variante 2"| YES
    NS_001 -->|"NS_001_R01 · ¿Podría llevarle una comida hoy y pasar a ver cómo está? · variante 3"| LATE
    NS_001 -->|"NS_001_R01 · ¿Podría llevarle una comida hoy y pasar a ver cómo está? · variante 4"| NOCONSENT
    NS_001 -->|"NS_001_R02 · ¿Podría quedarse con él por las tardes mientras se organiza el cuidado?"| PERMANENT
    NS_001 -->|"NS_001_R03 · Muchas gracias. Continuaremos revisando qué apoyos podemos conseguir."| BYE
    NS_100 -->|"NS_100_R01 · ¿Podría llevarle una comida hoy y pasar a ver cómo está? · variante 1"| KNOWN
    NS_100 -->|"NS_100_R01 · ¿Podría llevarle una comida hoy y pasar a ver cómo está? · variante 2"| YES
    NS_100 -->|"NS_100_R01 · ¿Podría llevarle una comida hoy y pasar a ver cómo está? · variante 3"| LATE
    NS_100 -->|"NS_100_R01 · ¿Podría llevarle una comida hoy y pasar a ver cómo está? · variante 4"| NOCONSENT
    NS_100 -->|"NS_100_R02 · ¿Podría quedarse con él por las tardes mientras se organiza el cuidado?"| PERMANENT
    NS_100 -->|"NS_100_R03 · Muchas gracias. Continuaremos revisando qué apoyos podemos conseguir."| BYE
    YES -->|"YES_R01 · Muchas gracias. Tendremos en cuenta ese apoyo puntual."| BYE
    LATE -->|"LATE_R01 · Gracias. Para hoy buscaremos otra alternativa."| BYE
    NOCONSENT -->|"NOCONSENT_R01 · Entiendo. Primero hablaré con don Joaquín."| BYE
    PERMANENT -->|"PERMANENT_R01 · Entiendo, no queremos sobrecargarla. ¿Podría al menos llevarle una comida hoy y pasar a verlo? · variante 1"| KNOWN
    PERMANENT -->|"PERMANENT_R01 · Entiendo, no queremos sobrecargarla. ¿Podría al menos llevarle una comida hoy y pasar a verlo? · variante 2"| YES
    PERMANENT -->|"PERMANENT_R01 · Entiendo, no queremos sobrecargarla. ¿Podría al menos llevarle una comida hoy y pasar a verlo? · variante 3"| LATE
    PERMANENT -->|"PERMANENT_R01 · Entiendo, no queremos sobrecargarla. ¿Podría al menos llevarle una comida hoy y pasar a verlo? · variante 4"| NOCONSENT
    PERMANENT -->|"PERMANENT_R02 · Comprendo. Buscaremos otra forma de organizar el cuidado."| BYE
    KNOWN -->|"KNOWN_R01 · Muchas gracias por su ayuda."| BYE
    BYE --> FIN
```

## Especificación de nodos

### NS_001

Don Joaquín me preocupa. ¿En qué le podría ayudar?

**NS_001_R01** — ¿Podría llevarle una comida hoy y pasar a ver cómo está?
- Repetición: `stateChange`.
- Variante de opción: Don Joaquín está de acuerdo. ¿Podría llevarle una comida hoy y pasar a ver cómo está? — `{"conditions":[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]}`
- Destino `KNOWN` · condiciones `[{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `YES` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"},{"op":"timeAtLeast","valueInt":420,"negate":true},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q001_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q001"]`.
- Destino `LATE` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"},{"op":"timeAtLeast","valueInt":420},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"conditional"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q002_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q002"]`.
- Destino `NOCONSENT` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"conditional"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q003"]`.

**NS_001_R02** — ¿Podría quedarse con él por las tardes mientras se organiza el cuidado?
- Repetición: `onceSession`.
- Destino `PERMANENT` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q004"]`.

**NS_001_R03** — Muchas gracias. Continuaremos revisando qué apoyos podemos conseguir.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### NS_100

Dígame, ¿pudieron organizar algo para don Joaquín?

**NS_100_R01** — ¿Podría llevarle una comida hoy y pasar a ver cómo está?
- Repetición: `stateChange`.
- Variante de opción: Don Joaquín está de acuerdo. ¿Podría llevarle una comida hoy y pasar a ver cómo está? — `{"conditions":[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]}`
- Destino `KNOWN` · condiciones `[{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `YES` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"},{"op":"timeAtLeast","valueInt":420,"negate":true},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q001_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q001"]`.
- Destino `LATE` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"},{"op":"timeAtLeast","valueInt":420},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"conditional"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q002_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q002"]`.
- Destino `NOCONSENT` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"conditional"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q003"]`.

**NS_100_R02** — ¿Podría quedarse con él por las tardes mientras se organiza el cuidado?
- Repetición: `onceSession`.
- Destino `PERMANENT` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q004"]`.

**NS_100_R03** — Muchas gracias. Continuaremos revisando qué apoyos podemos conseguir.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### YES

Sí, hoy le llevo comida y paso a verlo. Eso sí, no puedo hacerlo todos los días.

**YES_R01** — Muchas gracias. Tendremos en cuenta ese apoyo puntual.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### LATE

Hoy ya no alcanzo, tengo que salir. Mañana temprano sí puedo pasar.

**LATE_R01** — Gracias. Para hoy buscaremos otra alternativa.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### NOCONSENT

Con gusto, pero primero quisiera que don Joaquín esté de acuerdo. No quiero meterme.

**NOCONSENT_R01** — Entiendo. Primero hablaré con don Joaquín.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PERMANENT

Eso no lo puedo prometer; tengo mis cosas. Algo puntual, sí.

**PERMANENT_R01** — Entiendo, no queremos sobrecargarla. ¿Podría al menos llevarle una comida hoy y pasar a verlo?
- Repetición: `stateChange`.
- Variante de opción: Don Joaquín está de acuerdo. Entiendo, no queremos sobrecargarla. ¿Podría al menos llevarle una comida hoy y pasar a verlo? — `{"conditions":[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]}`
- Destino `KNOWN` · condiciones `[{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `YES` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"},{"op":"timeAtLeast","valueInt":420,"negate":true},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q001_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q001"]`.
- Destino `LATE` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"},{"op":"timeAtLeast","valueInt":420},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"conditional"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q002_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q002"]`.
- Destino `NOCONSENT` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true},{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_N_FOOD","valueString":"conditional"}]` · claves únicas `["D_NEIGHBOR_SUPPORT_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_SUPPORT_HOME_Q003"]`.

**PERMANENT_R02** — Comprendo. Buscaremos otra forma de organizar el cuidado.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### KNOWN

Sí, quedamos en que hoy le llevaría comida y pasaría a verlo. No puedo hacerlo todos los días.

**KNOWN_R01** — Muchas gracias por su ayuda.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Con mucho gusto. Espero que don Joaquín esté bien.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
