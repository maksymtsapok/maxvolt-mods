MaxVolt Mods é a base de todos os meus mods para EM26. Sozinho, não muda nada no jogo: instala o carregador de mods e puxa todos os mods MaxVolt com inscrição. Fiz isso para ninguém precisar mexer com arquivos e pastas: configura uma vez e depois cada mod é só uma inscrição.

## Instalação

1. Uma inscrição neste item.
2. Esta linha vai uma única vez na Steam: Esports Manager 2026 → Propriedades → Opções de inicialização.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Pronto. A primeira inicialização demora um pouco mais, depois é tudo como sempre.

## O que o MaxVolt.cmd faz

1. Copia o carregador de mods (BepInEx) e o hub da pasta deste item para a pasta do jogo, ou os atualiza.
2. Verifica a versão do jogo. Se o jogo foi atualizado e os mods ainda não, ele mesmo adapta o carregador de mods à nova versão: uma única vez, cerca de um minuto, uma pequena janela mostra isso. Usa só ferramentas que vêm com este item (pasta regen) e não baixa nada. Se não der certo, o jogo inicia sem mods para não travar, até os mods serem atualizados.
3. Inicia o jogo.

Ele não acessa a internet e não altera nada fora da pasta do jogo. É um simples arquivo de texto: botão direito, abrir no Bloco de Notas, e dá para ver cada linha. O mesmo arquivo está no [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/MaxVolt.cmd). O mesmo vale para regen\regen.ps1, também no [GitHub](https://github.com/maksymtsapok/maxvolt-mods/blob/main/MaxVolt/Launcher/regen/regen.ps1).

## O que tem dentro

- Uma opção MAXVOLT MODS no menu principal: a lista de mods, cada um com seu próprio interruptor e configurações.
- Os mods MaxVolt são puxados das inscrições sozinhos, as atualizações também. Depois da inscrição, o mod funciona a partir da próxima inicialização.
- Se já houver um BepInEx de outros mods, ele fica como está e nada quebra.
- Fala o idioma do jogo, todos os 20.

## Mods MaxVolt

- Auto Sponsors: assina os melhores patrocinadores que o time realmente pode conseguir, resgata as recompensas das missões e equipa dispositivos melhores.
- Rewind: salvar a carreira a qualquer momento (F5), carregar em segundos (F9), uma cópia antes de cada partida. Se o jogo cair no meio da partida, Continuar volta para antes dela em vez de W.O.
- Player Forge: criar qualquer jogador dentro da carreira (F7), editar os existentes e compartilhar jogadores com um código curto.
- Auto Inbox: sem spam nem sugestões do olheiro; passagens, hotéis, processos, cartas de "só OK" e dinheiro livre resolvidos por você.
- Cash Menu: menu de trapaça de dinheiro (F2), adiciona ou define qualquer orçamento do time e da academia. Desligado até você ativar em MAXVOLT MODS.

## Como remover

Primeiro sai a linha de inicialização, depois a inscrição. Com a linha ainda lá e sem inscrição, a Steam não consegue iniciar o jogo. Para remover o próprio carregador, apagam-se winhttp.dll, doorstop_config.ini, .doorstop_version e as pastas BepInEx e dotnet na pasta do jogo.

## Apoiar

Se os mods pouparam alguns nervos, um café é sempre bem-vindo no [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) para a Ucrânia). Uma avaliação e um comentário na página da Oficina também ajudam muito.

O código-fonte está aberto no [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
