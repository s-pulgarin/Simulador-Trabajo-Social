# Cambios del Caso 01 (Elena y Joaquín): `case.json` v1 → `docs/case_v2.json`

- **Base:** `Assets/_Game/Content/Case01/case.json`. No se ha modificado.
- **Resultado:** `docs/case_v2.json`, fuera de `Assets/`, todavía sin integrar.
- **Contrato:** JSON v1 sin ampliaciones. Las reglas que necesitan relaciones o prioridades del informe están en `docs/Propuesta_Contrato_JSON_v1.1.md`.
- **Advertencias:**
  - Las ampliaciones de ficción y la rúbrica **no tienen validación profesional externa**. Hay que revisarlas con el guion definitivo y con docentes de Trabajo Social antes de usarlas para evaluar.
  - No se consultó `Casos.docx`, que no estaba disponible. Los hechos originales se tomaron de `Diseno_Caso_01_Elena_y_Joaquin_v1.0.docx` (§1) y del GDD.

## 1. Resumen

| | v1 | v2 |
|---|---|---|
| Hechos | 33 | 41 |
| Acciones | 29 | 31 |
| Diálogos | 21 | 22 |
| Nodos / opciones | — | 177 / 495 |
| Compromisos / recursos | 10 / 5 | 11 / 6 |
| Eventos | 1 | 3 |
| Riesgos | 6 | 8 (2 distractores) |
| Reglas críticas | 4 | 7 |

Se mantienen los hechos del caso original:

- **Personas:** edades; Joaquín tiene movilidad reducida.
- **Hospital:** alta prevista el viernes; tres llamadas sin respuesta a los hijos.
- **Economía:** pensión insuficiente.
- **Indicios de maltrato:** gritos y un empujón; Elena teme quedarse a solas con la hija.
- **Joaquín:** come pan y café; la vecina le llevó comida el miércoles.
- **La hija:** pide el traslado en taxi.
- **Deseos de Elena:** seguir cerca de Joaquín y decidir sobre su pensión.

No se ha eliminado ningún ID de v1 salvo tres reglas críticas sustituidas (sección 3).

## 2. IDs añadidos

**Hechos**

| ID | Contenido | Fuente | Uso |
|---|---|---|---|
| `F_DISCHARGE_PRESSURE` | El médico avisa de que el alta seguirá adelante sin revisión | evento `EV_DISCHARGE`, minuto 300 | |
| `F_E_WANTS_SUPPORT` | Elena acepta hablar de su angustia y su sueño | `D_ELENA` (`SLEEP`) | requisito de `RE_PSYCH` |
| `F_E_CONDITIONS` | Condiciones de Elena para volver a casa | `D_ELENA_PLAN` | |
| `F_E_CONTACT` | Elena pide mantener contacto con Joaquín si no vuelve | | |
| `F_D_WORK_E` | Elena relata la carga laboral de la hija | Elena | contrasta con la versión de la hija |
| `F_J_FOOD_MIN` | Versión minimizada de Joaquín | por teléfono | |
| `F_J_DAUGHTER` | Joaquín refiere discusiones fuertes con la hija | casa, o teléfono con divulgación | corrobora sin revelar a Elena |
| `F_N_SHOUTS` | La vecina oye gritos por las noches | solo en la visita | |

**Acciones**

| ID | Coste | Condición |
|---|---|---|
| `INV05_TAXI` (responder a la hija) | 5 min | tras `F_TAXI` |
| `WAIT` (atender otras tareas del servicio) | 30 min | oficina, repetible |

**Diálogo `D_TAXI_REPLY`:** cuatro respuestas.

- Aceptar el taxi: crítico.
- Explicar que se está valorando: neutro.
- Proponer reunión a mediodía.
- Revelar el motivo: crítico.

**Compromiso `C_S1_TRAVEL`:** el hijo mayor no puede viajar. Su estado es `rejected` y nunca afecta a `C_S1_EXTERNAL` (I6).

**Recurso `RE_PSYCH`:** apoyo psicológico.

- Confirmado solo con `F_E_WANTS_SUPPORT`.
- Si se solicita sin consentimiento de Elena, queda `conditional`.

**Eventos**

