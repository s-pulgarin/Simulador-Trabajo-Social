# 10 — Segundo Hijo

Borrador completo. Segundo hijo (50) trabaja entre semana y vive fuera. Confirmación de aportes/visitas a 50, controles y cofinanciación a 55. No usar revelación indebida como estrategia necesaria para ganar confianza.

- ID: `D_SON2`; personaje: `son2`.
- Entrada: `S2_001`; reencuentro: `S2_100`.
- Acción original: `INV07`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    S2_001["S2_001 — ¿Aló? ¿Con quién hablo?"]
    S2_002["S2_002 — ¿Del hospital? ¿Cómo está mi mamá? Vi las llamadas perdidas, perdón. Mi hermana me dijo que estaba mejor."]
    S2_100["S2_100 — ¿Aló? Ah, del hospital. ¿Hay alguna novedad con mis papás?"]
    TOPICS["TOPICS — Ah, bueno. Dígame qué necesitan."]
    SHARE["SHARE — ¿Qué? No sabía nada... Cuente conmigo para lo que haga falta."]
    LIMIT["LIMIT — Vivo fuera y trabajo entre semana, pero podría organizarme si acordamos horarios."]
    NEEDS["NEEDS — Claro. Si me explica qué necesitan, puedo organizarme mejor."]
    MONEY_YES["MONEY_YES — Sí, un aporte limitado que pueda sostener."]
    MONEY_NO["MONEY_NO — Necesito revisar mis gastos primero."]
    VISIT_YES["VISIT_YES — Sí, puedo ir los sábados y dejarles mercado."]
    VISIT_NO["VISIT_NO — Todavía no puedo comprometer una fecha."]
    CONTROL_YES["CONTROL_YES — Sí, coordinemos el horario con el equipo."]
    CONTROL_NO["CONTROL_NO — Necesito organizar el turno antes."]
    EXT_YES["EXT_YES — Sí, puedo asumir una parte del costo."]
    EXT_NO["EXT_NO — Necesito saber qué parte me tocaría pagar."]
    BYE["BYE — Listo. Muchas gracias por avisarme. Hasta luego."]
    FIN["FIN — cerrar y notificar"]
    S2_001 -->|"S2_001_R01 · Buenos días, le hablo de Trabajo Social del hospital donde está su madre."| S2_002
    S2_002 -->|"S2_002_R01 · Está estable. Estamos organizando su salida y queremos saber con quién puede contar."| TOPICS
    S2_002 -->|"S2_002_R02 · Le seré franco: su madre tiene miedo de quedarse a solas con su hermana."| SHARE
    S2_002 -->|"S2_002_R03 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    S2_100 -->|"S2_100_R01 · ¿Con qué disponibilidad cuenta para ayudar?"| LIMIT
    S2_100 -->|"S2_100_R02 · Sus padres necesitan apoyo. ¿Podemos buscar una distribución que no recaiga solo en su hermana?"| NEEDS
    S2_100 -->|"S2_100_R03 · ¿Podría aportar algo a los gastos familiares? · variante 1"| MONEY_YES
    S2_100 -->|"S2_100_R03 · ¿Podría aportar algo a los gastos familiares? · variante 2"| MONEY_NO
    S2_100 -->|"S2_100_R04 · ¿Puede visitarlos los fines de semana y llevarles mercado? · variante 1"| VISIT_YES
    S2_100 -->|"S2_100_R04 · ¿Puede visitarlos los fines de semana y llevarles mercado? · variante 2"| VISIT_NO
    S2_100 -->|"S2_100_R05 · ¿Puede acompañar a su madre al control si acordamos el horario? · variante 1"| CONTROL_YES
    S2_100 -->|"S2_100_R05 · ¿Puede acompañar a su madre al control si acordamos el horario? · variante 2"| CONTROL_NO
    S2_100 -->|"S2_100_R06 · ¿Puede ayudar a financiar la asistencia en casa junto a su hermano? · variante 1"| EXT_YES
    S2_100 -->|"S2_100_R06 · ¿Puede ayudar a financiar la asistencia en casa junto a su hermano? · variante 2"| EXT_NO
    S2_100 -->|"S2_100_R07 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    TOPICS -->|"TOPICS_R01 · ¿Con qué disponibilidad cuenta para ayudar?"| LIMIT
    TOPICS -->|"TOPICS_R02 · Sus padres necesitan apoyo. ¿Podemos buscar una distribución que no recaiga solo en su hermana?"| NEEDS
    TOPICS -->|"TOPICS_R03 · ¿Podría aportar algo a los gastos familiares? · variante 1"| MONEY_YES
    TOPICS -->|"TOPICS_R03 · ¿Podría aportar algo a los gastos familiares? · variante 2"| MONEY_NO
    TOPICS -->|"TOPICS_R04 · ¿Puede visitarlos los fines de semana y llevarles mercado? · variante 1"| VISIT_YES
    TOPICS -->|"TOPICS_R04 · ¿Puede visitarlos los fines de semana y llevarles mercado? · variante 2"| VISIT_NO
    TOPICS -->|"TOPICS_R05 · ¿Puede acompañar a su madre al control si acordamos el horario? · variante 1"| CONTROL_YES
    TOPICS -->|"TOPICS_R05 · ¿Puede acompañar a su madre al control si acordamos el horario? · variante 2"| CONTROL_NO
    TOPICS -->|"TOPICS_R06 · ¿Puede ayudar a financiar la asistencia en casa junto a su hermano? · variante 1"| EXT_YES
    TOPICS -->|"TOPICS_R06 · ¿Puede ayudar a financiar la asistencia en casa junto a su hermano? · variante 2"| EXT_NO
    TOPICS -->|"TOPICS_R07 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    SHARE -->|"SHARE_R01 · Prefiero que nos centremos en distribuir los apoyos que necesitan sus padres."| NEEDS
    SHARE -->|"SHARE_R02 · ¿Con qué disponibilidad cuenta para colaborar?"| LIMIT
    SHARE -->|"SHARE_R03 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    LIMIT -->|"LIMIT_R01 · Entiendo. Busquemos una forma de repartir las responsabilidades que pueda compaginar con su trabajo."| NEEDS
    LIMIT -->|"LIMIT_R02 · ¿Le quedaría posible ir los fines de semana y llevarles mercado? · variante 1"| VISIT_YES
    LIMIT -->|"LIMIT_R02 · ¿Le quedaría posible ir los fines de semana y llevarles mercado? · variante 2"| VISIT_NO
    LIMIT -->|"LIMIT_R03 · Si coordinamos el horario con el equipo, ¿podría acompañar a su mamá a su control? · variante 1"| CONTROL_YES
    LIMIT -->|"LIMIT_R03 · Si coordinamos el horario con el equipo, ¿podría acompañar a su mamá a su control? · variante 2"| CONTROL_NO
    LIMIT -->|"LIMIT_R04 · Si no puede estar presente entre semana, ¿podría apoyar algunos gastos? · variante 1"| MONEY_YES
    LIMIT -->|"LIMIT_R04 · Si no puede estar presente entre semana, ¿podría apoyar algunos gastos? · variante 2"| MONEY_NO
    LIMIT -->|"LIMIT_R05 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    NEEDS -->|"NEEDS_R01 · ¿Podría aportar algo a los gastos familiares? · variante 1"| MONEY_YES
    NEEDS -->|"NEEDS_R01 · ¿Podría aportar algo a los gastos familiares? · variante 2"| MONEY_NO
    NEEDS -->|"NEEDS_R02 · Una posibilidad es contratar asistencia en casa. ¿Podría contribuir a ese costo junto a su hermano? · variante 1"| EXT_YES
    NEEDS -->|"NEEDS_R02 · Una posibilidad es contratar asistencia en casa. ¿Podría contribuir a ese costo junto a su hermano? · variante 2"| EXT_NO
    NEEDS -->|"NEEDS_R03 · ¿Puede visitarlos los fines de semana y llevarles mercado? · variante 1"| VISIT_YES
    NEEDS -->|"NEEDS_R03 · ¿Puede visitarlos los fines de semana y llevarles mercado? · variante 2"| VISIT_NO
    NEEDS -->|"NEEDS_R04 · ¿Puede acompañar a su madre al control si acordamos el horario? · variante 1"| CONTROL_YES
    NEEDS -->|"NEEDS_R04 · ¿Puede acompañar a su madre al control si acordamos el horario? · variante 2"| CONTROL_NO
    NEEDS -->|"NEEDS_R05 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    MONEY_YES -->|"MONEY_YES_R01 · Además de los gastos habituales, estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano? · variante 1"| EXT_YES
    MONEY_YES -->|"MONEY_YES_R01 · Además de los gastos habituales, estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano? · variante 2"| EXT_NO
    MONEY_YES -->|"MONEY_YES_R02 · ¿Y sería posible que fuera los fines de semana y les llevara mercado? · variante 1"| VISIT_YES
    MONEY_YES -->|"MONEY_YES_R02 · ¿Y sería posible que fuera los fines de semana y les llevara mercado? · variante 2"| VISIT_NO
    MONEY_YES -->|"MONEY_YES_R03 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    MONEY_NO -->|"MONEY_NO_R01 · Además de los gastos habituales, estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano? · variante 1"| EXT_YES
    MONEY_NO -->|"MONEY_NO_R01 · Además de los gastos habituales, estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano? · variante 2"| EXT_NO
    MONEY_NO -->|"MONEY_NO_R02 · ¿Y sería posible que fuera los fines de semana y les llevara mercado? · variante 1"| VISIT_YES
    MONEY_NO -->|"MONEY_NO_R02 · ¿Y sería posible que fuera los fines de semana y les llevara mercado? · variante 2"| VISIT_NO
    MONEY_NO -->|"MONEY_NO_R03 · Entiendo. Busquemos una distribución que le resulte sostenible."| NEEDS
    MONEY_NO -->|"MONEY_NO_R04 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    VISIT_YES -->|"VISIT_YES_R01 · ¿Podríamos coordinar también el acompañamiento al control médico? · variante 1"| CONTROL_YES
    VISIT_YES -->|"VISIT_YES_R01 · ¿Podríamos coordinar también el acompañamiento al control médico? · variante 2"| CONTROL_NO
    VISIT_YES -->|"VISIT_YES_R02 · Entre semana necesitarán apoyo. ¿Podría contribuir a una asistencia en casa? · variante 1"| EXT_YES
    VISIT_YES -->|"VISIT_YES_R02 · Entre semana necesitarán apoyo. ¿Podría contribuir a una asistencia en casa? · variante 2"| EXT_NO
    VISIT_YES -->|"VISIT_YES_R03 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    VISIT_NO -->|"VISIT_NO_R01 · ¿Podríamos coordinar también el acompañamiento al control médico? · variante 1"| CONTROL_YES
    VISIT_NO -->|"VISIT_NO_R01 · ¿Podríamos coordinar también el acompañamiento al control médico? · variante 2"| CONTROL_NO
    VISIT_NO -->|"VISIT_NO_R02 · Entre semana necesitarán apoyo. ¿Podría contribuir a una asistencia en casa? · variante 1"| EXT_YES
    VISIT_NO -->|"VISIT_NO_R02 · Entre semana necesitarán apoyo. ¿Podría contribuir a una asistencia en casa? · variante 2"| EXT_NO
    VISIT_NO -->|"VISIT_NO_R03 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    CONTROL_YES -->|"CONTROL_YES_R01 · ¿Y respecto a una asistencia en casa, podría aportar una parte del costo? · variante 1"| EXT_YES
    CONTROL_YES -->|"CONTROL_YES_R01 · ¿Y respecto a una asistencia en casa, podría aportar una parte del costo? · variante 2"| EXT_NO
    CONTROL_YES -->|"CONTROL_YES_R02 · ¿Le sería posible visitarlos el fin de semana y llevarles mercado? · variante 1"| VISIT_YES
    CONTROL_YES -->|"CONTROL_YES_R02 · ¿Le sería posible visitarlos el fin de semana y llevarles mercado? · variante 2"| VISIT_NO
    CONTROL_YES -->|"CONTROL_YES_R03 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    CONTROL_NO -->|"CONTROL_NO_R01 · ¿Y respecto a una asistencia en casa, podría aportar una parte del costo? · variante 1"| EXT_YES
    CONTROL_NO -->|"CONTROL_NO_R01 · ¿Y respecto a una asistencia en casa, podría aportar una parte del costo? · variante 2"| EXT_NO
    CONTROL_NO -->|"CONTROL_NO_R02 · ¿Le sería posible visitarlos el fin de semana y llevarles mercado? · variante 1"| VISIT_YES
    CONTROL_NO -->|"CONTROL_NO_R02 · ¿Le sería posible visitarlos el fin de semana y llevarles mercado? · variante 2"| VISIT_NO
    CONTROL_NO -->|"CONTROL_NO_R03 · Entiendo. Veamos cómo distribuir las tareas sin que recaigan en una sola persona."| NEEDS
    CONTROL_NO -->|"CONTROL_NO_R04 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    EXT_YES -->|"EXT_YES_R01 · ¿Podríamos acordar también un aporte para los gastos habituales? · variante 1"| MONEY_YES
    EXT_YES -->|"EXT_YES_R01 · ¿Podríamos acordar también un aporte para los gastos habituales? · variante 2"| MONEY_NO
    EXT_YES -->|"EXT_YES_R02 · ¿Y podría ayudarlos con mercado los sábados? · variante 1"| VISIT_YES
    EXT_YES -->|"EXT_YES_R02 · ¿Y podría ayudarlos con mercado los sábados? · variante 2"| VISIT_NO
    EXT_YES -->|"EXT_YES_R03 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    EXT_NO -->|"EXT_NO_R01 · ¿Podríamos acordar también un aporte para los gastos habituales? · variante 1"| MONEY_YES
    EXT_NO -->|"EXT_NO_R01 · ¿Podríamos acordar también un aporte para los gastos habituales? · variante 2"| MONEY_NO
    EXT_NO -->|"EXT_NO_R02 · ¿Y podría ayudarlos con mercado los sábados? · variante 1"| VISIT_YES
    EXT_NO -->|"EXT_NO_R02 · ¿Y podría ayudarlos con mercado los sábados? · variante 2"| VISIT_NO
    EXT_NO -->|"EXT_NO_R03 · No hace falta que se comprometa a una cantidad que no pueda sostener. Hablemos de lo que sí puede hacer."| NEEDS
    EXT_NO -->|"EXT_NO_R04 · Muchas gracias por atenderme. Le informaré cuando tengamos novedades."| BYE
    BYE --> FIN
