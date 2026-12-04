# 03 — Joaquin Llamada

Guion aprobado. El permiso temprano conserva +5 original Q003; el permiso tardío conserva Q012 sin aumento. Continuidad con visita y vecina.

- ID: `D_JOAQUIN`; personaje: `joaquin`.
- Entrada: `JO_001`; reencuentro: `JO_100`.
- Acción original: `INV04`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    JO_001["JO_001 — ¿Aló? ¿Con quién hablo?"]
    JO_002["JO_002 — Sí, con él. ¿Quién habla?"]
    JO_003["JO_003 — ¿Del hospital? ¿Cómo está Elena? ¿Le pasó algo?"]
    JO_004["JO_004 — Ah, bueno, qué alivio. Yo estoy esperando a que vuelva."]
    JO_005["JO_005 — Bueno... dígame qué necesita saber."]
    JO_006["JO_006 — ¿Miedo? ¿Qué pasó? Ella y nuestra hija han discutido mucho últimamente."]
    JO_010["JO_010 — Pues ahí voy. Me cuesta caminar, ando con el bastón, pero trato de hacer mis cosas solo."]
    JO_011["JO_011 — Yo puedo acompañarla, claro. Pero ayudarla a levantarse... ya no tengo fuerza para eso."]
    JO_012["JO_012 — Gracias. Es que la casa está muy callada sin ella."]
    JO_020["JO_020 — Ahí me las arreglo, no se preocupe. La vecina a veces me trae algo de comer."]
    JO_021["JO_021 — Yo estoy bien. No tiene que preocuparse por mí."]
    JO_022["JO_022 — Pues cosas sencillas... tampoco tengo mucho apetito últimamente."]
    JO_023["JO_023 — La verdad... estuve dos días comiendo pan y café, hasta que la vecina me trajo comida el miércoles."]
    JO_024["JO_024 — Gracias, pero tampoco quiero ser una carga para nadie."]
    JO_025["JO_025 — Sí, claro. Ella ha sido muy buena conmigo. Puede hablar con ella."]
    JO_030["JO_030 — Yo lo que quiero es seguir cerca de Elena. Si alguien puede venir a ayudarnos, pues mucho mejor."]
    JO_031["JO_031 — Bueno... es que me deja preocupado. Espero que ella esté bien."]
    JO_032["JO_032 — Pues no siempre es fácil. Yo hago lo que puedo, pero ya me cuesta mucho caminar."]
    JO_033["JO_033 — Muchas gracias. No quisiera que tuviéramos que separarnos."]
    JO_034["JO_034 — Sí, claro. Pero ojalá podamos seguir juntos."]
    JO_040["JO_040 — ¿Venir aquí a la casa?"]
    JO_041["JO_041 — Claro, venga cuando quiera. Hoy voy a estar aquí en la casa."]
    JO_042["JO_042 — Bueno, como usted vea."]
    JO_100["JO_100 — ¿Aló? Ah, del hospital otra vez. Dígame."]
    JO_101["JO_101 — Pues ahí voy, esperando noticias de Elena."]
    JO_102["JO_102 — Sí, claro. Aquí lo espero."]
    BYE["BYE — Bueno, muchas gracias por llamar. Hasta luego."]
    FIN["FIN — cerrar y notificar"]
    JO_001 -->|"JO_001_R01 · Buenos días, ¿hablo con don Joaquín?"| JO_002
    JO_001 -->|"JO_001_R02 · Buenos días, le hablo de Trabajo Social del hospital."| JO_003
    JO_002 -->|"JO_002_R01 · Soy de Trabajo Social del hospital donde está Elena."| JO_003
    JO_003 -->|"JO_003_R01 · Está estable, don Joaquín. Estamos preparando con ella su salida."| JO_004
    JO_003 -->|"JO_003_R02 · Está estable. Necesito conocer con qué apoyo familiar cuentan."| JO_005
    JO_003 -->|"JO_003_R03 · Está estable, pero tiene miedo de regresar a casa."| JO_006
    JO_003 -->|"JO_003_R04 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_004 -->|"JO_004_R01 · ¿Y usted cómo ha estado estos días?"| JO_010
    JO_004 -->|"JO_004_R02 · ¿Cómo se van a organizar cuando Elena regrese?"| JO_011
    JO_004 -->|"JO_004_R03 · Quisiera visitarlo para que podamos conversar personalmente."| JO_040
    JO_004 -->|"JO_004_R04 · Entiendo. Gracias por atenderme, don Joaquín."| BYE
    JO_005 -->|"JO_005_R01 · ¿Y usted cómo ha estado estos días?"| JO_010
    JO_005 -->|"JO_005_R02 · ¿Cómo se van a organizar cuando Elena regrese?"| JO_011
    JO_005 -->|"JO_005_R03 · Quisiera visitarlo para que podamos conversar personalmente."| JO_040
    JO_005 -->|"JO_005_R04 · Entiendo. Gracias por atenderme, don Joaquín."| BYE
    JO_006 -->|"JO_006_R01 · Discúlpeme. Prefiero hablar primero con Elena antes de compartir más información."| JO_031
    JO_006 -->|"JO_006_R02 · Quisiera entender un poco mejor cómo se organizan ustedes en casa."| JO_032
    JO_006 -->|"JO_006_R03 · Creo que sería mejor que habláramos personalmente."| JO_040
    JO_006 -->|"JO_006_R04 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_010 -->|"JO_010_R01 · ¿Cómo se ha organizado para preparar sus comidas?"| JO_020
    JO_010 -->|"JO_010_R02 · ¿Cree que podría ayudar a Elena a levantarse?"| JO_011
    JO_010 -->|"JO_010_R03 · Entiendo que no debe ser fácil estar solo estos días."| JO_012
    JO_010 -->|"JO_010_R04 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_011 -->|"JO_011_R01 · ¿Y quién le está ayudando a usted mientras ella está hospitalizada?"| JO_020
    JO_011 -->|"JO_011_R02 · Tendremos que pensar en una ayuda para los dos. ¿Qué espera usted de ese apoyo?"| JO_030
    JO_011 -->|"JO_011_R03 · Me gustaría conocer las condiciones de su vivienda."| JO_040
    JO_011 -->|"JO_011_R04 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_012 -->|"JO_012_R01 · ¿Ha tenido alguien que le ayude estos días?"| JO_020
    JO_012 -->|"JO_012_R02 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?"| JO_030
    JO_012 -->|"JO_012_R03 · ¿Le parece si paso por su casa y hablamos con más calma?"| JO_040
    JO_012 -->|"JO_012_R04 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_020 -->|"JO_020_R01 · Qué bueno que cuenta con ella. ¿Qué ha podido comer estos días? · variante 1"| JO_021
    JO_020 -->|"JO_020_R01 · Qué bueno que cuenta con ella. ¿Qué ha podido comer estos días? · variante 2"| JO_022
    JO_020 -->|"JO_020_R01 · Qué bueno que cuenta con ella. ¿Qué ha podido comer estos días? · variante 3"| JO_023
    JO_020 -->|"JO_020_R02 · ¿Podríamos hablar con su vecina para conocer cómo podría ayudarles?"| JO_025
    JO_020 -->|"JO_020_R03 · Entiendo. Me gustaría visitarlo para conocer mejor su situación."| JO_040
    JO_020 -->|"JO_020_R04 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_021 -->|"JO_021_R01 · De acuerdo, don Joaquín. Podemos hablarlo personalmente."| JO_040
    JO_021 -->|"JO_021_R02 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_022 -->|"JO_022_R01 · Entiendo. Quiero que también podamos ayudarle a usted."| JO_024
    JO_022 -->|"JO_022_R02 · ¿Le parece si conversamos personalmente?"| JO_040
    JO_022 -->|"JO_022_R03 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_023 -->|"JO_023_R01 · ¿Podemos conversar con su vecina sobre la ayuda que les podría ofrecer?"| JO_025
    JO_023 -->|"JO_023_R02 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?"| JO_030
    JO_023 -->|"JO_023_R03 · Me preocupa que esté pasando por esto. Quisiera visitarlo."| JO_040
    JO_023 -->|"JO_023_R04 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_024 -->|"JO_024_R01 · No se trata de eso. Queremos conocer qué apoyo necesita. · variante 1"| JO_023
    JO_024 -->|"JO_024_R01 · No se trata de eso. Queremos conocer qué apoyo necesita. · variante 2"| JO_040
    JO_024 -->|"JO_024_R01 · No se trata de eso. Queremos conocer qué apoyo necesita. · variante 3"| JO_101
    JO_024 -->|"JO_024_R02 · Podemos hablar con más calma cuando lo visite."| JO_040
    JO_024 -->|"JO_024_R03 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_025 -->|"JO_025_R01 · Muchas gracias. Solo hablaremos de los apoyos que podría ofrecerles. ¿Le parece si lo visito?"| JO_040
    JO_025 -->|"JO_025_R02 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_030 -->|"JO_030_R01 · Entiendo. Tendremos en cuenta lo que usted y Elena desean."| JO_033
    JO_030 -->|"JO_030_R02 · Primero necesitamos conocer qué apoyos hay disponibles."| JO_034
    JO_030 -->|"JO_030_R03 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_031 -->|"JO_031_R01 · Está estable. ¿Cómo se encuentra usted?"| JO_010
    JO_031 -->|"JO_031_R02 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_032 -->|"JO_032_R01 · ¿Cómo se ha organizado con las comidas?"| JO_020
    JO_032 -->|"JO_032_R02 · ¿Podría ayudar a Elena cuando regrese?"| JO_011
    JO_032 -->|"JO_032_R03 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_033 -->|"JO_033_R01 · Me gustaría conocer su situación personalmente. ¿Le parece bien que lo visite hoy?"| JO_040
    JO_033 -->|"JO_033_R02 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_034 -->|"JO_034_R01 · Me gustaría conocer su situación personalmente. ¿Le parece bien que lo visite hoy?"| JO_040
    JO_034 -->|"JO_034_R02 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_040 -->|"JO_040_R01 · Sí. Quisiera conocer cómo se encuentra y conversar con usted sobre los cuidados que necesitarán. · variante 1"| JO_041
    JO_040 -->|"JO_040_R01 · Sí. Quisiera conocer cómo se encuentra y conversar con usted sobre los cuidados que necesitarán. · variante 2"| JO_041
    JO_040 -->|"JO_040_R02 · Sí, si a usted le parece bien. Podemos conversar con más tranquilidad. · variante 1"| JO_041
    JO_040 -->|"JO_040_R02 · Sí, si a usted le parece bien. Podemos conversar con más tranquilidad. · variante 2"| JO_041
    JO_040 -->|"JO_040_R03 · Si lo prefiere, podemos seguir hablando por teléfono."| JO_042
    JO_040 -->|"JO_040_R04 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_041 -->|"JO_041_R01 · Antes de colgar, quisiera saber cómo se encuentra usted."| JO_010
    JO_041 -->|"JO_041_R02 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_042 -->|"JO_042_R01 · ¿Cómo se ha encontrado de salud estos días?"| JO_010
    JO_042 -->|"JO_042_R02 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_100 -->|"JO_100_R01 · Quería saber cómo se encuentra, don Joaquín."| JO_010
    JO_100 -->|"JO_100_R02 · Quisiera aclarar los cuidados que necesitará Elena."| JO_011
    JO_100 -->|"JO_100_R03 · Quería preguntarle por las comidas."| JO_020
    JO_100 -->|"JO_100_R04 · Quisiera aclarar algo sobre la ayuda de su vecina."| JO_025
    JO_100 -->|"JO_100_R05 · Quería saber qué espera usted de los apoyos."| JO_030
    JO_100 -->|"JO_100_R06 · Sé que no es fácil estar solo estos días. Podemos ir con calma."| JO_012
    JO_100 -->|"JO_100_R07 · Quería confirmar si puedo visitarlo hoy. · variante 1"| JO_040
    JO_100 -->|"JO_100_R07 · Quería confirmar si puedo visitarlo hoy. · variante 2"| JO_102
    JO_100 -->|"JO_100_R07 · Quería confirmar si puedo visitarlo hoy. · variante 3"| JO_101
    JO_100 -->|"JO_100_R08 · Me quedé pensando en las comidas. ¿Qué ha podido comer? · variante 1"| JO_021
    JO_100 -->|"JO_100_R08 · Me quedé pensando en las comidas. ¿Qué ha podido comer? · variante 2"| JO_022
    JO_100 -->|"JO_100_R08 · Me quedé pensando en las comidas. ¿Qué ha podido comer? · variante 3"| JO_023
    JO_100 -->|"JO_100_R09 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_101 -->|"JO_101_R01 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    JO_102 -->|"JO_102_R01 · Muchas gracias, don Joaquín. Seguiremos en contacto."| BYE
    BYE --> FIN
