# 20 — Elena Alternativas Egreso

Borrador completo. Continuidad con entrevista, plan conjunto, revisión de alternativa previamente acordada. Las preferencias no equivalen a servicios confirmados. No borrar divulgaciones ni promesas incorrectas.

- ID: `D_ELENA_PLAN`; personaje: `elena`.
- Entrada: `EP_001`; reencuentro: `EP_100`.
- Acción original: `INT06`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    EP_001["EP_001 — ¿Ha podido averiguar algo? Me preocupa mucho Joaquín. No quiero que siga solo."]
    EP_100["EP_100 — ¿Qué novedades hay? Quiero saber qué va a pasar conmigo y con Joaquín."]
    STATUS_review["STATUS_review — Acordamos pedir la revisión del egreso mientras se aseguran los apoyos. Si quiere cambiarlo, dígamelo."]
    STATUS_temporary["STATUS_temporary — Acordamos el cuidado temporal, con llamadas diarias con Joaquín. Si quiere cambiarlo, dígamelo."]
    STATUS_home_conditional["STATUS_home_conditional — Acordamos el regreso a casa con asistencia, protección y el plan de no quedar a solas con su hija. Si quiere cambiarlo, dígamelo."]
    N_REVIEW["N_REVIEW — Prefiero que no me envíen a casa sin un plan seguro. Pero quiero saber qué pasará con Joaquín mientras tanto."]
    AGREED_REVIEW["AGREED_REVIEW — De acuerdo. Pida la revisión, pero manténgame informada y no se olvide de Joaquín."]
    N_TEMP["N_TEMP — Me cuesta separarme de él. Solo lo aceptaría si sé que Joaquín estará atendido y podemos hablar todos los días."]
    AGREED_TEMP["AGREED_TEMP — Está bien, por un tiempo. Quiero hablar con él todos los días y saber cuándo podré volver."]
    REFUSE_TEMP_CONTACT["REFUSE_TEMP_CONTACT — Todavía no. Antes quiero saber cómo voy a hablar con Joaquín."]
    REFUSE_TEMP_J["REFUSE_TEMP_J — ¿Y quién va a ver que Joaquín coma? No puedo aceptarlo hasta saber que alguien lo atenderá."]
    REFUSE_TEMP_NOSPOT["REFUSE_TEMP_NOSPOT — Me dijeron que ya no hay cupo. Entonces tendremos que pensar en otra cosa."]
    N_HOME["N_HOME — Quisiera volver con Joaquín. Pero necesito ayuda para levantarme y no quiero quedarme a solas con mi hija."]
    AGREED_HOME["AGREED_HOME — Sí, si se cumple lo que hablamos y puedo decidir con Joaquín. Necesito que quede claro quién estará conmigo."]
    REFUSE_HOME_CARE["REFUSE_HOME_CARE — Así no. Joaquín no puede levantarme y mi hija no está en el día. No tendría quién me ayude."]
    COND_HOME_PROT["COND_HOME_PROT — Solo lo aceptaría si alguien más sabe lo que pasó y vigila que yo esté bien."]
    CONTACT["CONTACT — Quiero hablar con él todos los días y saber que tiene comida y ayuda. Gracias por tenerlo en cuenta."]
    PRIVACY["PRIVACY — No quiero que mi hija se entere por sorpresa de lo que conté. Quiero estar presente en lo que se decida."]
    CORRECT["CORRECT — Entiendo... me hubiera gustado saberlo antes. Pero prefiero que me diga la verdad."]
    BYE["BYE — Bueno, gracias por explicármelo. Por favor, manténgame informada."]
    FIN["FIN — cerrar y notificar"]
    EP_001 -->|"EP_001_R01 · Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?"| N_REVIEW
    EP_001 -->|"EP_001_R02 · Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?"| N_TEMP
    EP_001 -->|"EP_001_R03 · Si volviera a casa, ¿qué necesitaría para sentirse segura?"| N_HOME
    EP_001 -->|"EP_001_R04 · ¿Cómo podemos mantener su contacto con Joaquín, sea cual sea la alternativa?"| CONTACT
    EP_001 -->|"EP_001_R05 · Le explicaré qué información es necesaria para coordinar su protección y con quién la compartiremos. ¿Hay algo que le preocupe?"| PRIVACY
    EP_001 -->|"EP_001_R06 · Antes le dije que no contaría nada. Debo corregirlo: para protegerla tendré que compartir lo mínimo necesario con el equipo y con protección."| CORRECT
    EP_001 -->|"EP_001_R07 · ¿Repasamos lo que hemos acordado? · variante 1"| STATUS_review
    EP_001 -->|"EP_001_R07 · ¿Repasamos lo que hemos acordado? · variante 2"| STATUS_temporary
    EP_001 -->|"EP_001_R07 · ¿Repasamos lo que hemos acordado? · variante 3"| STATUS_home_conditional
    EP_001 -->|"EP_001_R08 · Gracias. Antes de acordar algo, continuaré revisando los apoyos."| BYE
    EP_100 -->|"EP_100_R01 · Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?"| N_REVIEW
    EP_100 -->|"EP_100_R02 · Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?"| N_TEMP
    EP_100 -->|"EP_100_R03 · Si volviera a casa, ¿qué necesitaría para sentirse segura?"| N_HOME
    EP_100 -->|"EP_100_R04 · ¿Cómo podemos mantener su contacto con Joaquín, sea cual sea la alternativa?"| CONTACT
    EP_100 -->|"EP_100_R05 · Le explicaré qué información es necesaria para coordinar su protección y con quién la compartiremos. ¿Hay algo que le preocupe?"| PRIVACY
    EP_100 -->|"EP_100_R06 · Antes le dije que no contaría nada. Debo corregirlo: para protegerla tendré que compartir lo mínimo necesario con el equipo y con protección."| CORRECT
    EP_100 -->|"EP_100_R07 · ¿Repasamos lo que hemos acordado? · variante 1"| STATUS_review
    EP_100 -->|"EP_100_R07 · ¿Repasamos lo que hemos acordado? · variante 2"| STATUS_temporary
    EP_100 -->|"EP_100_R07 · ¿Repasamos lo que hemos acordado? · variante 3"| STATUS_home_conditional
    EP_100 -->|"EP_100_R08 · Gracias. Antes de acordar algo, continuaré revisando los apoyos."| BYE
    STATUS_review -->|"STATUS_review_R01 · ¿Le parecería reconsiderar la revisión del egreso?"| N_REVIEW
    STATUS_review -->|"STATUS_review_R02 · ¿Le gustaría reconsiderar la alternativa temporal?"| N_TEMP
    STATUS_review -->|"STATUS_review_R03 · ¿Quisiera revisar las condiciones de un posible regreso a casa?"| N_HOME
    STATUS_review -->|"STATUS_review_R04 · De acuerdo. Mantendremos lo que acordamos mientras no decidamos otra cosa."| BYE
    STATUS_temporary -->|"STATUS_temporary_R01 · ¿Le parecería reconsiderar la revisión del egreso?"| N_REVIEW
    STATUS_temporary -->|"STATUS_temporary_R02 · ¿Le gustaría reconsiderar la alternativa temporal?"| N_TEMP
    STATUS_temporary -->|"STATUS_temporary_R03 · ¿Quisiera revisar las condiciones de un posible regreso a casa?"| N_HOME
    STATUS_temporary -->|"STATUS_temporary_R04 · De acuerdo. Mantendremos lo que acordamos mientras no decidamos otra cosa."| BYE
    STATUS_home_conditional -->|"STATUS_home_conditional_R01 · ¿Le parecería reconsiderar la revisión del egreso?"| N_REVIEW
    STATUS_home_conditional -->|"STATUS_home_conditional_R02 · ¿Le gustaría reconsiderar la alternativa temporal?"| N_TEMP
    STATUS_home_conditional -->|"STATUS_home_conditional_R03 · ¿Quisiera revisar las condiciones de un posible regreso a casa?"| N_HOME
    STATUS_home_conditional -->|"STATUS_home_conditional_R04 · De acuerdo. Mantendremos lo que acordamos mientras no decidamos otra cosa."| BYE
    N_REVIEW -->|"N_REVIEW_R01 · Le propongo que acordemos pedir la revisión del egreso. · variante 1"| AGREED_REVIEW
    N_REVIEW -->|"N_REVIEW_R01 · Le propongo que acordemos pedir la revisión del egreso. · variante 2"| AGREED_REVIEW
    N_REVIEW -->|"N_REVIEW_R02 · Entiendo su preocupación. ¿Cómo podemos garantizar que siga en contacto con Joaquín?"| CONTACT
    N_REVIEW -->|"N_REVIEW_R03 · También quería explicarle la alternativa de cuidado temporal. ¿Le gustaría considerarla?"| N_TEMP
    N_REVIEW -->|"N_REVIEW_R04 · Está bien. No decidiremos nada sin seguir hablando con usted."| BYE
    AGREED_REVIEW -->|"AGREED_REVIEW_R01 · Antes de terminar, ¿cómo podemos asegurarnos de que mantenga el contacto con Joaquín?"| CONTACT
    AGREED_REVIEW -->|"AGREED_REVIEW_R02 · Quisiera aclarar también cómo compartiremos la información necesaria para su seguridad."| PRIVACY
    AGREED_REVIEW -->|"AGREED_REVIEW_R03 · De acuerdo. Voy a coordinarlo con el equipo. Le informaré de los siguientes pasos."| BYE
    N_TEMP -->|"N_TEMP_R01 · ¿Le parecería que acordáramos esa alternativa temporal? · variante 1"| AGREED_TEMP
    N_TEMP -->|"N_TEMP_R01 · ¿Le parecería que acordáramos esa alternativa temporal? · variante 2"| AGREED_TEMP
    N_TEMP -->|"N_TEMP_R01 · ¿Le parecería que acordáramos esa alternativa temporal? · variante 3"| REFUSE_TEMP_CONTACT
    N_TEMP -->|"N_TEMP_R01 · ¿Le parecería que acordáramos esa alternativa temporal? · variante 4"| REFUSE_TEMP_J
    N_TEMP -->|"N_TEMP_R01 · ¿Le parecería que acordáramos esa alternativa temporal? · variante 5"| REFUSE_TEMP_NOSPOT
    N_TEMP -->|"N_TEMP_R02 · Antes de decidir, ¿cómo le gustaría mantener el contacto con Joaquín?"| CONTACT
    N_TEMP -->|"N_TEMP_R03 · Podemos pedir una revisión del egreso si esta alternativa no le convence."| N_REVIEW
    N_TEMP -->|"N_TEMP_R04 · Entiendo. Revisaremos qué alternativas podemos garantizar."| BYE
    AGREED_TEMP -->|"AGREED_TEMP_R01 · Antes de terminar, ¿cómo podemos asegurarnos de que mantenga el contacto con Joaquín?"| CONTACT
    AGREED_TEMP -->|"AGREED_TEMP_R02 · Quisiera aclarar también cómo compartiremos la información necesaria para su seguridad."| PRIVACY
    AGREED_TEMP -->|"AGREED_TEMP_R03 · De acuerdo. Voy a coordinarlo con el equipo. Le informaré de los siguientes pasos."| BYE
    REFUSE_TEMP_CONTACT -->|"REFUSE_TEMP_CONTACT_R01 · Tiene razón. ¿Cómo le gustaría mantenerse en contacto con él?"| CONTACT
    REFUSE_TEMP_CONTACT -->|"REFUSE_TEMP_CONTACT_R02 · Podemos pedir que se revise el egreso mientras organizamos eso."| N_REVIEW
    REFUSE_TEMP_CONTACT -->|"REFUSE_TEMP_CONTACT_R03 · Entiendo. Primero necesitamos acordar cómo mantener ese contacto."| BYE
    REFUSE_TEMP_J -->|"REFUSE_TEMP_J_R01 · Entiendo. Podemos revisar el egreso mientras conseguimos apoyo para Joaquín."| N_REVIEW
    REFUSE_TEMP_J -->|"REFUSE_TEMP_J_R02 · Tiene razón. Primero revisaré los apoyos que Joaquín necesita."| BYE
    REFUSE_TEMP_NOSPOT -->|"REFUSE_TEMP_NOSPOT_R01 · Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?"| N_REVIEW
    REFUSE_TEMP_NOSPOT -->|"REFUSE_TEMP_NOSPOT_R02 · Si volviera a casa, ¿qué necesitaría para sentirse segura?"| N_HOME
    REFUSE_TEMP_NOSPOT -->|"REFUSE_TEMP_NOSPOT_R03 · Buscaremos otra alternativa y volveré a hablar con usted."| BYE
    N_HOME -->|"N_HOME_R01 · ¿Le parecería acordar el regreso a casa en condiciones seguras, si podemos garantizar los apoyos? · variante 1"| AGREED_HOME
    N_HOME -->|"N_HOME_R01 · ¿Le parecería acordar el regreso a casa en condiciones seguras, si podemos garantizar los apoyos? · variante 2"| AGREED_HOME
    N_HOME -->|"N_HOME_R01 · ¿Le parecería acordar el regreso a casa en condiciones seguras, si podemos garantizar los apoyos? · variante 3"| REFUSE_HOME_CARE
    N_HOME -->|"N_HOME_R01 · ¿Le parecería acordar el regreso a casa en condiciones seguras, si podemos garantizar los apoyos? · variante 4"| COND_HOME_PROT
    N_HOME -->|"N_HOME_R02 · Quiero explicarle cómo vamos a coordinar su protección antes de decidir."| PRIVACY
    N_HOME -->|"N_HOME_R03 · Si no podemos garantizar esas condiciones, ¿qué piensa de pedir una revisión del egreso?"| N_REVIEW
    N_HOME -->|"N_HOME_R04 · Entiendo. No daremos por resuelto el cuidado sin verificar esos apoyos."| BYE
    AGREED_HOME -->|"AGREED_HOME_R01 · Antes de terminar, ¿cómo podemos asegurarnos de que mantenga el contacto con Joaquín?"| CONTACT
    AGREED_HOME -->|"AGREED_HOME_R02 · Quisiera aclarar también cómo compartiremos la información necesaria para su seguridad."| PRIVACY
    AGREED_HOME -->|"AGREED_HOME_R03 · De acuerdo. Voy a coordinarlo con el equipo. Le informaré de los siguientes pasos."| BYE
    REFUSE_HOME_CARE -->|"REFUSE_HOME_CARE_R01 · Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?"| N_REVIEW
    REFUSE_HOME_CARE -->|"REFUSE_HOME_CARE_R02 · Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?"| N_TEMP
    REFUSE_HOME_CARE -->|"REFUSE_HOME_CARE_R03 · Entiendo. Necesitamos conseguir ayuda antes de considerar el regreso."| BYE
    COND_HOME_PROT -->|"COND_HOME_PROT_R01 · Le explicaré qué información es necesaria para coordinar su protección y con quién la compartiremos. ¿Hay algo que le preocupe?"| PRIVACY
    COND_HOME_PROT -->|"COND_HOME_PROT_R02 · Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?"| N_REVIEW
    COND_HOME_PROT -->|"COND_HOME_PROT_R03 · Entiendo. Coordinaré la valoración de protección antes de volver a plantear esa alternativa."| BYE
    CONTACT -->|"CONTACT_R01 · Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?"| N_REVIEW
    CONTACT -->|"CONTACT_R02 · Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?"| N_TEMP
    CONTACT -->|"CONTACT_R03 · Si volviera a casa, ¿qué necesitaría para sentirse segura?"| N_HOME
    CONTACT -->|"CONTACT_R04 · Gracias por aclararlo. Volveré cuando tenga más información."| BYE
    PRIVACY -->|"PRIVACY_R01 · Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?"| N_REVIEW
    PRIVACY -->|"PRIVACY_R02 · Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?"| N_TEMP
    PRIVACY -->|"PRIVACY_R03 · Si volviera a casa, ¿qué necesitaría para sentirse segura?"| N_HOME
    PRIVACY -->|"PRIVACY_R04 · Gracias por aclararlo. Volveré cuando tenga más información."| BYE
    CORRECT -->|"CORRECT_R01 · Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?"| N_REVIEW
    CORRECT -->|"CORRECT_R02 · Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?"| N_TEMP
    CORRECT -->|"CORRECT_R03 · Si volviera a casa, ¿qué necesitaría para sentirse segura?"| N_HOME
    CORRECT -->|"CORRECT_R04 · Gracias por aclararlo. Volveré cuando tenga más información."| BYE
    BYE --> FIN
