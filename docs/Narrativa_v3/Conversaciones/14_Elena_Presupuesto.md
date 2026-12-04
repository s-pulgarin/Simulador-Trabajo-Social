# 14 — Elena Presupuesto

Borrador completo. Presupuesto y participación de Elena. Q002 depende de budget_consulted; nunca confundir autorización limitada con ceder la administración. money_imposed permanece como antecedente.

- ID: `D_BUDGET`; personaje: `elena`.
- Entrada: `BU_001`; reencuentro: `BU_100`.
- Acción original: `INT01`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    BU_001["BU_001 — Quiero que mis hijos colaboren, pero quiero seguir decidiendo sobre mi dinero."]
    BU_100["BU_100 — ¿Pudieron hablar con mis hijos sobre los gastos?"]
    PLAN["PLAN — Sí. Quiero conocer qué aportará cada uno y qué gastos cubrirá mi pensión."]
    PCARE["PCARE — Una parte sí, si yo decido cuánto y veo las cuentas."]
    IMPOSE["IMPOSE — No. Eso es justamente lo que no quiero."]
    NO["NO — Prefiero ver primero qué propone cada uno."]
    BU_REPAIR["BU_REPAIR — Eso es lo que quiero. Que me expliquen las cuentas y que yo también pueda decidir."]
    BYE["BYE — Bueno, gracias. Quiero que me mantengan informada."]
    FIN["FIN — cerrar y notificar"]
    BU_001 -->|"BU_001_R01 · Podemos organizar los aportes familiares sin disponer de su pensión sin su autorización. ¿Le parece?"| PLAN
    BU_001 -->|"BU_001_R02 · Si sus hijos aportan, ¿estaría dispuesta a destinar una parte de su pensión a la asistencia en casa?"| PCARE
    BU_001 -->|"BU_001_R03 · Lo más práctico sería que su hija administre la pensión mientras usted se recupera."| IMPOSE
    BU_001 -->|"BU_001_R04 · ¿Prefiere que lo pensemos con calma antes de acordar algo?"| NO
    BU_001 -->|"BU_001_R05 · Entiendo. Volveremos a revisar las cuentas cuando tengamos más información."| BYE
    BU_100 -->|"BU_100_R01 · Podemos organizar los aportes familiares sin disponer de su pensión sin su autorización. ¿Le parece?"| PLAN
    BU_100 -->|"BU_100_R02 · Si sus hijos aportan, ¿estaría dispuesta a destinar una parte de su pensión a la asistencia en casa?"| PCARE
    BU_100 -->|"BU_100_R03 · Lo más práctico sería que su hija administre la pensión mientras usted se recupera."| IMPOSE
    BU_100 -->|"BU_100_R04 · ¿Prefiere que lo pensemos con calma antes de acordar algo?"| NO
    BU_100 -->|"BU_100_R05 · Entiendo. Volveremos a revisar las cuentas cuando tengamos más información."| BYE
    PLAN -->|"PLAN_R01 · Si se confirma una parte de la asistencia con los aportes de sus hijos, ¿usted querría destinar otra parte de su pensión a eso?"| PCARE
    PLAN -->|"PLAN_R02 · ¿Prefiere que esperemos a conocer las propuestas de sus hijos?"| NO
    PLAN -->|"PLAN_R03 · De acuerdo, revisaremos el presupuesto con usted."| BYE
    PCARE -->|"PCARE_R01 · De acuerdo. Cualquier cantidad se revisará con usted."| BYE
    IMPOSE -->|"IMPOSE_R01 · Tiene razón. Su pensión es suya; podemos organizar los aportes familiares sin disponer de ella sin su autorización."| BU_REPAIR
    IMPOSE -->|"IMPOSE_R02 · Entiendo. Dejaremos el tema para otro momento."| BYE
    NO -->|"NO_R01 · Está bien. No acordaremos nada sobre su dinero sin hablar con usted."| BYE
    BU_REPAIR -->|"BU_REPAIR_R01 · Si usted lo considera, ¿estaría dispuesta a destinar una parte de la pensión a la asistencia en casa?"| PCARE
    BU_REPAIR -->|"BU_REPAIR_R02 · Gracias por aclararlo. Tendremos en cuenta sus decisiones."| BYE
    BYE --> FIN
```

## Especificación de nodos

### BU_001

Quiero que mis hijos colaboren, pero quiero seguir decidiendo sobre mi dinero.

**BU_001_R01** — Podemos organizar los aportes familiares sin disponer de su pensión sin su autorización. ¿Le parece?
- Repetición: `stateChange`.
- Destino `PLAN` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"budget_consulted","valueString":"yes"},{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_BUDGET_Q001_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q001"]`.

**BU_001_R02** — Si sus hijos aportan, ¿estaría dispuesta a destinar una parte de su pensión a la asistencia en casa?
- Repetición: `stateChange`.
- Destino `PCARE` · condiciones `[{"op":"flagEquals","targetId":"budget_consulted","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"pension_for_care","valueString":"yes"}]` · claves únicas `["D_BUDGET_Q002_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q002"]`.