```

## Especificación de nodos

### JO_001

¿Aló? ¿Con quién hablo?

**JO_001_R01** — Buenos días, ¿hablo con don Joaquín?
- Repetición: `onceSession`.
- Destino `JO_002` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_001_R02** — Buenos días, le hablo de Trabajo Social del hospital.
- Repetición: `onceSession`.
- Destino `JO_003` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_002

Sí, con él. ¿Quién habla?

**JO_002_R01** — Soy de Trabajo Social del hospital donde está Elena.
- Repetición: `onceSession`.
- Destino `JO_003` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_003

¿Del hospital? ¿Cómo está Elena? ¿Le pasó algo?

**JO_003_R01** — Está estable, don Joaquín. Estamos preparando con ella su salida.
- Repetición: `onceSession`.
- Destino `JO_004` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":5}]` · claves únicas `["D_JOAQUIN_Q001_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q001"]`.

**JO_003_R02** — Está estable. Necesito conocer con qué apoyo familiar cuentan.
- Repetición: `onceSession`.
- Destino `JO_005` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_JOAQUIN_Q004"]`.

**JO_003_R03** — Está estable, pero tiene miedo de regresar a casa.
- Repetición: `onceSession`.
- Destino `JO_006` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"disclosure_minor","valueString":"yes"},{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_Q002_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q002"]`.

**JO_003_R04** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_004

Ah, bueno, qué alivio. Yo estoy esperando a que vuelva.

**JO_004_R01** — ¿Y usted cómo ha estado estos días?
- Repetición: `onceSession`.
- Destino `JO_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q005"]`.

**JO_004_R02** — ¿Cómo se van a organizar cuando Elena regrese?
- Repetición: `onceSession`.
- Destino `JO_011` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT"}]` · claves únicas `["D_JOAQUIN_Q006_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q006"]`.

**JO_004_R03** — Quisiera visitarlo para que podamos conversar personalmente.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_004_R04** — Entiendo. Gracias por atenderme, don Joaquín.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_005

Bueno... dígame qué necesita saber.

**JO_005_R01** — ¿Y usted cómo ha estado estos días?
- Repetición: `onceSession`.
- Destino `JO_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q005"]`.

**JO_005_R02** — ¿Cómo se van a organizar cuando Elena regrese?
- Repetición: `onceSession`.
- Destino `JO_011` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT"}]` · claves únicas `["D_JOAQUIN_Q006_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q006"]`.

**JO_005_R03** — Quisiera visitarlo para que podamos conversar personalmente.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_005_R04** — Entiendo. Gracias por atenderme, don Joaquín.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_006

¿Miedo? ¿Qué pasó? Ella y nuestra hija han discutido mucho últimamente.

**JO_006_R01** — Discúlpeme. Prefiero hablar primero con Elena antes de compartir más información.
- Repetición: `onceSession`.
- Destino `JO_031` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_006_R02** — Quisiera entender un poco mejor cómo se organizan ustedes en casa.
- Repetición: `onceSession`.
- Destino `JO_032` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q005"]`.

**JO_006_R03** — Creo que sería mejor que habláramos personalmente.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_006_R04** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_010

Pues ahí voy. Me cuesta caminar, ando con el bastón, pero trato de hacer mis cosas solo.

**JO_010_R01** — ¿Cómo se ha organizado para preparar sus comidas?
- Repetición: `onceSession`.
- Destino `JO_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD_MIN"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q007"]`.

**JO_010_R02** — ¿Cree que podría ayudar a Elena a levantarse?
- Repetición: `onceSession`.
- Destino `JO_011` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT"}]` · claves únicas `["D_JOAQUIN_Q006_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q006"]`.

**JO_010_R03** — Entiendo que no debe ser fácil estar solo estos días.
- Repetición: `onceSession`.
- Destino `JO_012` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":10}]` · claves únicas `["D_JOAQUIN_Q011_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q011"]`.

**JO_010_R04** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_011

Yo puedo acompañarla, claro. Pero ayudarla a levantarse... ya no tengo fuerza para eso.

**JO_011_R01** — ¿Y quién le está ayudando a usted mientras ella está hospitalizada?
- Repetición: `onceSession`.
- Destino `JO_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD_MIN"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q007"]`.

**JO_011_R02** — Tendremos que pensar en una ayuda para los dos. ¿Qué espera usted de ese apoyo?
- Repetición: `onceSession`.
- Destino `JO_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q010_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q010"]`.

**JO_011_R03** — Me gustaría conocer las condiciones de su vivienda.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_011_R04** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_012

Gracias. Es que la casa está muy callada sin ella.

**JO_012_R01** — ¿Ha tenido alguien que le ayude estos días?
- Repetición: `onceSession`.
- Destino `JO_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD_MIN"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q007"]`.

**JO_012_R02** — ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?
- Repetición: `onceSession`.
- Destino `JO_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q010_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q010"]`.

**JO_012_R03** — ¿Le parece si paso por su casa y hablamos con más calma?
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_012_R04** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_020

Ahí me las arreglo, no se preocupe. La vecina a veces me trae algo de comer.

**JO_020_R01** — Qué bueno que cuenta con ella. ¿Qué ha podido comer estos días?
- Repetición: `onceSession`.
- Destino `JO_021` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JO_022` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":65,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JO_023` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD_MIN"},{"op":"trustAtLeast","targetId":"joaquin","valueInt":65},{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD"}]` · claves únicas `["D_JOAQUIN_Q008_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q008"]`.

**JO_020_R02** — ¿Podríamos hablar con su vecina para conocer cómo podría ayudarles?
- Repetición: `onceSession`.
- Destino `JO_025` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_NEIGHBOR"},{"op":"setFlag","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q009"]`.