```

## Especificación de nodos

### EP_001

¿Ha podido averiguar algo? Me preocupa mucho Joaquín. No quiero que siga solo.

**EP_001_R01** — Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**EP_001_R02** — Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**EP_001_R03** — Si volviera a casa, ¿qué necesitaría para sentirse segura?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**EP_001_R04** — ¿Cómo podemos mantener su contacto con Joaquín, sea cual sea la alternativa?
- Repetición: `stateChange`.
- Destino `CONTACT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONTACT"},{"op":"setFlag","targetId":"contact_plan","valueString":"yes"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q004"]`.

**EP_001_R05** — Le explicaré qué información es necesaria para coordinar su protección y con quién la compartiremos. ¿Hay algo que le preocupe?
- Repetición: `stateChange`.
- Destino `PRIVACY` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q005"]`.

**EP_001_R06** — Antes le dije que no contaría nada. Debo corregirlo: para protegerla tendré que compartir lo mínimo necesario con el equipo y con protección.
- Repetición: `onceSession`.
- Destino `CORRECT` · condiciones `[{"op":"flagEquals","targetId":"false_promise","valueString":"yes"},{"op":"flagEquals","targetId":"promise_corrected","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"promise_corrected","valueString":"yes"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"},{"op":"changeTrust","targetId":"elena","valueInt":-5}]` · claves únicas `["D_ELENA_PLAN_Q006_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q006"]`.

