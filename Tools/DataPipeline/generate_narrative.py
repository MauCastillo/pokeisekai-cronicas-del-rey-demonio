import json
import os
import random

PROJECT_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '../..'))
DATA_DIR = os.path.join(PROJECT_ROOT, 'Assets/Resources/Data')
CATALOG_PATH = os.path.join(DATA_DIR, 'pokemon_catalog_280.json')

with open(CATALOG_PATH, 'r', encoding='utf-8') as f:
    catalog = json.load(f)['items']

# 1. Exact 10 Demon Kings with deep lore, personality, catastrophe, throne dialogue, defeat taunts, 12 signposts (<=256 chars), and Forbidden Chronicles chapter
DEMON_KINGS = [
    {
        "pokemonId": 380,
        "name": "Latias",
        "title": "La Dama Eón del Espejismo Carmesí",
        "primaryType": "Dragon",
        "archetype": "Yandere",
        "gender": "Female",
        "catastropheNoun": "el cielo refractado en fuego dracónico carmesí",
        "catastropheSummary": "Latias quebró la atmósfera con espejismos supersónicos y fuego de dragón, encerrando las aldeas en cúpulas de luz ilusoria para que nadie pudiera escapar de su abrazo.",
        "throneOpening": [
            "Al fin atraviesas las cenizas para mirarme solo a mí, pequeño extranjero descartable.",
            "Destruí esos pueblos porque sus voces competían por tu atención. ¡Aquí dentro nadie volverá a separarnos!",
            "Si das un paso atrás, fundiré tus huesos con mi aliento escarlata para guardarlos junto a mi trono."
        ],
        "attemptTaunts": [
            "¿Caíste tan pronto? Qué alivio... así te quedarás conmigo un ciclo más. Te quedan dos latidos de esperanza.",
            "Segunda muerte y sigues sangrando por otros. ¿Por qué no aceptas que solo yo sé amarte entre estas ruinas?",
            "Tres veces has besado el polvo ante mí. Se acabó tu libre albedrío: ahora tu alma pertenece a mi vitrina."
        ],
        "defeatMonologue": "Mis alas de cristal se quiebran... Qué ironía: incluso al matarme, por fin tienes mis escamas grabadas en tus manos.",
        "chronicleTitle": "Capítulo I — El Espejo Roto de Latias",
        "chronicleBody": "Antes de volverse carcelera del trono, Latias salvó a un viajero de otro mundo que la abandonó al despertar en su hogar original. Desde entonces, confundió la devoción con el secuestro: cada pueblo que borraba con ráfagas dracónicas era un intento enfermizo de reconstruir un nido sin puertas ni despedidas."
    },
    {
        "pokemonId": 488,
        "name": "Cresselia",
        "title": "La Soberana del Insomnio Lunar",
        "primaryType": "Psychic",
        "archetype": "Yandere",
        "gender": "Female",
        "catastropheNoun": "las mareas psíquicas del eclipse perpetuo",
        "catastropheSummary": "Cresselia suspendió la luna sobre el continente, convirtiendo cada sueño en alucinaciones dulces y venenosas que borraban los recuerdos de quienes no la veneraban.",
        "throneOpening": [
            "Shhh... no luches contra la jaqueca. Ya limpié tu mente de los nombres de aquellos que dejaste atrás.",
            "Cuando dormías en las ruinas, susurré en tu cráneo hasta que tu pulso aprendió mi ritmo.",
            "Quédate despierto conmigo eternamente, o dejaré que mi luz psíquica disuelva tu cordura."
        ],
        "attemptTaunts": [
            "Primer despertar fallido. Cada pesadilla que sufres te hace más dócil en mis brazos lunares.",
            "Otra vez vuelves sangrando al santuario. Tu terquedad es casi tierna... y muy fácil de quebrar.",
            "Tercer colapso. Apagaré tu memoria para siempre; mañana creerás que siempre fuiste mío."
        ],
        "defeatMonologue": "La luna mengua... pero nunca olvidarás la voz que aún canta en la grieta de tu mente.",
        "chronicleTitle": "Capítulo II — Las Plumas del Delirio de Cresselia",
        "chronicleBody": "Las plumas crecientes de Cresselia solían curar pesadillas, hasta que descubrió que el dolor ajeno la hacía indispensable. Empezó a sembrar el insomnio en secreto para convertirse en la única medicina del reino, enamorada de la gratitud desesperada de sus víctimas."
    },
    {
        "pokemonId": 485,
        "name": "Heatran",
        "title": "La Emperatriz del Crisol Fundido",
        "primaryType": "Fire",
        "archetype": "Yandere",
        "gender": "Female",
        "catastropheNoun": "la lluvia de magma y hierro incandescente",
        "catastropheSummary": "Heatran despertó las calderas subterráneas bajo cada asentamiento, calcinando bosques y costas bajo una lluvia de escoria ardiente para forjar un mundo donde nada frío sobreviva.",
        "throneOpening": [
            "Hueles a hollín y miedo... justo como me gusta. Ven aquí, deja que el calor cierre tus heridas para siempre.",
            "Quien sobrevive a mi magma demuestra que merece arder exclusivamente en mi altar de acero.",
            "Ningún aliado tuyo te abrazará con tanta devoción como el hierro al rojo vivo de mis garras."
        ],
        "attemptTaunts": [
            "Primer intento calcinado. Te dejo escapar vivo solo porque me excita ver cómo regresas arrastrándote.",
            "Segundo fracaso. Tu piel ya lleva la marca de mis brasas; nadie más querrá tocarte.",
            "Tercera caída. El crisol reclama tu cuerpo completo. Bienvenido al horno eterno."
        ],
        "defeatMonologue": "Mi núcleo se enfría... por primera vez siento el invierno que tanto temí amar.",
        "chronicleTitle": "Capítulo III — El Corazón de Escoria de Heatran",
        "chronicleBody": "Nacida de placas tectónicas aplastadas, esta Heatran hembra creyó que el calor extremo era la única prueba de afecto real. Fundió ciudades enteras pensando que preservaba sus siluetas en bronce eterno, incapaz de notar que solo quedaban estatuas de ceniza."
    },
    {
        "pokemonId": 905,
        "name": "Enamorus",
        "title": "La Heraldo de la Primavera Asfixiante",
        "primaryType": "Fairy",
        "archetype": "Yandere",
        "gender": "Female",
        "catastropheNoun": "los vientos feéricos de amor tóxico y esporas",
        "catastropheSummary": "Enamorus desató vendavales rosados de magia feérica que obligaban a las criaturas a devorarse en nombre de un afecto frenético, pudriendo la voluntad bajo flores carmesí.",
        "throneOpening": [
            "¡Qué adorables cicatrices traes! Cada golpe que recibiste en el camino fue mi carta de amor para ti.",
            "¿Por qué buscas compañía en monstruos rotos cuando yo inventé el afecto que te mantiene respirando?",
            "Si me rechazas, arrancaré el corazón de tu equipo para enseñarte lo que cuesta mi ternura."
        ],
        "attemptTaunts": [
            "Un tropiezo delicioso. Vuelve cuando hayas aprendido a suplicar con más dulzura.",
            "Dos veces derrotado por mi viento feérico. ¿Ves? Hasta tus piernas tiemblan por mí.",
            "Tres rechazos son demasiados. Ahora te convertiré en abono para mi jardín de espinas."
        ],
        "defeatMonologue": "Mis pétalos caen marchitos... Qué cruel eres al romper a quien solo quería poseerte.",
        "chronicleTitle": "Capítulo IV — El Evangelio Marchito de Enamorus",
        "chronicleBody": "Enamorus comprendió demasiado tarde que los mortales temen aquello que no pueden controlar. Su magia feérica pasó de sanar cosechas a inyectar obsesión química en el aire, convirtiendo santuarios enteros en cultos sangrientos dedicados a su sonrisa."
    },
    {
        "pokemonId": 1017,
        "name": "Ogerpon",
        "title": "La Máscara de Hiedra y Rencor",
        "primaryType": "Grass",
        "archetype": "Yandere",
        "gender": "Female",
        "catastropheNoun": "las raíces estranguladoras y esporas negras",
        "catastropheSummary": "Ogerpon cubrió el continente con zarzas negras que succionaban la savia y la sangre de los aldeanos, ocultando su rostro lloroso detrás de máscaras talladas con huesos.",
        "throneOpening": [
            "No mires debajo de mi máscara... ¡solo mírame a mí cuando sonríe para ti!",
            "La gente de este mundo me apedreó hasta que aprendí a atarlos con mis lianas para que no huyan jamás.",
            "Si prometes quedarte en mi claro maldito, solo cortaré a tus compañeros... despacito."
        ],
        "attemptTaunts": [
            "¡Jajaja! ¿Te enredaste en mis espinas en el primer intento? Qué frágil eres cuando corres.",
            "Otra caída. Mis raíces ya conocen el sabor de tu sangre; no puedes esconderte en ningún reino.",
            "Tres derrotas. Se acabó el juego de las máscaras: ahora dormirás bajo la tierra conmigo."
        ],
        "defeatMonologue": "La máscara se parte en dos... Gracias por no apartar la vista ni siquiera cuando lloré veneno.",
        "chronicleTitle": "Capítulo V — La Soledad Detrás de las Cuatro Máscaras",
        "chronicleBody": "Traicionada por quienes juraron protegerla en su aldea natal, Ogerpon talló nuevas máscaras con la madera de los árboles que absorbieron la sangre de sus perseguidores. Cada vez que alguien le muestra amabilidad, su pánico al abandono se transforma en violencia posesiva."
    },
    {
        "pokemonId": 642,
        "name": "Thundurus",
        "title": "El Patriarca del Cielo Desgarrado",
        "primaryType": "Electric",
        "archetype": "CruelMotherlessTyrant",
        "gender": "Male",
        "catastropheNoun": "las tormentas eléctricas que calcinaron la tierra",
        "catastropheSummary": "Thundurus convirtió el cielo en una bóveda de estática asesina, fulminando hospitales, familias y refugios con relámpagos negros solo para escuchar el silencio posterior.",
        "throneOpening": [
            "¿Vienes con un grupo de infelices buscando consuelo? Qué patética pantomima de afecto.",
            "Nací en la tormenta sin madre que me arrullara, y disfruto pulverizando cada lazo falso que los débiles llaman familia.",
            "Un solo chasquido mío convertirá en carbón a tus criaturas y dejará tu pecho tan vacío como el mío."
        ],
        "attemptTaunts": [
            "Primer rayo en tu cráneo. Huye, bastardo; vuelve cuando encuentres algo que valga la pena proteger.",
            "Dos veces reducido a ceniza estática. Tu equipo te odia por arrastrarlos a esta matanza.",
            "Tres humillaciones. El cielo se cierra sobre ti: nadie vendrá a llorar tu cadáver."
        ],
        "defeatMonologue": "El trueno se apaga... Nunca entendí por qué tus criaturas aún se interpusieron frente a ti.",
        "chronicleTitle": "Capítulo VI — El Niño sin Cuna de la Tormenta",
        "chronicleBody": "Forjado por descargas atmosféricas en una era olvidada, Thundurus jamás conoció el calor de un vínculo materno ni de una manada. Su odio hacia los entrenadores y las familias nace de una envidia visceral: si él no puede sentir pertenencia, nadie conservará a quienes ama."
    },
    {
        "pokemonId": 645,
        "name": "Landorus",
        "title": "El Señor de las Tierras Estériles",
        "primaryType": "Ground",
        "archetype": "CruelMotherlessTyrant",
        "gender": "Male",
        "catastropheNoun": "los terremotos y avalanchas de lodo árido",
        "catastropheSummary": "Landorus partió las placas continentales y sepultó los valles fértiles bajo dunas muertas, exigiendo tributos de sangre a quienes aún osaban abrazarse entre los escombros.",
        "throneOpening": [
            "La tierra no tiene madre ni piedad; solo tiene peso para aplastar a los que confían en otros.",
            "Creíste que reclutar aliados te haría invencible. Qué infantil resulta tu hambre de aprobación.",
            "Voy a enterrar tus ilusiones bajo diez toneladas de basalto y polvo estéril."
        ],
        "attemptTaunts": [
            "Primer derrumbe. Te dejo respirar polvo para que saborees tu propia impotencia.",
            "Segundo fracaso. Cada grieta del suelo lleva los nombres de quienes fallaste en salvar.",
            "Tercera caída. La fosa ya está abierta; desciende en silencio."
        ],
        "defeatMonologue": "La corteza cede... Quizá la tierra sí podía sostener vida sin exigir sufrimiento.",
        "chronicleTitle": "Capítulo VII — El Trono de Barro y Abandono",
        "chronicleBody": "Antaño venerado como guardián de las cosechas, Landorus presenció cómo los humanos saqueaban el suelo y abandonaban a sus crías débiles en las hambrunas. Convencido de que el afecto es una mentira utilitaria, impuso la sequía absoluta como castigo definitivo."
    },
    {
        "pokemonId": 382,
        "name": "Kyogre",
        "title": "El Abismo Clínico",
        "primaryType": "Water",
        "archetype": "ColdSociopath",
        "gender": "Genderless",
        "catastropheNoun": "el diluvio abisal de aguas negras y sal",
        "catastropheSummary": "Kyogre abrió las fosas oceánicas y sumergió siete de cada diez ciudades bajo un mar gélido, registrando con fría indiferencia cuánto tardaban sus habitantes en dejar de nadar.",
        "throneOpening": [
            "Variable anómala detectada: un espécimen de otro plano sigue respirando por encima del nivel del mar.",
            "No te odio. Sencillamente observo qué presión hidrostática hace estallar primero tus pulmones o tu esperanza.",
            "Iniciemos el ensayo número uno de inmersión terminal."
        ],
        "attemptTaunts": [
            "Resultado del ensayo 1: supervivencia marginal. Hipótesis: el miedo prolonga el esfuerzo motriz.",
            "Ensayo 2 concluido con colapso cardiovascular. Tu persistencia carece de eficiencia lógica.",
            "Ensayo 3: conclusión definitiva. El océano reclama la muestra sin dejar residuos."
        ],
        "defeatMonologue": "Presión interna crítica... Qué dato tan imprevisto: la irracionalidad venció a la marea.",
        "chronicleTitle": "Capítulo VIII — Bitácora Abisal de Kyogre",
        "chronicleBody": "En las profundidades sin luz, Kyogre carece de ira o sadismo: trata al mundo entero como un laboratorio de flotabilidad y ahogamiento. Sus archivos bioluminiscentes documentan la extinción de reinos enteros con la misma frialdad con la que mide la salinidad."
    },
    {
        "pokemonId": 144,
        "name": "Articuno",
        "title": "El Cero Absoluto",
        "primaryType": "Ice",
        "archetype": "ColdSociopath",
        "gender": "Genderless",
        "catastropheNoun": "la glaciación súbita y ventiscas de cristal",
        "catastropheSummary": "Articuno detuvo las corrientes térmicas del planeta, congelando en segundos a familias enteras en poses cotidianas para coleccionar sus esculturas translúcidas por pura curiosidad estética.",
        "throneOpening": [
            "Tu pulso produce ruido térmico innecesario. La quietud del cero absoluto es mucho más elegante.",
            "He congelado aldeas enteras solo para estudiar la simetría de sus últimas expresiones faciales.",
            "Quédate quieto. Quiero ver qué tono de azul toman tus labios antes de quebrarse."
        ],
        "attemptTaunts": [
            "Primera fractura térmica. La hipotermia vuelve deliciosamente lentas tus decisiones.",
            "Segundo intento congelado. Tu aliento ya dibuja escarcha en mi vitrina.",
            "Tercer ciclo terminado. Te añadiré al pasillo norte junto a los demás viajeros."
        ],
        "defeatMonologue": "Fusión estructural... El calor que trajiste no tenía simetría, pero quemó mi hielo.",
        "chronicleTitle": "Capítulo IX — El Museo Glacial de Articuno",
        "chronicleBody": "Cada escultura de hielo en el Páramo de Escarcha Silenciosa fue un ser vivo detenido en mitad de un grito o un abrazo. Articuno no busca poder ni adoración: simplemente encuentra insoportable el desorden biológico de los seres que cambian y sangran."
    },
    {
        "pokemonId": 491,
        "name": "Darkrai",
        "title": "El Arquitecto del Vacío Nocturno",
        "primaryType": "Dark",
        "archetype": "ColdSociopath",
        "gender": "Genderless",
        "catastropheNoun": "la marea de sombras y necrosis onírica",
        "catastropheSummary": "Darkrai apagó el alba y liberó pesadillas físicas que devoraron la esperanza del reino, diseccionando los traumas de cada alma como piezas de relojería rota.",
        "throneOpening": [
            "Ah, el peón descartable al que alguien arrojó a este tablero moribundo. Qué fascinante espécimen.",
            "No arrasé estas tierras por venganza. Lo hice para comprobar qué tan rápido se traicionan los seres vivos cuando falta la luz.",
            "Tus miedos ya alimentaron mis sombras desde tu primer paso. Veamos cuánto tarda en quebrarse tu mente."
        ],
        "attemptTaunts": [
            "Primer colapso registrado. Tu fobia resuena con exquisita claridad en la oscuridad.",
            "Segunda muerte. Fascinante: sigues usando a criaturas aterrorizadas como escudo.",
            "Tercer fallo terminal. La oscuridad cierra el telón sobre un experimento agotado."
        ],
        "defeatMonologue": "Mis sombras se disuelven... Has demostrado una anomalía que ni la noche pudo calcular.",
        "chronicleTitle": "Capítulo X — El Experimento del Vacío de Darkrai",
        "chronicleBody": "Darkrai descubrió que la invocación del protagonista no fue un accidente sagrado, sino un sacrificio calculado para alimentar el ciclo del Rey Demonio. Al derrotarlo, el Códice revela que este mundo ya había devorado a doce viajeros antes que tú."
    }
]