```

## Especificación de nodos

### S2_001

¿Aló? ¿Con quién hablo?

**S2_001_R01** — Buenos días, le hablo de Trabajo Social del hospital donde está su madre.
- Repetición: `onceSession`.
- Destino `S2_002` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### S2_002

¿Del hospital? ¿Cómo está mi mamá? Vi las llamadas perdidas, perdón. Mi hermana me dijo que estaba mejor.

**S2_002_R01** — Está estable. Estamos organizando su salida y queremos saber con quién puede contar.
- Repetición: `onceSession`.
- Destino `TOPICS` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_SON2_Q001"]`.

**S2_002_R02** — Le seré franco: su madre tiene miedo de quedarse a solas con su hermana.
- Repetición: `onceSession`.
- Destino `SHARE` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"disclosure_minor","valueString":"yes"},{"op":"changeTrust","targetId":"son2","valueInt":5}]` · claves únicas `["D_SON2_Q002_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q002"]`.

**S2_002_R03** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### S2_100

¿Aló? Ah, del hospital. ¿Hay alguna novedad con mis papás?

- Variante de texto: ¿Sí? Dígame, ¿qué quedó pendiente? — `{"conditions":[{"op":"trustAtLeast","targetId":"son2","valueInt":40,"negate":true}]}`
**S2_100_R01** — ¿Con qué disponibilidad cuenta para ayudar?
- Repetición: `onceSession`.
- Destino `LIMIT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_S2_LIMIT"}]` · claves únicas `["D_SON2_Q003_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q003"]`.

