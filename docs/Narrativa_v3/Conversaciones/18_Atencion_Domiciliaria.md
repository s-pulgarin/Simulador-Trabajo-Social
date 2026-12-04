# 18 — Atencion Domiciliaria

Borrador completo. Dos vías de financiación, autorización de Elena imprescindible para usar pensión; asistencia empieza mañana para Joaquín y desde regreso para Elena. Mantener evaluación y confirmaciones originales.

- ID: `D_HOMECARE`; personaje: `homecare`.
- Entrada: `HC_001`; reencuentro: `HC_100`.
- Acción original: `INT05_HOMECARE`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    HC_001["HC_001 — Coordinación de atención domiciliaria, buenos días. ¿Con quién hablo?"]
    HC_CONTEXT["HC_CONTEXT — Entiendo. ¿Qué tipo de asistencia necesita la familia?"]
    HC_100["HC_100 — Dígame, ¿pudieron concretar la financiación de la asistencia?"]
    ASSESS["ASSESS — Registramos la valoración. Hay asistencia disponible si se confirma la financiación: dos aportes familiares, o uno familiar más una parte autorizada de la pensión."]
    CONFIRM["CONFIRM — Confirmamos la asistencia: apoyo para Joaquín desde mañana y para Elena desde su regreso, con movilidad y preparación de alimentos."]
    PENDING["PENDING — La valoración y la financiación. Mientras tanto, no cuenten con el servicio como confirmado."]
    HC_KNOWN["HC_KNOWN — El servicio confirmado cubre movilidad y preparación de alimentos para Joaquín desde mañana y para Elena desde su regreso."]
    BYE["BYE — De acuerdo. Quedamos pendientes de la coordinación."]
    FIN["FIN — cerrar y notificar"]
    HC_001 -->|"HC_001_R01 · Buenos días. Soy de Trabajo Social del hospital. Quisiera revisar una posibilidad de apoyo domiciliario para dos adultos mayores."| HC_CONTEXT
    HC_CONTEXT -->|"HC_CONTEXT_R01 · Solicito una valoración para ambos adultos mayores: movilidad, alimentación y apoyo durante la recuperación de Elena."| ASSESS
    HC_CONTEXT -->|"HC_CONTEXT_R02 · Los dos hijos cofinancian y la valoración está registrada. ¿Podemos coordinar el inicio?"| CONFIRM
    HC_CONTEXT -->|"HC_CONTEXT_R03 · Un hijo cofinancia y Elena autorizó destinar una parte de su pensión. ¿Podemos coordinar el inicio?"| CONFIRM
    HC_CONTEXT -->|"HC_CONTEXT_R04 · ¿Qué falta para confirmar el apoyo?"| PENDING
    HC_CONTEXT -->|"HC_CONTEXT_R05 · ¿Me confirma cuándo empezará el servicio y qué cubrirá?"| HC_KNOWN
    HC_CONTEXT -->|"HC_CONTEXT_R06 · Muchas gracias. Continuaré con las gestiones."| BYE
    HC_100 -->|"HC_100_R01 · Solicito una valoración para ambos adultos mayores: movilidad, alimentación y apoyo durante la recuperación de Elena."| ASSESS
    HC_100 -->|"HC_100_R02 · Los dos hijos cofinancian y la valoración está registrada. ¿Podemos coordinar el inicio?"| CONFIRM
    HC_100 -->|"HC_100_R03 · Un hijo cofinancia y Elena autorizó destinar una parte de su pensión. ¿Podemos coordinar el inicio?"| CONFIRM
    HC_100 -->|"HC_100_R04 · ¿Qué falta para confirmar el apoyo?"| PENDING
    HC_100 -->|"HC_100_R05 · ¿Me confirma cuándo empezará el servicio y qué cubrirá?"| HC_KNOWN
    HC_100 -->|"HC_100_R06 · Muchas gracias. Continuaré con las gestiones."| BYE
    ASSESS -->|"ASSESS_R01 · Los dos hijos cofinancian y la valoración está registrada. ¿Podemos coordinar el inicio?"| CONFIRM
    ASSESS -->|"ASSESS_R02 · Un hijo cofinancia y Elena autorizó destinar una parte de su pensión. ¿Podemos coordinar el inicio?"| CONFIRM
    ASSESS -->|"ASSESS_R03 · ¿Qué falta para confirmar el apoyo?"| PENDING
    ASSESS -->|"ASSESS_R04 · ¿Me confirma cuándo empezará el servicio y qué cubrirá?"| HC_KNOWN
    ASSESS -->|"ASSESS_R05 · Muchas gracias. Continuaré con las gestiones."| BYE
    CONFIRM -->|"CONFIRM_R01 · Perfecto. Lo revisaré con Elena y el equipo. Gracias."| BYE
    PENDING -->|"PENDING_R01 · Solicito una valoración para ambos adultos mayores: movilidad, alimentación y apoyo durante la recuperación de Elena."| ASSESS
    PENDING -->|"PENDING_R02 · Los dos hijos cofinancian y la valoración está registrada. ¿Podemos coordinar el inicio?"| CONFIRM
    PENDING -->|"PENDING_R03 · Un hijo cofinancia y Elena autorizó destinar una parte de su pensión. ¿Podemos coordinar el inicio?"| CONFIRM
    PENDING -->|"PENDING_R04 · ¿Qué falta para confirmar el apoyo?"| PENDING
    PENDING -->|"PENDING_R05 · ¿Me confirma cuándo empezará el servicio y qué cubrirá?"| HC_KNOWN
    PENDING -->|"PENDING_R06 · Muchas gracias. Continuaré con las gestiones."| BYE
    HC_KNOWN -->|"HC_KNOWN_R01 · Gracias por confirmarlo."| BYE
    BYE --> FIN
