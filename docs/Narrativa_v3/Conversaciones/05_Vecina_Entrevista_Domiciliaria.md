# 05 — Vecina Entrevista Domiciliaria

Entrevista aprobada, completada con hechos originales F_N_FOOD y, solo en vivienda, F_N_SHOUTS. La negociación formal es INT03/INT03_HOME y no se duplica aquí.

- ID: `D_NEIGHBOR_HOME`; personaje: `neighbor`.
- Entrada: `VE_001`; reencuentro: `VE_100`.
- Acción original: `INV08_HOME`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    VE_001["VE_001 — Buenos días. ¿Se le ofrece algo?"]
    VE_002["VE_002 — Ah, sí, don Joaquín. Pobrecito, estos días ha estado muy solo."]
    VE_003["VE_003 — ¿Y usted de parte de quién viene?"]
    VE_010["VE_010 — Sí, el miércoles le llevé algo de comida. Me contó que llevaba dos días con pan y café. Me dio pesar verlo solo."]
    VE_011["VE_011 — Cuando puedo paso a saludarlo, pero también tengo mis propias obligaciones."]
    VE_012["VE_012 — Exactamente. Yo les tengo mucho cariño, pero tampoco puedo estar pendiente todo el día."]
    VE_020["VE_020 — Lo he visto bastante solo. A él le cuesta mucho salir de la casa."]
    VE_021["VE_021 — La verdad, yo no estoy pendiente de todo lo que pasa dentro de esa casa."]
    VE_022["VE_022 — Pues lo que sí sé es que don Joaquín necesita ayuda. Uno se da cuenta cuando lo ve caminar."]
    VE_030["VE_030 — Puedo llevarle comida y pasar a saludar de vez en cuando, pero no podría quedarme cuidándolos todo el día."]
    VE_031["VE_031 — Dentro de mis posibilidades, con mucho gusto. Habría que acordar qué necesita don Joaquín."]
    VE_032["VE_032 — Ay, no. Eso sí me quedaría muy difícil. Tengo mis propias cosas que atender."]
    VE_033["VE_033 — Muchas gracias por entender. Yo les ayudo porque les tengo cariño."]
    VE_SHARE["VE_SHARE — Ay, Dios mío... no me diga. Pobre doña Elena."]
    VE_100["VE_100 — Ah, volvió. ¿Pudo hablar con don Joaquín?"]
    BYE["BYE — Con mucho gusto. Espero que puedan ayudarles."]
    VE_NIGHTS["VE_NIGHTS — Se lo digo bajito: algunas noches, antes de que doña Elena se enfermara, se oían gritos. No sé de quién."]
    FIN["FIN — cerrar y notificar"]
    VE_001 -->|"VE_001_R01 · Buenos días. Soy de Trabajo Social del hospital. Don Joaquín me indicó que podía conversar con usted."| VE_002
    VE_001 -->|"VE_001_R02 · Buenos días. Quisiera conocer un poco cómo se encuentran don Joaquín y su esposa."| VE_003
    VE_001 -->|"VE_001_R03 · Le hablo del hospital. Elena está estable, pero tiene miedo de volver a casa por problemas con su hija."| VE_SHARE
    VE_002 -->|"VE_002_R01 · ¿Ha tenido oportunidad de ayudarlo durante estos días?"| VE_010
    VE_002 -->|"VE_002_R02 · ¿Cómo lo ha visto desde que Elena está hospitalizada?"| VE_020
    VE_002 -->|"VE_002_R03 · Quisiera saber con qué tipo de ayuda podríamos contar."| VE_030
    VE_002 -->|"VE_002_R04 · ¿Ha notado algo que le preocupe en la casa estos días?"| VE_NIGHTS
    VE_002 -->|"VE_002_R05 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_003 -->|"VE_003_R01 · Soy de Trabajo Social. Estamos valorando los apoyos que podrían necesitar."| VE_002
    VE_010 -->|"VE_010_R01 · Muchas gracias por haberlo ayudado. ¿Ha podido seguir pendiente de él?"| VE_011
    VE_010 -->|"VE_010_R02 · ¿Sabe si algún familiar ha estado ayudándolo?"| VE_021
    VE_010 -->|"VE_010_R03 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_011 -->|"VE_011_R01 · Entiendo. ¿Con qué tipo de ayuda cree que podríamos contar?"| VE_030
    VE_011 -->|"VE_011_R02 · Claro, tampoco queremos que toda la responsabilidad recaiga sobre usted."| VE_012
    VE_011 -->|"VE_011_R03 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_012 -->|"VE_012_R01 · ¿Qué ayuda podría ofrecerles sin afectar sus propias obligaciones?"| VE_030
    VE_012 -->|"VE_012_R02 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_020 -->|"VE_020_R01 · ¿Ha necesitado ayudarlo con alguna cosa estos días?"| VE_010
    VE_020 -->|"VE_020_R02 · ¿Ha visto si su familia viene a visitarlo?"| VE_021
    VE_020 -->|"VE_020_R03 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_021 -->|"VE_021_R01 · Entiendo. Me interesa principalmente conocer lo que usted ha podido observar."| VE_022
    VE_021 -->|"VE_021_R02 · ¿Ha escuchado o visto algo más que le preocupe?"| VE_NIGHTS
    VE_021 -->|"VE_021_R03 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_022 -->|"VE_022_R01 · ¿Cree que podría seguir ofreciéndole algún apoyo?"| VE_030
    VE_022 -->|"VE_022_R02 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_030 -->|"VE_030_R01 · Una ayuda ocasional también puede ser importante. ¿Podríamos contar con usted para eso?"| VE_031
    VE_030 -->|"VE_030_R02 · ¿Podría encargarse de sus comidas y estar pendiente de ellos diariamente?"| VE_032
    VE_030 -->|"VE_030_R03 · Entiendo. No queremos comprometerla con algo que no pueda asumir."| VE_033
    VE_030 -->|"VE_030_R04 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_031 -->|"VE_031_R01 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_032 -->|"VE_032_R01 · Tiene razón. Pensemos entonces en una ayuda más ocasional."| VE_031
    VE_032 -->|"VE_032_R02 · Entiendo. Buscaremos otras alternativas."| VE_033
    VE_032 -->|"VE_032_R03 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_033 -->|"VE_033_R01 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_SHARE -->|"VE_SHARE_R01 · Prefiero hablar de los apoyos que necesita don Joaquín. ¿Ha podido ayudarlo con las comidas?"| VE_010
    VE_SHARE -->|"VE_SHARE_R02 · Quisiera conocer qué apoyos podemos organizar para él."| VE_030
    VE_SHARE -->|"VE_SHARE_R03 · Le agradezco mucho que haya conversado conmigo."| BYE
    VE_100 -->|"VE_100_R01 · ¿Ha tenido oportunidad de ayudarlo durante estos días?"| VE_010
    VE_100 -->|"VE_100_R02 · ¿Cómo lo ha visto desde que Elena está hospitalizada?"| VE_020
    VE_100 -->|"VE_100_R03 · Quisiera saber con qué tipo de ayuda podríamos contar."| VE_030
    VE_100 -->|"VE_100_R04 · ¿Ha notado algo que le preocupe en la casa estos días?"| VE_NIGHTS
    VE_100 -->|"VE_100_R05 · Le agradezco mucho que haya conversado conmigo."| BYE
    BYE --> FIN
    VE_NIGHTS -->|"VE_NIGHTS_R01 · Gracias por aclararlo. ¿Qué tipo de ayuda puede ofrecer sin descuidar sus actividades?"| VE_030
    VE_NIGHTS -->|"VE_NIGHTS_R02 · Le agradezco mucho que haya conversado conmigo."| BYE
