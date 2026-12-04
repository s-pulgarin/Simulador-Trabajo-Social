# Adaptación de tests a Narrativa v3

## Alcance y decisiones

- Solo se modificaron C# de `Assets/_Game/Tests` y este informe. No se modificó producción, narrativa,
  `case.json`, escenas, prefabs, `.meta` ni ensamblados.
- `Choose`/`Topic` resuelven IDs originales desde opciones visibles de `DialogueService.GetView`.
  El planificador prueba primero rutas sin efectos intermedios y después rutas con efectos. Cada paso real
  se replanifica y se ejecuta mediante `SelectChoiceCommand`.
- La planificación usa sesiones aisladas y el motor real. Un envoltorio de test accede por reflexión a
  `CaseSession.state` y `CaseState.Clone`; no modifica la sesión viva ni requiere `InternalsVisibleTo`.
  Si cambian esos miembros, falla con diagnóstico de infraestructura de test.
- `Talk` y `ContinueTopic` solo reabren después de una ruta a `auto=FIN` y si una simulación de
  `EndDialogueCommand` + `PerformActionCommand` permite alcanzar el tema solicitado. Esto comprueba coste,
  condiciones, repetibilidad, ubicación y estado. `Topic` solo no reabre: falla con `CONTENIDO` en AutoClose.
- `ReopenedMinutes` registra únicamente los costes de estas reaperturas. REVIEW, visita y llamada a Joaquín
  suman ese coste explícitamente, con comentario en cada aserción modificada. Los objetivos temporales
  absolutos y expectativas de eventos se conservan. Si una llamada adicional de 15 minutos desalineó el
  reloj, `AdvanceWithDoctorTo` usa `AdvanceTo` con acciones reales para llegar exactamente al objetivo.
- La unión `sourceChoices` no distingue ramas alternativas. Se congeló la cobertura por rama para las
  131 opciones ambiguas (308 entradas) desde `docs/Narrativa_v3/Datos/dialogos_v3.json`. El destino original
  debe corresponder a la primera rama elegible, además de estar en la unión. Un ID v3 visible se respeta
  directamente. Así no se sustituye una confirmación por una negativa, ni Q012 por Q003 de Joaquín.
- La prueba de repetición admite la retirada de temas de v3 y exige rechazo transaccional o repetición
  sin efectos, conservando las comprobaciones de hechos, confianza, acuerdos y claves once.
- PlayMode conserva clics y verificaciones de respuesta/scroll; espera la escritura del texto y usa
  `Continuar` en AutoClose. Las esperas de diálogo tienen hasta 60 segundos; las demás mantienen 5.
- Los helpers y la tabla de ramas tienen copias iguales en los dos ensamblados de tests para evitar
  cambiar `.asmdef`. No hay dependencia de PlayMode sobre el ensamblado exclusivo de Editor.

## Archivos

Modificados en `Tests/EditMode/RealCase`: `RealCasePlayer.cs`, `RealCaseRoutes.cs`,
`RealCaseStateTests.cs`, `RealCasePlaythroughTests.cs`, `RealCaseReachabilityTests.cs`,
`RealCaseValidationTests.cs`.

Modificados en `Tests/PlayMode`: `PlayModeDriver.cs`, `PhysicalInteractionTests.cs`,
`RealSceneJourneyTests.cs`.

Nuevos en `Tests/EditMode/RealCase`: `NarrativaV3ContentTests.cs`, `NarrativaV3SourceCoverage.cs`,
`V3TestNavigation.cs`, `V3BranchSourceCoverage.cs`. Los dos últimos también existen en `Tests/PlayMode`.

`QaCorrectionsFixtureTests.cs` y `RealCaseTimeTests.cs` usan la adaptación a través de `RealCasePlayer`;
no se cambiaron sus fixtures ni expectativas.

## Comprobaciones realizadas

Inspección de tipos/APIs y datos, sin compilar ni ejecutar Unity:

- 22 diálogos, 323 nodos, 905 opciones; actualizados los recuentos antiguos de nodos/opciones.
- Los 169 IDs de `sourceCoverage`, incluidos los especiales DISCLOSE, aparecen en `sourceChoices`.
- Todos los nodos son alcanzables estructuralmente desde entry/reentry ignorando condiciones.
- Ningún nodo vacío sin FIN; ningún texto base duplicado en el mismo nodo.
- Los guards presentes son conocidos. El orden de destinos de ramas coincide entre autoría y `case.json`.
- Los nuevos tests cubren entradas, cobertura, alcanzabilidad, FIN, guards y textos, además de planificación
  sin mutación, selección directa v3, diagnóstico AutoClose y reapertura pagada para Q012 de Joaquín.
- `reentryNodeId` vacío es válido por contrato y reutiliza entry; no se exige un nodo de reentrada ficticio.

`ContentValidator` y sus aserciones de ausencia de errores siguen intactos. Estos controles estáticos no
certifican que la carga ni las suites pasen en Unity. Claude debe compilar y ejecutar EditMode y PlayMode.

## Discrepancias pendientes para Claude

Son incompatibilidades comprobables de las rutas heredadas con los datos; no resultados de ejecución.
Se mantienen las expectativas para no ocultarlas.

| Ruta/prueba | ID original | Diálogo / nodo | Síntoma y decisión |
| --- | --- | --- | --- |
| `RealCasePlaythroughTests.ReportAndAutonomyRegressions`, S12/S12b, después de `ReviewPlan` | `D_ELENA_Q001` | `D_ELENA / EL_AGAIN`; opción original en `EL_001` | El saludo inicial no es alcanzable desde reentry. Reabrir de nuevo no vuelve a entry. Se conserva la petición y falla con CONTENIDO; decidir una ruta pedagógicamente equivalente. |
| Misma ruta S12/S12b, siguiente tema | `D_ELENA_Q_DISCLOSE_T` | `D_ELENA / EL_037`, `EL_037_R02` hacia `EL_040` | `ReviewPlan` ya requiere `F_ABUSE`; esta rama exige `notAbuseKnown`. Retirar solo el saludo no resuelve la ruta. No se borra el hecho ni se omite la expectativa de falsa promesa Q030. |
| Misma ruta, falsa promesa | `D_ELENA_Q030` | `D_ELENA / EL_041`, `EL_042`, `EL_043` | Su efecto existe, pero esos nodos siguen a la revelación inicial. Revisar el orden del escenario o el acceso narrativo posterior, sin sustituir el efecto por uno artificial. |
| `RealSceneJourneyTests.DaughterMeetingTaxiDossierResultsAndRestart` y preparación extensa de `RealCaseReachabilityTests` para `INV05_TAXI` | Temas de `InterviewElena`/`ConsultJoaquin`, incluido `D_JOAQUIN_Q012` | `D_ELENA / BYE, EL_AGAIN`; `D_JOAQUIN / BYE, JO_100` | Las entrevistas adicionales pueden cruzar 120 antes de concertar la reunión o de `AdvanceWithDoctorTo(120)`. Se conserva el assert de minuto 130 y la variante `EV_TAXI_MEET`; verificar en Unity y resolver el orden temporal si falla. No se cambia silenciosamente a `EV_TAXI`. |

No se confirmó mediante ejecución ningún fallo adicional de motor o hecho globalmente inalcanzable.
Los fallos futuros del helper incluyen diálogo, nodo e ID original; un límite de 20000 estados se informa
como límite de búsqueda, no como prueba de que el contenido sea inalcanzable.
