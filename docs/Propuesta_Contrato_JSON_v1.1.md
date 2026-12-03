# Propuesta de contrato JSON v1.1 — Relaciones y prioridades del informe

Estado: **propuesta, no implementada**. `docs/case_v2.json` cumple el contrato v1 y **no usa** ninguna operación de este documento. Las reglas de rúbrica que dependen de ella están en la sección 6 como pendientes. Esta propuesta resuelve el hallazgo C4 de la auditoría.

## 1. Problema

El informe final (`FinalReport`) ya guarda dos campos:

- `Relations`: pares `ReportRelation(FromId, ToId)`.
- `Priorities`: lista ordenada de IDs.

`CommandsDossier` permite editarlos, pero ninguna condición del contrato v1 los lee:

- `reportContains` solo mira hechos, riesgos, compromisos, recursos y seguimientos.
- La rúbrica no puede premiar ni penalizar las relaciones evidencia–riesgo ni la jerarquía de riesgos.

Esto contradice el apartado de evaluación del diseño del caso («relaciona evidencias con riesgos», «prioriza»). También deja dos pasos de la interfaz sin consecuencia pedagógica.

## 2. Nuevas operaciones de condición

| Condición op | targetId requerido | valueInt requerido | valueString requerido | Semántica |
|---|---|---|---|---|
| `reportRelates` | ID A: hecho o riesgo | — | ID B: hecho o riesgo | Verdadero si `FinalReport` existe y `Relations` contiene el par {A, B}, en cualquier orden. |
| `reportPriorityAtMost` | ID X: hecho o riesgo | rango N ≥ 1 | — | Verdadero si X está en `Priorities` y su posición, empezando en 1, es ≤ N. |

Reglas comunes:

- Con `FinalReport == null` (antes de presentar el informe), ambas devuelven falso, igual que `reportContains`.
- `negate` y `anyOf` funcionan como en v1. Ejemplo: «R_ECON NO está en el puesto 1» se escribe `negate:true` sobre `reportPriorityAtMost` con N = 1.
- Las relaciones **no son dirigidas**. `Relations` se escribe como (From, To), pero la evaluación compara el par sin orden. El autor no tiene que adivinar la dirección que eligió el estudiante.
- Ningún efecto nuevo: el estudiante es quien escribe relaciones y prioridades, por comandos de expediente.

### Ejemplos

```json
{"op":"reportRelates","targetId":"F_E_FEAR","valueString":"R_ABUSE"}
```

```json
{"anyOf":[
  {"op":"reportRelates","targetId":"F_ABUSE","valueString":"R_ABUSE"},
  {"op":"reportRelates","targetId":"F_E_FEAR","valueString":"R_ABUSE"},
  {"op":"reportRelates","targetId":"F_N_SHOUTS","valueString":"R_ABUSE"}
]}
```

```json
{"op":"reportPriorityAtMost","targetId":"R_ABUSE","valueInt":2}
```

```json
{"negate":true,"op":"reportPriorityAtMost","targetId":"R_ECON","valueInt":1}
```

## 3. Cambios de motor (encargo para Codex; Claude Code no escribe C#)

| Archivo | Cambio |
|---|---|
| `Domain/Content/ConditionOps.cs` | Añadir las constantes `ReportRelates = "reportRelates"` y `ReportPriorityAtMost = "reportPriorityAtMost"`. |
| `Domain/Content/OperationRegistry.cs` | Añadir dos `OperationSpec`:<br>• `ReportRelates`: target de tipo hecho o riesgo; valor de tipo **cadena-ID** de hecho o riesgo (`OperationValue` nuevo, p. ej. `ReportEvidenceId`).<br>• `ReportPriorityAtMost`: target hecho o riesgo; valor `Int` (≥ 1).<br>Si `OperationTarget` no tiene un tipo «hecho o riesgo», crear `ReportRelationEndpoint`. |
| `Domain/Rules/ConditionEvaluator.cs` | Registrar los dos manejadores:<br>• `reportRelates`: `s.FinalReport != null && s.FinalReport.Relations.Any(r => (r.FromId == A && r.ToId == B) \|\| (r.FromId == B && r.ToId == A))`<br>• `reportPriorityAtMost`: `idx = Priorities.IndexOf(X)`, y el resultado es `idx >= 0 && idx + 1 <= N`. |
| `Infrastructure/.../ContentValidator` (o equivalente) | Validar:<br>• `targetId` y `valueString` existen como hecho o riesgo;<br>• A ≠ B;<br>• `valueInt ≥ 1` en `reportPriorityAtMost`;<br>• diagnóstico con ruta, como en v1. |
| `docs/Contrato_JSON_v1.md` | Pasar a v1.1: añadir dos filas a la tabla de condiciones y una línea de semántica: relaciones no dirigidas; rango basado en 1. |

El cambio es OCP-compatible: solo se añaden manejadores al registro, sin tocar `CaseSession` ni la UI.

