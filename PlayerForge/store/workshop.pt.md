**Sem o [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) e uma linha nas opções de inicialização, o mod não funciona.** Assinar só o Player Forge não basta: o Steam oferece o botão "somente este item", e aí o hub não é instalado.

Eu queria me ver no elenco, eu, um amigo ou o meu streamer favorito, e o EM26 não faz isso. Então fiz o Player Forge: o jogador é criado direto na carreira e depois dá para compartilhar com um código curto.

## Instalação

1. Assinar o Player Forge e o [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Na janela do Steam sobre itens necessários, escolher a opção que assina os dois.
2. Colar esta linha uma vez no Steam: Esports Manager 2026 → Propriedades → Opções de inicialização.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Abrir o jogo. A primeira vez demora um pouco mais, depois é normal.

Se a linha já estiver lá por causa de outro mod MaxVolt, basta assinar.

## O que ele faz

- F7 ou o botão "+ Player Forge" na barra de cima abre a janela do mod.
- Apelido, nome, sobrenome, país, data de nascimento, sexo, função (AWPer, Rifler + segunda função), IGL, potencial e os 20 atributos. Quick level define todos os atributos com um clique.
- O jogador aparece como agente livre, direto no meu time ou na academia.
- Novo na 1.1: a aba “Editar”. Em qualquer jogador da carreira — do meu elenco, da academia, dos agentes livres ou qualquer um pela busca — dá para mudar tudo o que está acima e trocar a foto. O jogador continua no clube dele; um agente livre pode ir direto para o meu time ou a academia.
- Foto do disco ou por link. O mod recorta o fundo sozinho e enquadra a foto em cabeça e ombros, então ela fica como a dos jogadores reais, no perfil e nas partidas. O recorte acontece no PC, nada é enviado para lugar nenhum.
- Todo jogador criado tem um código: My players → Copy code. Um amigo cola em Add by code e recebe o mesmo jogador na carreira dele, com foto.
- Se o mesmo jogador já estiver na carreira, o mod não cria um gêmeo.

## Foto por link

Para a foto chegar aos amigos, ela precisa estar na internet. Eu subo no imgbb, sem conta, com "Don't autodelete", e pego o link de lá. Um link de página tipo imgbb também funciona, o mod acha a imagem nela. As capturas mostram como fica.

## Como funciona

O jogador é criado pelo próprio gerador do jogo e depois vive como qualquer outro: evolui, joga, é transferido. A foto fica na pasta de fotos do jogo e sincroniza pelo Steam Cloud. Se o mod for removido, os jogadores continuam na carreira.

O fundo é removido por uma pequena rede neural, U-2-Net, via ONNX Runtime, por isso o mod tem ~16 MB. Se ela não rodar em algum PC, a foto só ganha bordas suaves. Para desenhos e logos o recorte pode ser desligado.

## Idiomas

A janela, os avisos e as configurações seguem o idioma do jogo, todos os 20 idiomas do jogo são suportados.

## Compatibilidade

Saves antigos funcionam. Outros mods de BepInEx continuam funcionando.

## Apoiar

Se o mod agradou, um café ajuda: [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) da Ucrânia). Uma avaliação e um comentário na Oficina também ajudam muito.

O código-fonte está aberto no [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
