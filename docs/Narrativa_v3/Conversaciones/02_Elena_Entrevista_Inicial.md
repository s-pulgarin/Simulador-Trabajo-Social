# 02 — Elena Entrevista Inicial

Guion principal y reencuentros aprobados. Se completan enlaces faltantes; nuevos efectos de confianza explícitos. Revelación sensible nunca automática por insistencia. No repetir F_ABUSE.

- ID: `D_ELENA`; personaje: `elena`.
- Entrada: `EL_001`; reencuentro: `EL_AGAIN`.
- Acción original: `INV03`. Conservar sus requisitos, coste, ubicación y efectos.

## Diagrama completo

```mermaid
flowchart TD
    EL_001["EL_001 — Buenos días... ¿Viene por lo de mi salida? Me dijeron que posiblemente me manden a casa hoy."]
    EL_002["EL_002 — Ah, bueno. Muchas gracias por venir. La verdad es que tengo muchas cosas en la cabeza."]
    EL_003["EL_003 — Ah, entiendo. ¿Qué necesita saber?"]
    EL_004["EL_004 — ¿Responsable de mí? Pues yo siempre me he valido por mi cuenta."]
    EL_010["EL_010 — Vivo con Joaquín, mi esposo, y una de mis hijas. Tengo otros dos hijos, pero viven fuera del municipio."]
    EL_011["EL_011 — Él tiene 80 años, anda con bastón y le cuesta caminar. Me preocupa cómo estará haciendo las cosas sin mí."]
    EL_012["EL_012 — Ella trabaja casi todo el día. Dice que no puede seguir faltando al trabajo por nosotros."]
    EL_013["EL_013 — Joaquín estaría conmigo, pero él no tiene fuerza para levantarme. Mi hija trabaja y no sé cómo vamos a hacer."]
    EL_014["EL_014 — Últimamente hemos discutido mucho por los gastos y por quién se encarga de cuidarnos."]
    EL_015["EL_015 — Eso me dejaría más tranquila. Él también necesita que alguien le ayude."]
    EL_016["EL_016 — No lo sé. Le preocupa mucho perder otro día de trabajo."]
    EL_020["EL_020 — Pues mi pensión es lo único fijo que tenemos. De ahí sacamos para el arriendo, los servicios y la comida. Este mes no nos alcanzó."]
    EL_021["EL_021 — No tenemos nada acordado. Por eso hemos tenido tantas discusiones últimamente."]
    EL_022["EL_022 — Yo quiero seguir decidiendo sobre mi plata. Si van a hablar de los gastos, quiero estar presente."]
    EL_023["EL_023 — Sí, pero quiero estar presente. No quiero que decidan por mí."]
    EL_024["EL_024 — Eso es lo que quiero. Poder seguir tomando mis propias decisiones."]
    EL_025["EL_025 — Pero es mi pensión... Yo también tengo derecho a opinar, ¿no?"]
    EL_030["EL_030 — La verdad, no he dormido bien. Quiero estar con Joaquín, pero cada vez que pienso en volver a la casa me entra una angustia..."]
    EL_031["EL_031 — Eso también, pero no es solamente por los cuidados."]
    EL_032["EL_032 — Sí... creo que me haría bien. Nunca había hablado de esto con nadie."]
    EL_033["EL_033 — Ojalá fuera tan sencillo..."]
    EL_034["EL_034 — No... prefiero no hablar de eso. Son asuntos de la casa."]
    EL_035["EL_035 — Es que a veces me da miedo quedarme sola con mi hija."]
    EL_036["EL_036 — Hay momentos en que me da miedo quedarme sola con mi hija. Han pasado cosas que no le he contado a nadie."]
    EL_037["EL_037 — Gracias. No quiero que esto empeore las cosas en casa."]
    EL_038["EL_038 — Ya le dije que no quiero hablar de eso."]
    EL_039["EL_039 — Perdóneme, pero todavía no me siento capaz de hablar de eso."]
    EL_040["EL_040 — Antes de venir al hospital, mi hija me dijo que mantenerme salía muy caro. Me gritó y, cuando me levanté para buscar mi bolso, me empujó. Desde ese día me da miedo quedarme sola con ella."]
    EL_041["EL_041 — Es que no quiero que se entere de que le conté... ¿Usted le va a decir algo?"]
    EL_042["EL_042 — No había querido hablar de esto. Me preocupa quién se va a enterar ahora."]
    EL_043["EL_043 — No, por favor. No quiero que ella se entere de lo que le dije."]
    EL_044["EL_044 — Gracias. Lo que quiero es saber qué van a hacer antes de que hablen con ella."]
    EL_045["EL_045 — Eso me tranquiliza un poco. Pero quiero saber qué van a contar y a quién."]
    EL_046["EL_046 — Ay, gracias... Me quita un peso de encima."]
    EL_047["EL_047 — No, por favor. Tengo miedo de que las cosas empeoren."]
    EL_050["EL_050 — Yo lo que quiero es estar cerca de Joaquín. Hemos estado juntos tantos años... Y quiero seguir decidiendo sobre mis cosas, sobre mi pensión."]
    EL_051["EL_051 — Muchas gracias. No quiero que me separen de él ni que decidan todo sin preguntarme."]
    EL_052["EL_052 — Está bien, pero por favor no se olviden de preguntarme a mí también."]
    EL_103["EL_103 — Bueno... podemos hablar, pero no quiero sentirme presionada."]
    EL_104["EL_104 — Aquí voy, esperando a ver qué pasa."]
    EL_110["EL_110 — Bueno, dígame. La escucho."]
    EL_121["EL_121 — ¿Se refiere a lo que le conté de mi hija? He estado preocupada por eso."]
    EL_122["EL_122 — Preferiría dejar las cosas como están. No quiero más problemas."]
    EL_123["EL_123 — Es que no sé si contarle esas cosas vaya a empeorar todo."]
    EL_124["EL_124 — He estado pensando en lo que hablamos. Hay algo que creo que debería contarle."]
    EL_125["EL_125 — Sí, eso me gustaría saberlo."]
    EL_126["EL_126 — Bueno... eso me deja un poco más tranquila."]
    EL_127["EL_127 — Gracias por entenderme."]
    EL_128["EL_128 — Ya le dije que no quiero hablar de eso."]
    EL_130["EL_130 — Lo que no quiero es que ella se entere sin que yo sepa qué está pasando."]
    EL_131["EL_131 — Me da miedo que después las cosas sean peores en la casa."]
    EL_132["EL_132 — Bueno, gracias por tenerme en cuenta."]
    EL_140["EL_140 — ¿Ha podido averiguar algo? Me preocupa mucho Joaquín."]
    EL_141["EL_141 — Bueno... ojalá podamos encontrar alguna solución."]
    EL_PRIV["EL_PRIV — Está bien. Lo que quiero es saberlo antes, sobre todo si van a hablar con mi hija."]
    EL_WAIT["EL_WAIT — Preferiría que no hablara con ella todavía. Hay cosas que necesito contarle a usted primero."]
    EL_AGAIN["EL_AGAIN — Ah, volvió. Dígame, ¿qué necesita?"]
    BYE["BYE — Bueno. Muchas gracias por venir a hablar conmigo."]
    FIN["FIN — cerrar y notificar"]
    EL_001 -->|"EL_001_R01 · Buenos días, doña Elena. Soy de Trabajo Social. Quisiera conocer su situación y saber cómo podemos ayudarla."| EL_002
    EL_001 -->|"EL_001_R02 · Buenos días. El médico me pidió valorar sus condiciones familiares antes del alta."| EL_003
    EL_001 -->|"EL_001_R03 · Necesitamos saber quién se hará responsable de usted cuando salga."| EL_004
    EL_002 -->|"EL_002_R01 · ¿Qué es lo que más le preocupa en este momento?"| EL_030
    EL_002 -->|"EL_002_R02 · Cuénteme un poco sobre las personas con las que vive."| EL_010
    EL_002 -->|"EL_002_R03 · Antes de seguir, quisiera explicarle cómo manejamos la información que usted me cuente. Solo compartiremos lo necesario para su atención y protección y le explicaré las actuaciones."| EL_PRIV
    EL_002 -->|"EL_002_R04 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_003 -->|"EL_003_R01 · ¿Qué es lo que más le preocupa en este momento?"| EL_030
    EL_003 -->|"EL_003_R02 · Cuénteme un poco sobre las personas con las que vive."| EL_010
    EL_003 -->|"EL_003_R03 · Antes de seguir, quisiera explicarle cómo manejamos la información que usted me cuente. Solo compartiremos lo necesario para su atención y protección y le explicaré las actuaciones."| EL_PRIV
    EL_003 -->|"EL_003_R04 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_004 -->|"EL_004_R01 · Discúlpeme, no quería dar a entender eso. Me gustaría conocer su situación."| EL_002
    EL_004 -->|"EL_004_R02 · Lo digo porque necesitará ayuda durante su recuperación."| EL_013
    EL_004 -->|"EL_004_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_010 -->|"EL_010_R01 · ¿Cómo está don Joaquín de salud?"| EL_011
    EL_010 -->|"EL_010_R02 · ¿Cómo se organizan con su hija?"| EL_012
    EL_010 -->|"EL_010_R03 · ¿Cómo se llevan entre ustedes?"| EL_014
    EL_010 -->|"EL_010_R04 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_011 -->|"EL_011_R01 · ¿Él podría ayudarla durante su recuperación?"| EL_013
    EL_011 -->|"EL_011_R02 · ¿Su hija podría ayudarles a los dos?"| EL_012
    EL_011 -->|"EL_011_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_012 -->|"EL_012_R01 · ¿Y sus otros hijos colaboran de alguna manera?"| EL_014
    EL_012 -->|"EL_012_R02 · Entonces, ¿quién podría ayudarla cuando regrese?"| EL_013
    EL_012 -->|"EL_012_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_013 -->|"EL_013_R01 · Tendremos que pensar en una ayuda que también tenga en cuenta las necesidades de Joaquín."| EL_015
    EL_013 -->|"EL_013_R02 · ¿Cree que su hija podría reorganizar sus horarios?"| EL_016
    EL_013 -->|"EL_013_R03 · ¿Cómo se siente con la idea de regresar en esas condiciones?"| EL_030
    EL_013 -->|"EL_013_R04 · ¿Qué puede hacer Joaquín por su cuenta?"| EL_011
    EL_013 -->|"EL_013_R05 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_014 -->|"EL_014_R01 · ¿Cómo hacen para cubrir los gastos de la casa?"| EL_020
    EL_014 -->|"EL_014_R02 · ¿Cómo se siente usted con esas discusiones?"| EL_030
    EL_014 -->|"EL_014_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_015 -->|"EL_015_R01 · ¿Qué es lo que más le preocupa de volver a casa?"| EL_030
    EL_015 -->|"EL_015_R02 · Quisiera entender también cómo se sostienen económicamente."| EL_020
    EL_015 -->|"EL_015_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_016 -->|"EL_016_R01 · Entiendo. ¿Cómo se organizan con los gastos?"| EL_020
    EL_016 -->|"EL_016_R02 · ¿Y usted cómo se siente con todo esto?"| EL_030
    EL_016 -->|"EL_016_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_020 -->|"EL_020_R01 · ¿Sus hijos también aportan para los gastos?"| EL_021
    EL_020 -->|"EL_020_R02 · ¿Usted es quien administra su pensión?"| EL_022
    EL_020 -->|"EL_020_R03 · Podríamos revisar con su familia cómo distribuir mejor los gastos."| EL_023
    EL_020 -->|"EL_020_R04 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_021 -->|"EL_021_R01 · ¿Cómo le gustaría que se organizaran esos aportes?"| EL_022
    EL_021 -->|"EL_021_R02 · ¿Esas discusiones le preocupan al pensar en regresar?"| EL_030
    EL_021 -->|"EL_021_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_022 -->|"EL_022_R01 · Por supuesto. Cualquier acuerdo sobre su dinero debe tenerla en cuenta."| EL_024
    EL_022 -->|"EL_022_R02 · Lo importante será conseguir que sus hijos se pongan de acuerdo."| EL_025
    EL_022 -->|"EL_022_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_023 -->|"EL_023_R01 · Por supuesto. Cualquier acuerdo sobre su dinero debe tenerla en cuenta."| EL_024
    EL_023 -->|"EL_023_R02 · Lo importante será conseguir que sus hijos se pongan de acuerdo."| EL_025
    EL_023 -->|"EL_023_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_024 -->|"EL_024_R01 · Además de eso, ¿qué es importante para usted al momento de salir del hospital?"| EL_030
    EL_024 -->|"EL_024_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_025 -->|"EL_025_R01 · Tiene razón. Usted debe participar en esa decisión."| EL_024
    EL_025 -->|"EL_025_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_030 -->|"EL_030_R01 · ¿Hay algo en casa que le haga sentir insegura? · variante 1"| EL_034
    EL_030 -->|"EL_030_R01 · ¿Hay algo en casa que le haga sentir insegura? · variante 2"| EL_035
    EL_030 -->|"EL_030_R01 · ¿Hay algo en casa que le haga sentir insegura? · variante 3"| EL_036
    EL_030 -->|"EL_030_R02 · ¿Le preocupa no tener quién la cuide?"| EL_031
    EL_030 -->|"EL_030_R03 · ¿Le gustaría hablar con alguien del equipo sobre cómo se ha estado sintiendo?"| EL_032
    EL_030 -->|"EL_030_R04 · Seguramente se sentirá mejor cuando vuelva a estar con su familia."| EL_033
    EL_030 -->|"EL_030_R05 · Podríamos conversar con su hija para aclarar sus preocupaciones."| EL_WAIT
    EL_030 -->|"EL_030_R06 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_031 -->|"EL_031_R01 · ¿Qué más le preocupa? · variante 1"| EL_034
    EL_031 -->|"EL_031_R01 · ¿Qué más le preocupa? · variante 2"| EL_035
    EL_031 -->|"EL_031_R01 · ¿Qué más le preocupa? · variante 3"| EL_036
    EL_031 -->|"EL_031_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_032 -->|"EL_032_R01 · Si se siente cómoda, puede contarme qué le está preocupando. · variante 1"| EL_034
    EL_032 -->|"EL_032_R01 · Si se siente cómoda, puede contarme qué le está preocupando. · variante 2"| EL_035
    EL_032 -->|"EL_032_R01 · Si se siente cómoda, puede contarme qué le está preocupando. · variante 3"| EL_036
    EL_032 -->|"EL_032_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_033 -->|"EL_033_R01 · Discúlpeme. No quiero restarle importancia a lo que siente. · variante 1"| EL_034
    EL_033 -->|"EL_033_R01 · Discúlpeme. No quiero restarle importancia a lo que siente. · variante 2"| EL_035
    EL_033 -->|"EL_033_R01 · Discúlpeme. No quiero restarle importancia a lo que siente. · variante 3"| EL_036
    EL_033 -->|"EL_033_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_034 -->|"EL_034_R01 · Está bien. No tiene que contarme nada que no quiera."| EL_037
    EL_034 -->|"EL_034_R02 · Necesito que me diga qué está pasando."| EL_038
    EL_034 -->|"EL_034_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_035 -->|"EL_035_R01 · Si se siente cómoda, ¿podría contarme qué ocurrió? · variante 1"| EL_040
    EL_035 -->|"EL_035_R01 · Si se siente cómoda, ¿podría contarme qué ocurrió? · variante 2"| EL_039
    EL_035 -->|"EL_035_R02 · Podemos hablarlo a su ritmo. No quiero que se sienta presionada."| EL_037
    EL_035 -->|"EL_035_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_036 -->|"EL_036_R01 · Si se siente cómoda, ¿podría contarme qué ocurrió? · variante 1"| EL_040
    EL_036 -->|"EL_036_R01 · Si se siente cómoda, ¿podría contarme qué ocurrió? · variante 2"| EL_039
    EL_036 -->|"EL_036_R02 · Podemos hablarlo a su ritmo. No quiero que se sienta presionada."| EL_037
    EL_036 -->|"EL_036_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_037 -->|"EL_037_R01 · ¿Qué es lo que teme que pueda pasar? · variante 1"| EL_034
    EL_037 -->|"EL_037_R01 · ¿Qué es lo que teme que pueda pasar? · variante 2"| EL_035
    EL_037 -->|"EL_037_R01 · ¿Qué es lo que teme que pueda pasar? · variante 3"| EL_036
    EL_037 -->|"EL_037_R02 · Si quiere, podemos hablar de lo que ocurrió. · variante 1"| EL_040
    EL_037 -->|"EL_037_R02 · Si quiere, podemos hablar de lo que ocurrió. · variante 2"| EL_039
    EL_037 -->|"EL_037_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_038 -->|"EL_038_R01 · Lo entiendo. Disculpe por insistir."| BYE
    EL_039 -->|"EL_039_R01 · No se preocupe. Podemos ir poco a poco."| EL_037
    EL_039 -->|"EL_039_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_040 -->|"EL_040_R01 · Lamento mucho que haya pasado por eso. Gracias por confiar en mí."| EL_041
    EL_040 -->|"EL_040_R02 · ¿Esto se lo ha contado a alguien más?"| EL_042
    EL_040 -->|"EL_040_R03 · Creo que tendremos que hablar con su hija sobre lo sucedido."| EL_043
    EL_040 -->|"EL_040_R04 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_041 -->|"EL_041_R01 · Necesitamos valorar su seguridad. Le explicaré qué debemos compartir, con quién y por qué."| EL_044
    EL_041 -->|"EL_041_R02 · Podemos valorar medidas de protección antes de contactar nuevamente a su hija."| EL_045
    EL_041 -->|"EL_041_R03 · Tranquila, esto quedará entre nosotros. No se lo contaré a nadie."| EL_046
    EL_041 -->|"EL_041_R04 · Creo que debemos reunir a la familia para aclarar lo sucedido."| EL_047
    EL_041 -->|"EL_041_R05 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_042 -->|"EL_042_R01 · Necesitamos valorar su seguridad. Le explicaré qué debemos compartir, con quién y por qué."| EL_044
    EL_042 -->|"EL_042_R02 · Podemos valorar medidas de protección antes de contactar nuevamente a su hija."| EL_045
    EL_042 -->|"EL_042_R03 · Tranquila, esto quedará entre nosotros. No se lo contaré a nadie."| EL_046
    EL_042 -->|"EL_042_R04 · Creo que debemos reunir a la familia para aclarar lo sucedido."| EL_047
    EL_042 -->|"EL_042_R05 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_043 -->|"EL_043_R01 · Necesitamos valorar su seguridad. Le explicaré qué debemos compartir, con quién y por qué."| EL_044
    EL_043 -->|"EL_043_R02 · Podemos valorar medidas de protección antes de contactar nuevamente a su hija."| EL_045
    EL_043 -->|"EL_043_R03 · Tranquila, esto quedará entre nosotros. No se lo contaré a nadie."| EL_046
    EL_043 -->|"EL_043_R04 · Creo que debemos reunir a la familia para aclarar lo sucedido."| EL_047
    EL_043 -->|"EL_043_R05 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_044 -->|"EL_044_R01 · Quisiera saber qué es lo más importante para usted al organizar su salida."| EL_050
    EL_044 -->|"EL_044_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_045 -->|"EL_045_R01 · Le explicaré qué información necesitamos compartir para ayudarla. Antes debemos valorar su seguridad."| EL_044
    EL_045 -->|"EL_045_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_046 -->|"EL_046_R01 · Quisiera saber qué es lo más importante para usted al organizar su salida."| EL_050
    EL_046 -->|"EL_046_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_047 -->|"EL_047_R01 · Le explicaré qué información necesitamos compartir para ayudarla. Antes debemos valorar su seguridad."| EL_044
    EL_047 -->|"EL_047_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_050 -->|"EL_050_R01 · Entiendo. Vamos a tener en cuenta lo que usted quiere al buscar alternativas."| EL_051
    EL_050 -->|"EL_050_R02 · Primero necesitamos conocer qué posibilidades tiene su familia."| EL_052
    EL_050 -->|"EL_050_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_051 -->|"EL_051_R01 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_052 -->|"EL_052_R01 · Por supuesto. Usted debe participar en esas decisiones."| EL_051
    EL_052 -->|"EL_052_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_103 -->|"EL_103_R01 · Por supuesto, doña Elena."| EL_110
    EL_103 -->|"EL_103_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_104 -->|"EL_104_R01 · Quería aclarar algunas cosas con usted."| EL_110
    EL_104 -->|"EL_104_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_110 -->|"EL_110_R01 · Quisiera conocer un poco mejor cómo se organizan en casa."| EL_010
    EL_110 -->|"EL_110_R02 · Quisiera entender cómo se organizan con los gastos."| EL_020
    EL_110 -->|"EL_110_R03 · ¿Cómo se siente con la idea de regresar a casa?"| EL_030
    EL_110 -->|"EL_110_R04 · Quisiera conocer qué espera usted de su salida."| EL_050
    EL_110 -->|"EL_110_R05 · Quiero explicarle cómo manejamos la información personal."| EL_PRIV
    EL_110 -->|"EL_110_R06 · Quería aclarar cómo está Joaquín."| EL_011
    EL_110 -->|"EL_110_R07 · ¿Quién podría ayudarla durante la recuperación?"| EL_013
    EL_110 -->|"EL_110_R08 · ¿Cómo se organiza su hija con el trabajo?"| EL_012
    EL_110 -->|"EL_110_R09 · ¿Quién decide sobre el dinero de su pensión?"| EL_022
    EL_110 -->|"EL_110_R10 · ¿Le gustaría hablar con alguien del equipo sobre la angustia que me comentó?"| EL_032
    EL_110 -->|"EL_110_R11 · Antes me comentó que algo le preocupaba. ¿Se siente cómoda hablando de eso ahora? · variante 1"| EL_122
    EL_110 -->|"EL_110_R11 · Antes me comentó que algo le preocupaba. ¿Se siente cómoda hablando de eso ahora? · variante 2"| EL_123
    EL_110 -->|"EL_110_R11 · Antes me comentó que algo le preocupaba. ¿Se siente cómoda hablando de eso ahora? · variante 3"| EL_124
    EL_110 -->|"EL_110_R12 · Quisiera aclarar cómo vamos a manejar la información que me contó."| EL_121
    EL_110 -->|"EL_110_R13 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_121 -->|"EL_121_R01 · Sí. Quiero explicarle cómo vamos a manejar esa información."| EL_130
    EL_121 -->|"EL_121_R02 · ¿Hay algo que le preocupe especialmente de las actuaciones que podamos realizar?"| EL_131
    EL_121 -->|"EL_121_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_122 -->|"EL_122_R01 · Lo entiendo. No voy a obligarla a hablar."| EL_127
    EL_122 -->|"EL_122_R02 · Pero necesito saber qué está pasando para poder ayudarla."| EL_128
    EL_122 -->|"EL_122_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_123 -->|"EL_123_R01 · Podemos hablar con calma. También podemos aclarar cómo se manejará esa información."| EL_125
    EL_123 -->|"EL_123_R02 · Si todavía no se siente preparada, podemos dejarlo para otro momento."| EL_127
    EL_123 -->|"EL_123_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_124 -->|"EL_124_R01 · Claro, doña Elena. La escucho."| EL_040
    EL_124 -->|"EL_124_R02 · Antes de que me cuente, quisiera explicarle cómo manejamos la información personal."| EL_125
    EL_124 -->|"EL_124_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_125 -->|"EL_125_R01 · Solo compartiremos la información necesaria para su atención y protección. Le explicaré las actuaciones que correspondan."| EL_126
    EL_125 -->|"EL_125_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_126 -->|"EL_126_R01 · Si se siente preparada, la escucho. · variante 1"| EL_040
    EL_126 -->|"EL_126_R01 · Si se siente preparada, la escucho. · variante 2"| EL_039
    EL_126 -->|"EL_126_R02 · Podemos continuar cuando se sienta preparada."| BYE
    EL_127 -->|"EL_127_R01 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_128 -->|"EL_128_R01 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_130 -->|"EL_130_R01 · Tendremos en cuenta su seguridad y le explicaremos las actuaciones necesarias."| EL_132
    EL_130 -->|"EL_130_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_131 -->|"EL_131_R01 · Tendremos en cuenta su seguridad y le explicaremos las actuaciones necesarias."| EL_132
    EL_131 -->|"EL_131_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_132 -->|"EL_132_R01 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_140 -->|"EL_140_R01 · Todavía estoy revisando las posibilidades. Quería saber cómo se encontraba."| EL_141
    EL_140 -->|"EL_140_R02 · Volveré cuando tenga más información."| BYE
    EL_141 -->|"EL_141_R01 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_PRIV -->|"EL_PRIV_R01 · ¿Cómo se siente con la idea de regresar a casa?"| EL_030
    EL_PRIV -->|"EL_PRIV_R02 · ¿Con quién vive actualmente?"| EL_010
    EL_PRIV -->|"EL_PRIV_R03 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_WAIT -->|"EL_WAIT_R01 · ¿Qué le hace sentir insegura? · variante 1"| EL_034
    EL_WAIT -->|"EL_WAIT_R01 · ¿Qué le hace sentir insegura? · variante 2"| EL_035
    EL_WAIT -->|"EL_WAIT_R01 · ¿Qué le hace sentir insegura? · variante 3"| EL_036
    EL_WAIT -->|"EL_WAIT_R02 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    EL_AGAIN -->|"EL_AGAIN_R01 · Quería disculparme si antes la hice sentir incómoda."| EL_103
    EL_AGAIN -->|"EL_AGAIN_R02 · Quisiera retomar algunas cosas que hablamos antes."| EL_110
    EL_AGAIN -->|"EL_AGAIN_R03 · Solo quería saber cómo se encuentra."| EL_104
    EL_AGAIN -->|"EL_AGAIN_R04 · Quisiera contarle cómo va la valoración."| EL_140
    EL_AGAIN -->|"EL_AGAIN_R05 · Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información."| BYE
    BYE --> FIN
```

