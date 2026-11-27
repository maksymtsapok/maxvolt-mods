**Senza [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) e una riga nelle opzioni di avvio la mod non funziona.** Iscriversi solo a Player Forge non basta: Steam propone il pulsante "solo questo oggetto", e allora l'hub non viene installato.

Volevo vedere in rosa me stesso, un amico o il mio streamer preferito, ed EM26 non lo permette. Così ho fatto Player Forge: il giocatore si crea direttamente nella carriera e poi si può condividere con un codice corto.

## Installazione

1. Iscriversi a Player Forge e a [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Nella finestra di Steam sugli oggetti richiesti, scegliere l'opzione che iscrive a entrambi.
2. Incollare questa riga una volta in Steam: Esports Manager 2026 → Proprietà → Opzioni di avvio.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Avviare il gioco. Il primo avvio è un po' più lungo, poi tutto come sempre.

Se la riga c'è già per un'altra mod MaxVolt, basta iscriversi.

## Cosa fa

- F7 o il pulsante "+ Player Forge" nella barra in alto apre la finestra della mod.
- Nickname, nome, cognome, paese, data di nascita, sesso, ruolo (AWPer, Rifler + secondo ruolo), IGL, potenziale e tutti i 20 attributi. Quick level imposta tutti gli attributi con un clic.
- Il giocatore arriva come svincolato, direttamente nella mia squadra o nell'academy.
- Novità della 1.1: la scheda «Modifica». A qualsiasi giocatore della carriera — dalla mia rosa, dall'academy, dagli svincolati o chiunque con la ricerca — si può cambiare tutto quello di sopra e mettere una foto nuova. Il giocatore resta nel suo club; uno svincolato lo posso portare subito nella mia squadra o nell'academy.
- Foto dal disco o da link. La mod scontorna lo sfondo da sola e ritaglia la foto su testa e spalle, così sta come quelle dei giocatori veri, nel profilo e nelle partite. Lo scontorno avviene sul PC, non viene inviato niente da nessuna parte.
- Ogni giocatore creato ha un codice: My players → Copy code. Un amico lo incolla in Add by code e ritrova lo stesso giocatore nella sua carriera, foto compresa.
- Se lo stesso giocatore è già nella carriera, la mod non crea un gemello.

## Foto da link

Perché la foto arrivi agli amici deve stare online. Io la carico su imgbb, senza account, con "Don't autodelete", e prendo il link da lì. Va bene anche un link di pagina tipo imgbb, la mod ci trova l'immagine. Gli screenshot mostrano come viene.

## Come funziona

Il giocatore lo crea il generatore del gioco stesso e poi vive come tutti gli altri: cresce, gioca, viene trasferito. La foto sta nella cartella foto del gioco e si sincronizza con Steam Cloud. Se la mod viene tolta, i giocatori restano nella carriera.

Lo sfondo lo toglie una piccola rete neurale, U-2-Net, tramite ONNX Runtime, per questo la mod pesa ~16 MB. Se su qualche PC non parte, la foto ha semplicemente i bordi sfumati. Per disegni e loghi lo scontorno si può spegnere.

## Lingue

Finestra, notifiche e impostazioni seguono la lingua del gioco, sono supportate tutte le 20 lingue del gioco.

## Compatibilità

I vecchi salvataggi funzionano. Le altre mod BepInEx continuano a funzionare.

## Supporto

Se la mod è piaciuta, un caffè fa piacere: [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) dall'Ucraina). Anche un voto e un commento nel Workshop aiutano molto.

Il codice sorgente è aperto su [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
