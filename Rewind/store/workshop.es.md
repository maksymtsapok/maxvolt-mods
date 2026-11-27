**Sin [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) y una línea en las opciones de lanzamiento, el mod no funciona.** Suscribirse solo a Rewind no basta: Steam ofrece el botón «solo este artículo», y entonces el hub no se instala.

EM26 no tiene guardado normal. El juego guarda solo, y con sus copias de seguridad solo se vuelve al guardado anterior o al inicio del mes. Y si el juego se cierra en mitad de un partido en directo, Continuar pone una derrota por incomparecencia y ya. Eso me molestaba, así que hice Rewind.

## Instalación

1. Suscribirse a Rewind y a [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). En la ventana de Steam sobre artículos necesarios, elegir la opción que suscribe a ambos.
2. Pegar esta línea una vez en Steam: Esports Manager 2026 → Propiedades → Opciones de lanzamiento.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Iniciar el juego. El primer inicio tarda un poco más, después todo normal.

Si la línea ya está puesta por otro mod de MaxVolt, basta con suscribirse.

## Qué hace

- F5 guarda la carrera en cualquier momento en que no esté corriendo el día ni se juegue un partido. El nombre es opcional.
- F9 o el botón Rewind de la barra superior abre la lista: fecha en el juego, cuándo se guardó, botones Cargar y borrar. Antes de cargar o borrar, el mod vuelve a preguntar.
- Cargar tarda unos segundos: el juego pasa solo por el menú y abre la carrera desde el momento elegido.
- Antes de cada carga, el mod guarda en silencio el momento actual. ¿Se cargó la que no era? «Antes de cargar» lo devuelve.
- Antes de cada partido del equipo del jugador, en directo o con resultado rápido, el mod hace una copia. ¿No gusta el resultado? Cargar «Antes del partido» y repetirlo, el marcador sale nuevo cada vez. Si el juego se cierra en mitad de un partido en directo, Continuar abre la carrera desde esa copia, es decir, otra vez antes del partido y no con una derrota. No hay que pulsar nada.
- La copia de antes del partido es el estado al inicio del día de juego, así que lo hecho ese día antes del partido hay que repetirlo.

## Espacio en disco

Cada guardado ocupa más o menos lo que la carrera, ~20 MB en mi caso, y también se sincroniza con Steam Cloud. Por eso guardo 5 manuales (3, 10 o 20 se eligen en MAXVOLT MODS), 3 antes de partidos y 1 antes de cargar. El más antiguo se borra solo. Si el disco está casi lleno, el mod no guarda y lo avisa.

## Cómo funciona

Rewind usa las copias de seguridad del propio juego y no cambia el formato de los guardados. Sus guardados aparecen incluso en la ventana de copias del juego, marcados como REWIND. Si se quita el mod, se quedan ahí.

## Idiomas

La ventana, los avisos y los ajustes siguen el idioma del juego, se admiten los 20 idiomas del juego.

## Compatibilidad

Las partidas antiguas funcionan. Otros mods de BepInEx siguen funcionando.

## Apoyar

Si el mod salvó un partido o una tarde, un café se agradece en [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) desde Ucrania). Una valoración y un comentario en Workshop también ayudan mucho.

El código fuente está abierto en [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