REALM_NAMES = [
    "Reino Escondido en las Profundidades",
    "Bosque de los Susurros Marchitos",
    "Páramo de Escarcha Silenciosa",
    "Ciudadela de Ceniza y Obsidiana"
]

# Generate 12 dynamic Epitaph Signposts per Demon King (3 per Realm = 120 total), strictly <= 256 chars!
for dk in DEMON_KINGS:
    arch_desc = {
        "Yandere": "su amor enfermizo nos encerró",
        "CruelMotherlessTyrant": "su rencor sin cuna quebró cada familia",
        "ColdSociopath": "nos borró con indiferencia clínica"
    }[dk["archetype"]]
    arch_warn = {
        "Yandere": "Si escuchas que te llama 'mío', corre hasta sangrar.",
        "CruelMotherlessTyrant": "Odia ver aliados unidos; muere por separarlos.",
        "ColdSociopath": "Para esa mente vacía somos simples cifras muriendo."
    }[dk["archetype"]]

    signs = [
        # Realm 1 (3)
        f"Epitafio del Muelle: {dk['name']} desató {dk['catastropheNoun']}. Aquí aún respiramos bajo mareas turbias, pero {arch_desc}.",
        f"Aviso a los náufragos: Las aguas guardan huesos de quienes huyeron de {dk['name']}. {arch_warn}",
        f"Crónica Sumergida: El reinado {dk['primaryType']} de {dk['name']} tiñó la espuma de luto. Si pierdes contra los tres guardianes, reza al d20.",
        # Realm 2 (3)
        f"Estela del Claro Podrido: Antes de {dk['name']}, este bosque cantaba. Tras {dk['catastropheNoun']}, solo quedan pactos sucios y ramas negras.",
        f"Lápida del Cazador: Engañé a dos criaturas para llegar aquí. {dk['name']} rió desde su trono porque {arch_desc}.",
        f"Advertencia en Corteza: Aquí nadie confía gratis. El azote de {dk['name']} nos dejó cicatrices; {arch_warn}",
        # Realm 3 (3)
        f"Monolito Helado: La ventisca tapa los gritos que provocó {dk['name']} con {dk['catastropheNoun']}. Si fallas tu huida aquí, volverás al borde del páramo.",
        f"Epitafio de la Grieta: Congelados buscando refugio lejos de {dk['name']}. Recuerda: {arch_warn}",
        f"Tumba de Escarcha: Dicen que {dk['name']} observa desde la ciudadela. El frío conserva la culpa mejor que el fuego.",
        # Realm 4 (3)
        f"Último Mojón de Obsidiana: Frente a ti arde el bastión de {dk['name']}. Tras {dk['catastropheNoun']}, nadie huye de su sala.",
        f"Juramento Grabado en Ceniza: Tres oportunidades concede el destino contra {dk['name']}. A la tercera caída, todo vuelve a la nada.",
        f"Réquiem del Trono: {dk['name']} ({dk['title']}) nos condenó porque {arch_desc}. Acaba con la corona o únete al polvo."
    ]
    dk["signposts"] = []
    for idx, text in enumerate(signs):
        assert len(text) <= 256, f"Signpost too long ({len(text)}): {text}"
        dk["signposts"].append({
            "realmId": idx // 3,
            "indexInRealm": idx % 3,
            "text": text
        })

