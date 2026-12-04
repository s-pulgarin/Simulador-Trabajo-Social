# Simulador de Trabajo Social

**Videojuego serio en primera persona para practicar la intervención sociofamiliar en un caso de egreso hospitalario.**
Prototipo académico desarrollado en Unity 6000.6.11f1.

<p align="center">
  <img src="capturas_ui/01_menu_1920x1080.png" alt="Menú principal del Simulador de Trabajo Social" width="720">
</p>

> **Aviso:** este proyecto es un prototipo académico con un caso ficticio. No sustituye la formación, la supervisión ni el criterio profesional en Trabajo Social, ni debe usarse para tomar decisiones sobre personas reales.

---

## Descripción y concepto

La persona jugadora asume el rol de profesional de Trabajo Social en un hospital. Recibe una **interconsulta** del servicio de Medicina interna: Elena, de 76 años, tiene prevista el alta médica hoy, necesita apoyo para movilidad, alimentación y controles posteriores, y el hospital no ha logrado contactar a su familia. Debe realizar una valoración sociofamiliar e identificar las condiciones de cuidado y apoyo para su regreso al domicilio.

Durante una jornada simulada de 480 minutos (desde las 08:00) puede entrevistar a Elena y a su familia, llamar por teléfono, consultar documentos físicos, hacer una visita domiciliaria opcional, ordenar lo que ha averiguado y presentar un **informe final** que se evalúa según una rúbrica declarativa del caso.

El juego es **individual, sin conexión y sin IA en tiempo de ejecución**: todo el contenido del caso vive en datos (JSON) interpretados por un motor propio.

## Objetivos del proyecto

- Ofrecer un entorno seguro para ensayar la entrevista, la recogida de información y la toma de decisiones en una intervención sociofamiliar.
- Mostrar que las decisiones tienen consecuencias: lo que se pregunta, a quién y cuándo cambia lo que se sabe, la confianza ganada y lo que se puede proponer.
- Practicar la elaboración de un informe sustentado en hechos, riesgos, recursos y compromisos verificables.
- Construir una arquitectura de software limpia, probada y con el contenido narrativo desacoplado del código, como ejercicio del curso de Desarrollo de Videojuegos.

## Mecánicas principales

- **Conversaciones ramificadas:** diálogos por opciones numeradas, con variantes de texto según la confianza, reentrada en entrevistas posteriores y efectos que dependen de lo respondido.
- **Confianza individual:** cada persona entrevistada tiene su propio nivel de confianza hacia quien juega. Se muestra de forma cualitativa (sin cifras) solo durante la conversación.
- **Decisiones y consecuencias narrativas:** preguntar demasiado pronto, omitir un tema o comprometer algo sin acordarlo puede cerrar caminos o penalizar la evaluación.
- **Expediente:** reúne los **hechos** (testimonios y evidencias que se pueden marcar como relevantes), los **riesgos**, las **relaciones y prioridades**, los **compromisos y recursos** y las **acciones desbloqueadas**.
- **Exploración de escenarios:** el hospital (oficina, habitación y estación médica) y la vivienda son escenas independientes que se recorren en primera persona e incluyen objetos interactuables.
- **Visita domiciliaria:** opcional; implica desplazamiento (30 minutos por trayecto), observaciones en la vivienda y regreso al hospital.
- **Tiempo simulado:** un reloj de 480 minutos; cada acción, llamada o desplazamiento consume tiempo y hay eventos que ocurren a una hora concreta.
- **Informe y evaluación multidimensional:** al cierre se valoran cinco dimensiones: **seguridad, cuidados, autonomía, análisis e intervención**, con retroalimentación sobre qué faltó o qué no estaba confirmado. Se puede **repetir el caso**.

## Características destacadas

- 22 conversaciones (323 nodos, 905 opciones y 1098 ramas) importadas del documento de autoría de la narrativa.
- Documentos físicos interactivos (interconsulta, expediente médico, expediente social e informe), teléfono con llamadas y mensajes de eventos.
- Presentación de diálogo con efecto de máquina de escribir, sonidos de voz por personaje (sin doblaje) y avisos de progreso sin spoilers.
- Audio original generado de forma procedimental, más efectos CC0 de Kenney. Sin música ni voces.
- Interfaz en español, con ajustes y pausa.
- Pruebas automatizadas del dominio, del motor narrativo y del recorrido por las escenas reales.

