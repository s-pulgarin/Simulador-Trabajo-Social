# 04 — Joaquin Visita

Guion aprobado. La visita presencial y la llamada comparten hechos y preferencias; no duplicar información. La observación de la nevera no equivale al testimonio.

- ID: `D_JOAQUIN_HOME`; personaje: `joaquin`.
- Entrada: `JV_001`; reencuentro: `JV_100`.
- Acción original: `INV09_TALK`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    JV_004["JV_004 — Con mucho gusto. Siéntese, por favor. Disculpe si tengo la casa un poco desorganizada."]
    JV_005["JV_005 — Bueno, está bien. Mire lo que necesite."]
    JV_006["JV_006 — ¿Cómo así que tiene miedo? ¿Qué le pasó? A veces discute mucho con nuestra hija."]
    JV_007["JV_007 — Sí, eso que me contó por teléfono me dejó preocupado. ¿Qué está pasando?"]
    JV_008["JV_008 — Bueno... espero que ella esté bien."]
    JV_010["JV_010 — Pues mire, me cuesta caminar. Por eso uso el bastón. Pero trato de hacer mis cosas sin molestar a nadie."]
    JV_011["JV_011 — Sí, como le contaba. Voy despacio, pero intento valerme por mí mismo."]
    JV_012["JV_012 — Acompañarla sí, pero levantarla no. Ya no tengo fuerza para eso."]
    JV_013["JV_013 — Muchas gracias. Es que uno tampoco quiere depender de los demás."]
    JV_014["JV_014 — Pues no sé. Nuestra hija trabaja y la vecina nos ayuda cuando puede."]
    JV_020["JV_020 — Pues ahí me las voy arreglando con las comidas."]
    JV_021["JV_021 — Sí, esos días fueron difíciles. Menos mal que la vecina estuvo pendiente de mí."]
    JV_022["JV_022 — No le voy a mentir. Estuve dos días comiendo pan y café, hasta que la vecina me trajo comida el miércoles."]
    JV_023["JV_023 — Ella me ayuda cuando puede, pero tampoco quiero estar molestándola tanto."]
    JV_024["JV_024 — Pues sí, nos vendría bien algo de ayuda. Sobre todo mientras Elena se recupera."]
    JV_031["JV_031 — Bien. Ella trabaja mucho, pero hace lo que puede."]
    JV_032["JV_032 — Últimamente llega muy cansada. A veces las cosas se complican aquí en la casa."]
    JV_033["JV_033 — Llega tarde y agotada. A veces discute fuerte con Elena y yo no logro calmarlas. Pero tampoco quiero pensar mal de mi hija."]
    JV_034["JV_034 — Gracias por entender. Yo solo quisiera que pudiéramos estar tranquilos."]
    JV_035["JV_035 — Pues me preocupa Elena. Yo quisiera ayudar, pero a veces no sé qué hacer."]
    JV_040["JV_040 — Sí, la vecina ha sido muy buena con nosotros. Vive aquí al lado."]
    JV_041["JV_041 — Como le dije por teléfono, puede hablar con ella."]
    JV_042["JV_042 — Sí, claro. Puede preguntarle. Ella siempre ha estado muy pendiente."]
    JV_050["JV_050 — Yo quisiera seguir al lado de Elena. Si alguien puede venir a ayudarnos, mucho mejor."]
    JV_051["JV_051 — Como le decía por teléfono, lo que más me importa es que podamos seguir juntos."]
    JV_052["JV_052 — Muchas gracias. Eso es lo que más quisiera."]
    JV_053["JV_053 — Bueno, espero que encontremos alguna solución."]
    JV_100["JV_100 — Dígame, ¿necesita algo más?"]
    JV_001["JV_001 — Buenos días, pase, por favor. ¿Cómo sigue Elena?"]
    BYE["BYE — Con mucho gusto. Gracias por venir. Si habla con Elena, dígale que estoy pendiente de ella."]
    FIN["FIN — cerrar y notificar"]
    JV_004 -->|"JV_004_R01 · ¿Cómo se ha encontrado de salud estos días? · variante 1"| JV_010
    JV_004 -->|"JV_004_R01 · ¿Cómo se ha encontrado de salud estos días? · variante 2"| JV_011
    JV_004 -->|"JV_004_R02 · ¿Cómo se las ha arreglado con las comidas? · variante 1"| JV_020
    JV_004 -->|"JV_004_R02 · ¿Cómo se las ha arreglado con las comidas? · variante 2"| JV_021
    JV_004 -->|"JV_004_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 1"| JV_031
    JV_004 -->|"JV_004_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 2"| JV_032
    JV_004 -->|"JV_004_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 3"| JV_033
    JV_004 -->|"JV_004_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 4"| JV_035
    JV_004 -->|"JV_004_R04 · Vi que tiene pocos alimentos. ¿Ha tenido dificultades para conseguir comida?"| JV_022
    JV_004 -->|"JV_004_R05 · Gracias por recibirme. Quisiera revisar un poco la vivienda."| BYE
    JV_005 -->|"JV_005_R01 · ¿Cómo se ha encontrado de salud estos días? · variante 1"| JV_010
    JV_005 -->|"JV_005_R01 · ¿Cómo se ha encontrado de salud estos días? · variante 2"| JV_011
    JV_005 -->|"JV_005_R02 · ¿Cómo se las ha arreglado con las comidas? · variante 1"| JV_020
    JV_005 -->|"JV_005_R02 · ¿Cómo se las ha arreglado con las comidas? · variante 2"| JV_021
    JV_005 -->|"JV_005_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 1"| JV_031
    JV_005 -->|"JV_005_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 2"| JV_032
    JV_005 -->|"JV_005_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 3"| JV_033
    JV_005 -->|"JV_005_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 4"| JV_035
    JV_005 -->|"JV_005_R04 · Vi que tiene pocos alimentos. ¿Ha tenido dificultades para conseguir comida?"| JV_022
    JV_005 -->|"JV_005_R05 · Gracias por recibirme. Quisiera revisar un poco la vivienda."| BYE
    JV_006 -->|"JV_006_R01 · Prefiero hablar primero con Elena antes de compartir más información."| JV_008
    JV_006 -->|"JV_006_R02 · Quisiera conocer mejor cómo es la convivencia aquí en casa. · variante 1"| JV_031
    JV_006 -->|"JV_006_R02 · Quisiera conocer mejor cómo es la convivencia aquí en casa. · variante 2"| JV_032
    JV_006 -->|"JV_006_R02 · Quisiera conocer mejor cómo es la convivencia aquí en casa. · variante 3"| JV_033
    JV_006 -->|"JV_006_R02 · Quisiera conocer mejor cómo es la convivencia aquí en casa. · variante 4"| JV_035
    JV_006 -->|"JV_006_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_007 -->|"JV_007_R01 · Prefiero hablar primero con Elena antes de compartir más información."| JV_008
    JV_007 -->|"JV_007_R02 · Quisiera conocer mejor cómo es la convivencia aquí en casa. · variante 1"| JV_031
    JV_007 -->|"JV_007_R02 · Quisiera conocer mejor cómo es la convivencia aquí en casa. · variante 2"| JV_032
    JV_007 -->|"JV_007_R02 · Quisiera conocer mejor cómo es la convivencia aquí en casa. · variante 3"| JV_033
    JV_007 -->|"JV_007_R02 · Quisiera conocer mejor cómo es la convivencia aquí en casa. · variante 4"| JV_035
    JV_007 -->|"JV_007_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_008 -->|"JV_008_R01 · ¿Cómo se ha encontrado de salud estos días? · variante 1"| JV_010
    JV_008 -->|"JV_008_R01 · ¿Cómo se ha encontrado de salud estos días? · variante 2"| JV_011
    JV_008 -->|"JV_008_R02 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_010 -->|"JV_010_R01 · ¿Cree que podría ayudar a Elena a levantarse cuando regrese?"| JV_012
    JV_010 -->|"JV_010_R02 · Entiendo. Tampoco queremos que usted tenga que hacer esfuerzos que le puedan perjudicar."| JV_013
    JV_010 -->|"JV_010_R03 · ¿Quién podría ayudarles cuando alguno de los dos necesite asistencia?"| JV_014
    JV_010 -->|"JV_010_R04 · ¿Cómo se las ha arreglado con las comidas? · variante 1"| JV_020
    JV_010 -->|"JV_010_R04 · ¿Cómo se las ha arreglado con las comidas? · variante 2"| JV_021
    JV_010 -->|"JV_010_R05 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_011 -->|"JV_011_R01 · ¿Cree que podría ayudar a Elena a levantarse cuando regrese?"| JV_012
    JV_011 -->|"JV_011_R02 · Entiendo. Tampoco queremos que usted tenga que hacer esfuerzos que le puedan perjudicar."| JV_013
    JV_011 -->|"JV_011_R03 · ¿Quién podría ayudarles cuando alguno de los dos necesite asistencia?"| JV_014
    JV_011 -->|"JV_011_R04 · ¿Cómo se las ha arreglado con las comidas? · variante 1"| JV_020
    JV_011 -->|"JV_011_R04 · ¿Cómo se las ha arreglado con las comidas? · variante 2"| JV_021
    JV_011 -->|"JV_011_R05 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_012 -->|"JV_012_R01 · Entonces necesitamos pensar en un apoyo que les sirva a los dos."| JV_013
    JV_012 -->|"JV_012_R02 · ¿Su hija podría encargarse de esos cuidados? · variante 1"| JV_031
    JV_012 -->|"JV_012_R02 · ¿Su hija podría encargarse de esos cuidados? · variante 2"| JV_032
    JV_012 -->|"JV_012_R02 · ¿Su hija podría encargarse de esos cuidados? · variante 3"| JV_033
    JV_012 -->|"JV_012_R02 · ¿Su hija podría encargarse de esos cuidados? · variante 4"| JV_035
    JV_012 -->|"JV_012_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_013 -->|"JV_013_R01 · ¿Cómo se las ha arreglado con las comidas? · variante 1"| JV_020
    JV_013 -->|"JV_013_R01 · ¿Cómo se las ha arreglado con las comidas? · variante 2"| JV_021
    JV_013 -->|"JV_013_R02 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 1"| JV_050
    JV_013 -->|"JV_013_R02 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 2"| JV_051
    JV_013 -->|"JV_013_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_014 -->|"JV_014_R01 · ¿Cómo ha sido la convivencia con su hija? · variante 1"| JV_031
    JV_014 -->|"JV_014_R01 · ¿Cómo ha sido la convivencia con su hija? · variante 2"| JV_032
    JV_014 -->|"JV_014_R01 · ¿Cómo ha sido la convivencia con su hija? · variante 3"| JV_033
    JV_014 -->|"JV_014_R01 · ¿Cómo ha sido la convivencia con su hija? · variante 4"| JV_035
    JV_014 -->|"JV_014_R02 · ¿Le parece bien que hable con su vecina? · variante 1"| JV_040
    JV_014 -->|"JV_014_R02 · ¿Le parece bien que hable con su vecina? · variante 2"| JV_041
    JV_014 -->|"JV_014_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_020 -->|"JV_020_R01 · ¿Qué ha podido comer desde que Elena está hospitalizada?"| JV_022
    JV_020 -->|"JV_020_R02 · Vi que tiene pocos alimentos. ¿Ha tenido dificultades para conseguir comida?"| JV_022
    JV_020 -->|"JV_020_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_021 -->|"JV_021_R01 · ¿La ayuda de su vecina es algo habitual?"| JV_023
    JV_021 -->|"JV_021_R02 · ¿Cree que necesitarían ayuda para organizar las comidas cuando Elena regrese?"| JV_024
    JV_021 -->|"JV_021_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_022 -->|"JV_022_R01 · ¿La ayuda de su vecina es algo habitual?"| JV_023
    JV_022 -->|"JV_022_R02 · ¿Cree que necesitarían ayuda para organizar las comidas cuando Elena regrese?"| JV_024
    JV_022 -->|"JV_022_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_023 -->|"JV_023_R01 · ¿Le parece bien que hable con su vecina? · variante 1"| JV_040
    JV_023 -->|"JV_023_R01 · ¿Le parece bien que hable con su vecina? · variante 2"| JV_041
    JV_023 -->|"JV_023_R02 · Entiendo. ¿Su hija también está pendiente de ustedes? · variante 1"| JV_031
    JV_023 -->|"JV_023_R02 · Entiendo. ¿Su hija también está pendiente de ustedes? · variante 2"| JV_032
    JV_023 -->|"JV_023_R02 · Entiendo. ¿Su hija también está pendiente de ustedes? · variante 3"| JV_033
    JV_023 -->|"JV_023_R02 · Entiendo. ¿Su hija también está pendiente de ustedes? · variante 4"| JV_035
    JV_023 -->|"JV_023_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_024 -->|"JV_024_R01 · ¿Qué posibilidades de apoyo tienen actualmente? · variante 1"| JV_040
    JV_024 -->|"JV_024_R01 · ¿Qué posibilidades de apoyo tienen actualmente? · variante 2"| JV_041
    JV_024 -->|"JV_024_R02 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 1"| JV_050
    JV_024 -->|"JV_024_R02 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 2"| JV_051
    JV_024 -->|"JV_024_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_031 -->|"JV_031_R01 · Entiendo. No quiero ponerlo en una situación incómoda."| JV_034
    JV_031 -->|"JV_031_R02 · ¿Qué apoyos cree que necesitarían ustedes? · variante 1"| JV_050
    JV_031 -->|"JV_031_R02 · ¿Qué apoyos cree que necesitarían ustedes? · variante 2"| JV_051
    JV_031 -->|"JV_031_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_032 -->|"JV_032_R01 · ¿A qué se refiere cuando dice que las cosas se complican? · variante 1"| JV_033
    JV_032 -->|"JV_032_R01 · ¿A qué se refiere cuando dice que las cosas se complican? · variante 2"| JV_034
    JV_032 -->|"JV_032_R02 · Debe ser difícil para todos encontrar una forma de organizarse."| JV_034
    JV_032 -->|"JV_032_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_033 -->|"JV_033_R01 · ¿Cómo se siente usted cuando ocurren esas discusiones?"| JV_035
    JV_033 -->|"JV_033_R02 · Entiendo. Debemos buscar una alternativa que tenga en cuenta las necesidades de todos. · variante 1"| JV_050
    JV_033 -->|"JV_033_R02 · Entiendo. Debemos buscar una alternativa que tenga en cuenta las necesidades de todos. · variante 2"| JV_051
    JV_033 -->|"JV_033_R03 · ¿Cree que sería útil hablar con alguien que pueda apoyarlos? · variante 1"| JV_040
    JV_033 -->|"JV_033_R03 · ¿Cree que sería útil hablar con alguien que pueda apoyarlos? · variante 2"| JV_041
    JV_033 -->|"JV_033_R04 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_034 -->|"JV_034_R01 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 1"| JV_050
    JV_034 -->|"JV_034_R01 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 2"| JV_051
    JV_034 -->|"JV_034_R02 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_035 -->|"JV_035_R01 · Vamos a tener en cuenta también su situación. ¿Qué espera usted? · variante 1"| JV_050
    JV_035 -->|"JV_035_R01 · Vamos a tener en cuenta también su situación. ¿Qué espera usted? · variante 2"| JV_051
    JV_035 -->|"JV_035_R02 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_040 -->|"JV_040_R01 · ¿Le parece bien que converse con ella sobre una posible ayuda, sin contarle asuntos privados de Elena?"| JV_042
    JV_040 -->|"JV_040_R02 · Entiendo. Por ahora prefiero revisar otras alternativas. ¿Qué espera usted? · variante 1"| JV_050
    JV_040 -->|"JV_040_R02 · Entiendo. Por ahora prefiero revisar otras alternativas. ¿Qué espera usted? · variante 2"| JV_051
    JV_040 -->|"JV_040_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_041 -->|"JV_041_R01 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 1"| JV_050
    JV_041 -->|"JV_041_R01 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 2"| JV_051
    JV_041 -->|"JV_041_R02 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_042 -->|"JV_042_R01 · Antes de irme, quisiera conocer qué espera usted de todo esto. · variante 1"| JV_050
    JV_042 -->|"JV_042_R01 · Antes de irme, quisiera conocer qué espera usted de todo esto. · variante 2"| JV_051
    JV_042 -->|"JV_042_R02 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_050 -->|"JV_050_R01 · Vamos a tener en cuenta lo que ustedes desean al buscar alternativas."| JV_052
    JV_050 -->|"JV_050_R02 · Primero necesitamos saber qué apoyos podemos conseguir."| JV_053
    JV_050 -->|"JV_050_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_051 -->|"JV_051_R01 · Vamos a tener en cuenta lo que ustedes desean al buscar alternativas."| JV_052
    JV_051 -->|"JV_051_R02 · Primero necesitamos saber qué apoyos podemos conseguir."| JV_053
    JV_051 -->|"JV_051_R03 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_052 -->|"JV_052_R01 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_053 -->|"JV_053_R01 · Gracias por recibirme. Voy a continuar con la valoración."| BYE
    JV_100 -->|"JV_100_R01 · ¿Cómo se ha encontrado de salud estos días? · variante 1"| JV_010
    JV_100 -->|"JV_100_R01 · ¿Cómo se ha encontrado de salud estos días? · variante 2"| JV_011
    JV_100 -->|"JV_100_R02 · ¿Cómo se las ha arreglado con las comidas? · variante 1"| JV_020
    JV_100 -->|"JV_100_R02 · ¿Cómo se las ha arreglado con las comidas? · variante 2"| JV_021
    JV_100 -->|"JV_100_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 1"| JV_031
    JV_100 -->|"JV_100_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 2"| JV_032
    JV_100 -->|"JV_100_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 3"| JV_033
    JV_100 -->|"JV_100_R03 · ¿Cómo se han organizado con su hija durante estos días? · variante 4"| JV_035
    JV_100 -->|"JV_100_R04 · Vi que tiene pocos alimentos. ¿Ha tenido dificultades para conseguir comida?"| JV_022
    JV_100 -->|"JV_100_R05 · Gracias por recibirme. Quisiera revisar un poco la vivienda."| BYE
    JV_100 -->|"JV_100_R06 · ¿Le parece bien que hable con su vecina? · variante 1"| JV_040
    JV_100 -->|"JV_100_R06 · ¿Le parece bien que hable con su vecina? · variante 2"| JV_041
    JV_100 -->|"JV_100_R07 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 1"| JV_050
    JV_100 -->|"JV_100_R07 · ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados? · variante 2"| JV_051
    JV_100 -->|"JV_100_R08 · Quisiera aclarar algo sobre los cuidados que necesitarán."| JV_012
    JV_001 -->|"JV_001_R01 · Está estable. Muchas gracias por recibirme, don Joaquín. Quería saber cómo se encuentra usted."| JV_004
    JV_001 -->|"JV_001_R02 · Está estable. Necesito revisar las condiciones de la vivienda antes de su salida."| JV_005
    JV_001 -->|"JV_001_R03 · Está estable, pero le da miedo regresar a casa. · variante 1"| JV_007
    JV_001 -->|"JV_001_R03 · Está estable, pero le da miedo regresar a casa. · variante 2"| JV_006
    BYE --> FIN
