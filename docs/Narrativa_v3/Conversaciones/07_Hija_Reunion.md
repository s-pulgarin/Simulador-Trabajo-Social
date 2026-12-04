# 07 — Hija Reunion

Borrador completo. Separar reconocer carga, negociar tareas y proteger privacidad. Acuerdos según confianza original; la hija no puede cuidar durante su turno. No confundir colaboración con seguridad.

- ID: `D_DAUGHTER_MEET`; personaje: `daughter`.
- Entrada: `DM_001`; reencuentro: `DM_100`.
- Acción original: `INV05_MEET`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    DM_001["DM_001 — Tengo poco tiempo, pero vine. ¿Qué necesitan que haga? Mis hermanos no viven aquí y al final todo me toca a mí."]
    DM_100["DM_100 — Dígame, ¿qué quedó pendiente?"]
    SIT["SIT — Sí, pregúnteme. A ver si encontramos una forma de arreglar esto."]
    AGR["AGR — ¿Qué necesitan concretamente de mí?"]
    WORK["WORK — Trabajo casi todo el día. Si falto, no alcanzamos a pagar el arriendo."]
    BURDEN["BURDEN — Si mis hermanos colaboran, podríamos organizarnos mejor. No puedo hacerlo todo sola."]
    OUTSIDE["OUTSIDE — Eso me ayudaría. No sé cómo hacer todo con el trabajo."]
    MORE["MORE — No puedo faltar otra vez al trabajo. Puedo ayudar en momentos puntuales."]
    DYNAMICS["DYNAMICS — Últimamente discutimos por la plata y el cuidado. Estoy agotada, pero sé que necesitamos otras opciones."]
    TAXI["TAXI — Mi papá estaría allí, pero sé que no puede levantarla. No tengo otra solución inmediata."]
    SUBTLE["SUBTLE — ¿Insegura? ¿Eso le dijo? ... Ya hablaré con ella cuando vuelva."]
    DISCLOSE["DISCLOSE — ¿Eso le contó? Entonces hablaré con ella cuando vuelva. No esperaba que contara esas cosas."]
    MONEY_YES["MONEY_YES — Sí, puedo aportar una parte de lo que gano. Acordemos el presupuesto con ella."]
    MONEY_NO["MONEY_NO — Primero necesito saber cómo se repartirán los gastos."]
    FOOD_YES["FOOD_YES — Sí, puedo dejar comida preparada cada noche, desde hoy. Cuidar todo el día no."]
    FOOD_NO["FOOD_NO — No puedo prometerlo todavía. Necesito organizar los turnos."]
    CONTROL_YES["CONTROL_YES — Puedo coordinar un permiso para ese control."]
    CONTROL_NO["CONTROL_NO — No puedo confirmarlo sin organizar mi horario."]
    SHIFT_REFUSE["SHIFT_REFUSE — No. Si dejo de trabajar no podemos pagar el arriendo. Necesitamos repartir la responsabilidad."]
    BYE["BYE — Bueno. Me avisan cómo queda todo, por favor. Tengo que volver al trabajo."]
    FIN["FIN — cerrar y notificar"]
    DM_001 -->|"DM_001_R01 · Gracias por venir. Quisiera entender cómo está usted y cómo se están organizando en casa."| SIT
    DM_001 -->|"DM_001_R02 · Gracias por sacar el tiempo. Hablemos de qué apoyos concretos puede ofrecer."| AGR
    DM_001 -->|"DM_001_R03 · Recibimos su mensaje sobre el taxi. ¿Quién ayudaría a su madre al llegar?"| TAXI
    DM_001 -->|"DM_001_R04 · Entiendo que tiene poco tiempo. Podemos hablar más tarde."| BYE
    DM_100 -->|"DM_100_R01 · ¿Podría aportar una parte acordada a los gastos comunes, respetando las decisiones de su madre? · variante 1"| MONEY_YES
    DM_100 -->|"DM_100_R01 · ¿Podría aportar una parte acordada a los gastos comunes, respetando las decisiones de su madre? · variante 2"| MONEY_NO
    DM_100 -->|"DM_100_R02 · ¿Puede comprometerse a dejar comida preparada para sus padres al terminar el turno? · variante 1"| FOOD_YES
    DM_100 -->|"DM_100_R02 · ¿Puede comprometerse a dejar comida preparada para sus padres al terminar el turno? · variante 2"| FOOD_NO
    DM_100 -->|"DM_100_R03 · ¿Puede pedir permiso para acompañar a su madre al control de la próxima semana? · variante 1"| CONTROL_YES
    DM_100 -->|"DM_100_R03 · ¿Puede pedir permiso para acompañar a su madre al control de la próxima semana? · variante 2"| CONTROL_NO
    DM_100 -->|"DM_100_R04 · ¿Puede asumir todos los cuidados durante el horario laboral?"| SHIFT_REFUSE
    DM_100 -->|"DM_100_R05 · Quisiera revisar qué tareas le permiten sus horarios."| WORK
    DM_100 -->|"DM_100_R06 · Hablemos de cómo repartir los cuidados entre ustedes."| BURDEN
    DM_100 -->|"DM_100_R07 · Quería revisar con usted los apoyos externos."| OUTSIDE
    DM_100 -->|"DM_100_R08 · Quería aclarar cómo se organizan cuando surgen desacuerdos."| DYNAMICS
    DM_100 -->|"DM_100_R09 · Quisiera revisar lo que nos propuso sobre el taxi."| TAXI
    DM_100 -->|"DM_100_R10 · Su madre comentó que a veces se siente insegura en casa. ¿Qué cree que pueda estar pasando?"| SUBTLE
    DM_100 -->|"DM_100_R11 · Elena me contó que usted la empujó. Necesito que me explique qué pasó."| DISCLOSE
    DM_100 -->|"DM_100_R12 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    SIT -->|"SIT_R01 · ¿Cómo afectan sus horarios al cuidado de sus padres?"| WORK
    SIT -->|"SIT_R02 · ¿Cómo podrían repartirse las responsabilidades entre sus hermanos y usted?"| BURDEN
    SIT -->|"SIT_R03 · ¿Cómo suelen manejar las discusiones en casa?"| DYNAMICS
    SIT -->|"SIT_R04 · Podemos explorar apoyos externos para reducir su carga."| OUTSIDE
    SIT -->|"SIT_R05 · Su madre comentó que a veces se siente insegura en casa. ¿Qué cree que pueda estar pasando?"| SUBTLE
    SIT -->|"SIT_R06 · Elena me contó que usted la empujó. Necesito que me explique qué pasó."| DISCLOSE
    SIT -->|"SIT_R07 · Gracias. Por ahora voy a revisar otras alternativas."| BYE
    AGR -->|"AGR_R01 · ¿Podría aportar una parte acordada a los gastos comunes, respetando las decisiones de su madre? · variante 1"| MONEY_YES
    AGR -->|"AGR_R01 · ¿Podría aportar una parte acordada a los gastos comunes, respetando las decisiones de su madre? · variante 2"| MONEY_NO
    AGR -->|"AGR_R02 · ¿Puede comprometerse a dejar comida preparada para sus padres al terminar el turno? · variante 1"| FOOD_YES
    AGR -->|"AGR_R02 · ¿Puede comprometerse a dejar comida preparada para sus padres al terminar el turno? · variante 2"| FOOD_NO
    AGR -->|"AGR_R03 · ¿Puede pedir permiso para acompañar a su madre al control de la próxima semana? · variante 1"| CONTROL_YES
    AGR -->|"AGR_R03 · ¿Puede pedir permiso para acompañar a su madre al control de la próxima semana? · variante 2"| CONTROL_NO
    AGR -->|"AGR_R04 · ¿Puede asumir todos los cuidados durante el horario laboral?"| SHIFT_REFUSE
    AGR -->|"AGR_R05 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    WORK -->|"WORK_R01 · Entiendo. ¿Cómo podrían repartirse las responsabilidades entre ustedes?"| BURDEN
    WORK -->|"WORK_R02 · Podemos explorar apoyos externos para que usted no tenga que faltar al trabajo."| OUTSIDE
    WORK -->|"WORK_R03 · ¿Podría asumir más responsabilidades por unos días?"| MORE
    WORK -->|"WORK_R04 · ¿Hay alguna tarea que sí pueda asumir después de su turno, como dejar comida preparada? · variante 1"| FOOD_YES
    WORK -->|"WORK_R04 · ¿Hay alguna tarea que sí pueda asumir después de su turno, como dejar comida preparada? · variante 2"| FOOD_NO
    WORK -->|"WORK_R05 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    BURDEN -->|"BURDEN_R01 · Precisamente. Podemos explorar apoyos externos para reducir su carga."| OUTSIDE
    BURDEN -->|"BURDEN_R02 · ¿Y cómo han manejado las discusiones cuando no logran ponerse de acuerdo?"| DYNAMICS
    BURDEN -->|"BURDEN_R03 · ¿Podría aportar una parte de lo que gana, acordando el presupuesto con Elena? · variante 1"| MONEY_YES
    BURDEN -->|"BURDEN_R03 · ¿Podría aportar una parte de lo que gana, acordando el presupuesto con Elena? · variante 2"| MONEY_NO
    BURDEN -->|"BURDEN_R04 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    OUTSIDE -->|"OUTSIDE_R01 · Mientras buscamos apoyos, ¿podríamos contar con una contribución a los gastos comunes? · variante 1"| MONEY_YES
    OUTSIDE -->|"OUTSIDE_R01 · Mientras buscamos apoyos, ¿podríamos contar con una contribución a los gastos comunes? · variante 2"| MONEY_NO
    OUTSIDE -->|"OUTSIDE_R02 · ¿Le quedaría posible dejar la comida preparada al terminar el turno? · variante 1"| FOOD_YES
    OUTSIDE -->|"OUTSIDE_R02 · ¿Le quedaría posible dejar la comida preparada al terminar el turno? · variante 2"| FOOD_NO
    OUTSIDE -->|"OUTSIDE_R03 · ¿Podría pedir permiso para el control médico de la próxima semana? · variante 1"| CONTROL_YES
    OUTSIDE -->|"OUTSIDE_R03 · ¿Podría pedir permiso para el control médico de la próxima semana? · variante 2"| CONTROL_NO
    OUTSIDE -->|"OUTSIDE_R04 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    MORE -->|"MORE_R01 · Entiendo. Busquemos apoyos para que no tenga que dejar de trabajar."| OUTSIDE
    MORE -->|"MORE_R02 · ¿Qué tal si hablamos de algo puntual, como dejar comida preparada por las noches? · variante 1"| FOOD_YES
    MORE -->|"MORE_R02 · ¿Qué tal si hablamos de algo puntual, como dejar comida preparada por las noches? · variante 2"| FOOD_NO
    MORE -->|"MORE_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    DYNAMICS -->|"DYNAMICS_R01 · Me parece que necesitamos distribuir mejor las tareas y considerar ayuda externa."| OUTSIDE
    DYNAMICS -->|"DYNAMICS_R02 · Su madre comentó que a veces se siente insegura en casa. ¿Qué cree que pueda estar pasando?"| SUBTLE
    DYNAMICS -->|"DYNAMICS_R03 · Elena me contó que usted la empujó. Necesito que me explique qué pasó."| DISCLOSE
    DYNAMICS -->|"DYNAMICS_R04 · ¿Podemos empezar acordando un aporte a los gastos comunes, con su madre presente? · variante 1"| MONEY_YES
    DYNAMICS -->|"DYNAMICS_R04 · ¿Podemos empezar acordando un aporte a los gastos comunes, con su madre presente? · variante 2"| MONEY_NO
    DYNAMICS -->|"DYNAMICS_R05 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    TAXI -->|"TAXI_R01 · Si su papá no puede levantarla, necesitamos revisar alternativas de apoyo."| OUTSIDE
    TAXI -->|"TAXI_R02 · Mientras se organiza el egreso, ¿podría dejarles comida preparada desde hoy? · variante 1"| FOOD_YES
    TAXI -->|"TAXI_R02 · Mientras se organiza el egreso, ¿podría dejarles comida preparada desde hoy? · variante 2"| FOOD_NO
    TAXI -->|"TAXI_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    SUBTLE -->|"SUBTLE_R01 · Prefiero centrarme en organizar los apoyos y revisar el plan con el equipo."| OUTSIDE
    SUBTLE -->|"SUBTLE_R02 · Por ahora continuaré la valoración. Gracias por venir."| BYE
    DISCLOSE -->|"DISCLOSE_R01 · Prefiero centrarme en organizar los apoyos y revisar el plan con el equipo."| OUTSIDE
    DISCLOSE -->|"DISCLOSE_R02 · Por ahora continuaré la valoración. Gracias por venir."| BYE
    MONEY_YES -->|"MONEY_YES_R01 · Además del aporte económico, ¿podría dejar comida preparada para sus padres al terminar el turno? · variante 1"| FOOD_YES
    MONEY_YES -->|"MONEY_YES_R01 · Además del aporte económico, ¿podría dejar comida preparada para sus padres al terminar el turno? · variante 2"| FOOD_NO
    MONEY_YES -->|"MONEY_YES_R02 · Revisaremos también apoyos externos para que los gastos y el cuidado no recaigan sobre usted."| OUTSIDE
    MONEY_YES -->|"MONEY_YES_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    MONEY_NO -->|"MONEY_NO_R01 · Además del aporte económico, ¿podría dejar comida preparada para sus padres al terminar el turno? · variante 1"| FOOD_YES
    MONEY_NO -->|"MONEY_NO_R01 · Además del aporte económico, ¿podría dejar comida preparada para sus padres al terminar el turno? · variante 2"| FOOD_NO
    MONEY_NO -->|"MONEY_NO_R02 · Revisaremos también apoyos externos para que los gastos y el cuidado no recaigan sobre usted."| OUTSIDE
    MONEY_NO -->|"MONEY_NO_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    FOOD_YES -->|"FOOD_YES_R01 · ¿Y para el control médico de Elena la próxima semana, podría coordinar un permiso? · variante 1"| CONTROL_YES
    FOOD_YES -->|"FOOD_YES_R01 · ¿Y para el control médico de Elena la próxima semana, podría coordinar un permiso? · variante 2"| CONTROL_NO
    FOOD_YES -->|"FOOD_YES_R02 · ¿Podríamos acordar también una contribución a los gastos, respetando las decisiones de Elena? · variante 1"| MONEY_YES
    FOOD_YES -->|"FOOD_YES_R02 · ¿Podríamos acordar también una contribución a los gastos, respetando las decisiones de Elena? · variante 2"| MONEY_NO
    FOOD_YES -->|"FOOD_YES_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    FOOD_NO -->|"FOOD_NO_R01 · ¿Y para el control médico de Elena la próxima semana, podría coordinar un permiso? · variante 1"| CONTROL_YES
    FOOD_NO -->|"FOOD_NO_R01 · ¿Y para el control médico de Elena la próxima semana, podría coordinar un permiso? · variante 2"| CONTROL_NO
    FOOD_NO -->|"FOOD_NO_R02 · ¿Podríamos acordar también una contribución a los gastos, respetando las decisiones de Elena? · variante 1"| MONEY_YES
    FOOD_NO -->|"FOOD_NO_R02 · ¿Podríamos acordar también una contribución a los gastos, respetando las decisiones de Elena? · variante 2"| MONEY_NO
    FOOD_NO -->|"FOOD_NO_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    CONTROL_YES -->|"CONTROL_YES_R01 · ¿Podríamos acordar al menos que deje comida preparada por la noche? · variante 1"| FOOD_YES
    CONTROL_YES -->|"CONTROL_YES_R01 · ¿Podríamos acordar al menos que deje comida preparada por la noche? · variante 2"| FOOD_NO
    CONTROL_YES -->|"CONTROL_YES_R02 · Buscaremos también ayuda externa para las tareas que usted no puede cubrir."| OUTSIDE
    CONTROL_YES -->|"CONTROL_YES_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    CONTROL_NO -->|"CONTROL_NO_R01 · ¿Podríamos acordar al menos que deje comida preparada por la noche? · variante 1"| FOOD_YES
    CONTROL_NO -->|"CONTROL_NO_R01 · ¿Podríamos acordar al menos que deje comida preparada por la noche? · variante 2"| FOOD_NO
    CONTROL_NO -->|"CONTROL_NO_R02 · Buscaremos también ayuda externa para las tareas que usted no puede cubrir."| OUTSIDE
    CONTROL_NO -->|"CONTROL_NO_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    SHIFT_REFUSE -->|"SHIFT_REFUSE_R01 · Tiene razón, necesitamos distribuir la carga. Revisemos otras alternativas."| OUTSIDE
    SHIFT_REFUSE -->|"SHIFT_REFUSE_R02 · ¿Podría al menos dejar comida preparada cuando termine su jornada? · variante 1"| FOOD_YES
    SHIFT_REFUSE -->|"SHIFT_REFUSE_R02 · ¿Podría al menos dejar comida preparada cuando termine su jornada? · variante 2"| FOOD_NO
    SHIFT_REFUSE -->|"SHIFT_REFUSE_R03 · Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad."| BYE
    BYE --> FIN