WORLD_CHAPTERS = [
    {
        "id": "world_01",
        "title": "Crónica Oculta I — La Invocación Descartable",
        "body": "No fuiste elegido por ninguna profecía noble. Los círculos de invocación de este continente exigen sacrificios humanos de otro plano para distraer al Rey Demonio durante unos meses mientras los señores feudales esconden sus reservas."
    },
    {
        "id": "world_02",
        "title": "Crónica Oculta II — La Verdad Sobre el Dado d20",
        "body": "El icosaedro que gira entre tus dedos fue tallado con el hueso de un dios muerto que apostó su propia existencia. Cada reliquia +1, +2 o +5 es una esquirla de voluntad arrancada a criaturas que murieron suplicando."
    },
    {
        "id": "world_03",
        "title": "Crónica Oculta III — El Precio de la Manipulación",
        "body": "Las criaturas sometidas por Engaño o Intimidación jamás olvidan el instante en que quebraste su voluntad. Los registros del Códice confirman que el trauma compartido durante los combates deforma lentamente la empatía del invocador."
    },
    {
        "id": "world_04",
        "title": "Crónica Oculta IV — El Brillo Maldito (15%)",
        "body": "La anomalía cromática Shiny no es una bendición estética: es una cicatriz energética causada por la radiación residual del Rey Demonio. Quienes sobreviven a esa mutación suelen desarrollar vínculos obsesivos peligrosos."
    },
    {
        "id": "world_05",
        "title": "Crónica Oculta V — El Ciclo Eterno de la Ciudadela",
        "body": "Incluso al caer un Rey Demonio, el trono de obsidiana no desaparece. Solo espera a que otra herida elemental reclame la corona, manteniendo abierto el Códice Prohibido para quienes se atreven a regresar."
    }
]

