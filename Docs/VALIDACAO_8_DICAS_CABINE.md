# Puzzles e dicas da Cabine

A v1.102 inicia a etapa de puzzles pela primeira fase da campanha. O HUD indica o que Lia precisa alcançar. A solução depende do que o jogador encontra nas duas épocas.

## Primeira dedução entre épocas

| Fonte | Informação |
|---|---|
| Programa de Helena no Passado | Cada parte da sessão corresponde a um símbolo. As três anotações aparecem fora da ordem de operação. |
| Placa acima dos botões no Presente | Abertura, filme principal e encerramento. A placa usa os nomes das partes da sessão. |

Depois de ler o programa, use **J** para consultá-lo no painel. Cruze as marcas com a placa. Uma tentativa incorreta zera os acertos e permite tentar de novo. A placa de pressão inicia o cronômetro de **03:00** quando recebe o carrinho.

## Ajuda opcional

- Durante a exploração, **H** abre a ajuda do objetivo atual no nível **1/3**, com uma orientação sutil.
- Solicite a próxima dica com **H** ou pelo botão **Revelar próxima dica**. O nível **2/3** aponta a pista ou o mecanismo. O nível **3/3** dá instruções diretas. A sequência do painel aparece só no terceiro nível dessa ajuda.
- **Enter** fecha o cartão quando **Continuar** está em foco. É possível chegar ao botão de dica com a seta esquerda e confirmar com **Enter**. Enquanto o cartão está aberto, o cronômetro espera. Ao reabrir, o jogo retoma o último nível revelado daquele objetivo durante a tentativa. Uma nova partida reinicia os níveis.
- **J** consulta o programa encontrado. O cartão de introdução, a ficha e o programa mantêm seus próprios comandos.

Em `Assets/TheLastSection/Content/OrientacaoCabine.asset`, o Inspector permite editar a meta de cada etapa e os três textos de ajuda. Os 27 textos cobrem nove objetivos com ajuda. A espera pela abertura do compartimento tem uma mensagem de estado. A placa é uma instância de **Placa de orientação**, filha do painel no Presente. O programa usa o prefab **Programa de sessão**.

## Curva proposta para a campanha

| Fase | O que o jogador deve deduzir |
|---|---|
| Cabine | Relacionar dois registros do mesmo equipamento em épocas diferentes. |
| Bilheteria | Cruzar o assento do canhoto com a série do mapa e localizar a etiqueta correspondente. |
| Manutenção | Instalar o módulo, localizar o horário de Inês no diagrama e traduzir os códigos nas placas do quadro. |
| Depósito | Cruzar os símbolos das caixas e os códigos das vagas e prever como os encaixes alteram a passagem na outra época. |
| Corredor de Serviço | Cruzar a ficha de ronda do Passado com os símbolos revelados pela lanterna no Presente e registrar a rota na ordem anotada. |
| Sala 2 | Deduzir o horário da entrega, traduzir as duas pistas de Helena nas tabelas do console e conferir a imagem da projeção. |
| Saguão | Associar a imagem descrita por Marta a um filme do programa e confrontar o resultado com a versão oficial. |
| Administração | Distinguir os horários dos acontecimentos e da impressão, montar a cronologia e identificar qual conclusão os documentos sustentam. |
| Arquivo Fechado | Deduzir a sequência dos símbolos, relacioná-la à ordem das posições do leitor e testar a permuta na outra época. |
| A Última Sessão | Deduzir a máscara pelo formato da mesa e montar as duas partes na ordem indicada pela anotação recuperada no Arquivo. |

As dez fases receberam pistas revisadas e ajuda opcional. A conferência técnica da curva passou nas dez fases em sequência. [Progressão da campanha](VALIDACAO_8_PROGRESSAO_CAMPANHA.md). [Bilheteria](VALIDACAO_8_DICAS_BILHETERIA.md) · [Manutenção](VALIDACAO_8_DICAS_MANUTENCAO.md) · [Depósito](VALIDACAO_8_DICAS_DEPOSITO.md) · [Corredor](VALIDACAO_8_DICAS_CORREDOR.md) · [Sala 2](VALIDACAO_8_DICAS_SALA2.md) · [Saguão](VALIDACAO_8_DICAS_SAGUAO.md) · [Administração](VALIDACAO_8_DICAS_ADMINISTRACAO.md) · [Arquivo Fechado](VALIDACAO_8_DICAS_ARQUIVO.md) · [A Última Sessão](VALIDACAO_8_DICAS_ULTIMA_SESSAO.md)

## Verificação na Unity

- O ensaio de ajuda na Unity 6000.6.6f1 exercitou a introdução, **H**, o evento de clique do botão, as setas e **Enter**, o limite de três níveis, a troca de objetivo e a reabertura. **Esc** preservou a dica e bloqueou novos pedidos durante a pausa. A leitura congelou o cronômetro em andamento.
- A partida independente sem dicas leu o programa, cruzou as marcas com a placa e operou os controles. Passaram a tentativa incorreta, o empurrão físico do carrinho, o gatilho da placa, os fragmentos, o avanço à Bilheteria e o reinício em **03:00** e **0/2**.
- Os ensaios usaram teclado virtual do Unity, raios de interação e a física real do jogador e do carrinho. O percurso e a escuta no executável continuam para validação manual.

O indexador de busca do Unity Editor registrou uma exceção durante os ensaios isolados. As duas partidas chegaram à Bilheteria. O reteste da placa confirmou que toda a ordem cabe no letreiro. A cena com onze objetos novos e seis vínculos ajustados gerou a mesma serialização da cena testada, com SHA-256 idêntico após reabrir e gravar na Unity. [Cartão de ajuda](Dicas_Cabine_Ajuda.png) · [Placa de operação](Dicas_Cabine_Placa.png)

## Build Windows

A build Windows x64 empacotou as **11 cenas** com **zero erros** e gerou 126.433.445 bytes. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. O relatório da Unity registrou sucesso antes de a espera pelo encerramento do Editor atingir o limite. A inicialização foi confirmada separadamente.

## Roteiro manual

1. Abra **CinemaPrototipo**. Feche a introdução e tente resolver sem dicas. Leia o programa no Passado e a placa no Presente. Confira se ambos são legíveis a partir da rota normal.
2. Abra as dicas com **H** antes e depois de iniciar o relógio. Em um objetivo novo, compare os três níveis e confira que o relógio espera durante o cartão. Feche e abra novamente.
3. Com a dica aberta, pause e retome. Consulte o programa com **J** depois de fechar a ajuda. Erre um símbolo, tente a sequência deduzida e conclua a fase.
4. Confirme a Bilheteria pelo resultado e volte à Cabine para conferir a contagem, os fragmentos e o nível inicial de ajuda.