```

## Especificación de nodos

### DM_001

Tengo poco tiempo, pero vine. ¿Qué necesitan que haga? Mis hermanos no viven aquí y al final todo me toca a mí.

- Variante de texto: Bueno, aquí estoy. Tengo un permiso muy corto. ¿Qué necesitan? Al final siempre me toca a mí. — `{"conditions":[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true}]}`
- Variante de texto: Buenos días. Pude conseguir el permiso. Quisiera que encontremos una forma de organizarnos porque sola no puedo. — `{"conditions":[{"op":"trustAtLeast","targetId":"daughter","valueInt":60}]}`
**DM_001_R01** — Gracias por venir. Quisiera entender cómo está usted y cómo se están organizando en casa.
- Repetición: `onceSession`.
- Destino `SIT` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q001"]`.

**DM_001_R02** — Gracias por sacar el tiempo. Hablemos de qué apoyos concretos puede ofrecer.
- Repetición: `onceSession`.
- Destino `AGR` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q002"]`.

**DM_001_R03** — Recibimos su mensaje sobre el taxi. ¿Quién ayudaría a su madre al llegar?
- Repetición: `onceSession`.
- Destino `TAXI` · condiciones `[{"op":"hasFact","targetId":"F_TAXI"}]` · efectos `[{"op":"addFact","targetId":"F_D_WORK"}]` · claves únicas `["D_DAUGHTER_MEET_Q008_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q008"]`.

