# 09 — Hijo Mayor

Borrador completo. Hijo mayor: distancia, gastos propios, resistencia inicial (30), apertura a aportes sostenibles. No revelar información privada para convencerlo. Q006 requiere compromiso confirmado del hermano además de confianza 40.

- ID: `D_SON1`; personaje: `son1`.
- Entrada: `S1_001`; reencuentro: `S1_100`.
- Acción original: `INV06`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    S1_001["S1_001 — ¿Aló? ¿Quién habla?"]
    S1_002["S1_002 — ¿Del hospital? Vivo lejos, tengo mis propios gastos y no puedo estar pendiente de todo lo que pasa allá."]
    S1_100["S1_100 — ¿Aló? Ah, del hospital otra vez. ¿Qué necesitan ahora?"]
    COST["COST — La plata de mi mamá no alcanza. Siento que se volvieron una carga, y mi hermana es la que vive con ellos."]
    CONCERN["CONCERN — Si mi mamá está de acuerdo y es algo fijo, lo puedo considerar."]
    LISTEN["LISTEN — Si es algo que pueda sostener, estoy dispuesto a escucharlo."]
    TRAVEL["TRAVEL — No puedo viajar entre semana por el trabajo. Puedo hablar de un aporte económico, pero no de eso."]
    MONEY_YES["MONEY_YES — Sí, puedo aportar algo cada mes, si se acuerda con mi mamá."]
    MONEY_NO["MONEY_NO — Por ahora no puedo confirmar una cantidad."]
    EXT_YES["EXT_YES — Si mi hermano ya se comprometió, yo también aporto mi parte."]
    EXT_NO["EXT_NO — Solo lo confirmaría si mi hermano también aporta y es algo que pueda sostener."]
    FULL["FULL — ¿Yo solo? No. Eso no lo puedo asumir."]
    BYE["BYE — Bueno, quedamos pendientes. Hasta luego."]
    FIN["FIN — cerrar y notificar"]
    S1_001 -->|"S1_001_R01 · Buenos días. Soy de Trabajo Social del hospital donde está su madre. Quisiera coordinar los apoyos que puedan necesitar sus padres."| S1_002
    S1_002 -->|"S1_002_R01 · ¿Cómo se reparten actualmente los gastos de sus padres?"| COST
    S1_002 -->|"S1_002_R02 · Entiendo que tenga gastos propios. ¿Podemos buscar una contribución que sea realista para usted?"| LISTEN
    S1_002 -->|"S1_002_R03 · ¿Podría viajar para acompañar a su madre a los controles?"| TRAVEL
    S1_002 -->|"S1_002_R04 · ¿Puede comprometer un aporte mensual a los gastos comunes? · variante 1"| MONEY_YES
    S1_002 -->|"S1_002_R04 · ¿Puede comprometer un aporte mensual a los gastos comunes? · variante 2"| MONEY_NO
    S1_002 -->|"S1_002_R05 · ¿Puede cofinanciar la asistencia en casa junto a su hermano? · variante 1"| EXT_YES
    S1_002 -->|"S1_002_R05 · ¿Puede cofinanciar la asistencia en casa junto a su hermano? · variante 2"| EXT_NO
    S1_002 -->|"S1_002_R06 · ¿Podría financiar usted solo toda la asistencia?"| FULL
    S1_002 -->|"S1_002_R07 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    S1_100 -->|"S1_100_R01 · ¿Cómo se reparten actualmente los gastos de sus padres?"| COST
    S1_100 -->|"S1_100_R02 · Entiendo que tenga gastos propios. ¿Podemos buscar una contribución que sea realista para usted?"| LISTEN
    S1_100 -->|"S1_100_R03 · ¿Podría viajar para acompañar a su madre a los controles?"| TRAVEL
    S1_100 -->|"S1_100_R04 · ¿Puede comprometer un aporte mensual a los gastos comunes? · variante 1"| MONEY_YES
    S1_100 -->|"S1_100_R04 · ¿Puede comprometer un aporte mensual a los gastos comunes? · variante 2"| MONEY_NO
    S1_100 -->|"S1_100_R05 · ¿Puede cofinanciar la asistencia en casa junto a su hermano? · variante 1"| EXT_YES
    S1_100 -->|"S1_100_R05 · ¿Puede cofinanciar la asistencia en casa junto a su hermano? · variante 2"| EXT_NO
    S1_100 -->|"S1_100_R06 · ¿Podría financiar usted solo toda la asistencia?"| FULL
    S1_100 -->|"S1_100_R07 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    COST -->|"COST_R01 · Entiendo su preocupación por la pensión de su madre. Ella quiere decidir sobre su dinero; buscamos un acuerdo que usted pueda sostener."| CONCERN
    COST -->|"COST_R02 · Entiendo que esto también le afecte económicamente. Busquemos un aporte realista."| LISTEN
    COST -->|"COST_R03 · ¿Puede comprometer un aporte mensual a los gastos comunes? · variante 1"| MONEY_YES
    COST -->|"COST_R03 · ¿Puede comprometer un aporte mensual a los gastos comunes? · variante 2"| MONEY_NO
    COST -->|"COST_R04 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    CONCERN -->|"CONCERN_R01 · ¿Podría comprometer una contribución mensual, acordada con ella? · variante 1"| MONEY_YES
    CONCERN -->|"CONCERN_R01 · ¿Podría comprometer una contribución mensual, acordada con ella? · variante 2"| MONEY_NO
    CONCERN -->|"CONCERN_R02 · ¿Y estaría dispuesto a compartir con su hermano el costo de una asistencia en casa? · variante 1"| EXT_YES
    CONCERN -->|"CONCERN_R02 · ¿Y estaría dispuesto a compartir con su hermano el costo de una asistencia en casa? · variante 2"| EXT_NO
    CONCERN -->|"CONCERN_R03 · Quisiera que hablemos de una cifra que usted pueda sostener."| LISTEN
    CONCERN -->|"CONCERN_R04 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    LISTEN -->|"LISTEN_R01 · ¿Puede comprometer un aporte mensual a los gastos comunes? · variante 1"| MONEY_YES
    LISTEN -->|"LISTEN_R01 · ¿Puede comprometer un aporte mensual a los gastos comunes? · variante 2"| MONEY_NO
    LISTEN -->|"LISTEN_R02 · ¿Puede cofinanciar la asistencia en casa junto a su hermano? · variante 1"| EXT_YES
    LISTEN -->|"LISTEN_R02 · ¿Puede cofinanciar la asistencia en casa junto a su hermano? · variante 2"| EXT_NO
    LISTEN -->|"LISTEN_R03 · Además, ¿le sería posible viajar para acompañarla a sus controles?"| TRAVEL
    LISTEN -->|"LISTEN_R04 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    TRAVEL -->|"TRAVEL_R01 · Entiendo. ¿Podríamos entonces acordar un aporte económico mensual? · variante 1"| MONEY_YES
    TRAVEL -->|"TRAVEL_R01 · Entiendo. ¿Podríamos entonces acordar un aporte económico mensual? · variante 2"| MONEY_NO
    TRAVEL -->|"TRAVEL_R02 · ¿Podría contribuir a financiar una ayuda que esté cerca de ellos? · variante 1"| EXT_YES
    TRAVEL -->|"TRAVEL_R02 · ¿Podría contribuir a financiar una ayuda que esté cerca de ellos? · variante 2"| EXT_NO
    TRAVEL -->|"TRAVEL_R03 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    MONEY_YES -->|"MONEY_YES_R01 · También estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano? · variante 1"| EXT_YES
    MONEY_YES -->|"MONEY_YES_R01 · También estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano? · variante 2"| EXT_NO
    MONEY_YES -->|"MONEY_YES_R02 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    MONEY_NO -->|"MONEY_NO_R01 · También estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano? · variante 1"| EXT_YES
    MONEY_NO -->|"MONEY_NO_R01 · También estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano? · variante 2"| EXT_NO
    MONEY_NO -->|"MONEY_NO_R02 · No quiero que prometa algo que no pueda cumplir. Hablemos de una contribución realista."| LISTEN
    MONEY_NO -->|"MONEY_NO_R03 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    EXT_YES -->|"EXT_YES_R01 · ¿Y respecto a los gastos habituales de sus padres, podría aportar algo mensualmente? · variante 1"| MONEY_YES
    EXT_YES -->|"EXT_YES_R01 · ¿Y respecto a los gastos habituales de sus padres, podría aportar algo mensualmente? · variante 2"| MONEY_NO
    EXT_YES -->|"EXT_YES_R02 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    EXT_NO -->|"EXT_NO_R01 · ¿Y respecto a los gastos habituales de sus padres, podría aportar algo mensualmente? · variante 1"| MONEY_YES
    EXT_NO -->|"EXT_NO_R01 · ¿Y respecto a los gastos habituales de sus padres, podría aportar algo mensualmente? · variante 2"| MONEY_NO
    EXT_NO -->|"EXT_NO_R02 · Entiendo. Quisiera encontrar una alternativa que usted pueda sostener."| LISTEN
    EXT_NO -->|"EXT_NO_R03 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    FULL -->|"FULL_R01 · Tiene razón, no se trata de que usted asuma todo. Busquemos una contribución realista."| LISTEN
    FULL -->|"FULL_R02 · ¿Y si el costo se reparte con su hermano? · variante 1"| EXT_YES
    FULL -->|"FULL_R02 · ¿Y si el costo se reparte con su hermano? · variante 2"| EXT_NO
    FULL -->|"FULL_R03 · Muchas gracias. Volveremos a comunicarnos cuando tengamos más información."| BYE
    BYE --> FIN