```

## Especificación de nodos

### VE_001

Buenos días. ¿Se le ofrece algo?

**VE_001_R01** — Buenos días. Soy de Trabajo Social del hospital. Don Joaquín me indicó que podía conversar con usted.
- Repetición: `onceSession`.
- Destino `VE_002` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q001"]`.

**VE_001_R02** — Buenos días. Quisiera conocer un poco cómo se encuentran don Joaquín y su esposa.
- Repetición: `onceSession`.
- Destino `VE_003` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_001_R03** — Le hablo del hospital. Elena está estable, pero tiene miedo de volver a casa por problemas con su hija.
- Repetición: `onceSession`.
- Destino `VE_SHARE` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"disclosure_minor","valueString":"yes"}]` · claves únicas `["D_NEIGHBOR_HOME_Q002_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q002"]`.

### VE_002

Ah, sí, don Joaquín. Pobrecito, estos días ha estado muy solo.

**VE_002_R01** — ¿Ha tenido oportunidad de ayudarlo durante estos días?
- Repetición: `onceSession`.
- Destino `VE_010` · condiciones `[{"op":"hasFact","targetId":"F_N_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_FOOD"}]` · claves únicas `["D_NEIGHBOR_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q003"]`.

**VE_002_R02** — ¿Cómo lo ha visto desde que Elena está hospitalizada?
- Repetición: `onceSession`.
- Destino `VE_020` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `destinationNotVisitedEver` · origen `[]`.

**VE_002_R03** — Quisiera saber con qué tipo de ayuda podríamos contar.
- Repetición: `onceSession`.
- Destino `VE_030` · condiciones `[{"op":"hasFact","targetId":"F_N_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_LIMIT"}]` · claves únicas `["D_NEIGHBOR_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q004"]`.

**VE_002_R04** — ¿Ha notado algo que le preocupe en la casa estos días?
- Repetición: `onceSession`.
- Destino `VE_NIGHTS` · condiciones `[{"op":"hasFact","targetId":"F_N_SHOUTS","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_SHOUTS"}]` · claves únicas `["D_NEIGHBOR_HOME_Q005_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q005"]`.

**VE_002_R05** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_003

¿Y usted de parte de quién viene?

**VE_003_R01** — Soy de Trabajo Social. Estamos valorando los apoyos que podrían necesitar.
- Repetición: `onceSession`.
- Destino `VE_002` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q001"]`.

