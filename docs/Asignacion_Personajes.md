# Asignación de personajes (Hodaart Low Poly Character Collection 3)

Decisión confirmada por el usuario (2026-12-03). Captura de referencia: `docs/Personajes_Hodaart.png`. Prefabs: `Assets/_Art/Imported/Hodaart/HodaartLowPolyCharacterCollection3/Prefabs/Character NN.prefab`.

| Personaje del caso | Modelo | Presencia física | Pose / nota visual |
|---|---|---|---|
| Elena | Character 09 | Hospital (habitación) | K3: sentada en cama, espalda inclinada, piernas extendidas y manos al regazo; pendiente de verificación visual |
| Joaquín | Character 08 | Vivienda (aún no se construye) | Sentado durante la entrevista domiciliaria; bastón cercano si hay modelo |
| Hija | Character 10 | Encuentro presencial | Apariencia cotidiana y neutral; no caracterizarla como antagonista |
| Hijo mayor | Character 03 | Ninguna (conversación telefónica) | Reservado para retrato de interfaz |
| Segundo hijo | Character 01 | Ninguna (conversación telefónica) | Reservado para retrato de interfaz |
| Vecina | Character 07 | Vivienda/entorno (según guion) | Pose natural de pie |
| Médico | Character 06 | Hospital (estación médica) | Material propio con bata blanca/uniforme sanitario; NO modificar el material compartido original (crear copia) |
| Recepcionista | Character 04 | Hospital (recepción, arte puro) | De pie tras el mostrador |

## Reglas
- K3: Elena alineada con el eje largo de la cama, pelvis 0.10 m sobre el colchón medido por geometría,
  muslos elevados 80°, rodillas 10°, espalda inclinada 12° y manos hacia el regazo.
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