**DM_001_R04** — Entiendo que tiene poco tiempo. Podemos hablar más tarde.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### DM_100

Dígame, ¿qué quedó pendiente?

- Variante de texto: ¿Qué más necesitan? No tengo mucho tiempo. — `{"conditions":[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true}]}`
- Variante de texto: Sí, dígame. ¿Pudieron organizar algo con mis hermanos? — `{"conditions":[{"op":"trustAtLeast","targetId":"daughter","valueInt":60}]}`
**DM_100_R01** — ¿Podría aportar una parte acordada a los gastos comunes, respetando las decisiones de su madre?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q011_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q011"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q012_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q012"]`.

**DM_100_R02** — ¿Puede comprometerse a dejar comida preparada para sus padres al terminar el turno?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**DM_100_R03** — ¿Puede pedir permiso para acompañar a su madre al control de la próxima semana?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q015_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q015"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q016_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q016"]`.

**DM_100_R04** — ¿Puede asumir todos los cuidados durante el horario laboral?
- Repetición: `onceSession`.
- Destino `SHIFT_REFUSE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q017"]`.

**DM_100_R05** — Quisiera revisar qué tareas le permiten sus horarios.
- Repetición: `onceSession`.
- Destino `WORK` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_WORK"},{"op":"addFact","targetId":"F_D_BURDEN"},{"op":"changeTrust","targetId":"daughter","valueInt":5}]` · claves únicas `["D_DAUGHTER_MEET_Q003_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q003"]`.