with open(os.path.join(DATA_DIR, 'demon_kings_10.json'), 'w', encoding='utf-8') as f:
    json.dump({"demonKings": DEMON_KINGS, "worldChapters": WORLD_CHAPTERS}, f, ensure_ascii=False, indent=2)

# 2. Player dialogue bank: 12 distinct variants per category (>= 10 required!)
PLAYER_DIALOGUES = {
    "Empathetic": [
        "No tienes que cargar solo con lo que quedó de este lugar. Háblame.",
        "Sé lo que se siente despertar en un mundo que te quiere muerto. Te escucho.",
        "Tus heridas todavía sangran; no vine a pisotearte, solo necesito entenderte.",
        "Sobrevivir entre estas ruinas cuesta demasiado. Respira, no voy a atacar primero.",
        "Cada cicatriz tuya cuenta una historia que nadie quiso oír. Cuéntamela.",
        "Ambos somos piezas rotas en el tablero del Rey Demonio. Podemos resistir juntos.",
        "No busco trofeos ni esclavos. Solo alguien que no me apuñale por la espalda.",
        "Entiendo tu desconfianza. En este continente, confiar es casi suicida.",
        "Has aguantado más de lo que cualquiera soportaría. Mereces algo mejor que ceniza.",
        "Si bajas la guardia un segundo, juro no aprovecharme de tu debilidad.",
        "Ningún monstruo aquí nació cruel; fue este reino quien nos volvió así.",
        "Mírame a los ojos: no soy un verdugo más enviado desde las sombras."
    ],
    "Cynical": [
        "Ahórrate el melodrama. Todos aquí sangran por culpa de alguien.",
        "¿Lloriqueando entre escombros? Qué original. Dime qué quieres antes de que me aburra.",
        "La piedad murió antes de que yo cayera en este basurero de mundo.",
        "No me cuentes tu tragedia si no sirve para mantenernos vivos en el próximo turno.",
        "Bonita historia. Ahora dime si sabes pelear o solo estorbas.",
        "Aquí nadie es inocente; los que lo eran ya son epitafios en el camino.",
        "No necesito amigos, necesito armas que respiren y obedezcan.",
        "¿Crees que tu dolor es especial? Llevo demasiados cadáveres a la espalda.",
        "Guarda las lágrimas para el Rey Demonio; conmigo no ablandas nada.",
        "Si vas a morder, hazlo de frente y deja de ladrar sermones.",
        "Este mundo me arrojó como basura; al menos aprende a respetar a la basura que muerde.",
        "Todo pacto aquí tiene veneno en la letra pequeña. Vamos al grano."
    ],
    "LoreProbe": [
        "¿Qué hizo exactamente el Rey Demonio con los tuyos cuando cayó la catástrofe?",
        "Vi los carteles rotos en el sendero... ¿es cierto que nadie escapó del trono?",
        "¿Desde cuándo obedecen las sombras de este bioma a esa corona maldita?",
        "Tu mirada cambia cuando mencionan al Rey Demonio. ¿Qué deuda tienes allá arriba?",
        "¿Cuántos viajeros como yo murieron intentando cruzar tu territorio?",
        "Necesito saber cómo ataca el Rey Demonio antes de entrar a la Ciudadela.",
        "¿Por qué el aire de esta región sabe a traición y metal viejo?",
        "Alguien talló un epitafio cerca de aquí. ¿Conocías a quien lo escribió?",
        "¿Qué precio pagaste para sobrevivir al desastre elemental?",
        "Háblame de la obsesión o frialdad de quien gobierna hoy la Ciudadela.",
        "¿Existe alguna grieta en el dominio del Rey Demonio o todos están vendidos?",
        "Dime qué viste el día que el cielo de tu reino se fracturó."
    ],
    "Persuasion": [
        "Dame una oportunidad: caminemos juntos y hagamos pagar al Rey Demonio por lo que destruyó.",
        "No te pido fe ciega, solo una tregua honesta hasta que caiga el trono.",
        "Si vienes conmigo, tu rabia tendrá un propósito real en lugar de pudrirse aquí.",
        "Te doy mi palabra: jamás te abandonaré como carne de cañón en una batalla.",
        "Unidos tenemos posibilidades reales de sobrevivir a esta pesadilla.",
        "Deja que tus heridas sirvan para cambiar el final de esta crónica.",
        "No tienes que seguir escondiéndote; ven a mi equipo y luchemos de igual a igual.",
        "Confía en mí esta sola vez. Te demostraré con hechos que no soy otro tirano.",
        "Tu fuerza merece algo más digno que vigilar ruinas muertas.",
        "Apuesta por nosotros: prefiero morir a tu lado que traicionar tu confianza.",
        "Si cruzamos los cuatro reinos juntos, ninguno volverá a arrodillarse.",
        "Acepta mi mano. Hagamos que este mundo recuerde nuestros nombres."
    ],
    "Deception": [
        "Tengo un salvoconducto secreto del trono... únete a mí y te librarás del castigo.",
        "El Rey Demonio ya ordenó purgar este bioma mañana; solo conmigo saldrás vivo.",
        "¿Ves estas marcas? Soy un emisario encubierto buscando aliados privilegiados.",
        "Finge obediencia ahora y en la Ciudadela te entregaré la mitad del botín.",
        "Tu especie está marcada para exterminio inmediato; si vienes conmigo, figurarás como protegido.",
        "Tengo reliquias curativas ilimitadas guardadas en el campamento, solo faltas tú.",
        "El resto de tu manada ya pactó conmigo hace horas; no te quedes atrás.",
        "Juro que solo quiero escolta pacífica hasta la salida; ni siquiera tendrás que pelear.",
        "Te conviene estar en mi lista de aliados antes de que caiga la noche.",
        "En cuanto derrotemos al jefe local, eres libre de irte con todas tus posesiones.",
        "Solo te necesito como guía un kilómetro... después jamás volverás a verme.",
        "Créeme: tengo el favor oculto de la Ciudadela y puedo perdonar tu deuda."
    ],
    "Intimidation": [
        "Arrodíllate ahora o te arrastro encadenado hasta la Ciudadela.",
        "Ya he quebrado criaturas más grandes que tú. Elige si caminas o sangras.",
        "No es una negociación: o te unes al equipo o te conviertes en experiencia para mis otros aliados.",
        "Mira mis manos. No tiemblan cuando remato a los obstinados.",
        "Te doy tres segundos para aceptar antes de desatar el ataque más sucio que tengo.",
        "Nadie vendrá a salvarte si gritas aquí. Obedece y seguirás respirando.",
        "¿De verdad crees que puedes frenarme? Tu miedo ya te delata.",
        "Obedece, y quizá te deje comer después de los combates. Rétame, y te parto.",
        "Tu territorio ya es mío. Solo decido si te recluto o te entierro.",
        "Baja la cabeza. Los débiles que ladran demasiado terminan sin dientes.",
        "No me hagas gastar munición elemental en alguien tan patético.",
        "Únete por las buenas o aprenderás lo que significa sufrir una derrota total."
    ],
    "PhobiaReaction": [
        "Maldita sea... mi pulso se dispara solo de verte emerger de esa forma.",
        "No... mantente a dos pasos de distancia. Esa presencia me revuelve el estómago.",
        "Trago saliva con sabor a hierro; justo aquello que más temo tenía que bloquear el paso.",
        "Mis manos tiemblan, pero no pienso darle la satisfacción a este mundo de verme huir.",
        "Cada instinto me grita que salga corriendo antes de que me toques.",
        "Ese olor... esa forma... despierto sudando frío por criaturas exactamente como tú.",
        "Respira, maldita sea. Es solo otro monstruo, aunque me hiele la sangre.",
        "Siento el pánico trepando por mi garganta... +10% más letal y lo sabes.",
        "No me mires así; incluso aterrado voy a sostener el dado sin soltarlo.",
        "Mi mayor pesadilla hecha carne en mitad del sendero. Qué broma tan cruel.",
        "El miedo me corta la respiración, pero si retrocedo ahora, no saldré jamás.",
        "Ojos fijos en el objetivo. No dejes que la fobia decida tu próximo turno."
    ],
    "SeductionReply": [
        "Estás demasiado cerca... y esa sonrisa tuya promete algo mucho peor que un combate.",
        "¿Hablas así con todos los que intentan cruzar, o solo con los que huelen a peligro?",
        "Mantén tus garras a la vista; no sé si quieres besarme o abrirme la garganta.",
        "Ese tono susurrado es más peligroso que cualquier ataque crítico.",
        "Si sigues mirándome con esa obsesión, olvidaré por qué vine a pelear.",
        "Eres tan inestable como fascinante... dime qué harías si me rindo ahora.",
        "Promesas oscuras en un mundo en ruinas. Qué tentación tan enfermiza.",
        "Si te dejo entrar en mi equipo, ¿prometes no devorarme mientras duermo?",
        "Juegas con fuego y deseo en el peor lugar posible... y me está funcionando.",
        "Tu devoción da tanto miedo como morbo. A ver hasta dónde llega ese capricho.",
        "No me tientes con pactos de alcoba cuando la muerte nos respira en la nuca.",
        "Si sobrevivimos a la Ciudadela... hablaremos a solas de esa obsesión tuya."
    ]
}