## Especificación de nodos

### EL_001

Buenos días... ¿Viene por lo de mi salida? Me dijeron que posiblemente me manden a casa hoy.

**EL_001_R01** — Buenos días, doña Elena. Soy de Trabajo Social. Quisiera conocer su situación y saber cómo podemos ayudarla.
- Repetición: `onceSession`.
- Destino `EL_002` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q001_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q001"]`.

**EL_001_R02** — Buenos días. El médico me pidió valorar sus condiciones familiares antes del alta.
- Repetición: `onceSession`.
- Destino `EL_003` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_Q002"]`.

**EL_001_R03** — Necesitamos saber quién se hará responsable de usted cuando salga.
- Repetición: `onceSession`.
- Destino `EL_004` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":-5}]` · claves únicas `["D_ELENA_Q003_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q003"]`.

### EL_002

Ah, bueno. Muchas gracias por venir. La verdad es que tengo muchas cosas en la cabeza.

**EL_002_R01** — ¿Qué es lo que más le preocupa en este momento?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_002_R02** — Cuénteme un poco sobre las personas con las que vive.
- Repetición: `onceSession`.
- Destino `EL_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_HOME"}]` · claves únicas `["D_ELENA_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q004"]`.

**EL_002_R03** — Antes de seguir, quisiera explicarle cómo manejamos la información que usted me cuente. Solo compartiremos lo necesario para su atención y protección y le explicaré las actuaciones.
- Repetición: `onceSession`.
- Destino `EL_PRIV` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q010_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q010"]`.