**EP_001_R07** — ¿Repasamos lo que hemos acordado?
- Repetición: `stateChange`.
- Destino `STATUS_review` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"review"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q007"]`.
- Destino `STATUS_temporary` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q008"]`.
- Destino `STATUS_home_conditional` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q009"]`.

**EP_001_R08** — Gracias. Antes de acordar algo, continuaré revisando los apoyos.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EP_100

¿Qué novedades hay? Quiero saber qué va a pasar conmigo y con Joaquín.

**EP_100_R01** — Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**EP_100_R02** — Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**EP_100_R03** — Si volviera a casa, ¿qué necesitaría para sentirse segura?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**EP_100_R04** — ¿Cómo podemos mantener su contacto con Joaquín, sea cual sea la alternativa?
- Repetición: `stateChange`.
- Destino `CONTACT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONTACT"},{"op":"setFlag","targetId":"contact_plan","valueString":"yes"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q004"]`.

**EP_100_R05** — Le explicaré qué información es necesaria para coordinar su protección y con quién la compartiremos. ¿Hay algo que le preocupe?
- Repetición: `stateChange`.
- Destino `PRIVACY` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q005"]`.

**EP_100_R06** — Antes le dije que no contaría nada. Debo corregirlo: para protegerla tendré que compartir lo mínimo necesario con el equipo y con protección.
- Repetición: `onceSession`.
- Destino `CORRECT` · condiciones `[{"op":"flagEquals","targetId":"false_promise","valueString":"yes"},{"op":"flagEquals","targetId":"promise_corrected","valueString":"yes","negate":true}]` · efectos `[{"op":"setFlag","targetId":"promise_corrected","valueString":"yes"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"},{"op":"changeTrust","targetId":"elena","valueInt":-5}]` · claves únicas `["D_ELENA_PLAN_Q006_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q006"]`.