<p align="center">
  <img src="capturas_ui/06_dialogo.png" alt="Conversación con Elena y barra de confianza" width="560">
  <img src="capturas_ui/07_expediente_hechos.png" alt="Expediente: hechos reunidos" width="560">
  <img src="capturas_ui/12_resultados.png" alt="Pantalla de resultados con las cinco dimensiones" width="560">
</p>

## Controles

| Tecla / ratón | Acción |
|---|---|
| `W` `A` `S` `D` o flechas | Desplazarse |
| Ratón | Mirar alrededor |
| `Shift` | Correr |
| `E` | Interactuar con el objeto o la persona señalada |
| `Tab` | Abrir el expediente |
| `Esc` | Pausa y ajustes |
| `1`–`9` | Elegir una respuesta en un diálogo |
| `Espacio` / `Enter` | Completar de golpe el texto que se está escribiendo |
| Ratón o flechas + `Enter` | Navegar por los menús |

## Tecnologías utilizadas

- **Unity 6000.6.11f1** (versión exacta del proyecto) con **Universal Render Pipeline** 17.6.0
- **Input System** 1.20.1 (solo el nuevo) y **Unity UI / TextMesh Pro** (uGUI 2.6.0)
- **C#**, con assemblies separados por capa (`Domain`, `Application`, `Infrastructure`, `Presentation`)
- **Unity Test Framework** para pruebas de EditMode y PlayMode
- **Newtonsoft.Json** (como dependencia de paquetes de Unity) para validar la forma del contenido
- Python 3 para las herramientas de apoyo en `tools/` (importación de narrativa y generación de audio)

## Cómo abrir y ejecutar el proyecto

1. Instala **Unity Hub** y el editor **6000.6.11f1**.
2. Clona el repositorio:
   ```bash
   git clone https://github.com/s-pulgarin/Simulador-Trabajo-Social.git
   ```
3. En Unity Hub: *Add → Add project from disk* y selecciona la carpeta. La primera apertura importa todos los recursos y puede tardar.
4. **Incorpora los recursos 3D que no se publican** (sección siguiente). Sin ellos el proyecto compila y la lógica funciona, pero las escenas aparecerán sin mobiliario ni personajes.
5. Abre `Assets/_Game/Scenes/MainMenu.unity` y pulsa **Play**. El flujo es: menú → aviso → hospital ↔ vivienda → informe → resultados.
6. Para ejecutar las pruebas: *Window → General → Test Runner* (pestañas **EditMode** y **PlayMode**).

> El manifiesto de paquetes incluye `com.coplaydev.unity-mcp`, una herramienta de desarrollo que se descarga desde GitHub y requiere tener **Git** instalado. No es necesaria para jugar; si da problemas al resolver paquetes puedes quitarla desde *Package Manager*.

### Recursos que debes incorporar

Por licencia (redistribución prohibida) o por no tener licencia localizada, **no se incluyen en el repositorio** los siguientes paquetes 3D; están en `.gitignore` para evitar subirlos por accidente. Colócalos en `Assets/_Art/Imported/<carpeta>/`:

| Carpeta esperada | Contenido | Estado de la licencia |
|---|---|---|
| `Hodaart/` (*Low Poly Character Collection 3*) | Personajes de la historia | Licencia no encontrada en el proyecto |
| `HospitalAssets_LowPoly/` | Estructura y mobiliario del hospital | Su ficha prohíbe reempaquetar o redistribuir |
| `HospitalRoomPack/` | Mobiliario de habitación | Licencia no encontrada |
| `LowPolyHospitalPack/` | Objetos de hospital | Su licencia prohíbe redistribuir los archivos |
| `LowPolyInteriorsFree/` | Interiores de la vivienda | Licencia no encontrada |
| `LowPolyOfficeEssentials/` | Mobiliario de oficina | Licencia no encontrada |

