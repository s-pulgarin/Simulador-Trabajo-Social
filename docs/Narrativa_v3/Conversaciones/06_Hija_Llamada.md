# 06 — Hija Llamada

Guion aprobado. Confirmación explícita de cita, efectos originales; sin anunciar reunión antes del consentimiento.

- ID: `D_DAUGHTER_CALL`; personaje: `daughter`.
- Entrada: `HI_001`; reencuentro: `HI_100`.
- Acción original: `INV05`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    HI_001["HI_001 — ¿Aló? ¿Quién habla?"]
    HI_002["HI_002 — ¿Le pasó algo a mi mamá? Estoy trabajando y no puedo salir otra vez."]
    HI_003["HI_003 — Es que yo sola no puedo encargarme de todo. ¿Qué necesitan que haga?"]
    HI_010["HI_010 — Durante el turno no puedo contestar el celular. Y mis hermanos tampoco contestan, ¿sabe?"]
    HI_020["HI_020 — Si pierdo otro día de trabajo, nos toca aplazar el pago del arriendo. Yo tampoco sé qué más hacer."]
    HI_030["HI_030 — ¿Preocupada? ¿Qué le dijo?"]
    HI_031["HI_031 — Pues no sé qué le habrá contado. Ya hablaré yo con ella cuando vuelva."]
    HI_032["HI_032 — Bueno, puedo pedir un permiso a mediodía. Pero quiero saber qué está pasando."]
    HI_033["HI_033 — Está bien... pero después voy a hablar con mi mamá."]
    HI_040["HI_040 — Puedo pedir un permiso corto a mediodía. Antes sí me queda imposible."]
    HI_041["HI_041 — Bueno, entonces paso por allá al mediodía."]
    HI_042["HI_042 — No, de verdad no puedo. Ya he tenido problemas por faltar al trabajo."]
    HI_043["HI_043 — Bueno, cualquier cosa me avisa."]
    HI_102["HI_102 — Sí, quedamos al mediodía. Allí estaré."]
    HI_103["HI_103 — Sí, nos vimos en la oficina. ¿Hay alguna novedad con mi mamá?"]
    HI_100["HI_100 — Aló, dígame. ¿Hay alguna novedad con mi mamá?"]
    BYE["BYE — Bueno, hasta luego."]
    FIN["FIN — cerrar y notificar"]
    HI_001 -->|"HI_001_R01 · Buenos días. Le hablo de Trabajo Social del hospital donde está su madre."| HI_002
    HI_002 -->|"HI_002_R01 · Su madre está estable. Quisiera coordinar con usted los cuidados que necesitará cuando salga."| HI_003
    HI_002 -->|"HI_002_R02 · Está estable. Hemos intentado comunicarnos con ustedes varias veces."| HI_010
    HI_002 -->|"HI_002_R03 · Está estable. ¿Tiene dificultades para ausentarse del trabajo?"| HI_020
    HI_002 -->|"HI_002_R04 · Su madre está preocupada por volver a casa. ¿Ha pasado algo entre ustedes?"| HI_030
    HI_002 -->|"HI_002_R05 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_003 -->|"HI_003_R01 · Me gustaría que nos reuniéramos para revisar cómo podemos distribuir los cuidados."| HI_040
    HI_003 -->|"HI_003_R02 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_010 -->|"HI_010_R01 · Entiendo. ¿Qué dificultades tiene para ausentarse del trabajo?"| HI_020
    HI_010 -->|"HI_010_R02 · Precisamente necesitamos organizar los cuidados entre todos."| HI_003
    HI_010 -->|"HI_010_R03 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_020 -->|"HI_020_R01 · Entiendo que faltar al trabajo tiene consecuencias para ustedes. Busquemos un momento en el que podamos conversar."| HI_003
    HI_020 -->|"HI_020_R02 · ¿Podría conseguir un permiso corto para venir al hospital?"| HI_040
    HI_020 -->|"HI_020_R03 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_030 -->|"HI_030_R01 · Prefiero que conversemos sobre cómo organizar los cuidados que necesitan sus padres."| HI_031
    HI_030 -->|"HI_030_R02 · Me gustaría que habláramos personalmente sobre la situación familiar."| HI_032
    HI_030 -->|"HI_030_R03 · Disculpe, no quiero adelantar conclusiones. Continuaré con la valoración."| HI_033
    HI_030 -->|"HI_030_R04 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_031 -->|"HI_031_R01 · Necesitamos encontrar un momento para conversar."| HI_040
    HI_031 -->|"HI_031_R02 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_032 -->|"HI_032_R01 · De acuerdo. La espero a mediodía en el hospital."| HI_041
    HI_032 -->|"HI_032_R02 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_033 -->|"HI_033_R01 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_040 -->|"HI_040_R01 · Perfecto. La espero a mediodía en la oficina de Trabajo Social."| HI_041
    HI_040 -->|"HI_040_R02 · ¿No podría venir un poco antes?"| HI_042
    HI_040 -->|"HI_040_R03 · Entiendo. Por ahora continuaré con la valoración."| HI_043
    HI_040 -->|"HI_040_R04 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_041 -->|"HI_041_R01 · Antes de colgar, quisiera entender sus dificultades laborales."| HI_020
    HI_041 -->|"HI_041_R02 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_042 -->|"HI_042_R01 · Está bien. Nos reuniremos a mediodía entonces."| HI_041
    HI_042 -->|"HI_042_R02 · Comprendo. Seguiremos en contacto."| HI_043
    HI_042 -->|"HI_042_R03 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_043 -->|"HI_043_R01 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_102 -->|"HI_102_R01 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_103 -->|"HI_103_R01 · Muchas gracias. Seguiremos en contacto."| BYE
    HI_100 -->|"HI_100_R01 · Quisiera coordinar un momento para conversar."| HI_040
    HI_100 -->|"HI_100_R02 · Quería aclarar sus posibilidades de ausentarse del trabajo."| HI_020
    HI_100 -->|"HI_100_R03 · Solo quería confirmar nuestra reunión de hoy."| HI_102
    HI_100 -->|"HI_100_R04 · Gracias por haber venido a la reunión. Continuamos revisando los apoyos."| HI_103
    HI_100 -->|"HI_100_R05 · Muchas gracias. Seguiremos en contacto."| BYE
    BYE --> FIN
