**Senza [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) e una riga nelle opzioni di avvio la mod non fa nulla.** Iscriversi solo ad Auto Sponsors non basta: Steam propone «solo questo oggetto» e allora l'hub non viene installato.

Gli sponsor di EM26 sono spiegati nel glossario del gioco, ma tenere tutto a mente è una fatica: confrontare la valutazione della squadra con i livelli, considerare la probabilità di rifiuto legata all'Event Manager, confrontare le missioni e ricordare che uno sponsor che dice di no non risponde per un anno. Mi ero stufato di farlo a mano, così ho fatto una mod che se ne occupa da sola.

## Installazione

1. Iscrizioni ad Auto Sponsors e a [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Nella finestra di Steam sugli oggetti richiesti, l'opzione per entrambi.
2. Questa riga va inserita una volta in Steam: Esports Manager 2026 → Proprietà → Opzioni di avvio.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Fatto. Il primo avvio dura un po' di più, poi tutto come sempre.

La riga si incolla una sola volta. Le altre mod MaxVolt sono solo un'iscrizione, e gli aggiornamenti arrivano da soli.

## Cosa fa

- Ogni giorno di gioco controlla se c'è un posto libero. Se c'è, contatta uno sponsor.
- Punta al livello più alto che la valutazione della squadra consente e salta gli sponsor che direbbero comunque di no.
- A parità di livello confronta le missioni di ogni sponsor e quanto pagano. Se ci sono cose come MVP del torneo o arrivare ai playoff e la squadra non è ancora a quel punto, quello sponsor finisce in fondo alla fila. Finché tutte le missioni non sono completate, uno sponsor non paga niente al mese.
- Dopo un no, lo stesso giorno passa al successivo della stessa categoria.
- Riscuote da sola le ricompense delle missioni: i soldi vanno nel budget, i dispositivi nel bootcamp.
- Il gioco mette il dispositivo dello sponsor nell'inventario e lo lascia lì. La mod lo confronta con quello in uso e, se il nuovo è migliore, lo monta subito.
- Funziona da sola appena si carica una carriera. F10 mostra la situazione: posti occupati, livello più alto raggiungibile e probabilità di un sì.
- Le impostazioni sono nel menu principale, alla voce MAXVOLT MODS: lì ogni funzione si accende o si spegne.

## Le regole in breve

- Ogni livello richiede una valutazione minima della squadra: D 0, C 5, B 9, A 14, S 17.
- La PR non viene controllata affatto.
- Probabilità di rifiuto = 40% meno l'organizzazione eventi dell'Event Manager diviso 50. Senza Event Manager falliscono 4 offerte su 10. Con 20, nessuna.
- Uno sponsor inizia a pagare ogni mese solo quando tutte le sue missioni sono completate. Le missioni non si rinnovano mai, quindi uno sponsor concluso paga e basta.

## Pilota automatico completo (disattivato di default)

Per chi non vuole proprio occuparsi degli sponsor. Quando uno sponsor finisce le missioni e le ricompense sono riscosse, la mod chiude il contratto e ne firma uno nuovo dello stesso livello o superiore. Nuove missioni, nuove ricompense. Sinceramente rende parecchi soldi in più di quanto previsto dagli sviluppatori, per questo il pilota automatico non si attiva mai da solo.

## Lingue

Notifiche e impostazioni seguono la lingua del gioco. Tutte le 20 lingue del gioco sono coperte.

## Compatibilità

I vecchi salvataggi funzionano. La mod non cambia nessuna regola del gioco: fa solo quello che si può fare a mano nella finestra degli sponsor. Basta annullare l'iscrizione per toglierla, i contratti firmati restano. Le altre mod BepInEx già installate continuano a funzionare.

## Supporto

Se la mod ha risparmiato qualche nervo, un caffè è sempre gradito su [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) per l'Ucraina). Anche un voto e un commento sulla pagina del Workshop aiutano molto.

Il codice sorgente è aperto su [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