```

## Especificación de nodos

### HC_001

Coordinación de atención domiciliaria, buenos días. ¿Con quién hablo?

**HC_001_R01** — Buenos días. Soy de Trabajo Social del hospital. Quisiera revisar una posibilidad de apoyo domiciliario para dos adultos mayores.
- Repetición: `onceSession`.
- Destino `HC_CONTEXT` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HC_CONTEXT

Entiendo. ¿Qué tipo de asistencia necesita la familia?

**HC_CONTEXT_R01** — Solicito una valoración para ambos adultos mayores: movilidad, alimentación y apoyo durante la recuperación de Elena.
- Repetición: `onceSession`.
- Destino `ASSESS` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true},{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_assessed","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"conditional"}]` · claves únicas `["D_HOMECARE_Q001_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q001"]`.

**HC_CONTEXT_R02** — Los dos hijos cofinancian y la valoración está registrada. ¿Podemos coordinar el inicio?
- Repetición: `stateChange`.
- Destino `CONFIRM` · condiciones `[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes"},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_funded","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · claves únicas `["D_HOMECARE_Q002_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q002"]`.

**HC_CONTEXT_R03** — Un hijo cofinancia y Elena autorizó destinar una parte de su pensión. ¿Podemos coordinar el inicio?
- Repetición: `stateChange`.
- Destino `CONFIRM` · condiciones `[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes"},{"anyOf":[{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]},{"op":"flagEquals","targetId":"pension_for_care","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_funded","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · claves únicas `["D_HOMECARE_Q003_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q003"]`.

**HC_CONTEXT_R04** — ¿Qué falta para confirmar el apoyo?
- Repetición: `onceSession`.
- Destino `PENDING` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_HOMECARE_Q004"]`.

**HC_CONTEXT_R05** — ¿Me confirma cuándo empezará el servicio y qué cubrirá?
- Repetición: `onceSession`.
- Destino `HC_KNOWN` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HC_CONTEXT_R06** — Muchas gracias. Continuaré con las gestiones.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HC_100

Dígame, ¿pudieron concretar la financiación de la asistencia?

- Variante de texto: Coordinación de atención domiciliaria. ¿Qué tipo de asistencia necesita la familia? — `{"conditions":[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes","negate":true}]}`
- Variante de texto: La asistencia ya está confirmada. ¿Necesita aclarar cómo se iniciará? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]}`
**HC_100_R01** — Solicito una valoración para ambos adultos mayores: movilidad, alimentación y apoyo durante la recuperación de Elena.
- Repetición: `onceSession`.
- Destino `ASSESS` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true},{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_assessed","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"conditional"}]` · claves únicas `["D_HOMECARE_Q001_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q001"]`.