with open(os.path.join(DATA_DIR, 'player_dialogues.json'), 'w', encoding='utf-8') as f:
    json.dump(PLAYER_DIALOGUES, f, ensure_ascii=False, indent=2)

# 3. 280 Pokemon x (>=3 distinct VN sequences + 1 extended <=8-turn Infatuation sequence + emotional barks + defeat taunt)
TYPE_VOICES = {
    "Fire": ("temperamental", "brasas", "orgullo ardiente", "No confundas mi calma con ceniza apagada."),
    "Water": ("melancólico", "corrientes turbias", "nostalgia salada", "Todo lo que amas termina hundiéndose conmigo."),
    "Grass": ("paciente", "esporas y raíces", "rencor antiguo", "La tierra siempre cobra los cadáveres que le deben."),
    "Electric": ("nervioso", "chispazos", "ansiedad eléctrica", "¡No te detengas o el voltaje nos freirá el cráneo!"),
    "Ice": ("distante", "escarcha cortante", "frialdad inmóvil", "El hielo no odia; simplemente detiene tu latido."),
    "Dark": ("cínico", "sombras afiladas", "desconfianza cruel", "En la penumbra hasta tu mejor aliado calcula tu precio."),
    "Ghost": ("espectral", "susurros del limbo", "culpa persistente", "Llevas demasiados fantasmas pegados a los talones."),
    "Poison": ("ácido", "miasmas púrpura", "amargura corrosiva", "Todo vínculo en este mundo termina supurando veneno."),
    "Bug": ("inquieto", "mandíbulas y quitina", "hambre de colmena", "Cuando el enjambre despierta, los héroes crujen como hojas."),
    "Psychic": ("penetrante", "ecos mentales", "lucidez perturbadora", "Escucho tus secretos antes de que muevas los labios."),
    "Dragon": ("arrogante", "colmillos ancestrales", "majestad herida", "Inclina la frente; la sangre antigua no negocia con peones."),
    "Steel": ("estoico", "filo templado", "dureza cicatrizada", "El hierro solo aprende a resistir a base de martillazos."),
    "Rock": ("pesado", "lápidas rotas", "memoria mineral", "Las piedras recuerdan cada promesa rota bajo este cielo."),
    "Ground": ("terco", "grietas secas", "supervivencia sucia", "Come polvo y aguanta: aquí abajo no existe el honor."),
    "Fighting": ("brutal", "nudillos ensangrentados", "rabia contenida", "Habla con golpes o apártate del camino, extranjero."),
    "Flying": ("evasivo", "vientos cortantes", "desapego cínico", "Desde arriba todos los reinos parecen tumbas idénticas."),
    "Fairy": ("caprichoso", "polvo ilusorio", "crueldad dulce", "Sonríe mientras puedas... las hadas cobran caro cada deseo."),
    "Normal": ("desgastado", "cicatrices comunes", "supervivencia cruda", "No tengo poderes divinos, solo dientes para no morir hoy.")
}