**JO_020_R03** — Entiendo. Me gustaría visitarlo para conocer mejor su situación.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_020_R04** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_021

Yo estoy bien. No tiene que preocuparse por mí.

**JO_021_R01** — De acuerdo, don Joaquín. Podemos hablarlo personalmente.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_021_R02** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_022

Pues cosas sencillas... tampoco tengo mucho apetito últimamente.

**JO_022_R01** — Entiendo. Quiero que también podamos ayudarle a usted.
- Repetición: `onceSession`.
- Destino `JO_024` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":5}]` · claves únicas `["V3_JO_FOOD_EMPATHY"]` · guard `ninguno` · origen `[]`.

**JO_022_R02** — ¿Le parece si conversamos personalmente?
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_022_R03** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_023

La verdad... estuve dos días comiendo pan y café, hasta que la vecina me trajo comida el miércoles.

**JO_023_R01** — ¿Podemos conversar con su vecina sobre la ayuda que les podría ofrecer?
- Repetición: `onceSession`.
- Destino `JO_025` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_NEIGHBOR"},{"op":"setFlag","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q009"]`.

**JO_023_R02** — ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?
- Repetición: `onceSession`.
- Destino `JO_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q010_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q010"]`.

**JO_023_R03** — Me preocupa que esté pasando por esto. Quisiera visitarlo.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_023_R04** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_024