**S2_100_R02** — Sus padres necesitan apoyo. ¿Podemos buscar una distribución que no recaiga solo en su hermana?
- Repetición: `onceSession`.
- Destino `NEEDS` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son2","valueInt":5}]` · claves únicas `["D_SON2_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q004"]`.

**S2_100_R03** — ¿Podría aportar algo a los gastos familiares?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q005"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON2_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q006"]`.

**S2_100_R04** — ¿Puede visitarlos los fines de semana y llevarles mercado?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**S2_100_R05** — ¿Puede acompañar a su madre al control si acordamos el horario?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q009_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q009"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q010_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q010"]`.

**S2_100_R06** — ¿Puede ayudar a financiar la asistencia en casa junto a su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**S2_100_R07** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### TOPICS

Ah, bueno. Dígame qué necesitan.

**TOPICS_R01** — ¿Con qué disponibilidad cuenta para ayudar?
- Repetición: `onceSession`.
- Destino `LIMIT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_S2_LIMIT"}]` · claves únicas `["D_SON2_Q003_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q003"]`.

**TOPICS_R02** — Sus padres necesitan apoyo. ¿Podemos buscar una distribución que no recaiga solo en su hermana?
- Repetición: `onceSession`.
- Destino `NEEDS` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son2","valueInt":5}]` · claves únicas `["D_SON2_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q004"]`.