Descárgalos de su fuente original respetando sus condiciones. Si necesitas saber qué modelos concretos usan las escenas, consulta [`docs/Inventario_Assets.md`](docs/Inventario_Assets.md) y [`docs/Ambientacion_Escenas.md`](docs/Ambientacion_Escenas.md). Además, `Assets/_Art/Textures/Characters/Character06_Doctor.png` (textura del personaje del médico) tampoco se publica, ya que por su nombre parece derivada de esa colección de personajes; los materiales que la usan quedarán sin textura.

Con los paquetes y sus archivos `.meta` en su sitio, las referencias de las escenas y prefabs deberían restablecerse.

## Estructura general del repositorio

```text
Simulador-Trabajo-Social/
├── Assets/
│   ├── _Game/
│   │   ├── Scripts/
│   │   │   ├── Domain/          Dominio en C# puro (sin UnityEngine): estado del caso, reglas
│   │   │   ├── Application/     Servicios: sesión, diálogo, acciones, expediente, evaluación
│   │   │   ├── Infrastructure/  Carga y validación del contenido JSON
│   │   │   ├── Presentation/    Interfaz, jugador en primera persona, interacción, audio
│   │   │   └── Editor/          Herramientas de montaje de escenas y de arte
│   │   ├── Content/Case01/      case.json: el caso (personajes, diálogos, hechos, rúbrica)
│   │   ├── Scenes/              MainMenu, Hospital y Home
│   │   ├── Resources/           Audio original y fuentes
│   │   └── Tests/               Pruebas EditMode y PlayMode
│   ├── _Art/                    Materiales, layouts y escenas de arte propias
│   └── Screenshots/             Capturas de desarrollo
├── Packages/ · ProjectSettings/
├── docs/                        GDD, arquitectura, contrato JSON, narrativa v3, inventario y audio
├── tools/                       Scripts de apoyo (Python) y briefs de desarrollo
├── capturas_ui/                 Capturas de la interfaz
└── estado.md                    Seguimiento del desarrollo, decisiones y pendientes
```

## Arquitectura del sistema narrativo

El diseño sigue una arquitectura por capas con dependencias hacia el dominio y principios SOLID: la interfaz lee instantáneas del estado y emite comandos; solo la sesión del caso (`CaseSession`) modifica el estado.

- **Contenido por datos:** el caso es un JSON validado al cargar (esquema, destinos, referencias, guards). Añadir un caso o nodos no requiere cambiar código.
- **Motor de diálogo:** nodos y opciones con ramas condicionadas; se ejecuta la primera rama elegible, los efectos usan claves de «una sola vez» y las opciones repetibles se controlan con una firma de elegibilidad, de modo que no se puede «cultivar» confianza repitiendo preguntas.
- **Acciones y desbloqueos:** una opción puede estar desconocida, en espera, disponible o completada; las llamadas agotadas se retiran del expediente.
- **Reloj, compromisos y recursos, expediente y evaluación** son servicios separados, cada uno con una única responsabilidad.
- **Inyección manual** de dependencias desde un único `GameBootstrapper`; sin singletons múltiples ni contenedores.

Documentación: [`docs/Arquitectura_Tecnica_Trabajo_Social_v1.0.md`](docs/Arquitectura_Tecnica_Trabajo_Social_v1.0.md), [`docs/Contrato_JSON_v1.md`](docs/Contrato_JSON_v1.md) y [`docs/Narrativa_v3_Integracion.md`](docs/Narrativa_v3_Integracion.md). El diseño general está en el [GDD](docs/GDD_Trabajo_Social_v1.0.pdf).

## Documentación narrativa

Las ramificaciones, decisiones y consecuencias del caso se pueden consultar **directamente en GitHub, sin abrir Unity ni leer el JSON**: cada una de las 22 conversaciones tiene un diagrama Mermaid que GitHub dibuja en el navegador, seguido de la especificación de cada nodo (condiciones, efectos y cambios de confianza).