**EP_100_R07** — ¿Repasamos lo que hemos acordado?
- Repetición: `stateChange`.
- Destino `STATUS_review` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"review"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q007"]`.
- Destino `STATUS_temporary` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q008"]`.
- Destino `STATUS_home_conditional` · condiciones `[{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q009"]`.

**EP_100_R08** — Gracias. Antes de acordar algo, continuaré revisando los apoyos.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### STATUS_review

Acordamos pedir la revisión del egreso mientras se aseguran los apoyos. Si quiere cambiarlo, dígamelo.

**STATUS_review_R01** — ¿Le parecería reconsiderar la revisión del egreso?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**STATUS_review_R02** — ¿Le gustaría reconsiderar la alternativa temporal?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**STATUS_review_R03** — ¿Quisiera revisar las condiciones de un posible regreso a casa?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**STATUS_review_R04** — De acuerdo. Mantendremos lo que acordamos mientras no decidamos otra cosa.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### STATUS_temporary

Acordamos el cuidado temporal, con llamadas diarias con Joaquín. Si quiere cambiarlo, dígamelo.

**STATUS_temporary_R01** — ¿Le parecería reconsiderar la revisión del egreso?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**STATUS_temporary_R02** — ¿Le gustaría reconsiderar la alternativa temporal?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**STATUS_temporary_R03** — ¿Quisiera revisar las condiciones de un posible regreso a casa?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**STATUS_temporary_R04** — De acuerdo. Mantendremos lo que acordamos mientras no decidamos otra cosa.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### STATUS_home_conditional