```

## Especificación de nodos

### HI_001

¿Aló? ¿Quién habla?

**HI_001_R01** — Buenos días. Le hablo de Trabajo Social del hospital donde está su madre.
- Repetición: `onceSession`.
- Destino `HI_002` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_002

¿Le pasó algo a mi mamá? Estoy trabajando y no puedo salir otra vez.

**HI_002_R01** — Su madre está estable. Quisiera coordinar con usted los cuidados que necesitará cuando salga.
- Repetición: `onceSession`.
- Destino `HI_003` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_002_R02** — Está estable. Hemos intentado comunicarnos con ustedes varias veces.
- Repetición: `onceSession`.
- Destino `HI_010` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q003"]`.

**HI_002_R03** — Está estable. ¿Tiene dificultades para ausentarse del trabajo?
- Repetición: `onceSession`.
- Destino `HI_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_WORK"}]` · claves únicas `["D_DAUGHTER_CALL_Q002_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q002"]`.

**HI_002_R04** — Su madre está preocupada por volver a casa. ¿Ha pasado algo entre ustedes?
- Repetición: `onceSession`.
- Destino `HI_030` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"unsafe_disclosure","valueString":"yes"},{"op":"changeTrust","targetId":"daughter","valueInt":-10}]` · claves únicas `["D_DAUGHTER_CALL_Q004_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q004"]`.

**HI_002_R05** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_003

Es que yo sola no puedo encargarme de todo. ¿Qué necesitan que haga?

**HI_003_R01** — Me gustaría que nos reuniéramos para revisar cómo podemos distribuir los cuidados.
- Repetición: `onceSession`.
- Destino `HI_040` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_003_R02** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_010

Durante el turno no puedo contestar el celular. Y mis hermanos tampoco contestan, ¿sabe?

**HI_010_R01** — Entiendo. ¿Qué dificultades tiene para ausentarse del trabajo?
- Repetición: `onceSession`.
- Destino `HI_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_WORK"}]` · claves únicas `["D_DAUGHTER_CALL_Q002_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q002"]`.

**HI_010_R02** — Precisamente necesitamos organizar los cuidados entre todos.
- Repetición: `onceSession`.
- Destino `HI_003` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_010_R03** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_020

Si pierdo otro día de trabajo, nos toca aplazar el pago del arriendo. Yo tampoco sé qué más hacer.

**HI_020_R01** — Entiendo que faltar al trabajo tiene consecuencias para ustedes. Busquemos un momento en el que podamos conversar.
- Repetición: `onceSession`.
- Destino `HI_003` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_020_R02** — ¿Podría conseguir un permiso corto para venir al hospital?
- Repetición: `onceSession`.
- Destino `HI_040` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_020_R03** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_030

¿Preocupada? ¿Qué le dijo?

**HI_030_R01** — Prefiero que conversemos sobre cómo organizar los cuidados que necesitan sus padres.
- Repetición: `onceSession`.
- Destino `HI_031` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_030_R02** — Me gustaría que habláramos personalmente sobre la situación familiar.
- Repetición: `onceSession`.
- Destino `HI_032` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_030_R03** — Disculpe, no quiero adelantar conclusiones. Continuaré con la valoración.
- Repetición: `onceSession`.
- Destino `HI_033` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_030_R04** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_031

