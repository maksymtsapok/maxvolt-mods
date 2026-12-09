MaxVolt Mods è la base di tutte le mie mod per EM26. Da sola non cambia il gioco: installa il caricatore di mod e recupera tutte le mod MaxVolt a cui c'è un'iscrizione. L'ho fatta per non dover più armeggiare con archivi e cartelle: si imposta una volta, poi ogni mod è solo un'iscrizione.

## Installazione

1. Un'iscrizione a questo elemento.
2. Questa riga va inserita una volta in Steam: Esports Manager 2026 → Proprietà → Opzioni di avvio.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Fatto. Il primo avvio dura un po' di più, poi tutto come sempre.

## Cosa fa MaxVolt.cmd

1. Copia il mod loader (BepInEx) e l'hub dalla cartella di questo oggetto alla cartella del gioco, oppure li aggiorna.
2. Controlla la versione del gioco. Se il gioco è stato aggiornato e le mod non ancora, adatta da solo il caricatore di mod alla nuova versione: una volta sola, circa un minuto, lo mostra una piccola finestra. Usa solo strumenti inclusi in questo oggetto (cartella regen) e non scarica nulla. Se non ci riesce, il gioco parte senza mod per evitare il crash, finché le mod non vengono aggiornate.
3. Avvia il gioco.

Non si collega a internet e non modifica nulla fuori dalla cartella del gioco. È un semplice file di testo: tasto destro, apri con Blocco note, e si vede ogni riga. Lo stesso file è su [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). Lo stesso vale per regen\regen.ps1, anch'esso su [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## Cosa c'è dentro

- Una voce MAXVOLT MODS nel menu principale: l'elenco delle mod, ognuna con il suo interruttore e le sue impostazioni.
- Le mod MaxVolt vengono recuperate da sole dalle iscrizioni, gli aggiornamenti pure. Dopo l'iscrizione, una mod funziona dall'avvio successivo.
- Se c'è già un BepInEx di altre mod, resta com'è e non si rompe niente.
- Parla la lingua del gioco, tutte e 20.

## Mod MaxVolt

- Auto Sponsors: firma con i migliori sponsor alla reale portata della squadra, riscuote le ricompense delle missioni e monta dispositivi migliori.
- Rewind: salvare la carriera in qualsiasi momento (F5), ricaricarla in pochi secondi (F9), una copia prima di ogni partita. Se il gioco crasha a metà partita, Continua riporta a prima della partita invece di una sconfitta.
- Player Forge: creare qualsiasi giocatore nella carriera (F7), modificare quelli esistenti e condividerli con un codice breve.
- Auto Inbox: niente spam né proposte dell'osservatore; biglietti, hotel, cause, lettere "solo OK" e soldi liberi gestiti per te.
- Cash Menu: menu trucchi per i soldi (F2), aggiunge o imposta qualsiasi budget della squadra e dell'accademia. Spento finché non lo attivi in MAXVOLT MODS.

## Come toglierla

Prima va tolta la riga di avvio, poi l'iscrizione. Con la riga ancora lì e senza iscrizione, Steam non riesce ad avviare il gioco. Per togliere anche il caricatore si cancellano winhttp.dll, doorstop_config.ini, .doorstop_version e le cartelle BepInEx e dotnet nella cartella del gioco.

## Supporto

Se le mod hanno risparmiato qualche nervo, un caffè è sempre gradito su [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) per l'Ucraina). Anche un voto e un commento sulla pagina del Workshop aiutano molto.

Il codice sorgente è aperto su [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