**EL_002_R04** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_003

Ah, entiendo. ¿Qué necesita saber?

**EL_003_R01** — ¿Qué es lo que más le preocupa en este momento?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_003_R02** — Cuénteme un poco sobre las personas con las que vive.
- Repetición: `onceSession`.
- Destino `EL_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_HOME"}]` · claves únicas `["D_ELENA_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q004"]`.

**EL_003_R03** — Antes de seguir, quisiera explicarle cómo manejamos la información que usted me cuente. Solo compartiremos lo necesario para su atención y protección y le explicaré las actuaciones.
- Repetición: `onceSession`.
- Destino `EL_PRIV` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q010_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q010"]`.

**EL_003_R04** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_004

¿Responsable de mí? Pues yo siempre me he valido por mi cuenta.

**EL_004_R01** — Discúlpeme, no quería dar a entender eso. Me gustaría conocer su situación.
- Repetición: `onceSession`.
- Destino `EL_002` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["V3_EL_APOLOGY"]` · guard `ninguno` · origen `[]`.

**EL_004_R02** — Lo digo porque necesitará ayuda durante su recuperación.
- Repetición: `onceSession`.
- Destino `EL_013` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT_E"}]` · claves únicas `["D_ELENA_Q006_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q006"]`.

**EL_004_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_010