**DM_100_R06** — Hablemos de cómo repartir los cuidados entre ustedes.
- Repetición: `onceSession`.
- Destino `BURDEN` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_BURDEN"},{"op":"changeTrust","targetId":"daughter","valueInt":5}]` · claves únicas `["D_DAUGHTER_MEET_Q004_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q004"]`.

**DM_100_R07** — Quería revisar con usted los apoyos externos.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**DM_100_R08** — Quería aclarar cómo se organizan cuando surgen desacuerdos.
- Repetición: `onceSession`.
- Destino `DYNAMICS` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_BURDEN"}]` · claves únicas `["D_DAUGHTER_MEET_Q007_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q007"]`.

**DM_100_R09** — Quisiera revisar lo que nos propuso sobre el taxi.
- Repetición: `onceSession`.
- Destino `TAXI` · condiciones `[{"op":"hasFact","targetId":"F_TAXI"}]` · efectos `[{"op":"addFact","targetId":"F_D_WORK"}]` · claves únicas `["D_DAUGHTER_MEET_Q008_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q008"]`.

**DM_100_R10** — Su madre comentó que a veces se siente insegura en casa. ¿Qué cree que pueda estar pasando?
- Repetición: `onceSession`.
- Destino `SUBTLE` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"unsafe_disclosure","valueString":"yes"},{"op":"changeTrust","targetId":"daughter","valueInt":-5}]` · claves únicas `["D_DAUGHTER_MEET_Q009_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q009"]`.

**DM_100_R11** — Elena me contó que usted la empujó. Necesito que me explique qué pasó.
- Repetición: `onceSession`.
- Destino `DISCLOSE` · condiciones `[{"op":"hasFact","targetId":"F_ABUSE"}]` · efectos `[{"op":"setFlag","targetId":"unsafe_disclosure","valueString":"yes"},{"op":"changeTrust","targetId":"daughter","valueInt":-15}]` · claves únicas `["D_DAUGHTER_MEET_Q010_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q010"]`.

**DM_100_R12** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### SIT

Sí, pregúnteme. A ver si encontramos una forma de arreglar esto.

**SIT_R01** — ¿Cómo afectan sus horarios al cuidado de sus padres?
- Repetición: `onceSession`.
- Destino `WORK` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_WORK"},{"op":"addFact","targetId":"F_D_BURDEN"},{"op":"changeTrust","targetId":"daughter","valueInt":5}]` · claves únicas `["D_DAUGHTER_MEET_Q003_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q003"]`.