```

## Especificación de nodos

### S1_001

¿Aló? ¿Quién habla?

**S1_001_R01** — Buenos días. Soy de Trabajo Social del hospital donde está su madre. Quisiera coordinar los apoyos que puedan necesitar sus padres.
- Repetición: `onceSession`.
- Destino `S1_002` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### S1_002

¿Del hospital? Vivo lejos, tengo mis propios gastos y no puedo estar pendiente de todo lo que pasa allá.

**S1_002_R01** — ¿Cómo se reparten actualmente los gastos de sus padres?
- Repetición: `onceSession`.
- Destino `COST` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_S1_COST"}]` · claves únicas `["D_SON1_Q001_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q001"]`.

**S1_002_R02** — Entiendo que tenga gastos propios. ¿Podemos buscar una contribución que sea realista para usted?
- Repetición: `onceSession`.
- Destino `LISTEN` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":10}]` · claves únicas `["D_SON1_Q002_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q002"]`.

**S1_002_R03** — ¿Podría viajar para acompañar a su madre a los controles?
- Repetición: `onceSession`.
- Destino `TRAVEL` · condiciones `[]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_TRAVEL","valueString":"rejected"}]` · claves únicas `["D_SON1_Q003_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q003"]`.

**S1_002_R04** — ¿Puede comprometer un aporte mensual a los gastos comunes?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q004"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON1_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q005"]`.

**S1_002_R05** — ¿Puede cofinanciar la asistencia en casa junto a su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q006"]`.
- Destino `EXT_NO` · condiciones `[{"anyOf":[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON1_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q007"]`.