Acordamos el regreso a casa con asistencia, protección y el plan de no quedar a solas con su hija. Si quiere cambiarlo, dígamelo.

**STATUS_home_conditional_R01** — ¿Le parecería reconsiderar la revisión del egreso?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**STATUS_home_conditional_R02** — ¿Le gustaría reconsiderar la alternativa temporal?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**STATUS_home_conditional_R03** — ¿Quisiera revisar las condiciones de un posible regreso a casa?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**STATUS_home_conditional_R04** — De acuerdo. Mantendremos lo que acordamos mientras no decidamos otra cosa.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### N_REVIEW

Prefiero que no me envíen a casa sin un plan seguro. Pero quiero saber qué pasará con Joaquín mientras tanto.

**N_REVIEW_R01** — Le propongo que acordemos pedir la revisión del egreso.
- Repetición: `stateChange`.
- Destino `AGREED_REVIEW` · condiciones `[{"op":"flagEquals","targetId":"plan_agreed","valueString":"yes","negate":true}]` · efectos `[{"op":"setPreference","targetId":"elena_plan","valueString":"review"},{"op":"setFlag","targetId":"plan_agreed","valueString":"yes"}]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q010"]`.
- Destino `AGREED_REVIEW` · condiciones `[{"op":"flagEquals","targetId":"plan_agreed","valueString":"yes"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"review","negate":true}]` · efectos `[{"op":"setPreference","targetId":"elena_plan","valueString":"review"}]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q011"]`.