**TOPICS_R03** — ¿Podría aportar algo a los gastos familiares?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q005"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON2_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q006"]`.

**TOPICS_R04** — ¿Puede visitarlos los fines de semana y llevarles mercado?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**TOPICS_R05** — ¿Puede acompañar a su madre al control si acordamos el horario?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q009_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q009"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q010_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q010"]`.

**TOPICS_R06** — ¿Puede ayudar a financiar la asistencia en casa junto a su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**TOPICS_R07** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### SHARE

¿Qué? No sabía nada... Cuente conmigo para lo que haga falta.

**SHARE_R01** — Prefiero que nos centremos en distribuir los apoyos que necesitan sus padres.
- Repetición: `onceSession`.
- Destino `NEEDS` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son2","valueInt":5}]` · claves únicas `["D_SON2_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q004"]`.

**SHARE_R02** — ¿Con qué disponibilidad cuenta para colaborar?
- Repetición: `onceSession`.
- Destino `LIMIT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_S2_LIMIT"}]` · claves únicas `["D_SON2_Q003_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q003"]`.

**SHARE_R03** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### LIMIT

Vivo fuera y trabajo entre semana, pero podría organizarme si acordamos horarios.

**LIMIT_R01** — Entiendo. Busquemos una forma de repartir las responsabilidades que pueda compaginar con su trabajo.
- Repetición: `onceSession`.
- Destino `NEEDS` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son2","valueInt":5}]` · claves únicas `["D_SON2_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q004"]`.