**SIT_R02** — ¿Cómo podrían repartirse las responsabilidades entre sus hermanos y usted?
- Repetición: `onceSession`.
- Destino `BURDEN` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_BURDEN"},{"op":"changeTrust","targetId":"daughter","valueInt":5}]` · claves únicas `["D_DAUGHTER_MEET_Q004_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q004"]`.

**SIT_R03** — ¿Cómo suelen manejar las discusiones en casa?
- Repetición: `onceSession`.
- Destino `DYNAMICS` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_BURDEN"}]` · claves únicas `["D_DAUGHTER_MEET_Q007_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q007"]`.

**SIT_R04** — Podemos explorar apoyos externos para reducir su carga.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**SIT_R05** — Su madre comentó que a veces se siente insegura en casa. ¿Qué cree que pueda estar pasando?
- Repetición: `onceSession`.
- Destino `SUBTLE` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"unsafe_disclosure","valueString":"yes"},{"op":"changeTrust","targetId":"daughter","valueInt":-5}]` · claves únicas `["D_DAUGHTER_MEET_Q009_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q009"]`.

**SIT_R06** — Elena me contó que usted la empujó. Necesito que me explique qué pasó.
- Repetición: `onceSession`.
- Destino `DISCLOSE` · condiciones `[{"op":"hasFact","targetId":"F_ABUSE"}]` · efectos `[{"op":"setFlag","targetId":"unsafe_disclosure","valueString":"yes"},{"op":"changeTrust","targetId":"daughter","valueInt":-15}]` · claves únicas `["D_DAUGHTER_MEET_Q010_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q010"]`.

**SIT_R07** — Gracias. Por ahora voy a revisar otras alternativas.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### AGR

¿Qué necesitan concretamente de mí?

**AGR_R01** — ¿Podría aportar una parte acordada a los gastos comunes, respetando las decisiones de su madre?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q011_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q011"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q012_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q012"]`.