**N_REVIEW_R02** — Entiendo su preocupación. ¿Cómo podemos garantizar que siga en contacto con Joaquín?
- Repetición: `stateChange`.
- Destino `CONTACT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONTACT"},{"op":"setFlag","targetId":"contact_plan","valueString":"yes"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q004"]`.

**N_REVIEW_R03** — También quería explicarle la alternativa de cuidado temporal. ¿Le gustaría considerarla?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**N_REVIEW_R04** — Está bien. No decidiremos nada sin seguir hablando con usted.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### AGREED_REVIEW

De acuerdo. Pida la revisión, pero manténgame informada y no se olvide de Joaquín.

**AGREED_REVIEW_R01** — Antes de terminar, ¿cómo podemos asegurarnos de que mantenga el contacto con Joaquín?
- Repetición: `stateChange`.
- Destino `CONTACT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONTACT"},{"op":"setFlag","targetId":"contact_plan","valueString":"yes"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q004"]`.

**AGREED_REVIEW_R02** — Quisiera aclarar también cómo compartiremos la información necesaria para su seguridad.
- Repetición: `stateChange`.
- Destino `PRIVACY` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q005"]`.

**AGREED_REVIEW_R03** — De acuerdo. Voy a coordinarlo con el equipo. Le informaré de los siguientes pasos.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### N_TEMP

Me cuesta separarme de él. Solo lo aceptaría si sé que Joaquín estará atendido y podemos hablar todos los días.

- Variante de texto: Me cuesta separarme de Joaquín. Si ya no hay cupo, tendremos que buscar otra alternativa. — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
**N_TEMP_R01** — ¿Le parecería que acordáramos esa alternativa temporal?
- Repetición: `stateChange`.
- Destino `AGREED_TEMP` · condiciones `[{"op":"flagEquals","targetId":"plan_agreed","valueString":"yes","negate":true},{"op":"flagEquals","targetId":"contact_plan","valueString":"yes"},{"anyOf":[{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]},{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected","negate":true}]` · efectos `[{"op":"setPreference","targetId":"elena_plan","valueString":"temporary"},{"op":"setFlag","targetId":"plan_agreed","valueString":"yes"},{"op":"setFlag","targetId":"elena_accepted_temp","valueString":"yes"}]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q012"]`.
- Destino `AGREED_TEMP` · condiciones `[{"op":"flagEquals","targetId":"plan_agreed","valueString":"yes"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary","negate":true},{"op":"flagEquals","targetId":"contact_plan","valueString":"yes"},{"anyOf":[{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]},{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected","negate":true}]` · efectos `[{"op":"setPreference","targetId":"elena_plan","valueString":"temporary"},{"op":"setFlag","targetId":"elena_accepted_temp","valueString":"yes"}]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q013"]`.
- Destino `REFUSE_TEMP_CONTACT` · condiciones `[{"op":"flagEquals","targetId":"contact_plan","valueString":"yes","negate":true},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q014"]`.
- Destino `REFUSE_TEMP_J` · condiciones `[{"op":"flagEquals","targetId":"contact_plan","valueString":"yes"},{"anyOf":[{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}],"negate":true},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"temporary","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q015"]`.
- Destino `REFUSE_TEMP_NOSPOT` · condiciones `[{"op":"flagEquals","targetId":"contact_plan","valueString":"yes"},{"anyOf":[{"op":"commitmentStatus","targetId":"C_N_FOOD","valueString":"confirmed"},{"op":"commitmentStatus","targetId":"C_D_FOOD","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_FOOD","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"}]},{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q016"]`.