### VE_010

Sí, el miércoles le llevé algo de comida. Me contó que llevaba dos días con pan y café. Me dio pesar verlo solo.

**VE_010_R01** — Muchas gracias por haberlo ayudado. ¿Ha podido seguir pendiente de él?
- Repetición: `onceSession`.
- Destino `VE_011` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_010_R02** — ¿Sabe si algún familiar ha estado ayudándolo?
- Repetición: `onceSession`.
- Destino `VE_021` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_010_R03** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_011

Cuando puedo paso a saludarlo, pero también tengo mis propias obligaciones.

**VE_011_R01** — Entiendo. ¿Con qué tipo de ayuda cree que podríamos contar?
- Repetición: `onceSession`.
- Destino `VE_030` · condiciones `[{"op":"hasFact","targetId":"F_N_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_LIMIT"}]` · claves únicas `["D_NEIGHBOR_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q004"]`.

**VE_011_R02** — Claro, tampoco queremos que toda la responsabilidad recaiga sobre usted.
- Repetición: `onceSession`.
- Destino `VE_012` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_011_R03** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_012

Exactamente. Yo les tengo mucho cariño, pero tampoco puedo estar pendiente todo el día.

**VE_012_R01** — ¿Qué ayuda podría ofrecerles sin afectar sus propias obligaciones?
- Repetición: `onceSession`.
- Destino `VE_030` · condiciones `[{"op":"hasFact","targetId":"F_N_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_LIMIT"}]` · claves únicas `["D_NEIGHBOR_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q004"]`.

**VE_012_R02** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_020

Lo he visto bastante solo. A él le cuesta mucho salir de la casa.

**VE_020_R01** — ¿Ha necesitado ayudarlo con alguna cosa estos días?
- Repetición: `onceSession`.
- Destino `VE_010` · condiciones `[{"op":"hasFact","targetId":"F_N_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_FOOD"}]` · claves únicas `["D_NEIGHBOR_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q003"]`.

**VE_020_R02** — ¿Ha visto si su familia viene a visitarlo?
- Repetición: `onceSession`.
- Destino `VE_021` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_020_R03** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_021

La verdad, yo no estoy pendiente de todo lo que pasa dentro de esa casa.

**VE_021_R01** — Entiendo. Me interesa principalmente conocer lo que usted ha podido observar.
- Repetición: `onceSession`.
- Destino `VE_022` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_021_R02** — ¿Ha escuchado o visto algo más que le preocupe?
- Repetición: `onceSession`.
- Destino `VE_NIGHTS` · condiciones `[{"op":"hasFact","targetId":"F_N_SHOUTS","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_SHOUTS"}]` · claves únicas `["D_NEIGHBOR_HOME_Q005_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q005"]`.

**VE_021_R03** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_022

Pues lo que sí sé es que don Joaquín necesita ayuda. Uno se da cuenta cuando lo ve caminar.

**VE_022_R01** — ¿Cree que podría seguir ofreciéndole algún apoyo?
- Repetición: `onceSession`.
- Destino `VE_030` · condiciones `[{"op":"hasFact","targetId":"F_N_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_LIMIT"}]` · claves únicas `["D_NEIGHBOR_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q004"]`.