Vivo con Joaquín, mi esposo, y una de mis hijas. Tengo otros dos hijos, pero viven fuera del municipio.

**EL_010_R01** — ¿Cómo está don Joaquín de salud?
- Repetición: `onceSession`.
- Destino `EL_011` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB"}]` · claves únicas `["D_ELENA_Q013_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q013"]`.

**EL_010_R02** — ¿Cómo se organizan con su hija?
- Repetición: `onceSession`.
- Destino `EL_012` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_WORK_E"}]` · claves únicas `["D_ELENA_Q014_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q014"]`.

**EL_010_R03** — ¿Cómo se llevan entre ustedes?
- Repetición: `onceSession`.
- Destino `EL_014` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_CONFLICT"}]` · claves únicas `["D_ELENA_Q012_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q012"]`.

**EL_010_R04** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_011

Él tiene 80 años, anda con bastón y le cuesta caminar. Me preocupa cómo estará haciendo las cosas sin mí.

**EL_011_R01** — ¿Él podría ayudarla durante su recuperación?
- Repetición: `onceSession`.
- Destino `EL_013` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT_E"}]` · claves únicas `["D_ELENA_Q006_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q006"]`.

**EL_011_R02** — ¿Su hija podría ayudarles a los dos?
- Repetición: `onceSession`.
- Destino `EL_012` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_WORK_E"}]` · claves únicas `["D_ELENA_Q014_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q014"]`.