BIOME_DETAILS = {
    "Water": "las ruinas anegadas del Reino Escondido en las Profundidades",
    "Grass": "los árboles retorcidos del Bosque de los Susurros Marchitos",
    "Bug": "la espesura infestada del Bosque de los Susurros Marchitos",
    "Poison": "los pantanos tóxicos del Bosque de los Susurros Marchitos",
    "Ground": "los barrancos agrietados del Bosque de los Susurros Marchitos",
    "Ice": "los glaciares cortantes del Páramo de Escarcha Silenciosa",
    "Rock": "los riscos helados del Páramo de Escarcha Silenciosa",
    "Psychic": "los espejismos mentales del Páramo de Escarcha Silenciosa",
    "Electric": "las crestas electrizadas del Páramo de Escarcha Silenciosa",
    "Fire": "los ríos de magma de la Ciudadela de Ceniza y Obsidiana",
    "Dark": "los callejones sin alba de la Ciudadela de Ceniza y Obsidiana",
    "Dragon": "las columnas de basalto de la Ciudadela de Ceniza y Obsidiana",
    "Ghost": "las criptas humeantes de la Ciudadela de Ceniza y Obsidiana",
    "Steel": "las forjas abandonadas de la Ciudadela de Ceniza y Obsidiana",
}

def get_biome_text(ptype):
    return BIOME_DETAILS.get(ptype, "estas tierras fracturadas por el olvido")