**VE_022_R02** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_030

Puedo llevarle comida y pasar a saludar de vez en cuando, pero no podría quedarme cuidándolos todo el día.

**VE_030_R01** — Una ayuda ocasional también puede ser importante. ¿Podríamos contar con usted para eso?
- Repetición: `onceSession`.
- Destino `VE_031` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_030_R02** — ¿Podría encargarse de sus comidas y estar pendiente de ellos diariamente?
- Repetición: `onceSession`.
- Destino `VE_032` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_030_R03** — Entiendo. No queremos comprometerla con algo que no pueda asumir.
- Repetición: `onceSession`.
- Destino `VE_033` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_030_R04** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_031

Dentro de mis posibilidades, con mucho gusto. Habría que acordar qué necesita don Joaquín.

**VE_031_R01** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_032

Ay, no. Eso sí me quedaría muy difícil. Tengo mis propias cosas que atender.

**VE_032_R01** — Tiene razón. Pensemos entonces en una ayuda más ocasional.
- Repetición: `onceSession`.
- Destino `VE_031` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_032_R02** — Entiendo. Buscaremos otras alternativas.
- Repetición: `onceSession`.
- Destino `VE_033` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**VE_032_R03** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_033

Muchas gracias por entender. Yo les ayudo porque les tengo cariño.

**VE_033_R01** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_SHARE

Ay, Dios mío... no me diga. Pobre doña Elena.

**VE_SHARE_R01** — Prefiero hablar de los apoyos que necesita don Joaquín. ¿Ha podido ayudarlo con las comidas?
- Repetición: `onceSession`.
- Destino `VE_010` · condiciones `[{"op":"hasFact","targetId":"F_N_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_FOOD"}]` · claves únicas `["D_NEIGHBOR_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q003"]`.

**VE_SHARE_R02** — Quisiera conocer qué apoyos podemos organizar para él.
- Repetición: `onceSession`.
- Destino `VE_030` · condiciones `[{"op":"hasFact","targetId":"F_N_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_LIMIT"}]` · claves únicas `["D_NEIGHBOR_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q004"]`.

**VE_SHARE_R03** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### VE_100

Ah, volvió. ¿Pudo hablar con don Joaquín?

- Variante de texto: Ah, usted es la persona de Trabajo Social. ¿Cómo sigue doña Elena? — `{"conditions":[{"op":"actionDone","targetId":"INV08"}]}`
**VE_100_R01** — ¿Ha tenido oportunidad de ayudarlo durante estos días?
- Repetición: `onceSession`.
- Destino `VE_010` · condiciones `[{"op":"hasFact","targetId":"F_N_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_FOOD"}]` · claves únicas `["D_NEIGHBOR_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q003"]`.

**VE_100_R02** — ¿Cómo lo ha visto desde que Elena está hospitalizada?
- Repetición: `onceSession`.
- Destino `VE_020` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `destinationNotVisitedEver` · origen `[]`.

**VE_100_R03** — Quisiera saber con qué tipo de ayuda podríamos contar.
- Repetición: `onceSession`.
- Destino `VE_030` · condiciones `[{"op":"hasFact","targetId":"F_N_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_LIMIT"}]` · claves únicas `["D_NEIGHBOR_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q004"]`.

**VE_100_R04** — ¿Ha notado algo que le preocupe en la casa estos días?
- Repetición: `onceSession`.
- Destino `VE_NIGHTS` · condiciones `[{"op":"hasFact","targetId":"F_N_SHOUTS","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_SHOUTS"}]` · claves únicas `["D_NEIGHBOR_HOME_Q005_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q005"]`.

**VE_100_R05** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Con mucho gusto. Espero que puedan ayudarles.

**Transición automática al terminar el texto:** `FIN`.

### VE_NIGHTS

Se lo digo bajito: algunas noches, antes de que doña Elena se enfermara, se oían gritos. No sé de quién.

**VE_NIGHTS_R01** — Gracias por aclararlo. ¿Qué tipo de ayuda puede ofrecer sin descuidar sus actividades?
- Repetición: `onceSession`.
- Destino `VE_030` · condiciones `[{"op":"hasFact","targetId":"F_N_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_N_LIMIT"}]` · claves únicas `["D_NEIGHBOR_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_NEIGHBOR_HOME_Q004"]`.

**VE_NIGHTS_R02** — Le agradezco mucho que haya conversado conmigo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