Gracias, pero tampoco quiero ser una carga para nadie.

**JO_024_R01** — No se trata de eso. Queremos conocer qué apoyo necesita.
- Repetición: `onceSession`.
- Destino `JO_023` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD_MIN"},{"op":"trustAtLeast","targetId":"joaquin","valueInt":65},{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD"}]` · claves únicas `["D_JOAQUIN_Q008_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q008"]`.
- Destino `JO_040` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":65,"negate":true},{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JO_101` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":65,"negate":true},{"op":"flagEquals","targetId":"visit_permission","valueString":"yes"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_024_R02** — Podemos hablar con más calma cuando lo visite.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_024_R03** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_025

Sí, claro. Ella ha sido muy buena conmigo. Puede hablar con ella.

**JO_025_R01** — Muchas gracias. Solo hablaremos de los apoyos que podría ofrecerles. ¿Le parece si lo visito?
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_025_R02** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_030

Yo lo que quiero es seguir cerca de Elena. Si alguien puede venir a ayudarnos, pues mucho mejor.

**JO_030_R01** — Entiendo. Tendremos en cuenta lo que usted y Elena desean.
- Repetición: `onceSession`.
- Destino `JO_033` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_030_R02** — Primero necesitamos conocer qué apoyos hay disponibles.
- Repetición: `onceSession`.
- Destino `JO_034` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_030_R03** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_031