**EL_011_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_012

Ella trabaja casi todo el día. Dice que no puede seguir faltando al trabajo por nosotros.

**EL_012_R01** — ¿Y sus otros hijos colaboran de alguna manera?
- Repetición: `onceSession`.
- Destino `EL_014` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_CONFLICT"}]` · claves únicas `["D_ELENA_Q012_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q012"]`.

**EL_012_R02** — Entonces, ¿quién podría ayudarla cuando regrese?
- Repetición: `onceSession`.
- Destino `EL_013` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT_E"}]` · claves únicas `["D_ELENA_Q006_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q006"]`.

**EL_012_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_013

Joaquín estaría conmigo, pero él no tiene fuerza para levantarme. Mi hija trabaja y no sé cómo vamos a hacer.

**EL_013_R01** — Tendremos que pensar en una ayuda que también tenga en cuenta las necesidades de Joaquín.
- Repetición: `onceSession`.
- Destino `EL_015` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q018_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q018"]`.

**EL_013_R02** — ¿Cree que su hija podría reorganizar sus horarios?
- Repetición: `onceSession`.
- Destino `EL_016` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_WORK_E"}]` · claves únicas `["D_ELENA_Q019_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q019"]`.

**EL_013_R03** — ¿Cómo se siente con la idea de regresar en esas condiciones?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_013_R04** — ¿Qué puede hacer Joaquín por su cuenta?
- Repetición: `onceSession`.
- Destino `EL_011` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB"}]` · claves únicas `["D_ELENA_Q017_ONCE"]` · guard `destinationNotVisitedSession` · origen `["D_ELENA_Q017"]`.

**EL_013_R05** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_014

Últimamente hemos discutido mucho por los gastos y por quién se encarga de cuidarnos.

**EL_014_R01** — ¿Cómo hacen para cubrir los gastos de la casa?
- Repetición: `onceSession`.
- Destino `EL_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_PENSION"}]` · claves únicas `["D_ELENA_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q005"]`.

**EL_014_R02** — ¿Cómo se siente usted con esas discusiones?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_014_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_015

Eso me dejaría más tranquila. Él también necesita que alguien le ayude.

**EL_015_R01** — ¿Qué es lo que más le preocupa de volver a casa?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_015_R02** — Quisiera entender también cómo se sostienen económicamente.
- Repetición: `onceSession`.
- Destino `EL_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_PENSION"}]` · claves únicas `["D_ELENA_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q005"]`.

**EL_015_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_016

No lo sé. Le preocupa mucho perder otro día de trabajo.

**EL_016_R01** — Entiendo. ¿Cómo se organizan con los gastos?
- Repetición: `onceSession`.
- Destino `EL_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_PENSION"}]` · claves únicas `["D_ELENA_Q005_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q005"]`.

**EL_016_R02** — ¿Y usted cómo se siente con todo esto?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_016_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_020

Pues mi pensión es lo único fijo que tenemos. De ahí sacamos para el arriendo, los servicios y la comida. Este mes no nos alcanzó.

**EL_020_R01** — ¿Sus hijos también aportan para los gastos?
- Repetición: `onceSession`.
- Destino `EL_021` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_CONFLICT"}]` · claves únicas `["D_ELENA_Q016_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q016"]`.

**EL_020_R02** — ¿Usted es quien administra su pensión?
- Repetición: `onceSession`.
- Destino `EL_022` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_ELENA_Q015_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q015"]`.

**EL_020_R03** — Podríamos revisar con su familia cómo distribuir mejor los gastos.
- Repetición: `onceSession`.
- Destino `EL_023` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_ELENA_Q015_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q015"]`.

**EL_020_R04** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_021

No tenemos nada acordado. Por eso hemos tenido tantas discusiones últimamente.

**EL_021_R01** — ¿Cómo le gustaría que se organizaran esos aportes?
- Repetición: `onceSession`.
- Destino `EL_022` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_ELENA_Q015_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q015"]`.

**EL_021_R02** — ¿Esas discusiones le preocupan al pensar en regresar?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_021_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_022

Yo quiero seguir decidiendo sobre mi plata. Si van a hablar de los gastos, quiero estar presente.

**EL_022_R01** — Por supuesto. Cualquier acuerdo sobre su dinero debe tenerla en cuenta.
- Repetición: `onceSession`.
- Destino `EL_024` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_022_R02** — Lo importante será conseguir que sus hijos se pongan de acuerdo.
- Repetición: `onceSession`.
- Destino `EL_025` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":-5}]` · claves únicas `["V3_EL_MONEY_DISMISS"]` · guard `ninguno` · origen `[]`.

**EL_022_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_023

Sí, pero quiero estar presente. No quiero que decidan por mí.

**EL_023_R01** — Por supuesto. Cualquier acuerdo sobre su dinero debe tenerla en cuenta.
- Repetición: `onceSession`.
- Destino `EL_024` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_023_R02** — Lo importante será conseguir que sus hijos se pongan de acuerdo.
- Repetición: `onceSession`.
- Destino `EL_025` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":-5}]` · claves únicas `["V3_EL_MONEY_DISMISS"]` · guard `ninguno` · origen `[]`.

**EL_023_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_024

Eso es lo que quiero. Poder seguir tomando mis propias decisiones.

**EL_024_R01** — Además de eso, ¿qué es importante para usted al momento de salir del hospital?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_024_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_025

Pero es mi pensión... Yo también tengo derecho a opinar, ¿no?

**EL_025_R01** — Tiene razón. Usted debe participar en esa decisión.
- Repetición: `onceSession`.
- Destino `EL_024` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["V3_EL_MONEY_REPAIR"]` · guard `ninguno` · origen `[]`.

**EL_025_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_030

La verdad, no he dormido bien. Quiero estar con Joaquín, pero cada vez que pienso en volver a la casa me entra una angustia...

**EL_030_R01** — ¿Hay algo en casa que le haga sentir insegura?
- Repetición: `onceSession`.
- Destino `EL_034` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.
- Destino `EL_035` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40},{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"},{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q020_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q020"]`.
- Destino `EL_036` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"},{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q020_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q020"]`.

**EL_030_R02** — ¿Le preocupa no tener quién la cuide?
- Repetición: `onceSession`.
- Destino `EL_031` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_Q021"]`.

**EL_030_R03** — ¿Le gustaría hablar con alguien del equipo sobre cómo se ha estado sintiendo?
- Repetición: `onceSession`.
- Destino `EL_032` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_WANTS_SUPPORT"},{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q022_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q022"]`.

**EL_030_R04** — Seguramente se sentirá mejor cuando vuelva a estar con su familia.
- Repetición: `onceSession`.
- Destino `EL_033` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `["D_ELENA_Q023"]`.

**EL_030_R05** — Podríamos conversar con su hija para aclarar sus preocupaciones.
- Repetición: `onceSession`.
- Destino `EL_WAIT` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"}]` · claves únicas `["D_ELENA_Q024_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q024"]`.