- **Índice de conversaciones:** [`docs/Narrativa_v3/03_Indice_Conversaciones.md`](docs/Narrativa_v3/03_Indice_Conversaciones.md)
- **Diferencias entre el diseño narrativo y la implementación:** [`docs/Narrativa_v3/04_Diferencias_Diseno_Implementacion.md`](docs/Narrativa_v3/04_Diferencias_Diseno_Implementacion.md)
- Reglas, biblia narrativa y contrato: [`00`](docs/Narrativa_v3/00_Reglas_Generales.md) · [`01`](docs/Narrativa_v3/01_Biblia_Narrativa.md) · [`02`](docs/Narrativa_v3/02_Contrato_Dialogos.md)

**Cómo leer un diagrama:** cada nodo es una intervención del personaje; cada flecha, una opción del jugador (`ID · texto`). `FIN` indica que la conversación se cierra. Las condiciones y los efectos no se dibujan: están bajo el diagrama, en «Especificación de nodos». Los diagramas grandes (p. ej. Elena, 187 flechas) se leen mejor ampliando la vista (en GitHub, el icono de pantalla completa del diagrama) o con el zoom del navegador.

| # | Conversación | ID | Nodos | Opciones | Diagrama |
|---:|---|---|---:|---:|---|
| 01 | Medico Interconsulta | `D_DOCTOR` | 9 | 21 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/01_Medico_Interconsulta.md#diagrama-completo) |
| 02 | Elena Entrevista Inicial | `D_ELENA` | 58 | 168 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/02_Elena_Entrevista_Inicial.md#diagrama-completo) |
| 03 | Joaquin Llamada | `D_JOAQUIN` | 27 | 80 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/03_Joaquin_Llamada.md#diagrama-completo) |
| 04 | Joaquin Visita | `D_JOAQUIN_HOME` | 30 | 92 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/04_Joaquin_Visita.md#diagrama-completo) |
| 05 | Vecina Entrevista Domiciliaria | `D_NEIGHBOR_HOME` | 17 | 44 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/05_Vecina_Entrevista_Domiciliaria.md#diagrama-completo) |
| 06 | Hija Llamada | `D_DAUGHTER_CALL` | 17 | 40 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/06_Hija_Llamada.md#diagrama-completo) |
| 07 | Hija Reunion | `D_DAUGHTER_MEET` | 20 | 77 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/07_Hija_Reunion.md#diagrama-completo) |
| 08 | Hija Mensaje Taxi | `D_TAXI_REPLY` | 6 | 5 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/08_Hija_Mensaje_Taxi.md#diagrama-completo) |
| 09 | Hijo Mayor | `D_SON1` | 13 | 43 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/09_Hijo_Mayor.md#diagrama-completo) |
| 10 | Segundo Hijo | `D_SON2` | 16 | 58 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/10_Segundo_Hijo.md#diagrama-completo) |
| 11 | Vecina Llamada | `D_NEIGHBOR` | 16 | 39 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/11_Vecina_Llamada.md#diagrama-completo) |
| 12 | Vecina Apoyo Telefono | `D_NEIGHBOR_SUPPORT` | 8 | 12 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/12_Vecina_Apoyo_Telefono.md#diagrama-completo) |
| 13 | Vecina Apoyo Domicilio | `D_NEIGHBOR_SUPPORT_HOME` | 8 | 12 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/13_Vecina_Apoyo_Domicilio.md#diagrama-completo) |
| 14 | Elena Presupuesto | `D_BUDGET` | 8 | 19 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/14_Elena_Presupuesto.md#diagrama-completo) |
| 15 | Elena Cuidados | `D_CARE_PLAN` | 7 | 20 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/15_Elena_Cuidados.md#diagrama-completo) |
| 16 | Servicio Proteccion | `D_PROTECTION` | 6 | 11 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/16_Servicio_Proteccion.md#diagrama-completo) |
| 17 | Servicios Municipales | `D_MUNICIPAL` | 7 | 8 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/17_Servicios_Municipales.md#diagrama-completo) |
| 18 | Atencion Domiciliaria | `D_HOMECARE` | 8 | 26 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/18_Atencion_Domiciliaria.md#diagrama-completo) |
| 19 | Cuidado Temporal | `D_TEMP` | 6 | 9 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/19_Cuidado_Temporal.md#diagrama-completo) |
| 20 | Elena Alternativas Egreso | `D_ELENA_PLAN` | 20 | 75 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/20_Elena_Alternativas_Egreso.md#diagrama-completo) |
| 21 | Medico Coordinacion Egreso | `D_MEDICAL_PLAN` | 11 | 36 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/21_Medico_Coordinacion_Egreso.md#diagrama-completo) |
| 22 | Medico Seguimiento | `D_FOLLOW` | 5 | 10 | [Ver diagrama](docs/Narrativa_v3/Conversaciones/22_Medico_Seguimiento.md#diagrama-completo) |

Los diagramas coinciden con el contenido que ejecuta el juego (comprobado por script: las 1098 ramas son idénticas al `case.json`). Las diferencias relevantes —traducción de *guards*, hubs de reencuentro y llamadas agotadas— están en el documento de diferencias enlazado arriba. Las conversaciones 1–6 parten de la revisión del autor; el resto son borradores delegados aún sin validación pedagógica externa.

## Pruebas automatizadas

Según el último registro de [`estado.md`](estado.md): **735 pruebas de EditMode** (dominio, servicios, validación de contenido, motor de diálogo v3, reentradas, accesibilidad de acciones) y **8 pruebas de PlayMode** que recorren las escenas reales (menú → hospital → vivienda → informe → resultados → reinicio) con el controlador de entrada real. Esos resultados son los registrados durante el desarrollo; no se han vuelto a ejecutar para esta publicación.

## Créditos y atribuciones

**Incluidos en el repositorio**

- **Kenney** (Kenney Vleugels, kenney.nl) — *Impact Sounds* y *RPG Audio* (pasos y apertura/cierre del expediente). Licencia CC0 1.0; textos en [`docs/Licencia_Kenney_ImpactSounds.txt`](docs/Licencia_Kenney_ImpactSounds.txt) y [`docs/Licencia_Kenney_RPGAudio.txt`](docs/Licencia_Kenney_RPGAudio.txt).
- **Roboto** (Google) — fuente de la interfaz, licencia Apache 2.0.
- **TextMesh Pro** — recursos esenciales de Unity (Unity Technologies).
- Resto del audio: obra original generada con `tools/generate_audio.py` y `tools/generate_audio_v3.py`. Procedencia en [`docs/Audio_Procedencia.md`](docs/Audio_Procedencia.md).
- Guion, diálogos y rúbrica del caso, diseño de la experiencia y revisión: autor del proyecto.

**No incluidos (ver tabla de recursos):** los seis paquetes 3D de hospital, interiores, oficina y personajes citados arriba, que conservan las condiciones de sus autores.

## Contexto académico

Proyecto desarrollado en el curso **Desarrollo de Videojuegos** como videojuego serio. El desarrollo se apoyó en agentes de IA; las decisiones de diseño, el contenido narrativo final y la revisión fueron del autor. El flujo de trabajo y las decisiones están registrados en `estado.md` y en `tools/`.

## Estado actual y limitaciones conocidas

- Prototipo académico con **un solo caso** (Elena y Joaquín, 15–30 minutos). No hay guardado de partida intermedio, doblaje, multijugador ni editor de diálogos.
- **No se incluye una build compilada.** Hay que abrir el proyecto en Unity.
- Sin los paquetes 3D descritos arriba, las escenas aparecen incompletas.
- Está pendiente una sesión de QA manual completa: sensación de velocidad del texto, volumen y calidad de los sonidos, aspecto de algunos paneles y lectura narrativa de las variantes por confianza.
- Algunas decisiones de contenido están marcadas en `estado.md` como pendientes de validación (por ejemplo, las condiciones de desbloqueo de seguimientos y la traducción de *guards* del motor de diálogo).
- La evaluación es una rúbrica declarativa del caso; no pretende capturar toda la complejidad de una intervención real.
- Probado únicamente en Windows con Unity 6000.6.11f1.

## Licencia

Este repositorio **no declara una licencia de código abierto**. Los recursos de terceros conservan las suyas (ver *Créditos*). Si quieres reutilizar el código o el contenido propio, consulta antes con el autor.