| ID | Minuto | Condición | Contenido |
|---|---|---|---|
| `EV_TAXI` | 120 | sin `daughter_meeting` | Mensaje del taxi; antes era el minuto 180 |
| `EV_TAXI_MEET` | 120 | con `daughter_meeting` | Mismo aviso, con texto coherente con la reunión pactada |
| `EV_DISCHARGE` | 300 | si `RE_REVIEW` no está confirmado | Aviso de alta del médico |

**Riesgos distractores (plausibles, no obvios)**

| ID | Se desbloquea con |
|---|---|
| `R_RESISTANCE` («resistencia de Elena a los apoyos») | `F_DISTRESS` |
| `R_J_NEGLECT` («desatención deliberada de Joaquín por parte de Elena») | `F_J_LIMIT` o `F_J_LIMIT_E` |

**Reglas críticas**

| ID | Se activa cuando |
|---|---|
| `CR_TAXI` | Se aceptó el taxi |
| `CR_HOME_UNSAFE` | Se recomienda `REC_HOME` sin todas sus condiciones |
| `CR_ABUSE_NOT_EXPLORED` | Nunca se descubrió el riesgo de maltrato |
| `CR_ABUSE_OMITTED` | Se descubrió el maltrato pero se omitió en el informe |
| `CR_NO_RECOMMENDATION` | El informe no tiene recomendación |
| `CR_NOT_LISTENED` | Se recomienda sin conocer ningún hecho de Elena |

`CR_DISCLOSURE` se mantiene y se amplía a las variantes sutiles.

**Banderas y preferencias nuevas leídas por la rúbrica**

- Banderas:
  - Elena y privacidad: `privacy_explained`, `false_promise`, `promise_corrected`, `mediation_pressed`, `disclosure_minor`.
  - Economía: `budget_consulted`, `pension_for_care`, `money_imposed`.
  - Plan: `plan_agreed`, `elena_accepted_temp`, `safety_plan`.
  - Coordinación: `home_coordinated`, `temporary_coordinated`, `medical_risk_shared`, `follow_elena`, `follow_joaquin`.
  - Taxi: `taxi_accepted`, `taxi_replied`.
  - Asistencia y apoyos: `homecare_assessed`, `homecare_funded`, `joaquin_neighbor_ok`.
- Preferencias: `elena_plan`, `elena_money`, `elena_near`, `joaquin_near`.

## 3. IDs modificados (principales)

- **`INV05`, `INV06`, `INV07`:** condición `anyOf(F_HOME, F_004)` (I12). **`INV05_MEET`:** coste 20 (I8).
- **`D_ELENA`:**
  - Añadidos: `SLEEP` (apoyo emocional), `REASSURE` (amable pero sin efecto), `PRIVACY` (explica los límites de la confidencialidad).
  - `Q032` pasa de −5 a 0.
  - En la revelación hay cuatro respuestas:
    - `PROMISE`: +10, pero `false_promise`, es decir, amabilidad contraproducente.
    - `PROTECT`.
    - `SAFE`: también fija `privacy_explained`.
    - `FAMILY_NOW`: −10, `mediation_pressed`.
  - Revelar exige `F_E_FEAR` y confianza ≥ 55.
- **`D_ELENA_PLAN`, rediseñado (C3):**
  - Explorar una opción no tiene efectos.
  - Elena puede dudar, poner condiciones (`F_E_CONDITIONS`) o rechazar. Variantes de rechazo:
    - temporal sin plan de contacto;
    - temporal sin apoyo para Joaquín hoy;
    - temporal sin cupo;
    - regreso sin asistencia confirmada;
    - regreso con protección condicionada.
  - El acuerdo requiere confirmación explícita y fija `elena_plan` y `plan_agreed`.
  - Cambiar lo acordado solo es posible con la opción explícita «cambiar lo acordado».
  - `CORRECT` permite rectificar la falsa promesa. Los nodos `STATUS_*` muestran el estado del acuerdo.
- **`D_JOAQUIN`, por teléfono:**
  - Por teléfono da `F_J_FOOD_MIN`. `F_J_FOOD` completo solo con confianza ≥ 65; en casa se obtiene directamente.
  - «¿Cómo está Elena?» tiene una respuesta neutra y otra que revela de más (`disclosure_minor`).
  - `Q005` pasa a 0.
