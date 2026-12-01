# The Last Section · Atmosfera e luz das projeções v1.131

## Ambiências por fase

Cada uma das dez fases tem um par próprio de ambiências. A Cabine usa seus loops de 8 s. Bilheteria, Manutenção, Depósito, Corredor de Serviço, Sala 2, Saguão, Administração, Arquivo Fechado e A Última Sessão receberam pares de 12 s. O Presente tem menos pulso mecânico. No Passado, a síntese reforça o motor ou a ressonância de cada área. A Manutenção e o Corredor de Serviço têm as maiores proporções do componente mecânico.

Os 18 clipes novos foram sintetizados para o projeto. A fonte editável está em [Arte/Audio/gerar-ambiencias.cjs](../Arte/Audio/gerar-ambiencias.cjs). As amostras são PCM mono de 16 bits a 24 kHz. A emenda usa uma correção de 5 ms em cada ponta, chegando à mesma amostra de saída e entrada. O pico medido fica entre 0,303 e 0,380 da escala digital. O RMS fica entre 0,071 e 0,085. Uma nova geração em pasta isolada reproduziu o SHA-256 dos 18 clipes. Para substituir um clipe, abra a instância de **Projetor** na cena e selecione o AudioSource da época correspondente.

## Iluminação de projeção

A Sala 2 e A Última Sessão agora usam a opacidade do fotograma para controlar as luzes próximas às telas. Antes da imagem, os níveis são 0,25 e 0,30, respectivamente. Com a imagem integral, chegam a 5,2 e 6,6. As luzes pontuais existentes mantêm suas sombras desativadas. O ajuste usa o mesmo Animator que revela a imagem, inclusive durante a pausa. Na Sala 2, mudar para o Passado oculta a imagem e desativa a luz da tela com o conjunto do Presente. Voltar ao Presente recupera o fotograma e o nível da luz.

As comparações mostram o mesmo fotograma e o mesmo enquadramento, primeiro com a luz em penumbra e depois na intensidade total. Assim, a área que muda corresponde à iluminação do ambiente.

| Fase e qualidade | Luz em penumbra | Luz da projeção |
|---|---|---|
| Sala 2 · Padrão | ![Sala 2 com luz em penumbra](Atmosfera_Sala2_Penumbra.png) | ![Sala 2 com luz da projeção](Atmosfera_Sala2_Projecao.png) |
| A Última Sessão · Econômica | ![A Última Sessão com luz em penumbra](Atmosfera_UltimaSessao_Penumbra.png) | ![A Última Sessão com luz da projeção](Atmosfera_UltimaSessao_Projecao.png) |

## Verificações em jogo

- **Campanha.** A rota sem dicas em Padrão e a rota com dicas em Econômica chegaram ao epílogo com 10/10 memórias. O ensaio passou pela lanterna, obturadores, pausas e quatro depoimentos. A reabertura em outro processo confirmou as dez memórias e a preferência de Ambiência. Nas dez fases, os dois loops foram conferidos no grupo Ambiente, a trilha em Música e a troca de rolo em Efeitos.
- **Animação da luz.** Foram conferidos os níveis antes da projeção, durante a revelação e com a imagem integral. A troca para o Passado na Sala 2 desativou a luz da tela. A volta ao Presente recuperou o nível final.
- **Capturas.** Oito imagens de 960 × 540 em Direct3D 11. O pós-processamento ficou desligado nos dois presets. A área clareada conta pixels com aumento de pelo menos 4 pontos de luminância na escala de 0 a 255.

| Cena | Área clareada em Padrão | Área clareada em Econômica |
|---|---:|---:|
| Sala 2 | 27,4% | 28,0% |
| A Última Sessão | 24,7% | 24,1% |

O índice de busca do Unity Editor registrou uma exceção na reabertura isolada. A verificação das preferências e da campanha terminou no mesmo processo.

## Windows

As duas compilações Windows x64 incluíram 11 cenas com zero erros. A configuração isolada iniciou em Direct3D 11 com Windows.Gaming.Input. O ZIP local contém 225 arquivos, cada um comparado por SHA-256 à distribuição. O pacote tem 58.008.758 bytes e SHA-256 `2bd40fb9e54188cab82442cf2a3fd92d3cf7852d056d7896801561b4bdaf4cd4`.

## Roteiro de apresentação

1. Na Manutenção e no Corredor de Serviço, ouça o Presente antes de usar o projetor e acompanhe o som do Passado por um ciclo de 12 s. Repita com a música baixa para distinguir os detalhes dos loops.
2. Na Sala 2, observe as primeiras fileiras com a tela apagada. Projete um fotograma e confira a mudança no chão, nas poltronas e nas paredes. Alterne a época depois de revelar o registro e retorne.
3. Em A Última Sessão, observe a penumbra antes da montagem. Ao ligar a projeção, acompanhe a luz junto com a imagem e pause durante a entrada de um depoimento.
4. Repita a Sala 2 e A Última Sessão na qualidade Econômica e confira a leitura da circulação e das legendas.

A escuta da mixagem completa, os passos por superfície, os efeitos dos demais equipamentos e as medições de desempenho no executável continuam pendentes. [Status e percentuais](STATUS.md#quanto-falta-na-reestruturação)
