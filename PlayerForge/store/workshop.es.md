**Sin [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) y una línea en las opciones de lanzamiento, el mod no funciona.** Suscribirse solo a Player Forge no basta: Steam ofrece el botón «solo este artículo», y entonces el hub no se instala.

Quería verme en la plantilla, a mí, a un amigo o a mi streamer favorito, y EM26 no lo permite. Así que hice Player Forge: el jugador se crea directamente en la carrera y luego se puede compartir con un código corto.

## Instalación

1. Suscribirse a Player Forge y a [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). En la ventana de Steam sobre artículos necesarios, elegir la opción que suscribe a ambos.
2. Pegar esta línea una vez en Steam: Esports Manager 2026 → Propiedades → Opciones de lanzamiento.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Iniciar el juego. El primer inicio tarda un poco más, después todo normal.

Si la línea ya está puesta por otro mod de MaxVolt, basta con suscribirse.

## Qué hace

- F7 o el botón «+ Player Forge» de la barra superior abre la ventana del mod.
- Apodo, nombre, apellido, país, fecha de nacimiento, sexo, rol (AWPer, Rifler + segundo rol), IGL, potencial y los 20 atributos. Quick level pone todos los atributos con un clic.
- El jugador aparece como agente libre, directamente en mi equipo o en la academia.
- Nuevo en 1.1: la pestaña «Editar». A cualquier jugador de la carrera — de mi plantilla, la academia, los agentes libres o quien sea con la búsqueda — se le puede cambiar todo lo de arriba y poner una foto nueva. El jugador se queda en su club; a un agente libre lo puedo meter directo en mi equipo o en la academia.
- Foto desde el disco o por enlace. El mod recorta el fondo solo y encuadra la foto en cabeza y hombros, así queda como la de los jugadores reales, en el perfil y en los partidos. El recorte se hace en el PC, no se envía nada a ningún sitio.
- Cada jugador creado tiene un código: My players → Copy code. Un amigo lo pega en Add by code y tiene el mismo jugador en su carrera, con foto.
- Si ese jugador ya está en la carrera, el mod no crea un gemelo.

## Foto por enlace

Para que la foto llegue a los amigos tiene que estar en internet. Yo la subo a imgbb, sin cuenta, con «Don't autodelete», y copio el enlace. Un enlace de página tipo imgbb también vale, el mod encuentra la imagen en ella. En las capturas se ve cómo queda.

## Cómo funciona

El jugador lo crea el propio generador del juego y luego vive como cualquier otro: mejora, juega, se traspasa. La foto se guarda en la carpeta de fotos del juego y se sincroniza con Steam Cloud. Si se quita el mod, los jugadores se quedan en la carrera.

El fondo lo quita una pequeña red neuronal, U-2-Net, mediante ONNX Runtime, por eso el mod pesa ~16 MB. Si en algún PC no arranca, la foto simplemente tendrá bordes suaves. Para dibujos y logos el recorte se puede desactivar.

## Idiomas

La ventana, los avisos y los ajustes siguen el idioma del juego, se admiten los 20 idiomas del juego.

## Compatibilidad

Las partidas antiguas funcionan. Otros mods de BepInEx siguen funcionando.

## Apoyar

Si el mod gustó, un café ayuda: [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) desde Ucrania). Una valoración y un comentario en el Workshop también ayudan mucho.

El código fuente está abierto en [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