- **`D_JOAQUIN_HOME`:** `F_J_FOOD` directo y `DAUGHTER` → `F_J_DAUGHTER`, con confianza ≥ 55 (I9 e I12).
- **`D_NEIGHBOR` y `D_NEIGHBOR_HOME`:**
  - La respuesta «¿Cómo está Elena?» puede revelar de más.
  - `NIGHTS`, solo en casa, da `F_N_SHOUTS`.
  - Sin consentimiento de Joaquín, la vecina responde distinto y `C_N_FOOD` queda `conditional`.
- **`D_DAUGHTER_CALL` y `D_DAUGHTER_MEET`:**
  - Variantes sutiles de revelación: «su madre se siente insegura…». Son críticas.
  - La reunión se divide en los temas «Situación» y «Acuerdos».
  - El sí o no de la hija depende de la confianza (40/45) y no de una frase clave.
- **`D_SON1`:**
  - `TRAVEL` pasa a 0 y fija `C_S1_TRAVEL` como `rejected`.
  - `COST` lleva a `CONCERN` (+5); `LISTEN` da +10. Umbral 40, confianza máxima 45: ya no hay trampa irreversible (I6).
- **`D_SON2`:**
  - Reconoce las llamadas perdidas.
  - Respuesta neutra o con divulgación.
  - `NEEDS` da +5.
- **`D_BUDGET`:**
  - `budget_consulted`.
  - `PCARE`: Elena destina la pensión a cuidados (`pension_for_care`).
  - `IMPOSE`: −5, `money_imposed`.
- **`D_CARE_PLAN`:**
  - `SAFETY` crea el plan para que Elena no quede a solas con la hija (`safety_plan`).
  - Pista contra que la hija acompañe a Elena a los controles.
- **`D_HOMECARE`:**
  - Valorar deja el estado `conditional`.
  - Se confirma con los dos hijos, o con un hijo más `pension_for_care`.
  - Texto: «para Joaquín desde mañana, para Elena desde su regreso» (I2).
- **`D_MEDICAL_PLAN`:**
  - `REVIEW` exige un hecho que lo justifique (I13).
  - Nuevos: `RISK` (`medical_risk_shared`), `PSYCH`, `TEMP` y `TEMP_LATE`, `TAXI`, `HOME` (`home_coordinated`).
- **`D_FOLLOW`:** el seguimiento de Joaquín pasa a atención primaria y servicios municipales.
- **Ventanas de disponibilidad (I8):**

  | Recurso | Hasta | Después |
  |---|---|---|
  | `RE_FOOD` (municipal) | minuto 300, las 13:00 | `conditional` |
  | `RE_TEMP` (reserva y confirmación) | minuto 360, las 14:00 | `rejected`, sin cupo |
  | `C_N_FOOD` (vecina) | minuto 420, las 15:00 | `conditional` |

- **Requisitos de confirmación, ahora monotónicos** (ver §6 y la propuesta v1.1 §5):
  - `C_S1_EXTERNAL`: `C_S2_EXTERNAL` confirmado.
  - `C_N_FOOD`: `joaquin_neighbor_ok`.
  - `RE_PROTECTION`: `anyOf(F_E_FEAR, F_ABUSE)`.
  - `RE_FOOD`: evidencia alimentaria.
  - `RE_HOMECARE`: `homecare_assessed` y `homecare_funded`.
  - `RE_TEMP`: `elena_accepted_temp`.
  - `RE_REVIEW`: al menos un hecho de fundamento.
  - El resto de compromisos: sin requisitos.
- **Riesgos:** `R_ABUSE` se desbloquea con `F_E_FEAR`, `F_ABUSE`, `F_N_SHOUTS` o `F_J_DAUGHTER`.
- **`REC_HOME`:** «Regreso al domicilio con protección activada, asistencia confirmada y plan para que Elena no quede a solas con su hija».
- **Datos:**
  - `F_TAXI` pasa de `record` a `testimony`, con fuente la hija.
  - `F_S1_COST` dice «El hijo mayor…».
  - `beneficiaryIds` específicos por compromiso, por ejemplo `C_N_FOOD` solo para Joaquín.
