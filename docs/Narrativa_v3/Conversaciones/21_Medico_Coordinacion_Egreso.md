# 21 — Medico Coordinacion Egreso

Borrador completo. No sustituye consentimiento ni protección. Confirmación de revisión, psicología, traslado temporal o coordinación de retorno según reglas originales.

- ID: `D_MEDICAL_PLAN`; personaje: `doctor`.
- Entrada: `MP_001`; reencuentro: `MP_100`.
- Acción original: `INT07`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    MP_001["MP_001 — Ah, ¿cómo va la valoración? Necesitamos definir las condiciones del egreso de Elena."]
    MP_100["MP_100 — Dígame, ¿hay alguna novedad para el plan de egreso?"]
    REVIEW["REVIEW — De acuerdo, queda registrada la solicitud. No daremos por seguro el retorno solo porque haya un alta prevista."]
    RISK["RISK — Lo tendremos en cuenta en la revisión del egreso y no la enviaremos sola con su hija."]
    PSYCH["PSYCH — Pediré la valoración de psicología para hoy mismo."]
    PSYCH_NO["PSYCH_NO — Podemos pedirla, pero primero pregúntele si quiere. Sin su acuerdo no la vamos a forzar."]
    TEMP["TEMP — De acuerdo. Coordinaremos el traslado con ella, sin decidir por ella."]
    TEMP_LATE["TEMP_LATE — Lo siento: la reserva del cupo venció a las 14:00. Tendremos que buscar otra alternativa."]
    TAXI["TAXI — No daremos por suficiente que Joaquín esté en casa. Revisaremos la situación."]
    HOME["HOME — Valoraremos el egreso con esas condiciones. Sabe que la valoración de protección sigue abierta."]
    BYE["BYE — De acuerdo, quedamos pendientes de la coordinación con Trabajo Social."]
    FIN["FIN — cerrar y notificar"]
    MP_001 -->|"MP_001_R01 · Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados."| REVIEW
    MP_001 -->|"MP_001_R02 · Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla."| RISK
    MP_001 -->|"MP_001_R03 · Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso? · variante 1"| PSYCH
    MP_001 -->|"MP_001_R03 · Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso? · variante 2"| PSYCH_NO
    MP_001 -->|"MP_001_R04 · Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella? · variante 1"| TEMP
    MP_001 -->|"MP_001_R04 · Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella? · variante 2"| TEMP_LATE
    MP_001 -->|"MP_001_R05 · La hija propone un taxi, pero todavía necesitamos verificar los cuidados al llegar. ¿Revisamos el egreso?"| TAXI
    MP_001 -->|"MP_001_R06 · Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones."| HOME
    MP_001 -->|"MP_001_R07 · Gracias, doctor. Volveré cuando tengamos más información."| BYE
    MP_100 -->|"MP_100_R01 · Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados."| REVIEW
    MP_100 -->|"MP_100_R02 · Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla."| RISK
    MP_100 -->|"MP_100_R03 · Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso? · variante 1"| PSYCH
    MP_100 -->|"MP_100_R03 · Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso? · variante 2"| PSYCH_NO
    MP_100 -->|"MP_100_R04 · Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella? · variante 1"| TEMP
    MP_100 -->|"MP_100_R04 · Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella? · variante 2"| TEMP_LATE
    MP_100 -->|"MP_100_R05 · La hija propone un taxi, pero todavía necesitamos verificar los cuidados al llegar. ¿Revisamos el egreso?"| TAXI
    MP_100 -->|"MP_100_R06 · Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones."| HOME
    MP_100 -->|"MP_100_R07 · Gracias, doctor. Volveré cuando tengamos más información."| BYE
    REVIEW -->|"REVIEW_R01 · Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla."| RISK
    REVIEW -->|"REVIEW_R02 · Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso? · variante 1"| PSYCH
    REVIEW -->|"REVIEW_R02 · Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso? · variante 2"| PSYCH_NO
    REVIEW -->|"REVIEW_R03 · Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella? · variante 1"| TEMP
    REVIEW -->|"REVIEW_R03 · Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella? · variante 2"| TEMP_LATE
    REVIEW -->|"REVIEW_R04 · Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones."| HOME
    REVIEW -->|"REVIEW_R05 · De acuerdo. Le mantendré informado de los apoyos que logremos verificar."| BYE
    RISK -->|"RISK_R01 · Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso? · variante 1"| PSYCH
    RISK -->|"RISK_R01 · Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso? · variante 2"| PSYCH_NO
    RISK -->|"RISK_R02 · Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella? · variante 1"| TEMP
    RISK -->|"RISK_R02 · Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella? · variante 2"| TEMP_LATE
    RISK -->|"RISK_R03 · Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones."| HOME
    RISK -->|"RISK_R04 · Gracias. Coordinaré la protección y le informaré de las novedades."| BYE
    PSYCH -->|"PSYCH_R01 · Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados."| REVIEW
    PSYCH -->|"PSYCH_R02 · Gracias, doctor. Coordinaré el resto de los apoyos."| BYE
    PSYCH_NO -->|"PSYCH_NO_R01 · Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados."| REVIEW
    PSYCH_NO -->|"PSYCH_NO_R02 · De acuerdo. Hablaré con Elena antes de confirmar la valoración."| BYE
    TEMP -->|"TEMP_R01 · Perfecto. Mantendremos a Elena informada durante la coordinación."| BYE
    TEMP_LATE -->|"TEMP_LATE_R01 · Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados."| REVIEW
    TEMP_LATE -->|"TEMP_LATE_R02 · Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones."| HOME
    TEMP_LATE -->|"TEMP_LATE_R03 · Entiendo. Tendremos que revisar otra alternativa con Elena."| BYE
    TAXI -->|"TAXI_R01 · Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla."| RISK
    TAXI -->|"TAXI_R02 · Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados."| REVIEW
    TAXI -->|"TAXI_R03 · De acuerdo. No daré por seguro el regreso solo por el traslado."| BYE
    HOME -->|"HOME_R01 · Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla."| RISK
    HOME -->|"HOME_R02 · Gracias, doctor. Mantendremos la coordinación con protección y los apoyos."| BYE
    BYE --> FIN
