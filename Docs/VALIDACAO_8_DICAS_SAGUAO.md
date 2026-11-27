# Pistas e dicas do Saguão

A v1.108 revisa a sétima fase. O jogador identifica a imagem que Marta viu depois da pausa e confronta a descoberta com a versão pública.

## As três fontes

| Fonte | Informação |
|---|---|
| Programa do Cine Aurora | O totem, perto da recepção, distingue o documentário **Vozes do Aurora** do curta **Luzes do Aurora**. Pode ser lido nas duas épocas. |
| Relatório ao público | No Presente, o mural afirma que o documentário prosseguiu depois da pausa. |
| Depoimento de Marta | No Passado, Marta descreve a primeira imagem que viu quando a projeção voltou. |

**J** recupera o fotograma da Sala 2 para ajudar a reconhecer Marta pelo casaco claro. A segunda via do caixa da Bomboniere complementa o depoimento. O contador registra apenas as três fontes da tabela.

A mesa no Presente apresenta os três textos juntos após as leituras. O jogador identifica o filme retomado pelo que aparece na abertura. Uma conclusão incompatível mantém a comparação aberta. **Voltar** devolve o controle de exploração. A conclusão correta salva a memória e permite avançar para a Administração.

Na v1.116, o depoimento aparece no cartão inferior e Marta ergue o ingresso enquanto o texto está aberto. O fotograma de **J** continua acessível durante a exploração. [Modelo e gesto de Marta](VALIDACAO_9_MARTA.md)

## Ajuda opcional

**H** abre uma dica para a meta atual durante a exploração. Na mesa, também é possível usar **Dicas**. Solicite o próximo nível com **H**, com um clique em **Revelar próxima dica** ou com a seta esquerda seguida de **Enter**. A seta direita volta a **Continuar**. **Esc** preserva o nível durante a pausa. Fechar a ajuda na mesa retorna à comparação na seleção anterior e conserva o aviso de uma tentativa incorreta.

`CasoSaguao.asset` reúne as fontes, o recibo, a memória e três textos de ajuda para cada uma das seis metas. **Totem de programação** usa o colisor do próprio prefab e uma instância editável de **Placa de orientação**. Os dois botões de ajuda, os textos e a navegação da comparação estão gravados na cena **Saguao**.

## Verificações na Unity

- A cápsula passou pelos trajetos do salão nas duas épocas. O ensaio confirmou o acesso ao totem em ambas, a leitura do relatório no Presente e a conversa com Marta no Passado.
- Uma partida leu o relatório primeiro e o programa por último, com ajuda. A outra começou pelo depoimento, consultou o totem no Passado e concluiu sem pedir dicas. Passaram o bloqueio da mesa com fontes incompletas, as duas hipóteses incorretas, a memória e o avanço à Administração.
- O teclado virtual e o evento de clique testaram **J**, os três níveis de ajuda, a pausa, as setas e o retorno à seleção anterior na mesa. Uma nova visita zerou as leituras e conservou a memória gravada.
- O teste atravessou as duas passagens da Bomboniere e leu o recibo no Passado com o contador preservado. A partida sem ajuda concluiu sem consultar o recibo.
- O cartão exibiu as três fontes completas. A regravação no Editor produziu a mesma serialização nativa da cena. O indexador de busca registrou uma exceção durante o ensaio. [Totem](Dicas_Saguao_Totem.png) · [Comparação](Dicas_Saguao_Comparacao.png) · [Ajuda](Dicas_Saguao_Ajuda.png)

## Build Windows

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou **126.467.765 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. As verificações geraram `SAGUAO_DICAS_WINDOWS_OK` e `SAGUAO_DICAS_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra **Saguao** e use **J** para consultar a foto. Leia a programação no totem perto da entrada, o relatório no Presente e o depoimento de Marta no Passado.
2. No Presente, tente abrir a mesa antes e depois da terceira fonte. Compare os textos e teste uma conclusão incorreta.
3. Abra **H** dentro da comparação, revele uma dica e feche o cartão. Confira a posição da seleção e o aviso de tentativa incorreta.
4. Identifique qual filme voltou à tela. Leia a memória e use **Próxima fase** para abrir a Administração.

O percurso completo no executável com teclado e mouse, a leitura em movimento e a escuta da ambiência seguem para conferência manual.