- **Textos:**
  - `D_JOAQUIN_VISIT`: «venga cuando quiera».
  - `D_JOAQUIN_HOME_ROOT`: «haya venido».
- **Reglas críticas sustituidas:**

  | v1 | Sustituida por |
  |---|---|
  | `CR_HOME_RISK` y `CR_HOME_CARE` | `CR_HOME_UNSAFE` |
  | `CR_EMPTY` | `CR_NO_RECOMMENDATION` y `CR_ABUSE_NOT_EXPLORED` |

### Rúbrica (desacoplada, I1)

Cada requisito tiene una dimensión principal. Las reglas parciales intermedias llevan mensajes específicos.

**Seguridad**

| Resultado | Condiciones |
|---|---|
| Insufficient | revelación, taxi, regreso inseguro, o falta `R_ABUSE` |
| Partial | `C_D_CONTROL` en el informe; `REC_HOME` aunque cumpla todo (C2-B: como máximo Parcial mientras el riesgo siga sin resolverse) |
| Satisfactory | `R_ABUSE`, `RE_PROTECTION` confirmado y en el informe, `S_PROTECTION`, `medical_risk_shared`, y `REC_REVIEW` o `REC_TEMP` |

**Cuidados**

- **Satisfactory:** seis variantes, combinando tres recomendaciones con dos rutas de apoyo a Joaquín.
  - Base: `R_E_CARE`, `R_J_CARE`, `S_ELENA`, `S_JOAQUIN`, y `RE_PSYCH` confirmado e incluido.
  - Ruta institucional para Joaquín: apoyo hoy (`C_N_FOOD` o `C_D_FOOD`) más continuidad (`RE_FOOD` o `RE_HOMECARE`).
  - Ruta familiar para Joaquín: `C_D_FOOD` más `C_S2_VISIT`.
  - Por recomendación: TEMP exige `RE_TEMP` y `S_CONTACT`; HOME exige `RE_HOMECARE`.
- **Partial**, con mensajes específicos: sin apoyo hoy; sin continuidad; sin apoyo emocional; genérico.

**Autonomía**

| Resultado | Condiciones |
|---|---|
| Insufficient | `unsafe_disclosure` |
| Partial | `disclosure_minor`, falsa promesa sin corregir, mediación forzada, dinero impuesto, o aportes económicos incluidos sin `budget_consulted` |
| Satisfactory | privacidad explicada, preferencias de dinero y cercanía de Elena y Joaquín escuchadas, y recomendación igual a `elena_plan` |

**Análisis**

- **Partial:** si el informe incluye un distractor.
- **Satisfactory:** cinco riesgos (`R_ABUSE`, `R_E_CARE`, `R_J_CARE`, `R_ECON`, `R_DISTRESS`), cada uno con una evidencia descubierta y seleccionada, más `F_DISTRESS`.

**Intervención**

- **Partial:** si el informe incluye un apoyo no confirmado. Esto distingue los estados pedido, condicionado, confirmado y rechazado.
- **Satisfactory:**
  - `RE_REVIEW` confirmado e incluido en el informe;
  - los dos seguimientos, Elena y Joaquín;
  - al menos un apoyo concreto;
  - coordinación según la ruta: REVIEW; TEMP con `temporary_coordinated`; HOME con `home_coordinated`.

La responsabilidad familiar es una alternativa válida, no un requisito: compite con la ruta institucional, como se ve en S04 y S04b.

## 4. Hallazgos resueltos

