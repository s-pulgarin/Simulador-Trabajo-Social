# Integración de la Narrativa v3 (motor, contenido y experiencia)

Fuente de autoría: `docs/Narrativa_v3/` (no modificada). Contenido ejecutable: `Assets/_Game/Content/Case01/case.json`, generado con `python tools/import_narrativa_v3.py` (solo sustituye `dialogues`; el resto del caso no se toca).

## 1. Contenido integrado
- 22 conversaciones, 323 nodos, 905 opciones, 1098 ramas (los textos, destinos, condiciones, efectos, `onceKeys`, variantes y `sourceChoices` son los del JSON de autoría, sin reescritura).
- Cobertura: las 152 opciones originales con efectos o condiciones aparecen en algún `sourceChoices` (comprobado por script y por `NarrativaV3ContentTests`).
- Estructura: sin nodos huérfanos ni callejones sin salida; todo destino existe.

## 2. Motor (adaptaciones)
El esquema legacy (`nextNodeId`, `endDialogue`, `onceKey`) se conserva para fixtures; un diálogo que tiene ramas usa la lógica nueva (`DialogueBranches`, `DialogueGuards`).
- Entrada: reencuentro (`reentryNodeId`) si el diálogo ya se inició antes; contadores de entrevistas por diálogo.
- Opción visible = filtro de repetición + al menos una rama elegible (condiciones y guard). Se ejecuta la **primera rama elegible**; efectos una vez por ejecución; si todas las `onceKeys` de la rama ya estaban aplicadas, los efectos no se repiten pero la navegación sí.
- Repetición: `always` nunca se oculta; `onceSession` se oculta en la entrevista y entre entrevistas si no cambió la **firma de elegibilidad** (índice de la primera rama elegible + bits de elegibilidad de cada rama); `stateChange` puede repetirse también dentro de la entrevista si cambió la firma. El tiempo y la confianza solo cuentan a través de las condiciones de rama, así no se «cultiva» confianza repitiendo preguntas.
- Texto variable (nodo y opción): primera variante cuyo conjunto de condiciones se cumple, evaluada tras los efectos de la transición.
- `auto: FIN`: el interlocutor se despide y la presentación emite `EndDialogueCommand` al continuar (`AutoClose`). Un nodo sin opciones visibles nunca bloquea al jugador.
- Guards (decisiones explícitas, ajustables en `DialogueGuards`):
  - `destinationNotVisitedEver/Session`: historial de nodos de la partida / de la entrevista.
  - `notAbuseKnown`: sin `F_ABUSE`.
  - `priorElenaTrustLoss`: una decisión anterior bajó la confianza de Elena (`TrustLossCharacters`).
  - `initialElenaTopicsPending/Complete`: los cinco asuntos iniciales de Elena son los nodos `EL_010, EL_020, EL_030, EL_050, EL_PRIV` (alguno / todos visitados alguna vez).
  - `earlyJoaquinVisit/notEarlyJoaquinVisit`: primera entrevista telefónica con Joaquín (permiso temprano conserva +5 de Q003) frente a las posteriores (Q012, sin aumento).
  - `joaquinAlreadyToldFear/NotToldFear`: se eligió `D_JOAQUIN/JO_003_R03` (historial de divulgación a Joaquín, no cualquier divulgación).
  - Guard desconocido → error de validación y de ejecución (no se ignora).
- Validación de contenido ampliada (destinos, reentrada, `auto`, `repeat`, guards, ids únicos).

## 3. Cambios respecto a la especificación y justificación
- La traducción de guards (arriba) es nuestra: el contrato pedía traducirlos explícitamente y no definía las listas.
- `Index` de opciones visibles empieza en 0; `IsReentry` marca toda la entrevista de reencuentro.
- Datos de acciones en `case.json` (no narrativos): `channel` (`call`/`message`/`meeting`), `description` de `WAIT` (el título ya no duplica «30 min»; el coste real se muestra en el chip), y las acciones de la vivienda sin condición de acceso (observaciones y regreso) exigen `visit_permission = yes`.
- Pruebas de rutas del caso real: la narrativa v3 es un flujo ramificado sin menú de temas, por lo que algunas rutas antiguas se reordenaron (primero la revelación, luego las expectativas de Elena) o se omitió lo ya conocido (la visita a Joaquín no repite la salud ni las limitaciones comentadas por teléfono). Cada cambio está comentado en el código de la prueba y no debilita las aserciones funcionales (confirmaciones de compromisos, efectos de confianza −15 de la revelación, reglas críticas, resultados).

## 4. Experiencia
- Máquina de escribir (35 car./s, pausas en puntuación), opciones ocultas hasta terminar, tecla propia (Espacio/Intro) o clic que completa sin elegir, «armado» contra pulsaciones mantenidas, teclas numéricas solo con opciones visibles.
- Blips de texto suaves (3 clips, tono por personaje con `AudioSource.pitch`), cadencia 1 cada 2–3 caracteres con mínimo de 0,06 s, nada en espacios/signos, se detienen al completar/cerrar; volumen = efectos × 0,35.
- Llamadas: «Llamando a…», tono de llamada ≈3 s reales, sonido de conexión, conversación, desconexión; no suma tiempo simulado.
- Avisos de progreso al terminar la conversación (agrupados por categoría, escalonados, sonido discreto, sin revelar contenido ni valorar acierto). Observaciones físicas: «Nueva observación registrada» + contenido breve.
- Expediente: «Regresar al hospital» solo en la vivienda; «Ir a la vivienda» solo desde el hospital y si está autorizado; acciones desconocidas/bloqueadas ocultas.
- Respiración idle sutil de Elena (tumbada) y Joaquín (sentado), sin mover manos/pies/bastón/cabeza ni la raíz.

## 5. Audio nuevo (procedencia)
Todos generados proceduralmente con `tools/generate_audio_v3.py` (obra original, sin terceros): `blip_1..3`, `phone_ringback`, `phone_connect`, `phone_hangup`, `notify_progress`. Detalle en `docs/Audio_Procedencia.md`.

## 6. Verificación
Ver `estado.md` (resultados de EditMode/PlayMode y lista de comprobaciones visuales/auditivas pendientes de QA manual).