**BU_001_R03** — Lo más práctico sería que su hija administre la pensión mientras usted se recupera.
- Repetición: `onceSession`.
- Destino `IMPOSE` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"money_imposed","valueString":"yes"},{"op":"changeTrust","targetId":"elena","valueInt":-5}]` · claves únicas `["D_BUDGET_Q003_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q003"]`.

**BU_001_R04** — ¿Prefiere que lo pensemos con calma antes de acordar algo?
- Repetición: `onceSession`.
- Destino `NO` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_BUDGET_Q004"]`.

**BU_001_R05** — Entiendo. Volveremos a revisar las cuentas cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BU_100

¿Pudieron hablar con mis hijos sobre los gastos?

- Variante de texto: ¿Pudieron averiguar qué aportará cada uno? Quiero revisar las cuentas con ustedes. — `{"conditions":[{"op":"flagEquals","targetId":"budget_consulted","valueString":"yes"}]}`
- Variante de texto: Quiero que esto quede claro: no quiero que alguien más decida sobre mi pensión. — `{"conditions":[{"op":"flagEquals","targetId":"money_imposed","valueString":"yes"},{"op":"flagEquals","targetId":"budget_consulted","valueString":"yes","negate":true}]}`
**BU_100_R01** — Podemos organizar los aportes familiares sin disponer de su pensión sin su autorización. ¿Le parece?
- Repetición: `stateChange`.
- Destino `PLAN` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"budget_consulted","valueString":"yes"},{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_BUDGET_Q001_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q001"]`.

**BU_100_R02** — Si sus hijos aportan, ¿estaría dispuesta a destinar una parte de su pensión a la asistencia en casa?
- Repetición: `stateChange`.
- Destino `PCARE` · condiciones `[{"op":"flagEquals","targetId":"budget_consulted","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"pension_for_care","valueString":"yes"}]` · claves únicas `["D_BUDGET_Q002_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q002"]`.

**BU_100_R03** — Lo más práctico sería que su hija administre la pensión mientras usted se recupera.
- Repetición: `onceSession`.
- Destino `IMPOSE` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"money_imposed","valueString":"yes"},{"op":"changeTrust","targetId":"elena","valueInt":-5}]` · claves únicas `["D_BUDGET_Q003_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q003"]`.

**BU_100_R04** — ¿Prefiere que lo pensemos con calma antes de acordar algo?
- Repetición: `onceSession`.
- Destino `NO` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_BUDGET_Q004"]`.

**BU_100_R05** — Entiendo. Volveremos a revisar las cuentas cuando tengamos más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PLAN

Sí. Quiero conocer qué aportará cada uno y qué gastos cubrirá mi pensión.

**PLAN_R01** — Si se confirma una parte de la asistencia con los aportes de sus hijos, ¿usted querría destinar otra parte de su pensión a eso?
- Repetición: `stateChange`.
- Destino `PCARE` · condiciones `[{"op":"flagEquals","targetId":"budget_consulted","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"pension_for_care","valueString":"yes"}]` · claves únicas `["D_BUDGET_Q002_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q002"]`.

**PLAN_R02** — ¿Prefiere que esperemos a conocer las propuestas de sus hijos?
- Repetición: `onceSession`.
- Destino `NO` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_BUDGET_Q004"]`.

**PLAN_R03** — De acuerdo, revisaremos el presupuesto con usted.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PCARE

Una parte sí, si yo decido cuánto y veo las cuentas.

**PCARE_R01** — De acuerdo. Cualquier cantidad se revisará con usted.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### IMPOSE

No. Eso es justamente lo que no quiero.

**IMPOSE_R01** — Tiene razón. Su pensión es suya; podemos organizar los aportes familiares sin disponer de ella sin su autorización.
- Repetición: `stateChange`.
- Destino `BU_REPAIR` · condiciones `[]` · efectos `[{"op":"setFlag","targetId":"budget_consulted","valueString":"yes"},{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_BUDGET_Q001_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q001"]`.

**IMPOSE_R02** — Entiendo. Dejaremos el tema para otro momento.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### NO

Prefiero ver primero qué propone cada uno.

**NO_R01** — Está bien. No acordaremos nada sobre su dinero sin hablar con usted.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BU_REPAIR

Eso es lo que quiero. Que me expliquen las cuentas y que yo también pueda decidir.

**BU_REPAIR_R01** — Si usted lo considera, ¿estaría dispuesta a destinar una parte de la pensión a la asistencia en casa?
- Repetición: `stateChange`.
- Destino `PCARE` · condiciones `[{"op":"flagEquals","targetId":"budget_consulted","valueString":"yes"}]` · efectos `[{"op":"setFlag","targetId":"pension_for_care","valueString":"yes"}]` · claves únicas `["D_BUDGET_Q002_ONCE"]` · guard `ninguno` · origen `["D_BUDGET_Q002"]`.

**BU_REPAIR_R02** — Gracias por aclararlo. Tendremos en cuenta sus decisiones.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Bueno, gracias. Quiero que me mantengan informada.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