Bueno... es que me deja preocupado. Espero que ella esté bien.

**JO_031_R01** — Está estable. ¿Cómo se encuentra usted?
- Repetición: `onceSession`.
- Destino `JO_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q005"]`.

**JO_031_R02** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_032

Pues no siempre es fácil. Yo hago lo que puedo, pero ya me cuesta mucho caminar.

**JO_032_R01** — ¿Cómo se ha organizado con las comidas?
- Repetición: `onceSession`.
- Destino `JO_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD_MIN"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q007"]`.

**JO_032_R02** — ¿Podría ayudar a Elena cuando regrese?
- Repetición: `onceSession`.
- Destino `JO_011` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT"}]` · claves únicas `["D_JOAQUIN_Q006_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q006"]`.

**JO_032_R03** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_033

Muchas gracias. No quisiera que tuviéramos que separarnos.

**JO_033_R01** — Me gustaría conocer su situación personalmente. ¿Le parece bien que lo visite hoy?
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_033_R02** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_034

Sí, claro. Pero ojalá podamos seguir juntos.

**JO_034_R01** — Me gustaría conocer su situación personalmente. ¿Le parece bien que lo visite hoy?
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_034_R02** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_040

¿Venir aquí a la casa?

**JO_040_R01** — Sí. Quisiera conocer cómo se encuentra y conversar con usted sobre los cuidados que necesitarán.
- Repetición: `onceSession`.
- Destino `JO_041` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":5},{"op":"setFlag","targetId":"visit_permission","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q003_ONCE"]` · guard `earlyJoaquinVisit` · origen `["D_JOAQUIN_Q003"]`.
- Destino `JO_041` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"visit_permission","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q012_ONCE"]` · guard `notEarlyJoaquinVisit` · origen `["D_JOAQUIN_Q012"]`.

**JO_040_R02** — Sí, si a usted le parece bien. Podemos conversar con más tranquilidad.
- Repetición: `onceSession`.
- Destino `JO_041` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":5},{"op":"setFlag","targetId":"visit_permission","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q003_ONCE"]` · guard `earlyJoaquinVisit` · origen `["D_JOAQUIN_Q003"]`.
- Destino `JO_041` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"visit_permission","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q012_ONCE"]` · guard `notEarlyJoaquinVisit` · origen `["D_JOAQUIN_Q012"]`.

**JO_040_R03** — Si lo prefiere, podemos seguir hablando por teléfono.
- Repetición: `onceSession`.
- Destino `JO_042` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_040_R04** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_041

Claro, venga cuando quiera. Hoy voy a estar aquí en la casa.

**JO_041_R01** — Antes de colgar, quisiera saber cómo se encuentra usted.
- Repetición: `onceSession`.
- Destino `JO_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_Q005_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_JOAQUIN_Q005"]`.