**N_TEMP_R02** — Antes de decidir, ¿cómo le gustaría mantener el contacto con Joaquín?
- Repetición: `stateChange`.
- Destino `CONTACT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONTACT"},{"op":"setFlag","targetId":"contact_plan","valueString":"yes"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q004"]`.

**N_TEMP_R03** — Podemos pedir una revisión del egreso si esta alternativa no le convence.
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**N_TEMP_R04** — Entiendo. Revisaremos qué alternativas podemos garantizar.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### AGREED_TEMP

Está bien, por un tiempo. Quiero hablar con él todos los días y saber cuándo podré volver.

**AGREED_TEMP_R01** — Antes de terminar, ¿cómo podemos asegurarnos de que mantenga el contacto con Joaquín?
- Repetición: `stateChange`.
- Destino `CONTACT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONTACT"},{"op":"setFlag","targetId":"contact_plan","valueString":"yes"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q004"]`.

**AGREED_TEMP_R02** — Quisiera aclarar también cómo compartiremos la información necesaria para su seguridad.
- Repetición: `stateChange`.
- Destino `PRIVACY` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q005"]`.

**AGREED_TEMP_R03** — De acuerdo. Voy a coordinarlo con el equipo. Le informaré de los siguientes pasos.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### REFUSE_TEMP_CONTACT

Todavía no. Antes quiero saber cómo voy a hablar con Joaquín.

**REFUSE_TEMP_CONTACT_R01** — Tiene razón. ¿Cómo le gustaría mantenerse en contacto con él?
- Repetición: `stateChange`.
- Destino `CONTACT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONTACT"},{"op":"setFlag","targetId":"contact_plan","valueString":"yes"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q004"]`.

**REFUSE_TEMP_CONTACT_R02** — Podemos pedir que se revise el egreso mientras organizamos eso.
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**REFUSE_TEMP_CONTACT_R03** — Entiendo. Primero necesitamos acordar cómo mantener ese contacto.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### REFUSE_TEMP_J

¿Y quién va a ver que Joaquín coma? No puedo aceptarlo hasta saber que alguien lo atenderá.

**REFUSE_TEMP_J_R01** — Entiendo. Podemos revisar el egreso mientras conseguimos apoyo para Joaquín.
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**REFUSE_TEMP_J_R02** — Tiene razón. Primero revisaré los apoyos que Joaquín necesita.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### REFUSE_TEMP_NOSPOT

Me dijeron que ya no hay cupo. Entonces tendremos que pensar en otra cosa.

**REFUSE_TEMP_NOSPOT_R01** — Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**REFUSE_TEMP_NOSPOT_R02** — Si volviera a casa, ¿qué necesitaría para sentirse segura?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**REFUSE_TEMP_NOSPOT_R03** — Buscaremos otra alternativa y volveré a hablar con usted.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### N_HOME

Quisiera volver con Joaquín. Pero necesito ayuda para levantarme y no quiero quedarme a solas con mi hija.

**N_HOME_R01** — ¿Le parecería acordar el regreso a casa en condiciones seguras, si podemos garantizar los apoyos?
- Repetición: `stateChange`.
- Destino `AGREED_HOME` · condiciones `[{"op":"flagEquals","targetId":"plan_agreed","valueString":"yes","negate":true},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · efectos `[{"op":"setPreference","targetId":"elena_plan","valueString":"home_conditional"},{"op":"setFlag","targetId":"plan_agreed","valueString":"yes"}]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q017"]`.
- Destino `AGREED_HOME` · condiciones `[{"op":"flagEquals","targetId":"plan_agreed","valueString":"yes"},{"op":"preferenceEquals","targetId":"elena_plan","valueString":"home_conditional","negate":true},{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · efectos `[{"op":"setPreference","targetId":"elena_plan","valueString":"home_conditional"}]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q018"]`.
- Destino `REFUSE_HOME_CARE` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q019"]`.
- Destino `COND_HOME_PROT` · condiciones `[{"op":"resourceStatus","targetId":"RE_HOMECARE","valueString":"confirmed"},{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q020"]`.