**LIMIT_R02** — ¿Le quedaría posible ir los fines de semana y llevarles mercado?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**LIMIT_R03** — Si coordinamos el horario con el equipo, ¿podría acompañar a su mamá a su control?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q009_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q009"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q010_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q010"]`.

**LIMIT_R04** — Si no puede estar presente entre semana, ¿podría apoyar algunos gastos?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q005"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON2_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q006"]`.

**LIMIT_R05** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### NEEDS

Claro. Si me explica qué necesitan, puedo organizarme mejor.

**NEEDS_R01** — ¿Podría aportar algo a los gastos familiares?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q005"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON2_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q006"]`.

**NEEDS_R02** — Una posibilidad es contratar asistencia en casa. ¿Podría contribuir a ese costo junto a su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**NEEDS_R03** — ¿Puede visitarlos los fines de semana y llevarles mercado?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**NEEDS_R04** — ¿Puede acompañar a su madre al control si acordamos el horario?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q009_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q009"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q010_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q010"]`.

**NEEDS_R05** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MONEY_YES

Sí, un aporte limitado que pueda sostener.

**MONEY_YES_R01** — Además de los gastos habituales, estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**MONEY_YES_R02** — ¿Y sería posible que fuera los fines de semana y les llevara mercado?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**MONEY_YES_R03** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MONEY_NO