**JO_041_R02** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_042

Bueno, como usted vea.

**JO_042_R01** — ¿Cómo se ha encontrado de salud estos días?
- Repetición: `onceSession`.
- Destino `JO_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_Q005_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_JOAQUIN_Q005"]`.

**JO_042_R02** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_100

¿Aló? Ah, del hospital otra vez. Dígame.

- Variante de texto: ¿Aló? Ah, usted, la persona que vino a la casa. ¿Hay alguna novedad de Elena? — `{"conditions":[{"op":"actionDone","targetId":"INV09_TALK"}]}`
**JO_100_R01** — Quería saber cómo se encuentra, don Joaquín.
- Repetición: `onceSession`.
- Destino `JO_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_Q005_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_JOAQUIN_Q005"]`.

**JO_100_R02** — Quisiera aclarar los cuidados que necesitará Elena.
- Repetición: `onceSession`.
- Destino `JO_011` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT"}]` · claves únicas `["D_JOAQUIN_Q006_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_JOAQUIN_Q006"]`.

**JO_100_R03** — Quería preguntarle por las comidas.
- Repetición: `onceSession`.
- Destino `JO_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD_MIN"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_Q007_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_JOAQUIN_Q007"]`.

**JO_100_R04** — Quisiera aclarar algo sobre la ayuda de su vecina.
- Repetición: `onceSession`.
- Destino `JO_025` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_NEIGHBOR"},{"op":"setFlag","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q009_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_JOAQUIN_Q009"]`.

