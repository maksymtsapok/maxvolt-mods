MaxVolt Mods es la base de todos mis mods para EM26. Por sí sola no cambia el juego: instala el cargador de mods y trae todos los mods de MaxVolt a los que hay suscripción. La hice para no pelearse con archivos y carpetas: se configura una vez y después cada mod es solo una suscripción.

## Instalación

1. Una suscripción a este elemento.
2. Esta línea va una sola vez en Steam: Esports Manager 2026 → Propiedades → Opciones de lanzamiento.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Y ya. El primer arranque tarda un poco más, después todo va como siempre.

## Qué hace MaxVolt.cmd

1. Copia el cargador de mods (BepInEx) y el hub de la carpeta de este artículo a la carpeta del juego, o los actualiza.
2. Comprueba la versión del juego. Si el juego se actualizó y los mods todavía no, adapta por sí mismo el cargador de mods a la nueva versión: una sola vez, cerca de un minuto, una pequeña ventana lo muestra. Solo usa herramientas que vienen con este artículo (carpeta regen) y no descarga nada. Si no lo consigue, el juego se inicia sin mods para que no se cierre, hasta que los mods se actualicen.
3. Inicia el juego.

No se conecta a internet ni cambia nada fuera de la carpeta del juego. Es un simple archivo de texto: clic derecho, abrir con el Bloc de notas, y se ve cada línea. El mismo archivo está en [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). Lo mismo vale para regen\regen.ps1, también en [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Qué incluye

- Una entrada MAXVOLT MODS en el menú principal: la lista de mods, cada uno con su interruptor y sus ajustes.
- Los mods de MaxVolt se cargan solos desde las suscripciones, las actualizaciones también. Tras suscribirse, un mod funciona desde el siguiente arranque.
- Si ya hay un BepInEx de otros mods, se queda como está y no se rompe nada.
- Habla el idioma del juego, los 20.

## Mods de MaxVolt

- Auto Sponsors: ficha a los mejores patrocinadores a los que el equipo puede aspirar de verdad, cobra las recompensas de las misiones y pone mejores dispositivos.
- Rewind: guardar la carrera en cualquier momento (F5), cargar en segundos (F9), una copia antes de cada partido. Si el juego se cierra en mitad del partido, Continuar vuelve a antes del partido en lugar de una derrota.
- Player Forge: crear cualquier jugador dentro de la carrera (F7), editar los que ya existen y compartir jugadores con un código corto.
- Auto Inbox: sin spam ni propuestas del ojeador; billetes, hoteles, demandas, cartas de «solo OK» y dinero libre resueltos por ti.
- Cash Menu: menú de trucos de dinero (F2), suma o fija cualquier presupuesto del equipo y la academia. Desactivado hasta que lo actives en MAXVOLT MODS.

## Cómo quitarlo

Primero fuera la línea de lanzamiento y después la suscripción. Con la línea puesta y sin suscripción, Steam no puede arrancar el juego. Para quitar también el cargador, hay que borrar winhttp.dll, doorstop_config.ini, .doorstop_version y las carpetas BepInEx y dotnet de la carpeta del juego.

## Apoyar

Si los mods ahorraron algunos nervios, un café siempre se agradece en [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) para Ucrania). Una valoración y un comentario en la página del Workshop también ayudan mucho.

El código fuente está abierto en [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