**S1_002_R06** — ¿Podría financiar usted solo toda la asistencia?
- Repetición: `onceSession`.
- Destino `FULL` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":-5}]` · claves únicas `["D_SON1_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q008"]`.

**S1_002_R07** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### S1_100

¿Aló? Ah, del hospital otra vez. ¿Qué necesitan ahora?

- Variante de texto: Ah, del hospital. ¿Pudieron hablar con mi hermano? Dígame. — `{"conditions":[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]}`
**S1_100_R01** — ¿Cómo se reparten actualmente los gastos de sus padres?
- Repetición: `onceSession`.
- Destino `COST` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_S1_COST"}]` · claves únicas `["D_SON1_Q001_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q001"]`.

**S1_100_R02** — Entiendo que tenga gastos propios. ¿Podemos buscar una contribución que sea realista para usted?
- Repetición: `onceSession`.
- Destino `LISTEN` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":10}]` · claves únicas `["D_SON1_Q002_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q002"]`.

**S1_100_R03** — ¿Podría viajar para acompañar a su madre a los controles?
- Repetición: `onceSession`.
- Destino `TRAVEL` · condiciones `[]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_TRAVEL","valueString":"rejected"}]` · claves únicas `["D_SON1_Q003_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q003"]`.

**S1_100_R04** — ¿Puede comprometer un aporte mensual a los gastos comunes?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q004"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON1_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q005"]`.

**S1_100_R05** — ¿Puede cofinanciar la asistencia en casa junto a su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q006"]`.
- Destino `EXT_NO` · condiciones `[{"anyOf":[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON1_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q007"]`.