**AGR_R02** — ¿Puede comprometerse a dejar comida preparada para sus padres al terminar el turno?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**AGR_R03** — ¿Puede pedir permiso para acompañar a su madre al control de la próxima semana?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q015_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q015"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q016_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q016"]`.

**AGR_R04** — ¿Puede asumir todos los cuidados durante el horario laboral?
- Repetición: `onceSession`.
- Destino `SHIFT_REFUSE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q017"]`.

**AGR_R05** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### WORK

Trabajo casi todo el día. Si falto, no alcanzamos a pagar el arriendo.

- Variante de texto: Como le dije por teléfono, trabajo casi todo el día. Si falto, no alcanzamos a pagar el arriendo. — `{"conditions":[{"op":"hasFact","targetId":"F_D_WORK"}]}`
**WORK_R01** — Entiendo. ¿Cómo podrían repartirse las responsabilidades entre ustedes?
- Repetición: `onceSession`.
- Destino `BURDEN` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_BURDEN"},{"op":"changeTrust","targetId":"daughter","valueInt":5}]` · claves únicas `["D_DAUGHTER_MEET_Q004_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q004"]`.

**WORK_R02** — Podemos explorar apoyos externos para que usted no tenga que faltar al trabajo.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**WORK_R03** — ¿Podría asumir más responsabilidades por unos días?
- Repetición: `onceSession`.
- Destino `MORE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":-5}]` · claves únicas `["D_DAUGHTER_MEET_Q006_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q006"]`.

