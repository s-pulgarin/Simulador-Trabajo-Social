# 19 — Cuidado Temporal

Borrador completo. Reserva hasta 14:00; no confirmar traslado sin consentimiento y validación clínica. La hora se evalúa como en el motor actual, después del coste de acción.

- ID: `D_TEMP`; personaje: `temporary`.
- Entrada: `TE_001`; reencuentro: `TE_100`.
- Acción original: `INT05_TEMP`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    TE_001["TE_001 — Coordinación de cuidado temporal, buenos días. ¿En qué podemos ayudar?"]
    TE_100["TE_100 — Buenos días. ¿Consulta por la reserva de la señora Elena?"]
    AVAIL["AVAIL — Podemos reservar un cupo hasta las 14:00, con asistencia de movilidad, alimentación y controles. Para confirmarlo necesitamos que Elena lo acepte y que el equipo médico lo valide. Implica separarse de Joaquín por un tiempo."]
    FULL["FULL — Lo siento, hoy ya no quedan cupos disponibles."]
    STATE["STATE — La reserva sigue registrada en nuestro sistema con el estado que le informamos."]
    BYE["BYE — Con gusto. Quedamos atentos."]
    FIN["FIN — cerrar y notificar"]
    TE_001 -->|"TE_001_R01 · Soy de Trabajo Social del hospital. ¿Existe una alternativa temporal segura para Elena mientras se organiza el cuidado? · variante 1"| AVAIL
    TE_001 -->|"TE_001_R01 · Soy de Trabajo Social del hospital. ¿Existe una alternativa temporal segura para Elena mientras se organiza el cuidado? · variante 2"| FULL
    TE_001 -->|"TE_001_R02 · ¿Me confirma en qué estado está la reserva?"| STATE
    TE_001 -->|"TE_001_R03 · Muchas gracias. Continuaré revisando las alternativas."| BYE
    TE_100 -->|"TE_100_R01 · Soy de Trabajo Social del hospital. ¿Existe una alternativa temporal segura para Elena mientras se organiza el cuidado? · variante 1"| AVAIL
    TE_100 -->|"TE_100_R01 · Soy de Trabajo Social del hospital. ¿Existe una alternativa temporal segura para Elena mientras se organiza el cuidado? · variante 2"| FULL
    TE_100 -->|"TE_100_R02 · ¿Me confirma en qué estado está la reserva?"| STATE
    TE_100 -->|"TE_100_R03 · Muchas gracias. Continuaré revisando las alternativas."| BYE
    AVAIL -->|"AVAIL_R01 · Entendido. Hablaré con Elena y con el equipo antes de confirmar nada."| BYE
    FULL -->|"FULL_R01 · Gracias. Tendremos que buscar otra alternativa."| BYE
    STATE -->|"STATE_R01 · De acuerdo. Gracias por la información."| BYE
    BYE --> FIN
```

## Especificación de nodos

### TE_001

Coordinación de cuidado temporal, buenos días. ¿En qué podemos ayudar?

**TE_001_R01** — Soy de Trabajo Social del hospital. ¿Existe una alternativa temporal segura para Elena mientras se organiza el cuidado?
- Repetición: `stateChange`.
- Destino `AVAIL` · condiciones `[{"op":"timeAtLeast","valueInt":360,"negate":true},{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending"}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"conditional"}]` · claves únicas `["D_TEMP_Q001_ONCE"]` · guard `ninguno` · origen `["D_TEMP_Q001"]`.
- Destino `FULL` · condiciones `[{"op":"timeAtLeast","valueInt":360},{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending"}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]` · claves únicas `["D_TEMP_Q002_ONCE"]` · guard `ninguno` · origen `["D_TEMP_Q002"]`.

**TE_001_R02** — ¿Me confirma en qué estado está la reserva?
- Repetición: `stateChange`.
- Destino `STATE` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_TEMP_Q003"]`.

**TE_001_R03** — Muchas gracias. Continuaré revisando las alternativas.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### TE_100

Buenos días. ¿Consulta por la reserva de la señora Elena?

**TE_100_R01** — Soy de Trabajo Social del hospital. ¿Existe una alternativa temporal segura para Elena mientras se organiza el cuidado?
- Repetición: `stateChange`.
- Destino `AVAIL` · condiciones `[{"op":"timeAtLeast","valueInt":360,"negate":true},{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending"}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"conditional"}]` · claves únicas `["D_TEMP_Q001_ONCE"]` · guard `ninguno` · origen `["D_TEMP_Q001"]`.
- Destino `FULL` · condiciones `[{"op":"timeAtLeast","valueInt":360},{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending"}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]` · claves únicas `["D_TEMP_Q002_ONCE"]` · guard `ninguno` · origen `["D_TEMP_Q002"]`.

**TE_100_R02** — ¿Me confirma en qué estado está la reserva?
- Repetición: `stateChange`.
- Destino `STATE` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_TEMP_Q003"]`.

**TE_100_R03** — Muchas gracias. Continuaré revisando las alternativas.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### AVAIL

Podemos reservar un cupo hasta las 14:00, con asistencia de movilidad, alimentación y controles. Para confirmarlo necesitamos que Elena lo acepte y que el equipo médico lo valide. Implica separarse de Joaquín por un tiempo.

**AVAIL_R01** — Entendido. Hablaré con Elena y con el equipo antes de confirmar nada.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### FULL

Lo siento, hoy ya no quedan cupos disponibles.

**FULL_R01** — Gracias. Tendremos que buscar otra alternativa.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### STATE

La reserva sigue registrada en nuestro sistema con el estado que le informamos.

- Variante de texto: El cuidado temporal está confirmado. El traslado debe coordinarse con Elena y el equipo. — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"confirmed"}]}`
- Variante de texto: La reserva no está disponible. Tendrán que valorar otra alternativa. — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Variante de texto: La reserva era hasta las dos de la tarde. Consulten con el equipo; no la den por confirmada. — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"timeAtLeast","valueInt":360}]}`
- Variante de texto: Tenemos la reserva provisional hasta las dos de la tarde. Falta la aceptación de Elena y la validación del equipo médico. — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"}]}`
**STATE_R01** — De acuerdo. Gracias por la información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Con gusto. Quedamos atentos.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