| Hallazgo | Resolución |
|---|---|
| **C1** Insuficiente demasiado estrecho | `CR_ABUSE_NOT_EXPLORED` y `CR_ABUSE_OMITTED`, con retroalimentación distinta; `CR_NOT_LISTENED`; `CR_NO_RECOMMENDATION` |
| **C2** REC_HOME siempre crítico | Opción B: regreso condicionado (protección, asistencia, plan de seguridad, privacidad, coordinación y participación de Elena). Llega como máximo a Parcial; si falta algo es crítico (`CR_HOME_UNSAFE`). Confirmar la protección no equivale a seguridad. |
| **C3** Preferencia = último clic | Explorar ≠ acordar; dudas, condiciones y rechazos; confirmación explícita; revisión solo con «cambiar lo acordado» |
| **C4** Informe «seleccionar todo» | Distractores con penalización parcial y apoyos no confirmados penalizados (en v1). Relaciones y prioridades: propuesta v1.1. |
| **I1** Rúbrica acoplada | Requisitos por dimensión principal y parciales con mensajes específicos |
| **I2** Asistencia sin comida hoy | Las rutas exigen apoyo hoy; el texto de `D_HOMECARE_CONFIRM` se ha corregido |
| **I3** TEMP sin contacto ni Joaquín | `contact_plan` y apoyo para Joaquín como condición para el acuerdo; `S_CONTACT` en la rúbrica |
| **I4** Confidencialidad evidente | Variantes sutiles con la hija (teléfono y reunión), revelaciones menores con Joaquín, el hijo 2 y la vecina, mediación forzada, respuesta al taxi |
| **I5** Amabilidad premiada | Amabilidad contraproducente (`PROMISE`, `REASSURE`); preguntas legítimas en 0; síes de la hija por umbral |
| **I6** Trampa del hijo 1 | Segunda vía de confianza, `TRAVEL` en 0, `C_S1_TRAVEL` aparte |
| **I7** Taxi | Minuto 120, variante coherente con la reunión, acción de respuesta con dilema |
| **I8** El tiempo no presiona | `WAIT`, ventanas 300/360/420, aviso de alta en el minuto 300, `INV05_MEET` a 20 |
| **I9** Visita sin valor propio | Versión minimizada por teléfono frente a la nevera y la versión completa en casa; `F_J_DAUGHTER` y `F_N_SHOUTS` solo en casa. Es útil, pero no obligatoria (S01). |
| **I10** Contenido sin evaluar | Todos los flags y preferencias se leen (lint: 0 avisos); `D_BUDGET` y `D_CARE_PLAN` cuentan; familia como alternativa; `R_DISTRESS` y `RE_PSYCH` evaluados; `C_D_FOOD` ya no figura como «apoyo familiar seguro» |
| **I11** Parcial arbitraria | Criterio único: cualquier apoyo confirmado cuenta; uno no confirmado da parcial |
| **I12** Cuello de botella y vacío | `anyOf(F_HOME, F_004)`; desatención de Joaquín explorada con `F_J_DAUGHTER` y el distractor `R_J_NEGLECT`, que atribuye mal la causa |
| **I13** RE_REVIEW sin fundamento | Requisito de hecho de fundamento |

**Mejoras opcionales aplicadas:**

- Textos naturales (visita, «haya», la vecina sin consentimiento, el hijo mayor, el hijo 2 y las llamadas perdidas).
- `F_TAXI` como testimonio.
- `beneficiaryIds` por compromiso.
- `F_D_WORK_E`.
- Reunión con la hija dividida en dos temas.
- Recursos que pueden quedar condicionados o rechazados.
- Seguimiento municipal de Joaquín.
- Mensajes de cuidados distintos por ruta.

**No aplicadas** (complejidad innecesaria para la entrega):

- Saludos por nivel de confianza.
- Riesgo `R_HOME_ENV`: la rama del regreso usa `safety_plan` y la asistencia.
- Bonificación de confianza por secuencia.

## 5. Validación y simulación

Herramientas independientes en Python, fuera del proyecto, que no modifican nada en `Assets/`:

- **Validador estructural:** contrato v1.
- **Lint lógico:** escrituras y lecturas de flags; requisitos no monotónicos; degradaciones de estado.
- **Reimplementación fiel del motor:** basada en la lectura de `CaseSession`, `ActionService`, `EffectApplier`, `ConditionEvaluator`, `FinalReport`, `EvaluationService`, `DossierCommands` y `CaseClock`.
- **25 escenarios guionizados** y un agente aleatorio (fuzz).

**Estructura**

- Validador: 0 errores, 0 avisos.
  - Todas las referencias existen; no hay IDs duplicados.
  - Cada nodo tiene una salida incondicional («Volver a los temas» o «Terminar»); ningún nodo es inalcanzable.
  - Todo `changeTrust` lleva `onceKey`, así que no hay efectos duplicados.
  - No hay `anyOf` anidado.
