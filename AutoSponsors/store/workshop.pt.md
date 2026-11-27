**Sem o [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}) e uma linha nas opções de inicialização o mod não faz nada.** Inscrever-se só no Auto Sponsors não basta: a Steam oferece «apenas este item» e aí o hub não é instalado.

Os patrocinadores do EM26 estão explicados no glossário do jogo, mas guardar tudo isso na cabeça é um saco: comparar a nota do time com os níveis, lembrar da chance de recusa ligada ao Event Manager, comparar missões e não esquecer que um patrocinador que recusa passa um ano sem responder. Cansei de fazer isso na mão, então fiz um mod que faz sozinho.

## Instalação

1. Inscrições no Auto Sponsors e no [MaxVolt Mods](https://steamcommunity.com/sharedfiles/filedetails/?id={HUB_ID}). Na janela da Steam sobre itens necessários, a opção de inscrever-se nos dois.
2. Esta linha vai uma única vez na Steam: Esports Manager 2026 → Propriedades → Opções de inicialização.
[code]"..\..\workshop\content\2749950\{HUB_ID}\MaxVolt.cmd" %command%[/code]
3. Pronto. A primeira inicialização demora um pouco mais, depois é tudo como sempre.

A linha é colada só uma vez. Os outros mods MaxVolt são só uma inscrição, e as atualizações chegam sozinhas.

## O que ele faz

- Todo dia de jogo ele confere se há uma vaga livre. Se houver, entra em contato com um patrocinador.
- Vai no nível mais alto que a nota do time permite e pula quem ia recusar de qualquer jeito.
- Dentro de um nível, compara as missões de cada patrocinador e quanto pagam. Se tem coisa tipo MVP de torneio ou chegar aos playoffs e o time ainda não está nesse ponto, esse patrocinador vai para o fim da fila. Enquanto todas as missões não forem cumpridas, o patrocinador não paga nada por mês.
- Depois de uma recusa, no mesmo dia já passa para o próximo daquela categoria.
- Resgata sozinho as recompensas das missões: o dinheiro vai para o orçamento, os dispositivos para o bootcamp.
- O jogo só joga o dispositivo do patrocinador no inventário e deixa lá. O mod compara com o que está em uso e, se o novo for melhor, já equipa.
- Funciona sozinho assim que uma carreira é carregada. F10 mostra a situação: vagas ocupadas, o melhor nível disponível e a chance de um sim.
- As configurações ficam no menu principal, em MAXVOLT MODS: lá cada função pode ser ligada ou desligada.

## As regras em resumo

- Cada nível exige uma nota mínima do time: D 0, C 5, B 9, A 14, S 17.
- PR não é verificado de jeito nenhum.
- Chance de recusa = 40% menos a organização de eventos do Event Manager dividida por 50. Sem Event Manager, 4 de cada 10 propostas falham. Com 20, nenhuma.
- Um patrocinador só começa a pagar por mês quando todas as missões dele estão cumpridas. As missões nunca se renovam, então um patrocinador concluído só paga e pronto.

## Piloto automático completo (desligado por padrão)

Para quem não quer saber de patrocinador nenhum. Quando um patrocinador fica sem missões e as recompensas já foram resgatadas, o mod encerra o contrato e assina um novo do mesmo nível ou maior. Missões novas, recompensas novas. Sinceramente, rende bem mais dinheiro do que os devs imaginaram, por isso o piloto automático nunca liga sozinho.

## Idiomas

Notificações e configurações seguem o idioma do jogo. Os 20 idiomas do jogo estão cobertos.

## Compatibilidade

Saves antigos funcionam. O mod não muda nenhuma regra do jogo: só faz o que dá para fazer na mão na janela de patrocinadores. Cancelar a inscrição já remove o mod, os contratos assinados ficam. Outros mods de BepInEx já instalados continuam funcionando.

## Apoiar

Se o mod poupou alguns nervos, um café é sempre bem-vindo no [Ko-fi](https://ko-fi.com/maxvolt) ([Donatello](https://donatello.to/maksymtsapok) para a Ucrânia). Uma avaliação e um comentário na página da Oficina também ajudam muito.

O código-fonte está aberto no [GitHub](https://github.com/maksymtsapok/maxvolt-mods).

MaxVolt