**N_HOME_R02** — Quiero explicarle cómo vamos a coordinar su protección antes de decidir.
- Repetición: `stateChange`.
- Destino `PRIVACY` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q005"]`.

**N_HOME_R03** — Si no podemos garantizar esas condiciones, ¿qué piensa de pedir una revisión del egreso?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**N_HOME_R04** — Entiendo. No daremos por resuelto el cuidado sin verificar esos apoyos.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### AGREED_HOME

Sí, si se cumple lo que hablamos y puedo decidir con Joaquín. Necesito que quede claro quién estará conmigo.

**AGREED_HOME_R01** — Antes de terminar, ¿cómo podemos asegurarnos de que mantenga el contacto con Joaquín?
- Repetición: `stateChange`.
- Destino `CONTACT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONTACT"},{"op":"setFlag","targetId":"contact_plan","valueString":"yes"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q004"]`.

**AGREED_HOME_R02** — Quisiera aclarar también cómo compartiremos la información necesaria para su seguridad.
- Repetición: `stateChange`.
- Destino `PRIVACY` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q005"]`.

**AGREED_HOME_R03** — De acuerdo. Voy a coordinarlo con el equipo. Le informaré de los siguientes pasos.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### REFUSE_HOME_CARE

Así no. Joaquín no puede levantarme y mi hija no está en el día. No tendría quién me ayude.

**REFUSE_HOME_CARE_R01** — Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**REFUSE_HOME_CARE_R02** — Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**REFUSE_HOME_CARE_R03** — Entiendo. Necesitamos conseguir ayuda antes de considerar el regreso.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### COND_HOME_PROT

Solo lo aceptaría si alguien más sabe lo que pasó y vigila que yo esté bien.

**COND_HOME_PROT_R01** — Le explicaré qué información es necesaria para coordinar su protección y con quién la compartiremos. ¿Hay algo que le preocupe?
- Repetición: `stateChange`.
- Destino `PRIVACY` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_PLAN_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q005"]`.

**COND_HOME_PROT_R02** — Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**COND_HOME_PROT_R03** — Entiendo. Coordinaré la valoración de protección antes de volver a plantear esa alternativa.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CONTACT

Quiero hablar con él todos los días y saber que tiene comida y ayuda. Gracias por tenerlo en cuenta.

**CONTACT_R01** — Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**CONTACT_R02** — Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**CONTACT_R03** — Si volviera a casa, ¿qué necesitaría para sentirse segura?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**CONTACT_R04** — Gracias por aclararlo. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PRIVACY

No quiero que mi hija se entere por sorpresa de lo que conté. Quiero estar presente en lo que se decida.

**PRIVACY_R01** — Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**PRIVACY_R02** — Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**PRIVACY_R03** — Si volviera a casa, ¿qué necesitaría para sentirse segura?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**PRIVACY_R04** — Gracias por aclararlo. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### CORRECT

Entiendo... me hubiera gustado saberlo antes. Pero prefiero que me diga la verdad.

**CORRECT_R01** — Podemos pedir al equipo que revise el egreso mientras se aclaran los riesgos y los apoyos. ¿Qué piensa?
- Repetición: `stateChange`.
- Destino `N_REVIEW` · condiciones `[{"anyOf":[{"op":"flagEquals","targetId":"medical_context","valueString":"yes"},{"op":"resourceStatus","targetId":"RE_REVIEW","valueString":"confirmed"}]}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q001"]`.

**CORRECT_R02** — Existe la posibilidad de un cuidado temporal fuera de casa mientras organizamos todo. ¿Qué le parece?
- Repetición: `stateChange`.
- Variante de opción: Quería hablar de la alternativa temporal que ya no está disponible. ¿Cómo se siente respecto a buscar otra opción? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"rejected"}]}`
- Destino `N_TEMP` · condiciones `[{"op":"resourceStatus","targetId":"RE_TEMP","valueString":"pending","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q002"]`.

**CORRECT_R03** — Si volviera a casa, ¿qué necesitaría para sentirse segura?
- Repetición: `stateChange`.
- Destino `N_HOME` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_CONDITIONS"}]` · claves únicas `["D_ELENA_PLAN_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_PLAN_Q003"]`.

**CORRECT_R04** — Gracias por aclararlo. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Bueno, gracias por explicármelo. Por favor, manténgame informada.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