```

## Especificación de nodos

### JV_004

Con mucho gusto. Siéntese, por favor. Disculpe si tengo la casa un poco desorganizada.

**JV_004_R01** — ¿Cómo se ha encontrado de salud estos días?
- Repetición: `onceSession`.
- Variante de opción: Me comentó por teléfono que le cuesta caminar. ¿Cómo se organiza aquí en casa? — `{"conditions":[{"op":"hasFact","targetId":"F_J_MOB_SELF"}]}`
- Destino `JV_010` · condiciones `[{"op":"hasFact","targetId":"F_J_MOB_SELF","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q003"]`.
- Destino `JV_011` · condiciones `[{"op":"hasFact","targetId":"F_J_MOB_SELF"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_004_R02** — ¿Cómo se las ha arreglado con las comidas?
- Repetición: `onceSession`.
- Variante de opción: Me quedé pensando en lo que me contó de las comidas. — `{"conditions":[{"op":"hasFact","targetId":"F_J_FOOD"}]}`
- Destino `JV_020` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_021` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_004_R03** — ¿Cómo se han organizado con su hija durante estos días?
- Repetición: `onceSession`.
- Destino `JV_031` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_032` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_035` · condiciones `[{"op":"hasFact","targetId":"F_J_DAUGHTER"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_004_R04** — Vi que tiene pocos alimentos. ¿Ha tenido dificultades para conseguir comida?
- Repetición: `onceSession`.
- Destino `JV_022` · condiciones `[{"op":"hasFact","targetId":"F_OBS_FRIDGE"},{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_HOME_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q005"]`.

**JV_004_R05** — Gracias por recibirme. Quisiera revisar un poco la vivienda.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_005

Bueno, está bien. Mire lo que necesite.

**JV_005_R01** — ¿Cómo se ha encontrado de salud estos días?
- Repetición: `onceSession`.
- Variante de opción: Me comentó por teléfono que le cuesta caminar. ¿Cómo se organiza aquí en casa? — `{"conditions":[{"op":"hasFact","targetId":"F_J_MOB_SELF"}]}`
- Destino `JV_010` · condiciones `[{"op":"hasFact","targetId":"F_J_MOB_SELF","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q003"]`.
- Destino `JV_011` · condiciones `[{"op":"hasFact","targetId":"F_J_MOB_SELF"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_005_R02** — ¿Cómo se las ha arreglado con las comidas?
- Repetición: `onceSession`.
- Variante de opción: Me quedé pensando en lo que me contó de las comidas. — `{"conditions":[{"op":"hasFact","targetId":"F_J_FOOD"}]}`
- Destino `JV_020` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_021` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_005_R03** — ¿Cómo se han organizado con su hija durante estos días?
- Repetición: `onceSession`.
- Destino `JV_031` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_032` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_035` · condiciones `[{"op":"hasFact","targetId":"F_J_DAUGHTER"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_005_R04** — Vi que tiene pocos alimentos. ¿Ha tenido dificultades para conseguir comida?
- Repetición: `onceSession`.
- Destino `JV_022` · condiciones `[{"op":"hasFact","targetId":"F_OBS_FRIDGE"},{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_HOME_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q005"]`.

**JV_005_R05** — Gracias por recibirme. Quisiera revisar un poco la vivienda.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_006

¿Cómo así que tiene miedo? ¿Qué le pasó? A veces discute mucho con nuestra hija.

**JV_006_R01** — Prefiero hablar primero con Elena antes de compartir más información.
- Repetición: `onceSession`.
- Destino `JV_008` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_006_R02** — Quisiera conocer mejor cómo es la convivencia aquí en casa.
- Repetición: `onceSession`.
- Destino `JV_031` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_032` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_035` · condiciones `[{"op":"hasFact","targetId":"F_J_DAUGHTER"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_006_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_007

Sí, eso que me contó por teléfono me dejó preocupado. ¿Qué está pasando?

**JV_007_R01** — Prefiero hablar primero con Elena antes de compartir más información.
- Repetición: `onceSession`.
- Destino `JV_008` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_007_R02** — Quisiera conocer mejor cómo es la convivencia aquí en casa.
- Repetición: `onceSession`.
- Destino `JV_031` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_032` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_035` · condiciones `[{"op":"hasFact","targetId":"F_J_DAUGHTER"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_007_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_008

Bueno... espero que ella esté bien.

**JV_008_R01** — ¿Cómo se ha encontrado de salud estos días?
- Repetición: `onceSession`.
- Destino `JV_010` · condiciones `[{"op":"hasFact","targetId":"F_J_MOB_SELF","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q003"]`.
- Destino `JV_011` · condiciones `[{"op":"hasFact","targetId":"F_J_MOB_SELF"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_008_R02** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_010

Pues mire, me cuesta caminar. Por eso uso el bastón. Pero trato de hacer mis cosas sin molestar a nadie.

**JV_010_R01** — ¿Cree que podría ayudar a Elena a levantarse cuando regrese?
- Repetición: `onceSession`.
- Destino `JV_012` · condiciones `[{"op":"hasFact","targetId":"F_J_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT"}]` · claves únicas `["D_JOAQUIN_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q004"]`.

**JV_010_R02** — Entiendo. Tampoco queremos que usted tenga que hacer esfuerzos que le puedan perjudicar.
- Repetición: `onceSession`.
- Destino `JV_013` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":10}]` · claves únicas `["D_JOAQUIN_HOME_Q008_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q008"]`.

**JV_010_R03** — ¿Quién podría ayudarles cuando alguno de los dos necesite asistencia?
- Repetición: `onceSession`.
- Destino `JV_014` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["V3_JV_NEIGHBOR_KNOWN"]` · guard `ninguno` · origen `[]`.

**JV_010_R04** — ¿Cómo se las ha arreglado con las comidas?
- Repetición: `onceSession`.
- Destino `JV_020` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_021` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_010_R05** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_011

Sí, como le contaba. Voy despacio, pero intento valerme por mí mismo.

**JV_011_R01** — ¿Cree que podría ayudar a Elena a levantarse cuando regrese?
- Repetición: `onceSession`.
- Destino `JV_012` · condiciones `[{"op":"hasFact","targetId":"F_J_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT"}]` · claves únicas `["D_JOAQUIN_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q004"]`.

**JV_011_R02** — Entiendo. Tampoco queremos que usted tenga que hacer esfuerzos que le puedan perjudicar.
- Repetición: `onceSession`.
- Destino `JV_013` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":10}]` · claves únicas `["D_JOAQUIN_HOME_Q008_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q008"]`.

**JV_011_R03** — ¿Quién podría ayudarles cuando alguno de los dos necesite asistencia?
- Repetición: `onceSession`.
- Destino `JV_014` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["V3_JV_NEIGHBOR_KNOWN"]` · guard `ninguno` · origen `[]`.

**JV_011_R04** — ¿Cómo se las ha arreglado con las comidas?
- Repetición: `onceSession`.
- Destino `JV_020` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_021` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_011_R05** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_012

Acompañarla sí, pero levantarla no. Ya no tengo fuerza para eso.

**JV_012_R01** — Entonces necesitamos pensar en un apoyo que les sirva a los dos.
- Repetición: `onceSession`.
- Destino `JV_013` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":10}]` · claves únicas `["D_JOAQUIN_HOME_Q008_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q008"]`.

**JV_012_R02** — ¿Su hija podría encargarse de esos cuidados?
- Repetición: `onceSession`.
- Destino `JV_031` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_032` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_035` · condiciones `[{"op":"hasFact","targetId":"F_J_DAUGHTER"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_012_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_013

Muchas gracias. Es que uno tampoco quiere depender de los demás.

**JV_013_R01** — ¿Cómo se las ha arreglado con las comidas?
- Repetición: `onceSession`.
- Destino `JV_020` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_021` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_013_R02** — ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_013_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_014

Pues no sé. Nuestra hija trabaja y la vecina nos ayuda cuando puede.

**JV_014_R01** — ¿Cómo ha sido la convivencia con su hija?
- Repetición: `onceSession`.
- Destino `JV_031` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_032` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_035` · condiciones `[{"op":"hasFact","targetId":"F_J_DAUGHTER"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_014_R02** — ¿Le parece bien que hable con su vecina?
- Repetición: `onceSession`.
- Destino `JV_040` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_041` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_014_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_020

Pues ahí me las voy arreglando con las comidas.

**JV_020_R01** — ¿Qué ha podido comer desde que Elena está hospitalizada?
- Repetición: `onceSession`.
- Destino `JV_022` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_HOME_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q005"]`.

**JV_020_R02** — Vi que tiene pocos alimentos. ¿Ha tenido dificultades para conseguir comida?
- Repetición: `onceSession`.
- Destino `JV_022` · condiciones `[{"op":"hasFact","targetId":"F_OBS_FRIDGE"},{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_HOME_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q005"]`.

**JV_020_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_021

Sí, esos días fueron difíciles. Menos mal que la vecina estuvo pendiente de mí.

**JV_021_R01** — ¿La ayuda de su vecina es algo habitual?
- Repetición: `onceSession`.
- Destino `JV_023` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_021_R02** — ¿Cree que necesitarían ayuda para organizar las comidas cuando Elena regrese?
- Repetición: `onceSession`.
- Destino `JV_024` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_021_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_022

No le voy a mentir. Estuve dos días comiendo pan y café, hasta que la vecina me trajo comida el miércoles.

**JV_022_R01** — ¿La ayuda de su vecina es algo habitual?
- Repetición: `onceSession`.
- Destino `JV_023` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_022_R02** — ¿Cree que necesitarían ayuda para organizar las comidas cuando Elena regrese?
- Repetición: `onceSession`.
- Destino `JV_024` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_022_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_023

Ella me ayuda cuando puede, pero tampoco quiero estar molestándola tanto.

**JV_023_R01** — ¿Le parece bien que hable con su vecina?
- Repetición: `onceSession`.
- Destino `JV_040` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_041` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_023_R02** — Entiendo. ¿Su hija también está pendiente de ustedes?
- Repetición: `onceSession`.
- Destino `JV_031` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_032` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_035` · condiciones `[{"op":"hasFact","targetId":"F_J_DAUGHTER"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_023_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_024

Pues sí, nos vendría bien algo de ayuda. Sobre todo mientras Elena se recupera.

**JV_024_R01** — ¿Qué posibilidades de apoyo tienen actualmente?
- Repetición: `onceSession`.
- Destino `JV_040` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_041` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_024_R02** — ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_024_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_031

Bien. Ella trabaja mucho, pero hace lo que puede.

**JV_031_R01** — Entiendo. No quiero ponerlo en una situación incómoda.
- Repetición: `onceSession`.
- Destino `JV_034` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":5}]` · claves únicas `["V3_JV_RESPECT"]` · guard `ninguno` · origen `[]`.

**JV_031_R02** — ¿Qué apoyos cree que necesitarían ustedes?
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_031_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_032

Últimamente llega muy cansada. A veces las cosas se complican aquí en la casa.

**JV_032_R01** — ¿A qué se refiere cuando dice que las cosas se complican?
- Repetición: `onceSession`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_034` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_032_R02** — Debe ser difícil para todos encontrar una forma de organizarse.
- Repetición: `onceSession`.
- Destino `JV_034` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":5}]` · claves únicas `["V3_JV_RESPECT"]` · guard `ninguno` · origen `[]`.

**JV_032_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_033

Llega tarde y agotada. A veces discute fuerte con Elena y yo no logro calmarlas. Pero tampoco quiero pensar mal de mi hija.

**JV_033_R01** — ¿Cómo se siente usted cuando ocurren esas discusiones?
- Repetición: `onceSession`.
- Destino `JV_035` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_033_R02** — Entiendo. Debemos buscar una alternativa que tenga en cuenta las necesidades de todos.
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_033_R03** — ¿Cree que sería útil hablar con alguien que pueda apoyarlos?
- Repetición: `onceSession`.
- Destino `JV_040` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_041` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_033_R04** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_034

Gracias por entender. Yo solo quisiera que pudiéramos estar tranquilos.

**JV_034_R01** — ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_034_R02** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_035

Pues me preocupa Elena. Yo quisiera ayudar, pero a veces no sé qué hacer.

**JV_035_R01** — Vamos a tener en cuenta también su situación. ¿Qué espera usted?
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_035_R02** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_040

Sí, la vecina ha sido muy buena con nosotros. Vive aquí al lado.

**JV_040_R01** — ¿Le parece bien que converse con ella sobre una posible ayuda, sin contarle asuntos privados de Elena?
- Repetición: `onceSession`.
- Destino `JV_042` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_NEIGHBOR"},{"op":"setFlag","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q006_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q006"]`.

**JV_040_R02** — Entiendo. Por ahora prefiero revisar otras alternativas. ¿Qué espera usted?
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_040_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_041

Como le dije por teléfono, puede hablar con ella.

**JV_041_R01** — ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_041_R02** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_042

Sí, claro. Puede preguntarle. Ella siempre ha estado muy pendiente.

**JV_042_R01** — Antes de irme, quisiera conocer qué espera usted de todo esto.
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_042_R02** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_050

Yo quisiera seguir al lado de Elena. Si alguien puede venir a ayudarnos, mucho mejor.

**JV_050_R01** — Vamos a tener en cuenta lo que ustedes desean al buscar alternativas.
- Repetición: `onceSession`.
- Destino `JV_052` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_050_R02** — Primero necesitamos saber qué apoyos podemos conseguir.
- Repetición: `onceSession`.
- Destino `JV_053` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_050_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_051

Como le decía por teléfono, lo que más me importa es que podamos seguir juntos.

**JV_051_R01** — Vamos a tener en cuenta lo que ustedes desean al buscar alternativas.
- Repetición: `onceSession`.
- Destino `JV_052` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_051_R02** — Primero necesitamos saber qué apoyos podemos conseguir.
- Repetición: `onceSession`.
- Destino `JV_053` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_051_R03** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_052

Muchas gracias. Eso es lo que más quisiera.

**JV_052_R01** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_053

Bueno, espero que encontremos alguna solución.

**JV_053_R01** — Gracias por recibirme. Voy a continuar con la valoración.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### JV_100

Dígame, ¿necesita algo más?

**JV_100_R01** — ¿Cómo se ha encontrado de salud estos días?
- Repetición: `onceSession`.
- Variante de opción: Me comentó por teléfono que le cuesta caminar. ¿Cómo se organiza aquí en casa? — `{"conditions":[{"op":"hasFact","targetId":"F_J_MOB_SELF"}]}`
- Destino `JV_010` · condiciones `[{"op":"hasFact","targetId":"F_J_MOB_SELF","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_MOB_SELF"}]` · claves únicas `["D_JOAQUIN_HOME_Q003_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q003"]`.
- Destino `JV_011` · condiciones `[{"op":"hasFact","targetId":"F_J_MOB_SELF"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_100_R02** — ¿Cómo se las ha arreglado con las comidas?
- Repetición: `onceSession`.
- Variante de opción: Me quedé pensando en lo que me contó de las comidas. — `{"conditions":[{"op":"hasFact","targetId":"F_J_FOOD"}]}`
- Destino `JV_020` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_021` · condiciones `[{"op":"hasFact","targetId":"F_J_FOOD"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_100_R03** — ¿Cómo se han organizado con su hija durante estos días?
- Repetición: `onceSession`.
- Destino `JV_031` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_032` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40},{"op":"trustAtLeast","targetId":"joaquin","valueInt":55,"negate":true},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_033` · condiciones `[{"op":"trustAtLeast","targetId":"joaquin","valueInt":55},{"op":"hasFact","targetId":"F_J_DAUGHTER","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q009_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q009"]`.
- Destino `JV_035` · condiciones `[{"op":"hasFact","targetId":"F_J_DAUGHTER"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_100_R04** — Vi que tiene pocos alimentos. ¿Ha tenido dificultades para conseguir comida?
- Repetición: `onceSession`.
- Destino `JV_022` · condiciones `[{"op":"hasFact","targetId":"F_OBS_FRIDGE"},{"op":"hasFact","targetId":"F_J_FOOD","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_FOOD"},{"op":"addFact","targetId":"F_NEIGHBOR"}]` · claves únicas `["D_JOAQUIN_HOME_Q005_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q005"]`.

**JV_100_R05** — Gracias por recibirme. Quisiera revisar un poco la vivienda.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_100_R06** — ¿Le parece bien que hable con su vecina?
- Repetición: `onceSession`.
- Destino `JV_040` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `JV_041` · condiciones `[{"op":"flagEquals","targetId":"joaquin_neighbor_ok","valueString":"yes"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_100_R07** — ¿Qué le gustaría que tuviéramos en cuenta al organizar los cuidados?
- Repetición: `onceSession`.
- Destino `JV_050` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_NEAR"},{"op":"setPreference","targetId":"joaquin_near","valueString":"yes"}]` · claves únicas `["D_JOAQUIN_HOME_Q007_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q007"]`.
- Destino `JV_051` · condiciones `[{"op":"hasFact","targetId":"F_J_NEAR"}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_100_R08** — Quisiera aclarar algo sobre los cuidados que necesitarán.
- Repetición: `onceSession`.
- Destino `JV_012` · condiciones `[{"op":"hasFact","targetId":"F_J_LIMIT","negate":true}]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT"}]` · claves únicas `["D_JOAQUIN_HOME_Q004_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q004"]`.

### JV_001

Buenos días, pase, por favor. ¿Cómo sigue Elena?

- Variante de texto: Ah, usted es quien me llamó del hospital. Pase. ¿Cómo está Elena? — `{"conditions":[{"op":"trustAtLeast","targetId":"joaquin","valueInt":40,"negate":true}]}`
- Variante de texto: Qué bueno que vino. Lo estaba esperando. Cuénteme, ¿cómo sigue Elena? — `{"conditions":[{"op":"trustAtLeast","targetId":"joaquin","valueInt":60}]}`
**JV_001_R01** — Está estable. Muchas gracias por recibirme, don Joaquín. Quería saber cómo se encuentra usted.
- Repetición: `onceSession`.
- Destino `JV_004` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"joaquin","valueInt":5}]` · claves únicas `["D_JOAQUIN_HOME_Q001_ONCE"]` · guard `ninguno` · origen `["D_JOAQUIN_HOME_Q001"]`.

**JV_001_R02** — Está estable. Necesito revisar las condiciones de la vivienda antes de su salida.
- Repetición: `onceSession`.
- Destino `JV_005` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**JV_001_R03** — Está estable, pero le da miedo regresar a casa.
- Repetición: `onceSession`.
- Destino `JV_007` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"disclosure_minor","valueString":"yes"},{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q002_ONCE"]` · guard `joaquinAlreadyToldFear` · origen `["D_JOAQUIN_HOME_Q002"]`.
- Destino `JV_006` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"setFlag","targetId":"disclosure_minor","valueString":"yes"},{"op":"addFact","targetId":"F_J_DAUGHTER"}]` · claves únicas `["D_JOAQUIN_HOME_Q002_ONCE"]` · guard `joaquinNotToldFear` · origen `["D_JOAQUIN_HOME_Q002"]`.

### BYE

Con mucho gusto. Gracias por venir. Si habla con Elena, dígale que estoy pendiente de ella.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
