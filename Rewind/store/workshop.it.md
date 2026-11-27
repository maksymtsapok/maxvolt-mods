**Senza [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) e una riga nelle opzioni di avvio la mod non funziona.** Iscriversi solo a Rewind non basta: Steam propone il pulsante "solo questo oggetto", e allora l'hub non viene installato.

EM26 non ha un salvataggio normale. Il gioco salva da solo, e con i suoi backup si torna al massimo al salvataggio precedente o all'inizio del mese. E se il gioco crasha a metà di una partita dal vivo, Continua dà semplicemente una sconfitta a tavolino. Mi dava fastidio, quindi ho fatto Rewind.

## Installazione

1. Iscriversi a Rewind e a [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Nella finestra di Steam sugli oggetti richiesti, scegliere l'opzione che iscrive a entrambi.
2. Incollare questa riga una volta in Steam: Esports Manager 2026 → Proprietà → Opzioni di avvio.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Avviare il gioco. Il primo avvio è un po' più lungo, poi tutto come sempre.

Se la riga c'è già per un'altra mod MaxVolt, basta iscriversi.

## Cosa fa

- F5 salva la carriera in qualsiasi momento, purché la giornata non stia scorrendo e non ci sia una partita in corso. Il nome è facoltativo.
- F9 o il pulsante Rewind nella barra in alto apre l'elenco: data nel gioco, quando è stato salvato, pulsanti Carica ed elimina. Prima di caricare o eliminare la mod chiede conferma.
- Il caricamento dura pochi secondi: il gioco passa da solo dal menu e riapre la carriera dal momento scelto.
- Prima di ogni caricamento la mod salva in silenzio il momento attuale. Caricato quello sbagliato? "Prima del caricamento" riporta indietro.
- Prima di ogni partita della squadra del giocatore, dal vivo o con risultato rapido, la mod fa una copia. Risultato che non piace? Caricare "Prima della partita" e rigiocarla, il punteggio è nuovo ogni volta. Se il gioco crasha a metà di una partita dal vivo, Continua riapre la carriera da quella copia, quindi di nuovo prima della partita invece di una sconfitta. Niente da cliccare.
- La copia pre-partita è lo stato all'inizio della giornata di gioco, quindi quello che è stato fatto quel giorno prima della partita va rifatto.

## Spazio su disco

Ogni salvataggio pesa più o meno quanto la carriera, da me ~20 MB, e si sincronizza anche con Steam Cloud. Per questo ne tengo 5 manuali (3, 10 o 20 selezionabili in MAXVOLT MODS), 3 prima delle partite e 1 prima del caricamento. Il più vecchio se ne va da solo. Se il disco è quasi pieno, la mod non salva e lo segnala.

## Come funziona

Rewind usa i backup del gioco stesso e non cambia il formato dei salvataggi. I suoi salvataggi compaiono persino nella finestra dei backup del gioco, segnati come REWIND. Se la mod viene rimossa, restano lì.

## Lingue

Finestra, notifiche e impostazioni seguono la lingua del gioco, sono supportate tutte le 20 lingue del gioco.

## Compatibilità

I vecchi salvataggi funzionano. Le altre mod BepInEx continuano a funzionare.

## Supporto

Se la mod ha salvato una partita o una serata, un caffè su [Ko-fi](https://ko-fi.com/maxvolt) fa piacere ([Donatello](https://donatello.to/maksymtsapok) dall'Ucraina). Un voto e un commento nel Workshop aiutano molto.

Il codice sorgente è aperto su [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