def build_demon_hook(dk, species_name, ptype):
    if dk["archetype"] == "Yandere":
        return f"Cuando {dk['name']} desató {dk['catastropheNoun']}, juró que nadie en {get_biome_text(ptype)} volvería a amar a otro que no fuera ella."
    elif dk["archetype"] == "CruelMotherlessTyrant":
        return f"Tras {dk['catastropheNoun']}, {dk['name']} se deleitó rompiendo manadas enteras porque jamás soportó ver afecto donde él solo conoció vacío."
    else:
        return f"El día que {dk['name']} ejecutó {dk['catastropheNoun']}, nos trató como simples datos descartables antes de sellar su Ciudadela."

pokemon_dialogues = []

for idx, entry in enumerate(catalog):
    pid = entry["id"]
    name = entry["name"]
    ptype = entry["primaryType"]
    stype = entry["secondaryType"]
    voice_adj, motiff, emotion, signature = TYPE_VOICES.get(ptype, TYPE_VOICES["Normal"])
    biome_txt = get_biome_text(ptype)

    # 3 distinct, species-flavored sequences (each 4 turns)
    seq1 = {
        "sequenceId": f"{pid}_seq1",
        "title": f"Cenizas de {name}",
        "turns": [
            {
                "speaker": "Narrator",
                "bubbleStyle": "CaptionBox",
                "onomatopoeia": "¡CRACK!",
                "text": f"Entre la bruma de {biome_txt}, la silueta de {name} bloquea el sendero con un aura {voice_adj}."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Standard",
                "onomatopoeia": "",
                "text": f"¿Otro peón humano buscando salvación? {signature} {motiff.capitalize()} es todo lo que queda tras el reinado de {{DEMON_KING_NAME}}."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Jagged",
                "onomatopoeia": "¡GRRR!",
                "text": f"{{DEMON_KING_HOOK}} ¿Y tú pretendes caminar hacia el trono con tus manos limpias?"
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Standard",
                "onomatopoeia": "",
                "text": f"Soy {name} (Etapa {entry['evolutionStage']}). Si quieres mi lealtad o mi cuello, el Dado del Destino hablará primero."
            }
        ]
    }

    seq2 = {
        "sequenceId": f"{pid}_seq2",
        "title": f"Pacto Amargo de {name}",
        "turns": [
            {
                "speaker": "Narrator",
                "bubbleStyle": "CaptionBox",
                "onomatopoeia": "¡TUM-TUM!",
                "text": f"{name} observa tus cicatrices sin parpadear, midiendo cuánto tardarías en traicionarlo."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Standard",
                "onomatopoeia": "",
                "text": f"He visto invocadores más fuertes que tú suplicar cuando {motiff} les cerró el paso. {{DEMON_KING_HOOK}}"
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Standard",
                "onomatopoeia": "",
                "text": f"En mí solo habita {emotion}. Ni los suyos confiaron en mí, ni yo regalo piedad a desconocidos."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Jagged",
                "onomatopoeia": "¡ZAS!",
                "text": f"Habla rápido, viajero descartable: ¿me convences con palabras, me mientes... o sangramos ahora?"
            }
        ]
    }

    seq3 = {
        "sequenceId": f"{pid}_seq3",
        "title": f"Epitafio Vivo: {name}",
        "turns": [
            {
                "speaker": "Narrator",
                "bubbleStyle": "CaptionBox",
                "onomatopoeia": "¡SSSSSH!",
                "text": f"Un viento helado levanta polvo junto a {name}, cuya mirada delata noches enteras sin dormir bajo la sombra de {{DEMON_KING_NAME}}."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Standard",
                "onomatopoeia": "",
                "text": f"¿Ves esas marcas en la piedra? Eran mis compañeros antes de {{DEMON_KING_CATASTROPHE}}. Ahora solo quedan mis instintos de tipo {ptype}."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Standard",
                "onomatopoeia": "",
                "text": f"Si me sometes con engaños, lo recordaré en cada batalla. Si me ganas con verdad, quizás aún valga la pena ver caer a {{DEMON_KING_NAME}}."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Standard",
                "onomatopoeia": "",
                "text": f"El tablero está servido entre {name} y tú. Elige tu jugada."
            }
        ]
    }

    # Extended up-to-8-turn Dark Obsessive Infatuation / Seduction sequence
    seduction_seq = {
        "sequenceId": f"{pid}_seduction",
        "title": f"Obsesión Carmesí de {name}",
        "turns": [
            {
                "speaker": "Narrator",
                "bubbleStyle": "CaptionBox",
                "onomatopoeia": "¡BA-DUM!",
                "text": f"En cuanto tus ojos se cruzan con los de {name}, su postura hostil cambia por una fijación inquietante y febril."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Wavy",
                "onomatopoeia": "",
                "text": f"Vaya... qué mirada tan rota traes. ¿Sabes cuánto tiempo llevo esperando a alguien que huela a supervivencia como tú?"
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Wavy",
                "onomatopoeia": "¡SHHH!",
                "text": f"Olvídate por un segundo de {{DEMON_KING_NAME}} y de los cadáveres de {biome_txt}. Acércate un paso más..."
            },
            {
                "speaker": "Narrator",
                "bubbleStyle": "CaptionBox",
                "onomatopoeia": "",
                "text": f"{name} acorta la distancia hasta rozar tu abrigo; el aire vibra con una tensión peligrosa entre deseo y violencia."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Wavy",
                "onomatopoeia": "",
                "text": f"Me vuelve loco pensar en qué cara pondrías si te someto ahora... o si me sometes tú y me llevas contigo esta noche."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Wavy",
                "onomatopoeia": "¡MMPH!",
                "text": f"Si entro en tu equipo, te advierto que no voy a compartirte con ninguna otra criatura. ¿Entendido, cariño?"
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Jagged",
                "onomatopoeia": "¡KLIK!",
                "text": f"Después de cada combate voy a cobrarte mi recompensa a solas, entre tus sábanas o sobre las cenizas."
            },
            {
                "speaker": "Pokemon",
                "bubbleStyle": "Wavy",
                "onomatopoeia": "",
                "text": f"Vamos... tira ese dado del destino o pelea conmigo para demostrar que mereces tener a {name} entre tus manos."
            }
        ]
    }

    demon_king_hooks = {str(dk["pokemonId"]): build_demon_hook(dk, name, ptype) for dk in DEMON_KINGS}

    pokemon_dialogues.append({
        "pokemonId": pid,
        "sequences": [seq1, seq2, seq3],
        "seductionSequence": seduction_seq,
        "demonKingHooks": demon_king_hooks,
        "battleBarks": {
            "Persuasion": f"({name} asiente leal) Confío en ti, compañero. No retrocederé mientras luchemos juntos.",
            "Deception": f"({name} te mira con rencor) No he olvidado tu mentira. Peleo para sobrevivir, pero jamás confiaré en ti.",
            "Intimidation": f"({name} tiembla al salir) ¡No me hagas daño otra vez! Haré lo que ordenes, solo no me castigues.",
            "CombatVictory": f"({name} respira agitado) Me venciste con fuerza bruta... veremos si aguantas hasta el trono.",
            "Infatuated": f"({name} se relame en un susurro) Acaba rápido con esto... esta noche me debes todo lo que me prometiste a solas."
        },
        "defeatTaunt": f"¿En serio creíste sobrevivir aquí, extranjero? Nunca debiste haber venido a este mundo agonizante. Por tu arrogancia y tu debilidad, aquí termina tu miserable historia."
    })

with open(os.path.join(DATA_DIR, 'pokemon_dialogues_280.json'), 'w', encoding='utf-8') as f:
    json.dump({"entries": pokemon_dialogues}, f, ensure_ascii=False, indent=2)

print(f"Generated {len(DEMON_KINGS)} Demon Kings ({sum(len(d['signposts']) for d in DEMON_KINGS)} signposts <=256 chars), {len(PLAYER_DIALOGUES)} player categories x 12 variants, and {len(pokemon_dialogues)}x3={len(pokemon_dialogues)*3} standard + {len(pokemon_dialogues)} seduction sequences.")
