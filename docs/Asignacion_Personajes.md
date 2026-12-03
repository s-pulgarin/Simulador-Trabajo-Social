# Asignación de personajes (Hodaart Low Poly Character Collection 3)

Decisión confirmada por el usuario (2026-12-03). Captura de referencia: `docs/Personajes_Hodaart.png`. Prefabs: `Assets/_Art/Imported/Hodaart/HodaartLowPolyCharacterCollection3/Prefabs/Character NN.prefab`.

| Personaje del caso | Modelo | Presencia física | Pose / nota visual |
|---|---|---|---|
| Elena | Character 09 | Hospital (habitación) | M1: semirrecostada hacia los pies (+X), tronco 27.5° hacia cabecera oeste, manos al regazo, piernas extendidas; pendiente de verificación visual |
| Joaquín | Character 08 | Vivienda, sillón de sala | L2: sentado, columna erguida, manos al regazo, pies en suelo; bastón procedural cercano |
| Hija | Character 10 | Encuentro presencial | Apariencia cotidiana y neutral; no caracterizarla como antagonista |
| Hijo mayor | Character 03 | Ninguna (conversación telefónica) | Reservado para retrato de interfaz |
| Segundo hijo | Character 01 | Ninguna (conversación telefónica) | Reservado para retrato de interfaz |
| Vecina | Character 07 | Exterior de vivienda junto a entrada | L2: Idle muestreado, mirando al acceso; sin Animator en ejecución |
| Médico | Character 06 | Hospital (estación médica) | Material propio con bata blanca/uniforme sanitario; NO modificar el material compartido original (crear copia) |
| Recepcionista | Character 04 | Hospital (recepción, arte puro) | De pie tras el mostrador |

## Reglas
- L2 vivienda: Joaquín usa `seatId=joaquin_chair`; superficie del asiento medida por triángulos
  horizontales entre 0,30 y 0,60 m (estimación 0,43 m si faltan muestras).
  Pelvis a +0,06 m, muslos casi horizontales, rodillas ~90°, pies con radio de apoyo 0,04 m
  y manos al regazo mediante ajuste de brazos. Se registran alturas, ángulos y avisos de
  interpenetración. Frente hacia el comedor (+X); vecina hacia la entrada (-X), por faceTarget.
  Ambos parten de Idle muestreado y retiran Animator antes del ajuste; materiales originales.
  No aparece la hija ni otros personajes en Home. Pendiente revisión visual y tests en Unity.
- M1: Elena mira hacia +X, siguiendo el eje largo de la cama; espalda hacia la cabecera oeste.
  Tronco recostado 27.5°, apertura lateral de caderas de 8°, rodillas flexionadas unos 5.7°,
  pies relajados y cabeza inclinada 5°; brazos relajados con manos hacia el regazo.
  Pelvis objetivo +0.10 m sobre el colchón medido por geometría (tolerancia de ajuste 0.04 m).
  Se conservan las validaciones K6: cuerpo completo con margen de cama ≥0.02 m,
  cuerpo/pies ≥0.01 m sobre colchón y cabeza a ≥0.20 m de paredes.
  No se han medido valores reales en esta revisión: al regenerar se registran pelvis, pies,
  dedos, cabeza y bounds; se rechaza la pose si falla cualquier validación.
  Rig Humanoid (`animationType: 3`), huesos `mixamorig:*`; Animator retirado antes de aplicar pose.
  El compositor registra alturas de pelvis/cabeza y bounds, y exige margen de cabeza de 0.20 m a paredes.
  Médico y recepcionista de pie con Idle muestreado y brazos relajados, sin Animator en ejecución.
- Médico: copia recoloreada del atlas en `Assets/_Art/Textures/Characters/Character06_Doctor.png`
  y materiales propios. No se añade bata geométrica ni se modifica el atlas/importador original.
  Estas instrucciones describen la pose que genera K3; falta comprobarla visualmente en Unity.
- Sin T-pose: usar animaciones disponibles (Idle, etc.) o pose muestreada; poses apropiadas por situación.
- No añadir personajes interlocutores funcionales que no estén en el guion. La recepcionista es decorativa (sin anclaje ni diálogo).
- Los modelos sin presencia física (hijos) solo se conservan asignados para retratos de UI.
- La fuente única de la asignación en el proyecto es `Assets/_Art/Layouts/hospital_layout.json` (`characterIndex`) y este documento.