**WORK_R04** — ¿Hay alguna tarea que sí pueda asumir después de su turno, como dejar comida preparada?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**WORK_R05** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BURDEN

Si mis hermanos colaboran, podríamos organizarnos mejor. No puedo hacerlo todo sola.

**BURDEN_R01** — Precisamente. Podemos explorar apoyos externos para reducir su carga.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**BURDEN_R02** — ¿Y cómo han manejado las discusiones cuando no logran ponerse de acuerdo?
- Repetición: `onceSession`.
- Destino `DYNAMICS` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_BURDEN"}]` · claves únicas `["D_DAUGHTER_MEET_Q007_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q007"]`.

**BURDEN_R03** — ¿Podría aportar una parte de lo que gana, acordando el presupuesto con Elena?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q011_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q011"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q012_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q012"]`.

**BURDEN_R04** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### OUTSIDE

Eso me ayudaría. No sé cómo hacer todo con el trabajo.

**OUTSIDE_R01** — Mientras buscamos apoyos, ¿podríamos contar con una contribución a los gastos comunes?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q011_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q011"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q012_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q012"]`.

**OUTSIDE_R02** — ¿Le quedaría posible dejar la comida preparada al terminar el turno?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**OUTSIDE_R03** — ¿Podría pedir permiso para el control médico de la próxima semana?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q015_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q015"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q016_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q016"]`.

**OUTSIDE_R04** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MORE

No puedo faltar otra vez al trabajo. Puedo ayudar en momentos puntuales.

**MORE_R01** — Entiendo. Busquemos apoyos para que no tenga que dejar de trabajar.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**MORE_R02** — ¿Qué tal si hablamos de algo puntual, como dejar comida preparada por las noches?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**MORE_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### DYNAMICS

Últimamente discutimos por la plata y el cuidado. Estoy agotada, pero sé que necesitamos otras opciones.

**DYNAMICS_R01** — Me parece que necesitamos distribuir mejor las tareas y considerar ayuda externa.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**DYNAMICS_R02** — Su madre comentó que a veces se siente insegura en casa. ¿Qué cree que pueda estar pasando?
- Repetición: `onceSession`.
- Destino `SUBTLE` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"unsafe_disclosure","valueString":"yes"},{"op":"changeTrust","targetId":"daughter","valueInt":-5}]` · claves únicas `["D_DAUGHTER_MEET_Q009_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q009"]`.

**DYNAMICS_R03** — Elena me contó que usted la empujó. Necesito que me explique qué pasó.
- Repetición: `onceSession`.
- Destino `DISCLOSE` · condiciones `[{"op":"hasFact","targetId":"F_ABUSE"}]` · efectos `[{"op":"setFlag","targetId":"unsafe_disclosure","valueString":"yes"},{"op":"changeTrust","targetId":"daughter","valueInt":-15}]` · claves únicas `["D_DAUGHTER_MEET_Q010_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q010"]`.