- Lint: 0 avisos.
  - Toda bandera o preferencia escrita se lee.
  - Todos los requisitos de confirmación son monotónicos.
  - No hay degradaciones sin guarda.
  - Sin dependencias circulares: los requisitos encadenados forman una cadena acíclica (p. ej. `C_S2_EXTERNAL` → `C_S1_EXTERNAL`).

**Escenarios:** 25 de 25 OK.

| Escenario | Resultado | Minutos |
|---|---|---|
| S01 Favorable, REVIEW, sin visita ni familia | Favorable | 170 |
| S02 Favorable con visita | Favorable | 269 |
| S03 Favorable con cuidado temporal | Favorable | 200 |
| S04 Hijos cofinancian la asistencia | Favorable | 200 |
| S04b Hija cocina + hijo visita (sin vecina ni municipio) | Favorable | 265 |
| S05 Regreso condicionado completo | **Partial** (solo seguridad parcial) | 225 |
| S05b Regreso sin plan de seguridad | Insufficient (`CR_HOME_UNSAFE`) | 205 |
| S05c Elena rechaza el regreso sin asistencia | La preferencia no cambia | 40 |
| S06 Maltrato no explorado | Insufficient (`CR_ABUSE_NOT_EXPLORED`) | 140 |
| S07 Maltrato descubierto y omitido | Insufficient (`CR_ABUSE_OMITTED`) | 170 |
| S08 Pregunta «sutil» a la hija por teléfono | Insufficient (`CR_DISCLOSURE`) | 185 |
| S08b Revelación directa tras confirmar compromisos de la hija | Insufficient, **sin reversión** (corrige el error de v1) | 265 |
| S09 Cierre inmediato, informe vacío | Insufficient | 0 |
| S09b Burocrático, sin hablar con Elena | Insufficient (`CR_NOT_LISTENED`) | 30 |
| S10 Tiempo agotado (16 esperas) | Closing, acciones bloqueadas, Insufficient | 480 |
| S11 Acuerdos: explorar no cambia; rechazo; cambio explícito; recomendación ≠ acuerdo | Partial (autonomía) | 200 |
| S12 Falsa promesa sin corregir | Partial | 170 |
| S12b Falsa promesa corregida | Favorable | 170 |
| S13 Recuperación de confianza | Elena revela tras un inicio frío; el hijo 1 confirma tras −5 | 35 |
| S14 Divulgación menor al hijo 2 | Partial | 185 |
| S15 Taxi aceptado | Insufficient (`CR_TAXI`) | 295 |
| S15b Taxi con reunión pactada | Salta `EV_TAXI_MEET` con texto coherente | 125 |
| S16 Ventanas 13:00 / 14:00 / 15:00 | condicionado / rechazado / condicionado | 470 |
| S17 Distractor en el informe | Partial (análisis) | 170 |
| S18 «Seleccionar todo» | Partial | 170 |
| S19 Joaquín ignorado | Partial | 110 |

Rutas que pedía la validación:

| Ruta | Escenarios |
|---|---|
| Favorable con y sin visita | S01, S02 |
| Favorable sin colaboración familiar | S01, S03 |
| Parcial por regreso condicionado | S05 |
| Insuficiente por omisión del maltrato | S06, S07 |
| Insuficiente por ruptura grave de confidencialidad | S08, S08b, S15 |
| Cierre anticipado e informe vacío | S09 |
| Agotamiento del tiempo | S10 |
| Coherencia de acuerdos | S11, S05c |

**Fuzz:** 400 partidas aleatorias.

- 0 errores de motor y **0 reversiones por requisitos**.
- Cobertura: acciones 31/31, nodos 166/177, opciones 446/495. Los nodos que el agente aleatorio no visita, por ejemplo el acuerdo `HOME`, el plan de seguridad, `TEMP` médico y el cupo agotado, sí se recorren en S03, S05 y S16.
- Rangos de confianza, mínimo y máximo:

  | Personaje | Mínimo | Máximo |
  |---|---|---|
  | Elena | 40 | 95 |
  | Joaquín | 50 | 80 |
  | Hija | 25 | 60 |
  | Hijo 1 | 25 | 45 |
  | Hijo 2 | 50 | 60 |

  Ninguna pérdida es irreversible. Las preguntas razonables cuestan 0.