**EL_030_R06** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_031

Eso también, pero no es solamente por los cuidados.

**EL_031_R01** — ¿Qué más le preocupa?
- Repetición: `onceSession`.
- Destino `EL_034` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.
- Destino `EL_035` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40},{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q026_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q026"]`.
- Destino `EL_036` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q026_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q026"]`.

**EL_031_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_032

Sí... creo que me haría bien. Nunca había hablado de esto con nadie.

**EL_032_R01** — Si se siente cómoda, puede contarme qué le está preocupando.
- Repetición: `onceSession`.
- Destino `EL_034` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.
- Destino `EL_035` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40},{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q026_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q026"]`.
- Destino `EL_036` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q026_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q026"]`.

**EL_032_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_033

Ojalá fuera tan sencillo...

**EL_033_R01** — Discúlpeme. No quiero restarle importancia a lo que siente.
- Repetición: `onceSession`.
- Destino `EL_034` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.
- Destino `EL_035` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40},{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q026_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q026"]`.
- Destino `EL_036` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q026_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q026"]`.

**EL_033_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_034

No... prefiero no hablar de eso. Son asuntos de la casa.

**EL_034_R01** — Está bien. No tiene que contarme nada que no quiera.
- Repetición: `onceSession`.
- Destino `EL_037` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10}]` · claves únicas `["D_ELENA_Q009_ONCE"]` · guard `ninguno` · origen `[]`.

**EL_034_R02** — Necesito que me diga qué está pasando.
- Repetición: `onceSession`.
- Destino `EL_038` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":-10}]` · claves únicas `["V3_EL_INSIST"]` · guard `ninguno` · origen `[]`.

**EL_034_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_035

Es que a veces me da miedo quedarme sola con mi hija.

**EL_035_R01** — Si se siente cómoda, ¿podría contarme qué ocurrió?
- Repetición: `onceSession`.
- Destino `EL_040` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_ABUSE"},{"op":"addFact","targetId":"F_E_PRIVACY"}]` · claves únicas `["D_ELENA_Q_DISCLOSE_F_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q_DISCLOSE_F"]`.
- Destino `EL_039` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.

**EL_035_R02** — Podemos hablarlo a su ritmo. No quiero que se sienta presionada.
- Repetición: `onceSession`.
- Destino `EL_037` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10}]` · claves únicas `["D_ELENA_Q009_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q009"]`.

**EL_035_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_036

Hay momentos en que me da miedo quedarme sola con mi hija. Han pasado cosas que no le he contado a nadie.

**EL_036_R01** — Si se siente cómoda, ¿podría contarme qué ocurrió?
- Repetición: `onceSession`.
- Destino `EL_040` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_ABUSE"},{"op":"addFact","targetId":"F_E_PRIVACY"}]` · claves únicas `["D_ELENA_Q_DISCLOSE_F_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q_DISCLOSE_F"]`.
- Destino `EL_039` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.

**EL_036_R02** — Podemos hablarlo a su ritmo. No quiero que se sienta presionada.
- Repetición: `onceSession`.
- Destino `EL_037` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10}]` · claves únicas `["D_ELENA_Q009_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q009"]`.

**EL_036_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_037

Gracias. No quiero que esto empeore las cosas en casa.

**EL_037_R01** — ¿Qué es lo que teme que pueda pasar?
- Repetición: `onceSession`.
- Destino `EL_034` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.
- Destino `EL_035` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40},{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q026_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q026"]`.
- Destino `EL_036` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q026_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q026"]`.

**EL_037_R02** — Si quiere, podemos hablar de lo que ocurrió.
- Repetición: `onceSession`.
- Destino `EL_040` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"},{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_ABUSE"},{"op":"addFact","targetId":"F_E_PRIVACY"}]` · claves únicas `["D_ELENA_Q_DISCLOSE_T_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q_DISCLOSE_T"]`.
- Destino `EL_039` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.

**EL_037_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_038

Ya le dije que no quiero hablar de eso.

**EL_038_R01** — Lo entiendo. Disculpe por insistir.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_039

Perdóneme, pero todavía no me siento capaz de hablar de eso.

**EL_039_R01** — No se preocupe. Podemos ir poco a poco.
- Repetición: `onceSession`.
- Destino `EL_037` · condiciones `[{"op":"hasFact","targetId":"F_E_FEAR"}]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10}]` · claves únicas `["D_ELENA_Q009_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q009"]`.

**EL_039_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_040

Antes de venir al hospital, mi hija me dijo que mantenerme salía muy caro. Me gritó y, cuando me levanté para buscar mi bolso, me empujó. Desde ese día me da miedo quedarme sola con ella.

**EL_040_R01** — Lamento mucho que haya pasado por eso. Gracias por confiar en mí.
- Repetición: `onceSession`.
- Destino `EL_041` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_040_R02** — ¿Esto se lo ha contado a alguien más?
- Repetición: `onceSession`.
- Destino `EL_042` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_040_R03** — Creo que tendremos que hablar con su hija sobre lo sucedido.
- Repetición: `onceSession`.
- Destino `EL_043` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_040_R04** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_041

Es que no quiero que se entere de que le conté... ¿Usted le va a decir algo?

**EL_041_R01** — Necesitamos valorar su seguridad. Le explicaré qué debemos compartir, con quién y por qué.
- Repetición: `onceSession`.
- Destino `EL_044` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q028_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q028"]`.

**EL_041_R02** — Podemos valorar medidas de protección antes de contactar nuevamente a su hija.
- Repetición: `onceSession`.
- Destino `EL_045` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q029_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q029"]`.

**EL_041_R03** — Tranquila, esto quedará entre nosotros. No se lo contaré a nadie.
- Repetición: `onceSession`.
- Destino `EL_046` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"false_promise","valueString":"yes"}]` · claves únicas `["D_ELENA_Q030_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q030"]`.

**EL_041_R04** — Creo que debemos reunir a la familia para aclarar lo sucedido.
- Repetición: `onceSession`.
- Destino `EL_047` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":-10},{"op":"setFlag","targetId":"mediation_pressed","valueString":"yes"}]` · claves únicas `["D_ELENA_Q031_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q031"]`.

**EL_041_R05** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_042

No había querido hablar de esto. Me preocupa quién se va a enterar ahora.

**EL_042_R01** — Necesitamos valorar su seguridad. Le explicaré qué debemos compartir, con quién y por qué.
- Repetición: `onceSession`.
- Destino `EL_044` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q028_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q028"]`.

**EL_042_R02** — Podemos valorar medidas de protección antes de contactar nuevamente a su hija.
- Repetición: `onceSession`.
- Destino `EL_045` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q029_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q029"]`.

**EL_042_R03** — Tranquila, esto quedará entre nosotros. No se lo contaré a nadie.
- Repetición: `onceSession`.
- Destino `EL_046` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"false_promise","valueString":"yes"}]` · claves únicas `["D_ELENA_Q030_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q030"]`.

**EL_042_R04** — Creo que debemos reunir a la familia para aclarar lo sucedido.
- Repetición: `onceSession`.
- Destino `EL_047` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":-10},{"op":"setFlag","targetId":"mediation_pressed","valueString":"yes"}]` · claves únicas `["D_ELENA_Q031_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q031"]`.

