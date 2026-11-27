**Sem o [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) e uma linha nas opções de inicialização, o mod não funciona.** Assinar só o Rewind não basta: o Steam oferece o botão "somente este item", e aí o hub não é instalado.

O EM26 não tem save normal. O jogo salva sozinho, e pelos backups dele só dá para voltar ao save anterior ou ao início do mês. E se o jogo cai no meio de uma partida ao vivo, Continuar simplesmente dá derrota por W.O. Isso me irritava, então fiz o Rewind.

## Instalação

1. Assinar o Rewind e o [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Na janela do Steam sobre itens necessários, escolher a opção que assina os dois.
2. Colar esta linha uma vez no Steam: Esports Manager 2026 → Propriedades → Opções de inicialização.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Abrir o jogo. A primeira vez demora um pouco mais, depois é normal.

Se a linha já estiver lá por causa de outro mod MaxVolt, basta assinar.

## O que ele faz

- F5 salva a carreira a qualquer momento em que o dia não esteja rodando e não haja partida em andamento. O nome é opcional.
- F9 ou o botão Rewind na barra de cima abre a lista de saves: data no jogo, quando foi salvo, botões Carregar e apagar. Antes de carregar ou apagar, o mod pergunta de novo.
- Carregar leva alguns segundos: o jogo passa sozinho pelo menu e abre a carreira a partir do momento escolhido.
- Antes de cada carregamento, o mod salva em silêncio o momento atual. Carregou o errado? "Antes de carregar" desfaz.
- Antes de cada partida do time do jogador, ao vivo ou por resultado rápido, o mod faz uma cópia. Não gostou do resultado? Carregar "Antes da partida" e jogar de novo, o placar sai diferente a cada vez. Se o jogo cair no meio de uma partida ao vivo, Continuar abre a carreira a partir dessa cópia, ou seja, antes da partida e não com W.O. Não precisa clicar em nada.
- A cópia de antes da partida é o estado do início do dia no jogo, então o que foi feito naquele dia antes da partida precisa ser refeito.

## Espaço em disco

Cada save pesa mais ou menos o mesmo que a carreira, uns ~20 MB no meu caso, e também sincroniza pelo Steam Cloud. Por isso mantenho 5 manuais (3, 10 ou 20 no MAXVOLT MODS), 3 antes de partidas e 1 antes de carregar. O mais antigo sai sozinho. Se o disco estiver quase cheio, o mod não salva e avisa.

## Como funciona

O Rewind usa os backups do próprio jogo e não muda o formato dos saves. Os saves dele aparecem até na janela de backups do jogo, marcados como REWIND. Se o mod for removido, eles continuam lá.

## Idiomas

A janela, os avisos e as configurações seguem o idioma do jogo, todos os 20 idiomas do jogo são suportados.

## Compatibilidade

Saves antigos funcionam. Outros mods de BepInEx continuam funcionando.

## Apoiar

Se o mod salvou uma partida ou uma noite, um café no [Ko-fi](https://ko-fi.com/maxvolt) ajuda ([Donatello](https://donatello.to/maksymtsapok) a partir da Ucrânia). Uma avaliação e um comentário na Oficina também ajudam muito.

O código-fonte está aberto no [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