**S1_100_R06** — ¿Podría financiar usted solo toda la asistencia?
- Repetición: `onceSession`.
- Destino `FULL` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":-5}]` · claves únicas `["D_SON1_Q008_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q008"]`.

**S1_100_R07** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### COST

La plata de mi mamá no alcanza. Siento que se volvieron una carga, y mi hermana es la que vive con ellos.

**COST_R01** — Entiendo su preocupación por la pensión de su madre. Ella quiere decidir sobre su dinero; buscamos un acuerdo que usted pueda sostener.
- Repetición: `onceSession`.
- Destino `CONCERN` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":5}]` · claves únicas `["D_SON1_Q009_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q009"]`.

**COST_R02** — Entiendo que esto también le afecte económicamente. Busquemos un aporte realista.
- Repetición: `onceSession`.
- Destino `LISTEN` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":10}]` · claves únicas `["D_SON1_Q002_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q002"]`.

**COST_R03** — ¿Puede comprometer un aporte mensual a los gastos comunes?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q004"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON1_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q005"]`.

**COST_R04** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CONCERN

Si mi mamá está de acuerdo y es algo fijo, lo puedo considerar.

**CONCERN_R01** — ¿Podría comprometer una contribución mensual, acordada con ella?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q004"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON1_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q005"]`.

**CONCERN_R02** — ¿Y estaría dispuesto a compartir con su hermano el costo de una asistencia en casa?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q006"]`.
- Destino `EXT_NO` · condiciones `[{"anyOf":[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON1_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q007"]`.

**CONCERN_R03** — Quisiera que hablemos de una cifra que usted pueda sostener.
- Repetición: `onceSession`.
- Destino `LISTEN` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":10}]` · claves únicas `["D_SON1_Q002_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q002"]`.

**CONCERN_R04** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### LISTEN

Si es algo que pueda sostener, estoy dispuesto a escucharlo.

**LISTEN_R01** — ¿Puede comprometer un aporte mensual a los gastos comunes?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q004"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON1_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q005"]`.

**LISTEN_R02** — ¿Puede cofinanciar la asistencia en casa junto a su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q006"]`.
- Destino `EXT_NO` · condiciones `[{"anyOf":[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON1_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q007"]`.

**LISTEN_R03** — Además, ¿le sería posible viajar para acompañarla a sus controles?
- Repetición: `onceSession`.
- Destino `TRAVEL` · condiciones `[]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_TRAVEL","valueString":"rejected"}]` · claves únicas `["D_SON1_Q003_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q003"]`.

**LISTEN_R04** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### TRAVEL