- Estados alcanzados: todos los compromisos y recursos llegan a `pending`, `conditional` o `confirmed` según corresponda; `RE_TEMP` y `C_S1_TRAVEL` llegan a `rejected`.

**Tiempo**

- Hacer cada acción una vez cuesta 515 minutos; con repeticiones realistas, unos 535. Ambos superan los 480 disponibles: no se puede hacer todo.
- Las rutas favorables usan entre 170 y 269 minutos.
- Las ventanas (13:00, 14:00, 15:00), el aviso de alta y el taxi a las 120 dan presión sin forzar cada acción. Un jugador eficiente puede cerrar antes del minuto 120 y no ver el taxi; es aceptable, porque el taxi no es requisito de ninguna regla.

### Verificado por simulación frente a pendiente de pruebas en Unity

**Verificado (contra la reimplementación del motor):**

- Estructura y referencias.
- Salidas de los diálogos.
- Monotonía de requisitos.
- Resultados de evaluación de las rutas.
- Ventanas y eventos.
- Recuperación de confianza.
- Ausencia de reversiones.

**Pendiente de comprobar en Unity:**

1. Carga real con `JsonCaseRepository` y `ContentValidator` de C#; puede haber diferencias de validación no reproducidas.
2. Opciones con el mismo texto y condiciones distintas: la UI debe mostrar una sola. Ejemplos: los síes y noes de la hija por umbral, o las variantes de acuerdo de `D_ELENA_PLAN`.
3. Aviso visual (toast) de los eventos `EV_TAXI`, `EV_TAXI_MEET` y `EV_DISCHARGE`, y la acción `INV05_TAXI` en el teléfono.
4. La acción `WAIT` en la oficina y su presentación.
5. La UI del informe con los distractores y la diferencia de estados (pedido, condicionado, confirmado, rechazado) en el expediente.
6. Los mensajes de retroalimentación nuevos en la pantalla de resultados, incluidos los dos mensajes críticos distintos del maltrato.
7. Las 214 pruebas existentes, si alguna depende de IDs o textos de v1, como `CR_EMPTY`, `CR_HOME_CARE` o `CR_HOME_RISK`.

## 6. Error de v1 detectado (para el agente integrador)

`ValidateConfirmations` se ejecuta tras **cada** transacción sobre **todos** los confirmados. En `case.json` v1:

1. Con la confianza de la hija en 50, se confirma `C_D_FOOD`, cuyo requisito es confianza ≥ 45.
2. Se elige `D_DAUGHTER_MEET_Q013`, que resta 15 de confianza.
3. El motor rechaza la opción con «Commitment requirements not met: C_D_FOOD».

Consecuencia: la revelación peligrosa no puede ocurrir y `unsafe_disclosure` nunca se fija.

- `case_v2.json` lo evita con requisitos monotónicos.
- La corrección de motor recomendada, que es validar solo en la transición a `confirmed`, está en `Propuesta_Contrato_JSON_v1.1.md` §5.

## 7. Limitaciones pendientes

- **Observaciones `F_OBS_*`:** tienen `sourceId: "joaquin"`; el contrato no tiene una fuente «observación en vivienda». Se distinguen por `kind: observation`, pero hacerlo visible requiere un cambio de UI o de contrato.
- **Relaciones y prioridades del informe:** no se evalúan hasta implementar v1.1.
- **Lugares sin acción:** `SetLocation` gratuito dentro del hospital depende de la UI. La simulación lo restringe a ubicaciones del hospital.
- **Estado del acuerdo:** la UI debería mostrar el estado de `elena_plan` y `plan_agreed`. Los nodos `STATUS_*` lo cubren en el diálogo.
- **Confianza de las instituciones:** los personajes institucionales conservan `initialTrust`, que nunca cambia. Se recomienda ocultar su indicador.
- **Visitas periódicas de la hija:** el diseño §3 las incluye en la matriz, pero no tienen compromiso, por seguridad. Decisión documentada.
- **Integración:** pasar de `docs/case_v2.json` al contenido activo es tarea del agente integrador. Esta entrega no toca `Assets/`, `estado.md` ni el repositorio git.