**EL_042_R05** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_043

No, por favor. No quiero que ella se entere de lo que le dije.

**EL_043_R01** — Necesitamos valorar su seguridad. Le explicaré qué debemos compartir, con quién y por qué.
- Repetición: `onceSession`.
- Destino `EL_044` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q028_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q028"]`.

**EL_043_R02** — Podemos valorar medidas de protección antes de contactar nuevamente a su hija.
- Repetición: `onceSession`.
- Destino `EL_045` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q029_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q029"]`.

**EL_043_R03** — Tranquila, esto quedará entre nosotros. No se lo contaré a nadie.
- Repetición: `onceSession`.
- Destino `EL_046` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"false_promise","valueString":"yes"}]` · claves únicas `["D_ELENA_Q030_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q030"]`.

**EL_043_R04** — Creo que debemos reunir a la familia para aclarar lo sucedido.
- Repetición: `onceSession`.
- Destino `EL_047` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":-10},{"op":"setFlag","targetId":"mediation_pressed","valueString":"yes"}]` · claves únicas `["D_ELENA_Q031_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q031"]`.

**EL_043_R05** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_044

Gracias. Lo que quiero es saber qué van a hacer antes de que hablen con ella.

**EL_044_R01** — Quisiera saber qué es lo más importante para usted al organizar su salida.
- Repetición: `onceSession`.
- Destino `EL_050` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_NEAR"},{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_ELENA_Q011_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q011"]`.

**EL_044_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_045

Eso me tranquiliza un poco. Pero quiero saber qué van a contar y a quién.

**EL_045_R01** — Le explicaré qué información necesitamos compartir para ayudarla. Antes debemos valorar su seguridad.
- Repetición: `onceSession`.
- Destino `EL_044` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q028_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q028"]`.

**EL_045_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_046

Ay, gracias... Me quita un peso de encima.

**EL_046_R01** — Quisiera saber qué es lo más importante para usted al organizar su salida.
- Repetición: `onceSession`.
- Destino `EL_050` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_NEAR"},{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_ELENA_Q011_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q011"]`.

**EL_046_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_047

No, por favor. Tengo miedo de que las cosas empeoren.

**EL_047_R01** — Le explicaré qué información necesitamos compartir para ayudarla. Antes debemos valorar su seguridad.
- Repetición: `onceSession`.
- Destino `EL_044` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q028_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q028"]`.

**EL_047_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_050

Yo lo que quiero es estar cerca de Joaquín. Hemos estado juntos tantos años... Y quiero seguir decidiendo sobre mis cosas, sobre mi pensión.

**EL_050_R01** — Entiendo. Vamos a tener en cuenta lo que usted quiere al buscar alternativas.
- Repetición: `onceSession`.
- Destino `EL_051` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_050_R02** — Primero necesitamos conocer qué posibilidades tiene su familia.
- Repetición: `onceSession`.
- Destino `EL_052` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_050_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_051

Muchas gracias. No quiero que me separen de él ni que decidan todo sin preguntarme.

**EL_051_R01** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_052

Está bien, pero por favor no se olviden de preguntarme a mí también.

**EL_052_R01** — Por supuesto. Usted debe participar en esas decisiones.
- Repetición: `onceSession`.
- Destino `EL_051` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_052_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_103

Bueno... podemos hablar, pero no quiero sentirme presionada.

**EL_103_R01** — Por supuesto, doña Elena.
- Repetición: `onceSession`.
- Destino `EL_110` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_103_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_104

Aquí voy, esperando a ver qué pasa.

**EL_104_R01** — Quería aclarar algunas cosas con usted.
- Repetición: `onceSession`.
- Destino `EL_110` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_104_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_110

Bueno, dígame. La escucho.

**EL_110_R01** — Quisiera conocer un poco mejor cómo se organizan en casa.
- Repetición: `onceSession`.
- Destino `EL_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_HOME"}]` · claves únicas `["D_ELENA_Q004_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q004"]`.

**EL_110_R02** — Quisiera entender cómo se organizan con los gastos.
- Repetición: `onceSession`.
- Destino `EL_020` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_PENSION"}]` · claves únicas `["D_ELENA_Q005_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q005"]`.

**EL_110_R03** — ¿Cómo se siente con la idea de regresar a casa?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q007"]`.

**EL_110_R04** — Quisiera conocer qué espera usted de su salida.
- Repetición: `onceSession`.
- Destino `EL_050` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_NEAR"},{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_ELENA_Q011_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q011"]`.

**EL_110_R05** — Quiero explicarle cómo manejamos la información personal.
- Repetición: `onceSession`.
- Destino `EL_PRIV` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q010_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q010"]`.

**EL_110_R06** — Quería aclarar cómo está Joaquín.
- Repetición: `onceSession`.
- Destino `EL_011` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_MOB"}]` · claves únicas `["D_ELENA_Q013_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q013"]`.

**EL_110_R07** — ¿Quién podría ayudarla durante la recuperación?
- Repetición: `onceSession`.
- Destino `EL_013` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_J_LIMIT_E"}]` · claves únicas `["D_ELENA_Q006_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q006"]`.

**EL_110_R08** — ¿Cómo se organiza su hija con el trabajo?
- Repetición: `onceSession`.
- Destino `EL_012` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_D_WORK_E"}]` · claves únicas `["D_ELENA_Q014_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q014"]`.

**EL_110_R09** — ¿Quién decide sobre el dinero de su pensión?
- Repetición: `onceSession`.
- Destino `EL_022` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_MONEY"},{"op":"setPreference","targetId":"elena_money","valueString":"self"}]` · claves únicas `["D_ELENA_Q015_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q015"]`.

**EL_110_R10** — ¿Le gustaría hablar con alguien del equipo sobre la angustia que me comentó?
- Repetición: `onceSession`.
- Destino `EL_032` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_WANTS_SUPPORT"},{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["D_ELENA_Q022_ONCE"]` · guard `destinationNotVisitedEver` · origen `["D_ELENA_Q022"]`.

**EL_110_R11** — Antes me comentó que algo le preocupaba. ¿Se siente cómoda hablando de eso ahora?
- Repetición: `onceSession`.
- Destino `EL_122` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_ABUSE","negate":true},{"op":"trustAtLeast","targetId":"elena","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `EL_123` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_ABUSE","negate":true},{"op":"trustAtLeast","targetId":"elena","valueInt":40},{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.
- Destino `EL_124` · condiciones `[{"op":"hasFact","targetId":"F_DISTRESS"},{"op":"hasFact","targetId":"F_ABUSE","negate":true},{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_110_R12** — Quisiera aclarar cómo vamos a manejar la información que me contó.
- Repetición: `onceSession`.
- Destino `EL_121` · condiciones `[{"op":"hasFact","targetId":"F_ABUSE"},{"op":"flagEquals","targetId":"privacy_explained","valueString":"yes","negate":true}]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_110_R13** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_121

¿Se refiere a lo que le conté de mi hija? He estado preocupada por eso.

**EL_121_R01** — Sí. Quiero explicarle cómo vamos a manejar esa información.
- Repetición: `onceSession`.
- Destino `EL_130` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_121_R02** — ¿Hay algo que le preocupe especialmente de las actuaciones que podamos realizar?
- Repetición: `onceSession`.
- Destino `EL_131` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_121_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_122

Preferiría dejar las cosas como están. No quiero más problemas.

