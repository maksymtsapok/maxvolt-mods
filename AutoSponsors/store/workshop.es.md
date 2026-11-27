**Sin [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) y una línea en las opciones de lanzamiento el mod no hace nada.** Suscribirse solo a Auto Sponsors no basta: Steam ofrece «solo este artículo» y entonces el hub no se instala.

Los patrocinadores de EM26 están explicados en el glosario del juego, pero tenerlo todo en la cabeza es un lío: cuadrar la valoración del equipo con los niveles, tener en cuenta la probabilidad de rechazo según el Event Manager, comparar misiones y recordar que un patrocinador que dice que no deja de contestar durante un año. Me cansé de hacerlo a mano, así que hice un mod que lo hace solo.

## Instalación

1. Suscripciones a Auto Sponsors y a [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). En la ventana de Steam sobre artículos requeridos, la opción de suscribirse a ambos.
2. Esta línea va una sola vez en Steam: Esports Manager 2026 → Propiedades → Opciones de lanzamiento.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Y ya. El primer arranque tarda un poco más, después todo va como siempre.

La línea se pega una sola vez. Cualquier otro mod de MaxVolt es solo una suscripción, y las actualizaciones llegan solas.

## Qué hace

- Cada día de juego mira si hay un hueco libre. Si lo hay, escribe a un patrocinador.
- Va a por el nivel más alto que permite la valoración del equipo y no escribe a los que dirían que no de todas formas.
- Dentro de un nivel compara las misiones de cada patrocinador y lo que pagan. Si hay cosas como MVP de torneo o llegar a playoffs y el equipo aún no está para eso, ese patrocinador pasa al final de la cola. Hasta que no se cumplen todas las misiones, un patrocinador no paga nada al mes.
- Tras un no, ese mismo día pasa al siguiente de esa categoría.
- Cobra solo las recompensas de las misiones: el dinero va al presupuesto, los dispositivos al bootcamp.
- El juego deja el dispositivo de un patrocinador en el inventario y ahí se queda. El mod lo compara con el que está en uso y, si el nuevo es mejor, lo pone en el acto.
- Funciona solo en cuanto se carga una partida. F10 muestra cómo va: huecos ocupados, el mejor nivel disponible y la probabilidad de un sí.
- Los ajustes están en el menú principal, en MAXVOLT MODS: ahí cada función se puede activar o desactivar.

## Las reglas en breve

- Cada nivel pide una valoración mínima del equipo: D 0, C 5, B 9, A 14, S 17.
- La PR no se comprueba en absoluto.
- Probabilidad de rechazo = 40 % menos la organización de eventos del Event Manager dividida entre 50. Sin Event Manager fallan 4 de cada 10 ofertas. Con 20, ninguna.
- Un patrocinador solo empieza a pagar al mes cuando todas sus misiones están hechas. Las misiones nunca se renuevan, así que un patrocinador terminado paga y punto.

## Piloto automático completo (desactivado por defecto)

Para quien no quiera ocuparse de los patrocinadores para nada. Cuando un patrocinador se queda sin misiones y las recompensas están cobradas, el mod rescinde el contrato y ficha uno nuevo del mismo nivel o más alto. Misiones nuevas, recompensas nuevas. La verdad, da bastante más dinero del que pensaron los desarrolladores, por eso el piloto automático nunca se activa solo.

## Idiomas

Las notificaciones y los ajustes siguen el idioma del juego. Están cubiertos los 20 idiomas del juego.

## Compatibilidad

Las partidas antiguas funcionan. El mod no cambia ninguna regla del juego: solo hace lo que se puede hacer a mano en la ventana de patrocinadores. Basta con cancelar la suscripción para quitarlo, los contratos firmados se quedan. Otros mods de BepInEx ya instalados siguen funcionando.

## Apoyar

Si el mod ahorró algunos nervios, un café siempre se agradece en [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) para Ucrania). Una valoración y un comentario en la página del Workshop también ayudan mucho.

El código fuente está abierto en [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