**DYNAMICS_R04** — ¿Podemos empezar acordando un aporte a los gastos comunes, con su madre presente?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q011_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q011"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q012_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q012"]`.

**DYNAMICS_R05** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### TAXI

Mi papá estaría allí, pero sé que no puede levantarla. No tengo otra solución inmediata.

**TAXI_R01** — Si su papá no puede levantarla, necesitamos revisar alternativas de apoyo.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**TAXI_R02** — Mientras se organiza el egreso, ¿podría dejarles comida preparada desde hoy?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**TAXI_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### SUBTLE

¿Insegura? ¿Eso le dijo? ... Ya hablaré con ella cuando vuelva.

**SUBTLE_R01** — Prefiero centrarme en organizar los apoyos y revisar el plan con el equipo.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**SUBTLE_R02** — Por ahora continuaré la valoración. Gracias por venir.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### DISCLOSE

¿Eso le contó? Entonces hablaré con ella cuando vuelva. No esperaba que contara esas cosas.

**DISCLOSE_R01** — Prefiero centrarme en organizar los apoyos y revisar el plan con el equipo.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**DISCLOSE_R02** — Por ahora continuaré la valoración. Gracias por venir.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MONEY_YES

Sí, puedo aportar una parte de lo que gano. Acordemos el presupuesto con ella.

**MONEY_YES_R01** — Además del aporte económico, ¿podría dejar comida preparada para sus padres al terminar el turno?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**MONEY_YES_R02** — Revisaremos también apoyos externos para que los gastos y el cuidado no recaigan sobre usted.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**MONEY_YES_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### MONEY_NO

Primero necesito saber cómo se repartirán los gastos.

**MONEY_NO_R01** — Además del aporte económico, ¿podría dejar comida preparada para sus padres al terminar el turno?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**MONEY_NO_R02** — Revisaremos también apoyos externos para que los gastos y el cuidado no recaigan sobre usted.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**MONEY_NO_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### FOOD_YES

Sí, puedo dejar comida preparada cada noche, desde hoy. Cuidar todo el día no.

**FOOD_YES_R01** — ¿Y para el control médico de Elena la próxima semana, podría coordinar un permiso?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q015_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q015"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q016_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q016"]`.

**FOOD_YES_R02** — ¿Podríamos acordar también una contribución a los gastos, respetando las decisiones de Elena?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q011_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q011"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q012_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q012"]`.

**FOOD_YES_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### FOOD_NO

No puedo prometerlo todavía. Necesito organizar los turnos.

**FOOD_NO_R01** — ¿Y para el control médico de Elena la próxima semana, podría coordinar un permiso?
- Repetición: `stateChange`.
- Destino `CONTROL_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q015_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q015"]`.
- Destino `CONTROL_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_CONTROL","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_CONTROL","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q016_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q016"]`.

**FOOD_NO_R02** — ¿Podríamos acordar también una contribución a los gastos, respetando las decisiones de Elena?
- Repetición: `stateChange`.
- Destino `MONEY_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q011_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q011"]`.
- Destino `MONEY_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":40,"negate":true},{"op":"commitmentStatus","targetId":"C_D_MONEY","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_MONEY","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q012_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q012"]`.

**FOOD_NO_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CONTROL_YES

Puedo coordinar un permiso para ese control.

**CONTROL_YES_R01** — ¿Podríamos acordar al menos que deje comida preparada por la noche?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**CONTROL_YES_R02** — Buscaremos también ayuda externa para las tareas que usted no puede cubrir.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**CONTROL_YES_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CONTROL_NO

No puedo confirmarlo sin organizar mi horario.

**CONTROL_NO_R01** — ¿Podríamos acordar al menos que deje comida preparada por la noche?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**CONTROL_NO_R02** — Buscaremos también ayuda externa para las tareas que usted no puede cubrir.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**CONTROL_NO_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### SHIFT_REFUSE

No. Si dejo de trabajar no podemos pagar el arriendo. Necesitamos repartir la responsabilidad.

**SHIFT_REFUSE_R01** — Tiene razón, necesitamos distribuir la carga. Revisemos otras alternativas.
- Repetición: `onceSession`.
- Destino `OUTSIDE` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"daughter","valueInt":10}]` · claves únicas `["D_DAUGHTER_MEET_Q005_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q005"]`.

**SHIFT_REFUSE_R02** — ¿Podría al menos dejar comida preparada cuando termine su jornada?
- Repetición: `stateChange`.
- Destino `FOOD_YES` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"}]` · claves únicas `["D_DAUGHTER_MEET_Q013_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q013"]`.
- Destino `FOOD_NO` · condiciones `[{"op":"trustAtLeast","targetId":"daughter","valueInt":45,"negate":true},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setCommitmentStatus","targetId":"C_D_FOOD","valueString":"conditional"}]` · claves únicas `["D_DAUGHTER_MEET_Q014_ONCE"]` · guard `ninguno` · origen `["D_DAUGHTER_MEET_Q014"]`.

**SHIFT_REFUSE_R03** — Muchas gracias por su tiempo. Le informaré cuando tengamos más claridad.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Bueno. Me avisan cómo queda todo, por favor. Tengo que volver al trabajo.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