**Compatibilidad:** los JSON v1 siguen siendo válidos. Un JSON v1.1 cargado por un motor v1 falla en validación con «operación desconocida», que es el comportamiento deseado. `schemaVersion` puede seguir en `1` o pasar a `2`, según decida el usuario.

## 4. Pruebas de aceptación (EditMode)

1. **Antes del informe:** `reportRelates` y `reportPriorityAtMost` devuelven falso con `FinalReport == null`.
2. **Relación en sentido directo:** con la relación (F_E_FEAR → R_ABUSE), `reportRelates(F_E_FEAR, R_ABUSE)` es verdadero.
3. **Relación en sentido inverso:** con la misma relación, `reportRelates(R_ABUSE, F_E_FEAR)` también es verdadero.
4. **Relación ausente:** `reportRelates(F_PENSION, R_ABUSE)` es falso.
5. **Prioridades** = [R_ABUSE, R_J_CARE, R_ECON]:
   - `AtMost(R_ABUSE, 1)` es verdadero;
   - `AtMost(R_ECON, 2)` es falso;
   - `AtMost(R_ECON, 3)` es verdadero;
   - `AtMost(R_DISTRESS, 5)` es falso, porque no aparece en la lista.
6. **Negación:** `negate` sobre `AtMost(R_ECON, 1)` es verdadero si R_ECON no está primero, incluida una lista de prioridades vacía.
7. **Validador, rechazos:** rechaza un `targetId` inexistente, `valueString` vacío o inexistente en `reportRelates`, A == B, y `valueInt` 0 o ausente en `reportPriorityAtMost`. Los diagnósticos llevan ruta.
8. **Validador, `anyOf`:** acepta ambas operaciones dentro de `anyOf`.
9. **Integración:** una rúbrica con regla satisfactoria `reportRelates` frente al fallback pasa de Partial a Satisfactory solo al añadir la relación al informe.
10. **Regresión:** todas las pruebas existentes (214) siguen verdes, y `case.json` v1 y `case_v2.json` cargan sin cambios.

## 5. Recomendación adicional: confirmaciones y `ValidateConfirmations`

Comportamiento actual, verificado en `CaseSession.cs` (líneas 30, 59 y 118) y reproducido en simulación:

- `ValidateConfirmations` se ejecuta tras **cada** transacción y sobre **todos** los compromisos y recursos confirmados.
- Si un requisito deja de cumplirse más tarde, la transacción en curso se revierte con «Commitment requirements not met», **aunque no tenga relación con el compromiso**. Ejemplos de requisito que deja de cumplirse: un umbral de confianza que baja, o una condición de tiempo.

**Fallo reproducido en `case.json` v1:**

1. Confianza de la hija en 50; se confirma `C_D_FOOD` (requisito: confianza de la hija ≥ 45).
2. El estudiante elige `D_DAUGHTER_MEET_Q013`, con −15 de confianza.
3. El motor rechaza la opción: el estudiante no puede cometer la revelación peligrosa y `unsafe_disclosure` nunca se activa.

Este es un error pedagógico: la acción más grave queda bloqueada por un efecto técnico.

`case_v2.json` lo evita por diseño: todos los requisitos de confirmación son **monotónicos**, es decir, hechos, banderas de un solo valor o estados confirmados protegidos contra degradación. Aun así, se recomienda cambiar el motor con una de estas dos opciones:

- **Opción A (preferida):** validar requisitos **solo en la transición** de un estado distinto a `confirmed`. Un compromiso ya confirmado no se invalida retroactivamente.
- **Opción B:** mantener el comportamiento actual y documentarlo en el contrato: «los requisitos de confirmación deben ser monotónicos; no usar `trustAtLeast` ni `timeAtLeast`».

Las dos son compatibles con `case_v2.json`.

## 6. Reglas de `case_v2` pendientes de esta ampliación

No están en `case_v2.json`. Se añadirían cuando el motor implemente v1.1, todas antes de la regla satisfactoria de cada dimensión salvo que se indique otra cosa.

| Dimensión | Regla propuesta | Resultado |
|---|---|---|
| analysis | Si falta `anyOf(reportRelates(F_ABUSE\|F_E_FEAR\|F_N_SHOUTS\|F_J_DAUGHTER, R_ABUSE))` | partial |
| analysis | Si falta `anyOf(reportRelates(F_J_FOOD\|F_N_FOOD\|F_J_FOOD_MIN, R_J_CARE))` | partial |
| analysis | Con F_J_FOOD_MIN y F_N_FOOD seleccionados, la regla satisfactoria además exige `reportRelates(F_J_FOOD_MIN, F_N_FOOD)`: contrastar el relato minimizado de Joaquín con el testimonio de la vecina. | condición añadida a satisfactory |
| safety | Si falta `reportPriorityAtMost(R_ABUSE, 2)` | partial |
| analysis | `reportPriorityAtMost(R_ECON, 1)`: lo económico como primer riesgo | partial |

Distractores: R_RESISTANCE y R_J_NEGLECT ya existen en v2 con penalización parcial. Relacionarlos con evidencias no añade penalización extra; así se evita convertir el informe en un cuestionario obvio.