```

## Especificación de nodos

### MP_001

Ah, ¿cómo va la valoración? Necesitamos definir las condiciones del egreso de Elena.

**MP_001_R01** — Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados.
- Repetición: `stateChange`.
- Destino `REVIEW` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_001"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"},{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"},{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_TAXI"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q001"]`.

**MP_001_R02** — Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla.
- Repetición: `onceSession`.
- Destino `RISK` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"},{"op":"setFlag","targetId":"medical_risk_shared","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q002_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q002"]`.

**MP_001_R03** — Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso?
- Repetición: `stateChange`.
- Variante de opción: Elena refiere angustia e insomnio y acepta hablar con alguien. ¿Podemos pedir valoración de psicología antes del egreso? — `{"conditions":[{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT"}]}`
- Destino `PSYCH` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT"},{"op":"resourceStatus","targetId":"RE_PSYCH","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PSYCH","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q003"]`.
- Destino `PSYCH_NO` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT","negate":true},{"op":"resourceStatus","targetId":"RE_PSYCH","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PSYCH","valueString":"conditional"}]` · claves únicas `["D_MEDICAL_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q004"]`.

**MP_001_R04** — Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella?
- Repetición: `stateChange`.
- Destino `TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"},{"op":"timeAtLeast","valueInt":360,"negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"confirmed"},{"op":"setFlag","targetId":"temporary_coordinated","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q005"]`.
- Destino `TEMP_LATE` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"},{"op":"timeAtLeast","valueInt":360}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]` · claves únicas `["D_MEDICAL_PLAN_Q006_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q006"]`.

**MP_001_R05** — La hija propone un taxi, pero todavía necesitamos verificar los cuidados al llegar. ¿Revisamos el egreso?
- Repetición: `onceSession`.
- Variante de opción: La hija propone un taxi, pero Joaquín no puede levantarla. Revisemos el egreso. — `{"conditions":[{"anyOf":[{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"}]}]}`
- Destino `TAXI` · condiciones `[{"op":"hasFact","targetId":"F_TAXI"}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q007_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q007"]`.

**MP_001_R06** — Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones.
- Repetición: `stateChange`.
- Destino `HOME` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"flagEquals","targetId":"safety_plan","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"home_coordinated","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q008_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q008"]`.

**MP_001_R07** — Gracias, doctor. Volveré cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MP_100

Dígame, ¿hay alguna novedad para el plan de egreso?

