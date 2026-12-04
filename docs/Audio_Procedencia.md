# Procedencia y licencias de audio

| Archivo (`Assets/_Game/Resources/Audio`) | Origen | Autor | Licencia |
|---|---|---|---|
| `step_1.ogg` … `step_4.ogg` | Kenney «Impact Sounds» 1.0 (`footstep_carpet_000` … `footstep_carpet_003`), https://kenney.nl/assets/impact-sounds | Kenney Vleugels (kenney.nl) | CC0 1.0 (dominio público) |
| `doc_open.ogg` | Kenney «RPG Audio» (`bookOpen.ogg`), https://kenney.nl/assets/rpg-audio | Kenney Vleugels (kenney.nl) | CC0 1.0 |
| `doc_close.ogg` | Kenney «RPG Audio» (`bookClose.ogg`) | Kenney Vleugels (kenney.nl) | CC0 1.0 |
| `amb_hospital.wav`, `amb_home.wav`, `ui_click.wav`, `ui_confirm.wav`, `notify.wav`, `event.wav`, `phone_ring.wav`, `phone_pickup.wav`, `interact.wav`, `transition.wav` | Generados proceduralmente con `tools/generate_audio.py` | Proyecto (obra original) | Sin terceros; sin atribución necesaria |

- Descarga de los paquetes: 2026-12-03, con autorización expresa del usuario. Los textos de licencia originales están en `docs/Licencia_Kenney_*.txt`.
- CC0: libre uso comercial y redistribución sin atribución; se acredita igualmente a Kenney por cortesía.
- Los pasos y la apertura/cierre del expediente sustituyen a las versiones procedurales aprobadas como «golpes de martillo» y «relincho» en QA manual. No se regeneraron el resto de sonidos (ambientes y botones aprobados).
- Sin música ni voces.

## Narrativa v3 (añadidos)

| Archivo | Origen | Licencia |
|---|---|---|
| `blip_1.wav` … `blip_3.wav`, `phone_ringback.wav`, `phone_connect.wav`, `phone_hangup.wav`, `notify_progress.wav` | Generados proceduralmente con `tools/generate_audio_v3.py` (síntesis aditiva + ruido filtrado; sin muestras ni voces de terceros) | Obra original del proyecto; sin atribución necesaria |

- Los blips usan tres tonos base; el tono por personaje se obtiene con `AudioSource.pitch` en tiempo de ejecución.