**JO_100_R05** — Quería saber qué espera usted de los apoyos.
- Repetición: `onceSession`.
- Destino `JO_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_Q010_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_JOAQUIN_Q010"]`.

**JO_100_R06** — Sé que no es fácil estar solo estos días. Podemos ir con calma.
- Repetición: `onceSession`.
- Destino `JO_012` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":10}]` · claves únicas `["D_JOAQUIN_Q011_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_JOAQUIN_Q011"]`.

**JO_100_R07** — Quería confirmar si puedo visitarlo hoy.
- Repetición: `onceSession`.
- Destino `JO_040` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JO_102` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes"},{"op":"actionDone","targetId":"INV09_TALK","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JO_101` · condiciones `[{"op":"flagEquals","targetId":"visit_permission","valueString":"yes"},{"op":"actionDone","targetId":"INV09_TALK"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JO_100_R08** — Me quedé pensando en las comidas. ¿Qué ha podido comer?
- Repetición: `onceSession`.
- Destino `JO_021` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD_MIN"},{"op":"hasFact","targetId":"F_J_FOOD","negate":true},{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JO_022` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD_MIN"},{"op":"hasFact","targetId":"F_J_FOOD","negate":true},{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":65,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JO_023` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD_MIN"},{"op":"trustAtLeast","targetId":"joaquin","valueInt":65},{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD"}]` · claves únicas `["D_JOAQUIN_Q008_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_Q008"]`.

**JO_100_R09** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_101

Pues ahí voy, esperando noticias de Elena.

**JO_101_R01** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JO_102

Sí, claro. Aquí lo espero.

**JO_102_R01** — Muchas gracias, don Joaquín. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Bueno, muchas gracias por llamar. Hasta luego.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