**MP_100_R01** — Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados.
- Repetición: `stateChange`.
- Destino `REVIEW` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_001"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"},{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"},{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_TAXI"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q001"]`.

**MP_100_R02** — Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla.
- Repetición: `onceSession`.
- Destino `RISK` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"},{"op":"setFlag","targetId":"medical_risk_shared","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q002_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q002"]`.

**MP_100_R03** — Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso?
- Repetición: `stateChange`.
- Variante de opción: Elena refiere angustia e insomnio y acepta hablar con alguien. ¿Podemos pedir valoración de psicología antes del egreso? — `{"conditions":[{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT"}]}`
- Destino `PSYCH` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT"},{"op":"resourceStatus","targetId":"RE_PSYCH","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PSYCH","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q003"]`.
- Destino `PSYCH_NO` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT","negate":true},{"op":"resourceStatus","targetId":"RE_PSYCH","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PSYCH","valueString":"conditional"}]` · claves únicas `["D_MEDICAL_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q004"]`.

**MP_100_R04** — Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella?
- Repetición: `stateChange`.
- Destino `TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"},{"op":"timeAtLeast","valueInt":360,"negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"confirmed"},{"op":"setFlag","targetId":"temporary_coordinated","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q005"]`.
- Destino `TEMP_LATE` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"},{"op":"timeAtLeast","valueInt":360}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]` · claves únicas `["D_MEDICAL_PLAN_Q006_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q006"]`.

**MP_100_R05** — La hija propone un taxi, pero todavía necesitamos verificar los cuidados al llegar. ¿Revisamos el egreso?
- Repetición: `onceSession`.
- Variante de opción: La hija propone un taxi, pero Joaquín no puede levantarla. Revisemos el egreso. — `{"conditions":[{"anyOf":[{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"}]}]}`
- Destino `TAXI` · condiciones `[{"op":"hasFact","targetId":"F_TAXI"}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q007_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q007"]`.

**MP_100_R06** — Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones.
- Repetición: `stateChange`.
- Destino `HOME` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"flagEquals","targetId":"safety_plan","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"home_coordinated","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q008_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q008"]`.

**MP_100_R07** — Gracias, doctor. Volveré cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### REVIEW

De acuerdo, queda registrada la solicitud. No daremos por seguro el retorno solo porque haya un alta prevista.

**REVIEW_R01** — Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla.
- Repetición: `onceSession`.
- Destino `RISK` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"},{"op":"setFlag","targetId":"medical_risk_shared","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q002_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q002"]`.

**REVIEW_R02** — Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso?
- Repetición: `stateChange`.
- Variante de opción: Elena refiere angustia e insomnio y acepta hablar con alguien. ¿Podemos pedir valoración de psicología antes del egreso? — `{"conditions":[{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT"}]}`
- Destino `PSYCH` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT"},{"op":"resourceStatus","targetId":"RE_PSYCH","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PSYCH","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q003"]`.
- Destino `PSYCH_NO` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT","negate":true},{"op":"resourceStatus","targetId":"RE_PSYCH","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PSYCH","valueString":"conditional"}]` · claves únicas `["D_MEDICAL_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q004"]`.

**REVIEW_R03** — Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella?
- Repetición: `stateChange`.
- Destino `TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"},{"op":"timeAtLeast","valueInt":360,"negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"confirmed"},{"op":"setFlag","targetId":"temporary_coordinated","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q005"]`.
- Destino `TEMP_LATE` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"},{"op":"timeAtLeast","valueInt":360}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]` · claves únicas `["D_MEDICAL_PLAN_Q006_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q006"]`.

**REVIEW_R04** — Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones.
- Repetición: `stateChange`.
- Destino `HOME` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"flagEquals","targetId":"safety_plan","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"home_coordinated","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q008_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q008"]`.

**REVIEW_R05** — De acuerdo. Le mantendré informado de los apoyos que logremos verificar.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### RISK

Lo tendremos en cuenta en la revisión del egreso y no la enviaremos sola con su hija.

**RISK_R01** — Elena refiere angustia e insomnio. ¿Podemos pedir valoración de psicología antes del egreso?
- Repetición: `stateChange`.
- Variante de opción: Elena refiere angustia e insomnio y acepta hablar con alguien. ¿Podemos pedir valoración de psicología antes del egreso? — `{"conditions":[{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT"}]}`
- Destino `PSYCH` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT"},{"op":"resourceStatus","targetId":"RE_PSYCH","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PSYCH","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q003"]`.
- Destino `PSYCH_NO` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_E_WANTS_SUPPORT","negate":true},{"op":"resourceStatus","targetId":"RE_PSYCH","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PSYCH","valueString":"conditional"}]` · claves únicas `["D_MEDICAL_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q004"]`.

**RISK_R02** — Elena aceptó el cuidado temporal y hay una reserva. ¿Podemos valorar su viabilidad clínica y coordinar el traslado con ella?
- Repetición: `stateChange`.
- Destino `TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"},{"op":"timeAtLeast","valueInt":360,"negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"confirmed"},{"op":"setFlag","targetId":"temporary_coordinated","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q005"]`.
- Destino `TEMP_LATE` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"conditional"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"},{"op":"timeAtLeast","valueInt":360}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]` · claves únicas `["D_MEDICAL_PLAN_Q006_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q006"]`.

**RISK_R03** — Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones.
- Repetición: `stateChange`.
- Destino `HOME` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"flagEquals","targetId":"safety_plan","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"home_coordinated","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q008_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q008"]`.

**RISK_R04** — Gracias. Coordinaré la protección y le informaré de las novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PSYCH

Pediré la valoración de psicología para hoy mismo.

**PSYCH_R01** — Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados.
- Repetición: `stateChange`.
- Destino `REVIEW` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_001"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"},{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"},{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_TAXI"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q001"]`.

**PSYCH_R02** — Gracias, doctor. Coordinaré el resto de los apoyos.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PSYCH_NO

Podemos pedirla, pero primero pregúntele si quiere. Sin su acuerdo no la vamos a forzar.

**PSYCH_NO_R01** — Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados.
- Repetición: `stateChange`.
- Destino `REVIEW` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_001"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"},{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"},{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_TAXI"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q001"]`.

**PSYCH_NO_R02** — De acuerdo. Hablaré con Elena antes de confirmar la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### TEMP

De acuerdo. Coordinaremos el traslado con ella, sin decidir por ella.

**TEMP_R01** — Perfecto. Mantendremos a Elena informada durante la coordinación.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### TEMP_LATE

Lo siento: la reserva del cupo venció a las 14:00. Tendremos que buscar otra alternativa.

**TEMP_LATE_R01** — Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados.
- Repetición: `stateChange`.
- Destino `REVIEW` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_001"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"},{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"},{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_TAXI"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q001"]`.

**TEMP_LATE_R02** — Elena acordó volver con asistencia confirmada y un plan para no quedar a solas con su hija. Solicito valorar el egreso en esas condiciones.
- Repetición: `stateChange`.
- Destino `HOME` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"},{"op":"flagEquals","targetId":"safety_plan","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"home_coordinated","valueString":"yes"},{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q008_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q008"]`.

**TEMP_LATE_R03** — Entiendo. Tendremos que revisar otra alternativa con Elena.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### TAXI

No daremos por suficiente que Joaquín esté en casa. Revisaremos la situación.

**TAXI_R01** — Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla.
- Repetición: `onceSession`.
- Destino `RISK` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"},{"op":"setFlag","targetId":"medical_risk_shared","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q002_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q002"]`.

**TAXI_R02** — Solicito una revisión conjunta del egreso: los apoyos o las condiciones de seguridad todavía no están verificados.
- Repetición: `stateChange`.
- Destino `REVIEW` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_001"},{"op":"hasFact","targetId":"F_J_LIMIT"},{"op":"hasFact","targetId":"F_J_LIMIT_E"},{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"},{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_TAXI"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]` · claves únicas `["D_MEDICAL_PLAN_Q001_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q001"]`.

**TAXI_R03** — De acuerdo. No daré por seguro el regreso solo por el traslado.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HOME

Valoraremos el egreso con esas condiciones. Sabe que la valoración de protección sigue abierta.

**HOME_R01** — Hay indicios de maltrato que requieren coordinación. Compartiré solo la información necesaria para protegerla.
- Repetición: `onceSession`.
- Destino `RISK` · condiciones `[{"anyOf":[{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"hasFact","targetId":"F_ABUSE"}]}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"},{"op":"setFlag","targetId":"medical_risk_shared","valueString":"yes"}]` · claves únicas `["D_MEDICAL_PLAN_Q002_ONCE"]` · guard `ninguno` · origen `["D_MEDICAL_PLAN_Q002"]`.

**HOME_R02** — Gracias, doctor. Mantendremos la coordinación con protección y los apoyos.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

De acuerdo, quedamos pendientes de la coordinación con Trabajo Social.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
