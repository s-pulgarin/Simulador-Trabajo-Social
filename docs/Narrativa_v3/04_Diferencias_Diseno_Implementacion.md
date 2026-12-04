# Diferencias entre el diseño narrativo y la implementación

Qué cambia entre los diagramas de [`Conversaciones/`](Conversaciones/) (diseño de autoría) y lo que ejecuta el juego (`Assets/_Game/Content/Case01/case.json` + motor). Verificado el 2026-12-04.

## 1. El contenido es el mismo
Se comparó por script `Datos/dialogos_v3.json` con los diálogos de `case.json`: los **22 diálogos, 323 nodos, 905 opciones y 1098 ramas** coinciden en textos, variantes, destinos, condiciones, efectos, claves de «una sola vez» y guards. Solo difiere la serialización (el importador añade campos vacíos por defecto). Los diagramas, por tanto, describen fielmente las ramificaciones jugables.

## 2. Cómo leer los diagramas
- Cada flecha `-->|"ID · texto"|` es una opción del jugador; el texto es lo que se muestra.
- El nodo **`FIN — cerrar y notificar`** es una convención del diagrama (26 flechas en total): en el juego no existe como nodo, equivale a `auto: FIN` (el interlocutor se despide y la conversación se cierra). Por eso cada diagrama muestra un nodo más que la tabla del índice.
- Los diagramas **no muestran** condiciones, efectos, cambios de confianza ni claves de repetición; están en la sección «Especificación de nodos» de cada archivo, bajo el diagrama. Una flecha puede no ofrecerse en una partida concreta si su condición no se cumple.
- Las opciones `repeat` (`always`, `onceSession`, `stateChange`) pueden desaparecer o reaparecer según lo ya preguntado; el diagrama muestra todas.

## 3. Diferencias reales (decisiones de implementación)
| Tema | Diseño | Implementación |
|---|---|---|
| Guards | El contrato pedía traducirlos sin definir las listas | Traducción propia en `DialogueGuards` (ver [`../Narrativa_v3_Integracion.md`](../Narrativa_v3_Integracion.md) §2): p. ej. los «cinco asuntos iniciales de Elena» son `EL_010, EL_020, EL_030, EL_050, EL_PRIV`. Decisión nuestra, pendiente de validar. |
| Accesibilidad | «Todos los nodos alcanzables en el grafo sin condiciones» | Es cierto sin condiciones; en juego las condiciones, la confianza y los guards ocultan ramas. |
| Reencuentros (corrección QA3) | Los hubs de reentrada se recorren libremente | Una opción de navegación pura ya elegida **sigue ofrecida** si su destino tiene contenido pendiente, para no perder p. ej. `F_HOME` (necesario para llamar a Joaquín). Sin cultivo de confianza ni de hechos; el contenido no cambió. |
| Llamadas agotadas | No especificado | Una llamada sin asuntos pendientes se retira del expediente y se rechaza sin coste de tiempo; reaparece si cambia el estado. |
| Repetición | `repeat` por opción | Se evalúa con una «firma de elegibilidad»: repetir una pregunta no suma confianza. |
| Revelaciones intencionadas | — | `disclosure_minor`, `unsafe_disclosure` y `F_J_DAUGHTER` no son recuperables desde los hubs (son penalizaciones o revelaciones irreversibles a propósito). |
| Datos no narrativos | — | `case.json` añade `channel` (llamada/mensaje/reunión) a las acciones, descripción de `WAIT`, y las acciones de la vivienda exigen `visit_permission = yes`. |

## 4. Lo que no está validado
- Las seis primeras conversaciones parten de la revisión del autor; las otras 16 son borradores delegados. No se ha hecho validación pedagógica externa.
- La equivalencia funcional se respalda con pruebas (EditMode 735 y PlayMode 8, según [`estado.md`](../../estado.md); no se reejecutaron para esta publicación). Sigue pendiente una sesión de QA manual.