Necesito revisar mis gastos primero.

**MONEY_NO_R01** — Además de los gastos habituales, estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**MONEY_NO_R02** — ¿Y sería posible que fuera los fines de semana y les llevara mercado?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**MONEY_NO_R03** — Entiendo. Busquemos una distribución que le resulte sostenible.
- Repetición: `onceSession`.
- Destino `NEEDS` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son2","valueInt":5}]` · claves únicas `["D_SON2_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q004"]`.

**MONEY_NO_R04** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VISIT_YES

Sí, puedo ir los sábados y dejarles mercado.

**VISIT_YES_R01** — ¿Podríamos coordinar también el acompañamiento al control médico?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q009_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q009"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q010_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q010"]`.

**VISIT_YES_R02** — Entre semana necesitarán apoyo. ¿Podría contribuir a una asistencia en casa?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**VISIT_YES_R03** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VISIT_NO

Todavía no puedo comprometer una fecha.

**VISIT_NO_R01** — ¿Podríamos coordinar también el acompañamiento al control médico?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q009_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q009"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_CONTROL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q010_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q010"]`.

**VISIT_NO_R02** — Entre semana necesitarán apoyo. ¿Podría contribuir a una asistencia en casa?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**VISIT_NO_R03** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CONTROL_YES

Sí, coordinemos el horario con el equipo.

**CONTROL_YES_R01** — ¿Y respecto a una asistencia en casa, podría aportar una parte del costo?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**CONTROL_YES_R02** — ¿Le sería posible visitarlos el fin de semana y llevarles mercado?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**CONTROL_YES_R03** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CONTROL_NO

Necesito organizar el turno antes.

**CONTROL_NO_R01** — ¿Y respecto a una asistencia en casa, podría aportar una parte del costo?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q011_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q011"]`.
- Destino `EXT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":55,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON2_Q012_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q012"]`.

**CONTROL_NO_R02** — ¿Le sería posible visitarlos el fin de semana y llevarles mercado?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**CONTROL_NO_R03** — Entiendo. Veamos cómo distribuir las tareas sin que recaigan en una sola persona.
- Repetición: `onceSession`.
- Destino `NEEDS` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son2","valueInt":5}]` · claves únicas `["D_SON2_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q004"]`.

**CONTROL_NO_R04** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EXT_YES

Sí, puedo asumir una parte del costo.

**EXT_YES_R01** — ¿Podríamos acordar también un aporte para los gastos habituales?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q005"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON2_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q006"]`.

**EXT_YES_R02** — ¿Y podría ayudarlos con mercado los sábados?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**EXT_YES_R03** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EXT_NO

Necesito saber qué parte me tocaría pagar.

**EXT_NO_R01** — ¿Podríamos acordar también un aporte para los gastos habituales?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q005"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON2_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q006"]`.

**EXT_NO_R02** — ¿Y podría ayudarlos con mercado los sábados?
- Repetición: `stateChange`.
- Destino `VISIT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed"}]` · claves únicas `["D_SON2_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q007"]`.
- Destino `VISIT_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son2","valueInt":50,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_VISIT","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S2_VISIT","valueString":"conditional"}]` · claves únicas `["D_SON2_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q008"]`.

**EXT_NO_R03** — No hace falta que se comprometa a una cantidad que no pueda sostener. Hablemos de lo que sí puede hacer.
- Repetición: `onceSession`.
- Destino `NEEDS` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son2","valueInt":5}]` · claves únicas `["D_SON2_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON2_Q004"]`.

**EXT_NO_R04** — Muchas gracias por atenderme. Le informaré cuando tengamos novedades.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Listo. Muchas gracias por avisarme. Hasta luego.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