Pues no sé qué le habrá contado. Ya hablaré yo con ella cuando vuelva.

**HI_031_R01** — Necesitamos encontrar un momento para conversar.
- Repetición: `onceSession`.
- Destino `HI_040` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_031_R02** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_032

Bueno, puedo pedir un permiso a mediodía. Pero quiero saber qué está pasando.

**HI_032_R01** — De acuerdo. La espero a mediodía en el hospital.
- Repetición: `onceSession`.
- Destino `HI_041` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"daughter_meeting","valueString":"yes"},{"op":"addFact","targetId":"F_D_TIME"},{"op":"changeTrust","targetId":"daughter","valueInt":5}]` · claves únicas `["D_DAUGHTER_CALL_Q001_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q001"]`.

**HI_032_R02** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_033

Está bien... pero después voy a hablar con mi mamá.

**HI_033_R01** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_040

Puedo pedir un permiso corto a mediodía. Antes sí me queda imposible.

**HI_040_R01** — Perfecto. La espero a mediodía en la oficina de Trabajo Social.
- Repetición: `onceSession`.
- Destino `HI_041` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"daughter_meeting","valueString":"yes"},{"op":"addFact","targetId":"F_D_TIME"},{"op":"changeTrust","targetId":"daughter","valueInt":5}]` · claves únicas `["D_DAUGHTER_CALL_Q001_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q001"]`.

**HI_040_R02** — ¿No podría venir un poco antes?
- Repetición: `onceSession`.
- Destino `HI_042` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_040_R03** — Entiendo. Por ahora continuaré con la valoración.
- Repetición: `onceSession`.
- Destino `HI_043` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_040_R04** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_041

Bueno, entonces paso por allá al mediodía.

**HI_041_R01** — Antes de colgar, quisiera entender sus dificultades laborales.
- Repetición: `onceSession`.
- Destino `HI_020` · condiciones `[{"op":"hasFact","targetId":"F_D_WORK","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_D_WORK"}]` · claves únicas `["D_DAUGHTER_CALL_Q002_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q002"]`.

**HI_041_R02** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_042

No, de verdad no puedo. Ya he tenido problemas por faltar al trabajo.

**HI_042_R01** — Está bien. Nos reuniremos a mediodía entonces.
- Repetición: `onceSession`.
- Destino `HI_041` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"daughter_meeting","valueString":"yes"},{"op":"addFact","targetId":"F_D_TIME"},{"op":"changeTrust","targetId":"daughter","valueInt":5}]` · claves únicas `["D_DAUGHTER_CALL_Q001_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q001"]`.

**HI_042_R02** — Comprendo. Seguiremos en contacto.
- Repetición: `onceSession`.
- Destino `HI_043` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_042_R03** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_043

Bueno, cualquier cosa me avisa.

**HI_043_R01** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_102

Sí, quedamos al mediodía. Allí estaré.

**HI_102_R01** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_103

Sí, nos vimos en la oficina. ¿Hay alguna novedad con mi mamá?

**HI_103_R01** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### HI_100

Aló, dígame. ¿Hay alguna novedad con mi mamá?

- Variante de texto: ¿Sí? ¿Otra vez del hospital? Estoy trabajando. — `{"conditions":[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true}]}`
- Variante de texto: ¿Aló? Sí, ya hablamos en el hospital. ¿Hay alguna novedad con mi mamá? — `{"conditions":[{"op":"actionDone","targetId":"INV05_MEET"}]}`
**HI_100_R01** — Quisiera coordinar un momento para conversar.
- Repetición: `onceSession`.
- Destino `HI_040` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes","negate":true},{"op":"actionDone","targetId":"INV05_MEET","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_100_R02** — Quería aclarar sus posibilidades de ausentarse del trabajo.
- Repetición: `onceSession`.
- Destino `HI_020` · condiciones `[{"op":"hasFact","targetId":"F_D_WORK","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_D_WORK"}]` · claves únicas `["D_DAUGHTER_CALL_Q002_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_CALL_Q002"]`.

**HI_100_R03** — Solo quería confirmar nuestra reunión de hoy.
- Repetición: `onceSession`.
- Destino `HI_102` · condiciones `[{"op":"flagEquals","targetId":"daughter_meeting","valueString":"yes"},{"op":"actionDone","targetId":"INV05_MEET","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_100_R04** — Gracias por haber venido a la reunión. Continuamos revisando los apoyos.
- Repetición: `onceSession`.
- Destino `HI_103` · condiciones `[{"op":"actionDone","targetId":"INV05_MEET"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**HI_100_R05** — Muchas gracias. Seguiremos en contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Bueno, hasta luego.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