**HC_100_R02** — Los dos hijos cofinancian y la valoración está registrada. ¿Podemos coordinar el inicio?
- Repetición: `stateChange`.
- Destino `CONFIRM` · condiciones `[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes"},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_funded","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · claves únicas `["D_HOMECARE_Q002_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q002"]`.

**HC_100_R03** — Un hijo cofinancia y Elena autorizó destinar una parte de su pensión. ¿Podemos coordinar el inicio?
- Repetición: `stateChange`.
- Destino `CONFIRM` · condiciones `[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes"},{"anyOf":[{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]},{"op":"flagEquals","targetId":"pension_for_care","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_funded","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · claves únicas `["D_HOMECARE_Q003_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q003"]`.

**HC_100_R04** — ¿Qué falta para confirmar el apoyo?
- Repetición: `onceSession`.
- Destino `PENDING` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_HOMECARE_Q004"]`.

**HC_100_R05** — ¿Me confirma cuándo empezará el servicio y qué cubrirá?
- Repetición: `onceSession`.
- Destino `HC_KNOWN` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HC_100_R06** — Muchas gracias. Continuaré con las gestiones.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### ASSESS

Registramos la valoración. Hay asistencia disponible si se confirma la financiación: dos aportes familiares, o uno familiar más una parte autorizada de la pensión.

**ASSESS_R01** — Los dos hijos cofinancian y la valoración está registrada. ¿Podemos coordinar el inicio?
- Repetición: `stateChange`.
- Destino `CONFIRM` · condiciones `[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes"},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_funded","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · claves únicas `["D_HOMECARE_Q002_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q002"]`.

**ASSESS_R02** — Un hijo cofinancia y Elena autorizó destinar una parte de su pensión. ¿Podemos coordinar el inicio?
- Repetición: `stateChange`.
- Destino `CONFIRM` · condiciones `[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes"},{"anyOf":[{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]},{"op":"flagEquals","targetId":"pension_for_care","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_funded","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · claves únicas `["D_HOMECARE_Q003_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q003"]`.

**ASSESS_R03** — ¿Qué falta para confirmar el apoyo?
- Repetición: `onceSession`.
- Destino `PENDING` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_HOMECARE_Q004"]`.

**ASSESS_R04** — ¿Me confirma cuándo empezará el servicio y qué cubrirá?
- Repetición: `onceSession`.
- Destino `HC_KNOWN` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**ASSESS_R05** — Muchas gracias. Continuaré con las gestiones.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CONFIRM

Confirmamos la asistencia: apoyo para Joaquín desde mañana y para Elena desde su regreso, con movilidad y preparación de alimentos.

**CONFIRM_R01** — Perfecto. Lo revisaré con Elena y el equipo. Gracias.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PENDING

La valoración y la financiación. Mientras tanto, no cuenten con el servicio como confirmado.

**PENDING_R01** — Solicito una valoración para ambos adultos mayores: movilidad, alimentación y apoyo durante la recuperación de Elena.
- Repetición: `onceSession`.
- Destino `ASSESS` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true},{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_assessed","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"conditional"}]` · claves únicas `["D_HOMECARE_Q001_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q001"]`.

**PENDING_R02** — Los dos hijos cofinancian y la valoración está registrada. ¿Podemos coordinar el inicio?
- Repetición: `stateChange`.
- Destino `CONFIRM` · condiciones `[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes"},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_funded","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · claves únicas `["D_HOMECARE_Q002_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q002"]`.

**PENDING_R03** — Un hijo cofinancia y Elena autorizó destinar una parte de su pensión. ¿Podemos coordinar el inicio?
- Repetición: `stateChange`.
- Destino `CONFIRM` · condiciones `[{"op":"flagEquals","targetId":"homecare_assessed","valueString":"yes"},{"anyOf":[{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]},{"op":"flagEquals","targetId":"pension_for_care","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setFlag","targetId":"homecare_funded","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · claves únicas `["D_HOMECARE_Q003_ONCE"]` · guard `ninguno` · origen `["D_HOMECARE_Q003"]`.

**PENDING_R04** — ¿Qué falta para confirmar el apoyo?
- Repetición: `onceSession`.
- Destino `PENDING` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_HOMECARE_Q004"]`.

**PENDING_R05** — ¿Me confirma cuándo empezará el servicio y qué cubrirá?
- Repetición: `onceSession`.
- Destino `HC_KNOWN` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**PENDING_R06** — Muchas gracias. Continuaré con las gestiones.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HC_KNOWN

El servicio confirmado cubre movilidad y preparación de alimentos para Joaquín desde mañana y para Elena desde su regreso.

**HC_KNOWN_R01** — Gracias por confirmarlo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

De acuerdo. Quedamos pendientes de la coordinación.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