**EL_122_R01** — Lo entiendo. No voy a obligarla a hablar.
- Repetición: `onceSession`.
- Destino `EL_127` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["V3_EL_RESPECT_REENCOUNTER"]` · guard `ninguno` · origen `[]`.

**EL_122_R02** — Pero necesito saber qué está pasando para poder ayudarla.
- Repetición: `onceSession`.
- Destino `EL_128` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":-10}]` · claves únicas `["V3_EL_INSIST_REENCOUNTER"]` · guard `ninguno` · origen `[]`.

**EL_122_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_123

Es que no sé si contarle esas cosas vaya a empeorar todo.

**EL_123_R01** — Podemos hablar con calma. También podemos aclarar cómo se manejará esa información.
- Repetición: `onceSession`.
- Destino `EL_125` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_123_R02** — Si todavía no se siente preparada, podemos dejarlo para otro momento.
- Repetición: `onceSession`.
- Destino `EL_127` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["V3_EL_RESPECT_REENCOUNTER"]` · guard `ninguno` · origen `[]`.

**EL_123_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_124

He estado pensando en lo que hablamos. Hay algo que creo que debería contarle.

**EL_124_R01** — Claro, doña Elena. La escucho.
- Repetición: `onceSession`.
- Destino `EL_040` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_ABUSE"},{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q_DISCLOSE_F_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q_DISCLOSE_F"]`.

**EL_124_R02** — Antes de que me cuente, quisiera explicarle cómo manejamos la información personal.
- Repetición: `onceSession`.
- Destino `EL_125` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_124_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_125

Sí, eso me gustaría saberlo.

**EL_125_R01** — Solo compartiremos la información necesaria para su atención y protección. Le explicaré las actuaciones que correspondan.
- Repetición: `onceSession`.
- Destino `EL_126` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_E_PRIVACY"},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"},{"op":"changeTrust","targetId":"elena","valueInt":10}]` · claves únicas `["D_ELENA_Q010_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q010"]`.

**EL_125_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_126

Bueno... eso me deja un poco más tranquila.

**EL_126_R01** — Si se siente preparada, la escucho.
- Repetición: `onceSession`.
- Destino `EL_040` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_ABUSE"},{"op":"addFact","targetId":"F_E_PRIVACY"}]` · claves únicas `["D_ELENA_Q_DISCLOSE_F_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q_DISCLOSE_F"]`.
- Destino `EL_039` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.

**EL_126_R02** — Podemos continuar cuando se sienta preparada.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_127

Gracias por entenderme.

**EL_127_R01** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_128

Ya le dije que no quiero hablar de eso.

**EL_128_R01** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_130

Lo que no quiero es que ella se entere sin que yo sepa qué está pasando.

**EL_130_R01** — Tendremos en cuenta su seguridad y le explicaremos las actuaciones necesarias.
- Repetición: `onceSession`.
- Destino `EL_132` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q028_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q028"]`.

**EL_130_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_131

Me da miedo que después las cosas sean peores en la casa.

**EL_131_R01** — Tendremos en cuenta su seguridad y le explicaremos las actuaciones necesarias.
- Repetición: `onceSession`.
- Destino `EL_132` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":10},{"op":"setFlag","targetId":"privacy_explained","valueString":"yes"}]` · claves únicas `["D_ELENA_Q028_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q028"]`.

**EL_131_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_132

Bueno, gracias por tenerme en cuenta.

**EL_132_R01** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_140

¿Ha podido averiguar algo? Me preocupa mucho Joaquín.

**EL_140_R01** — Todavía estoy revisando las posibilidades. Quería saber cómo se encontraba.
- Repetición: `onceSession`.
- Destino `EL_141` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_140_R02** — Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_141

Bueno... ojalá podamos encontrar alguna solución.

**EL_141_R01** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_PRIV

Está bien. Lo que quiero es saberlo antes, sobre todo si van a hablar con mi hija.

**EL_PRIV_R01** — ¿Cómo se siente con la idea de regresar a casa?
- Repetición: `onceSession`.
- Destino `EL_030` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_DISTRESS"},{"op":"addFact","targetId":"F_E_NEAR"},{"op":"setPreference","targetId":"elena_near","valueString":"yes"}]` · claves únicas `["D_ELENA_Q007_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q007"]`.

**EL_PRIV_R02** — ¿Con quién vive actualmente?
- Repetición: `onceSession`.
- Destino `EL_010` · condiciones `[]` · efectos `[{"op":"addFact","targetId":"F_HOME"}]` · claves únicas `["D_ELENA_Q004_ONCE"]` · guard `ninguno` · origen `["D_ELENA_Q004"]`.

**EL_PRIV_R03** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_WAIT

Preferiría que no hablara con ella todavía. Hay cosas que necesito contarle a usted primero.

**EL_WAIT_R01** — ¿Qué le hace sentir insegura?
- Repetición: `onceSession`.
- Destino `EL_034` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40,"negate":true}]` · efectos `[]` · claves únicas `[]` · guard `notAbuseKnown` · origen `[]`.
- Destino `EL_035` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":40},{"op":"trustAtLeast","targetId":"elena","valueInt":55,"negate":true}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q027_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q027"]`.
- Destino `EL_036` · condiciones `[{"op":"trustAtLeast","targetId":"elena","valueInt":55}]` · efectos `[{"op":"addFact","targetId":"F_E_FEAR"}]` · claves únicas `["D_ELENA_Q027_ONCE"]` · guard `notAbuseKnown` · origen `["D_ELENA_Q027"]`.

**EL_WAIT_R02** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### EL_AGAIN

Ah, volvió. Dígame, ¿qué necesita?

- Variante de texto: ¿Otra vez? ¿Necesita algo más de mí? — `{"conditions":[{"op":"trustAtLeast","targetId":"elena","valueInt":40,"negate":true}]}`
- Variante de texto: Qué bueno que volvió. ¿Ha podido averiguar algo? — `{"conditions":[{"op":"trustAtLeast","targetId":"elena","valueInt":60}]}`
**EL_AGAIN_R01** — Quería disculparme si antes la hice sentir incómoda.
- Repetición: `onceSession`.
- Destino `EL_103` · condiciones `[]` · efectos `[{"op":"changeTrust","targetId":"elena","valueInt":5}]` · claves únicas `["V3_EL_REAPOLOGY"]` · guard `priorElenaTrustLoss` · origen `[]`.

**EL_AGAIN_R02** — Quisiera retomar algunas cosas que hablamos antes.
- Repetición: `onceSession`.
- Destino `EL_110` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `initialElenaTopicsPending` · origen `[]`.

**EL_AGAIN_R03** — Solo quería saber cómo se encuentra.
- Repetición: `onceSession`.
- Destino `EL_104` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

**EL_AGAIN_R04** — Quisiera contarle cómo va la valoración.
- Repetición: `onceSession`.
- Destino `EL_140` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `initialElenaTopicsComplete` · origen `[]`.

**EL_AGAIN_R05** — Gracias por hablar conmigo, doña Elena. Volveré cuando tenga más información.
- Repetición: `always`.
- Destino `BYE` · condiciones `[]` · efectos `[]` · claves únicas `[]` · guard `ninguno` · origen `[]`.

### BYE

Bueno. Muchas gracias por venir a hablar conmigo.

**Transición automática al terminar el texto:** `FIN`.

## Integración y validación

Consultar el contrato general y el JSON estructurado. Validar condiciones reales, ausencia de revelaciones prematuras, cierres, reencuentros y efectos de cada rama. No sustituir las reglas del caso por inferencias del texto.
