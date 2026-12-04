# 16 — Servicio Proteccion

Borrador completo. Derivación de protección por indicios, no prueba definitiva ni solución automática. La acción ya exige temor o maltrato conocido.

- ID: `D_PROTECTION`; personaje: `protection`.
- Entrada: `PR_001`; reencuentro: `PR_100`.
- Acción original: `INT04`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    PR_001["PR_001 — Servicio de protección, buenos días. ¿Con quién hablo?"]
    PR_CONTEXT["PR_CONTEXT — Gracias. Cuénteme qué situación necesita coordinar."]
    PR_100["PR_100 — Servicio de protección. Dígame, ¿hay alguna novedad de la situación que estamos valorando?"]
    REPORT["REPORT — Recibimos la solicitud y queda activada la valoración. Eso no significa que el riesgo esté resuelto ni garantiza su seguridad en casa."]
    ADVICE["ADVICE — Comuniquen el riesgo al equipo sanitario, explíquenle a ella qué se compartirá, no la confronten con su hija y no la dejen a solas con ella."]
    BYE["BYE — De acuerdo. Quedamos atentos a la coordinación con el equipo sanitario."]
    FIN["FIN — cerrar y notificar"]
    PR_001 -->|"PR_001_R01 · Buenos días. Soy de Trabajo Social del hospital. Quisiera consultar por una adulta mayor cuya salida estamos valorando."| PR_CONTEXT
    PR_CONTEXT -->|"PR_CONTEXT_R01 · Solicito una valoración de protección por indicios de maltrato a una adulta mayor. Compartiré la información mínima necesaria y coordinaré el seguimiento con el equipo."| REPORT
    PR_CONTEXT -->|"PR_CONTEXT_R02 · ¿Qué podemos hacer mientras se valora el riesgo?"| ADVICE
    PR_CONTEXT -->|"PR_CONTEXT_R03 · Gracias. Continuaremos coordinando con el equipo."| BYE
    PR_100 -->|"PR_100_R01 · Solicito una valoración de protección por indicios de maltrato a una adulta mayor. Compartiré la información mínima necesaria y coordinaré el seguimiento con el equipo."| REPORT
    PR_100 -->|"PR_100_R02 · ¿Qué podemos hacer mientras se valora el riesgo?"| ADVICE
    PR_100 -->|"PR_100_R03 · Gracias. Continuaremos coordinando con el equipo."| BYE
    REPORT -->|"REPORT_R01 · Mientras se realiza esa valoración, ¿qué medidas debemos tener en cuenta?"| ADVICE
    REPORT -->|"REPORT_R02 · Gracias. Lo comunicaré al equipo y coordinaré el seguimiento."| BYE
    ADVICE -->|"ADVICE_R01 · Quisiera entonces registrar una solicitud formal de valoración de protección."| REPORT
    ADVICE -->|"ADVICE_R02 · Entendido. Muchas gracias."| BYE
    BYE --> FIN
```

## Especificación de nodos

### PR_001

Servicio de protección, buenos días. ¿Con quién hablo?

**PR_001_R01** — Buenos días. Soy de Trabajo Social del hospital. Quisiera consultar por una adulta mayor cuya salida estamos valorando.
- Repetición: `onceSession`.
- Destino `PR_CONTEXT` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PR_CONTEXT

Gracias. Cuénteme qué situación necesita coordinar.

**PR_CONTEXT_R01** — Solicito una valoración de protección por indicios de maltrato a una adulta mayor. Compartiré la información mínima necesaria y coordinaré el seguimiento con el equipo.
- Repetición: `onceSession`.
- Destino `REPORT` · condiciones `[{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · claves únicas `["D_PROTECTION_Q001_ONCE"]` · guard `ninguno` · origen `["D_PROTECTION_Q001"]`.

**PR_CONTEXT_R02** — ¿Qué podemos hacer mientras se valora el riesgo?
- Repetición: `onceSession`.
- Destino `ADVICE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_PROTECTION_Q002"]`.

**PR_CONTEXT_R03** — Gracias. Continuaremos coordinando con el equipo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### PR_100

Servicio de protección. Dígame, ¿hay alguna novedad de la situación que estamos valorando?

- Variante de texto: Servicio de protección, buenos días. ¿Qué situación necesita coordinar? — `{"conditions":[{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed","negate":true}]}`
**PR_100_R01** — Solicito una valoración de protección por indicios de maltrato a una adulta mayor. Compartiré la información mínima necesaria y coordinaré el seguimiento con el equipo.
- Repetición: `onceSession`.
- Destino `REPORT` · condiciones `[{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · claves únicas `["D_PROTECTION_Q001_ONCE"]` · guard `ninguno` · origen `["D_PROTECTION_Q001"]`.

**PR_100_R02** — ¿Qué podemos hacer mientras se valora el riesgo?
- Repetición: `onceSession`.
- Destino `ADVICE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_PROTECTION_Q002"]`.

**PR_100_R03** — Gracias. Continuaremos coordinando con el equipo.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### REPORT

Recibimos la solicitud y queda activada la valoración. Eso no significa que el riesgo esté resuelto ni garantiza su seguridad en casa.

**REPORT_R01** — Mientras se realiza esa valoración, ¿qué medidas debemos tener en cuenta?
- Repetición: `onceSession`.
- Destino `ADVICE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_PROTECTION_Q002"]`.

**REPORT_R02** — Gracias. Lo comunicaré al equipo y coordinaré el seguimiento.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### ADVICE

Comuniquen el riesgo al equipo sanitario, explíquenle a ella qué se compartirá, no la confronten con su hija y no la dejen a solas con ella.

**ADVICE_R01** — Quisiera entonces registrar una solicitud formal de valoración de protección.
- Repetición: `onceSession`.
- Destino `REPORT` · condiciones `[{"op":"resourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed","negate":true}]` · efectos `[{"op":"setResourceStatus","targetId":"RE_PROTECTION","valueString":"confirmed"}]` · claves únicas `["D_PROTECTION_Q001_ONCE"]` · guard `ninguno` · origen `["D_PROTECTION_Q001"]`.

**ADVICE_R02** — Entendido. Muchas gracias.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

De acuerdo. Quedamos atentos a la coordinación con el equipo sanitario.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