No puedo viajar entre semana por el trabajo. Puedo hablar de un aporte económico, pero no de eso.

**TRAVEL_R01** — Entiendo. ¿Podríamos entonces acordar un aporte económico mensual?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q004"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON1_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q005"]`.

**TRAVEL_R02** — ¿Podría contribuir a financiar una ayuda que esté cerca de ellos?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q006"]`.
- Destino `EXT_NO` · condiciones `[{"anyOf":[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON1_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q007"]`.

**TRAVEL_R03** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MONEY_YES

Sí, puedo aportar algo cada mes, si se acuerda con mi mamá.

**MONEY_YES_R01** — También estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q006"]`.
- Destino `EXT_NO` · condiciones `[{"anyOf":[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON1_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q007"]`.

**MONEY_YES_R02** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MONEY_NO

Por ahora no puedo confirmar una cantidad.

**MONEY_NO_R01** — También estamos valorando asistencia en casa. ¿Podría compartir ese costo con su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q006"]`.
- Destino `EXT_NO` · condiciones `[{"anyOf":[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON1_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q007"]`.

**MONEY_NO_R02** — No quiero que prometa algo que no pueda cumplir. Hablemos de una contribución realista.
- Repetición: `onceSession`.
- Destino `LISTEN` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":10}]` · claves únicas `["D_SON1_Q002_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q002"]`.

**MONEY_NO_R03** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EXT_YES

Si mi hermano ya se comprometió, yo también aporto mi parte.

**EXT_YES_R01** — ¿Y respecto a los gastos habituales de sus padres, podría aportar algo mensualmente?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q004"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON1_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q005"]`.

**EXT_YES_R02** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EXT_NO

Solo lo confirmaría si mi hermano también aporta y es algo que pueda sostener.

- Variante de texto: Sé que mi hermano está dispuesto, pero todavía no puedo comprometer mi parte. Necesito entender mejor cuánto sería y qué puedo sostener. — `{"conditions":[{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"},{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true}]}`
- Variante de texto: Si mi hermano también se compromete, puedo considerar mi parte. Por ahora no puedo confirmarla. — `{"conditions":[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]}`
**EXT_NO_R01** — ¿Y respecto a los gastos habituales de sus padres, podría aportar algo mensualmente?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q004_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q004"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S1_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_MONEY","valueString":"conditional"}]` · claves únicas `["D_SON1_Q005_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q005"]`.

**EXT_NO_R02** — Entiendo. Quisiera encontrar una alternativa que usted pueda sostener.
- Repetición: `onceSession`.
- Destino `LISTEN` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":10}]` · claves únicas `["D_SON1_Q002_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q002"]`.

**EXT_NO_R03** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### FULL

¿Yo solo? No. Eso no lo puedo asumir.

**FULL_R01** — Tiene razón, no se trata de que usted asuma todo. Busquemos una contribución realista.
- Repetición: `onceSession`.
- Destino `LISTEN` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"son1","valueInt":10}]` · claves únicas `["D_SON1_Q002_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q002"]`.

**FULL_R02** — ¿Y si el costo se reparte con su hermano?
- Repetición: `stateChange`.
- Destino `EXT_YES` · condiciones `[{"op":"trustAtLeast","targetId":"son1","valueInt":40},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed"}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed"}]` · claves únicas `["D_SON1_Q006_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q006"]`.
- Destino `EXT_NO` · condiciones `[{"anyOf":[{"op":"trustAtLeast","targetId":"son1","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_S2_EXTERNAL","valueString":"confirmed","negate":true}]},{"op":"commitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_S1_EXTERNAL","valueString":"conditional"}]` · claves únicas `["D_SON1_Q007_ONCE"]` · guard `ninguno` · origen `["D_SON1_Q007"]`.

**FULL_R03** — Muchas gracias. Volveremos a comunicarnos cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Bueno, quedamos pendientes. Hasta luego.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
