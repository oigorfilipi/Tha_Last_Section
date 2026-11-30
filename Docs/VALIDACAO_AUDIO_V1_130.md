# The Last Section · Ambiência e mixagem v1.130

## Configurações e roteamento

O menu principal e a pausa usam o mesmo prefab de Configurações. A coluna Áudio tem quatro controles. **Volume geral** regula toda a mixagem. **Música** regula Sala Vazia, **Efeitos sonoros** regula a troca de rolo e os sons das ações, e **Ambiência** regula os loops do Cine Aurora.

Um perfil novo começa com os quatro controles em 100%. Quando o perfil já tem três volumes, Ambiência abre com o valor de Efeitos. Por exemplo, um perfil com 65% no geral, 35% na música e 55% nos efeitos começa com Ambiência em 55%. **Aplicar** ajusta os ganhos e grava o quarto volume. Esc fecha a tela e descarta as alterações pendentes.

| Menu principal | Pausa na Cabine |
|---|---|
| ![Ambiência no menu principal](Interface_Audio_Menu.png) | ![Ambiência no menu de pausa](Interface_Audio_Pausa.png) |

## Loops e troca de época

Os dois WAV originais sintetizados para o projeto têm 8 s em PCM mono de 16 bits a 24 kHz. A correção usa 5 ms em cada ponta e conserva as amostras do trecho central. O asset de cada loop mantém a referência do Unity.

| Loop | Diferença entre a primeira e a última amostra antes | Depois | Pico após o ajuste |
|---|---:|---:|---:|
| Aurora – Presente | −1.086 | 0 | 0,460 FS |
| Aurora – Passado | +213 | 0 | 0,460 FS |

Durante os 0,85 s da troca, os pesos senoidais mantêm a soma dos quadrados em 1. No ponto central, a contribuição de cada fonte fica perto de 70,7% do seu ganho de origem. Na mistura linear anterior, cada fonte passava por 50%. O produto cruzado normalizado dos dois WAV alinhados no início é 0,0047. O limite teórico para o pico das duas fontes ponderadas é 0,2082 FS, com volumes de origem em 0,32 e antes de somar os outros canais. Essas medidas descrevem os arquivos e os ganhos da transição.

## Verificações no Unity

- **Preferências.** O perfil novo apresentou 100% nos quatro valores padrão. O perfil antigo, sem a chave de Ambiência, carregou 55% para Efeitos e Ambiência, preservou a preferência ao cancelar e gravou Ambiência em 20% ao aplicar. Outro processo validou Ambiência em 20% e Memórias 10/10.
- **Independência.** O Audio Mixer confirmou separadamente os quatro parâmetros. Com o jogo pausado, Ambiência foi de 20% a 0% e de volta a 20%, com os demais ganhos estáveis. Para Ambiência em 0%, o parâmetro chegou a −80 dB.
- **Transições.** A Cabine verificou Presente → Passado, Passado → Presente e uma reversão durante a mistura. O ensaio conferiu o congelamento dos ganhos em pausa e a chegada ao volume previsto ao continuar.
- **Campanha.** Duas passagens completas, com e sem dicas, chegaram ao epílogo com 10/10 memórias. A trilha, as duas ambiências e o som do projetor foram conferidos nas dez fases.
- **Interface.** Doze capturas de Configurações, com 22 textos medidos por captura, cobriram 720p, 1080p e 4K, nos presets Padrão e Econômica. A navegação por setas alcançou Ambiência e alterou o valor pendente.

O índice de busca do Editor registrou uma exceção na primeira abertura automatizada. As duas passagens em jogo e a reabertura do perfil concluíram os testes.

## Windows

As duas compilações Windows x64 incluíram 11 cenas com zero erros. A configuração isolada iniciou em Direct3D 11 com Windows.Gaming.Input. O pacote local `Builds/TheLastSection-v1.130-Windows.zip` contém 217 arquivos, conferidos individualmente por SHA-256. O ZIP tem 48.503.879 bytes e SHA-256 `35b46a706a934338bc400e4cd05901d870b703eae07dbb42c68d4a5d3129dae1`.

## Escuta para a apresentação

1. No menu principal, abra **Configurações**. Com a música e os efeitos ajustados, defina Ambiência em 20% e aplique.
2. Na Cabine, alterne do Presente ao Passado e deixe cada época tocar por pelo menos oito segundos. Confira a passagem pela emenda de cada loop e o som da troca de rolo.
3. Abra **Esc → Configurações** e aplique Ambiência em 0%. Volte ao jogo e ouça a trilha e o projetor. Restaure Ambiência em 20% pela pausa.
4. Faça uma troca de época e pause durante a transição. Ao continuar, confira a mudança até o fim. Para continuar a apresentação, siga o [roteiro de abertura e epílogo](VALIDACAO_LOTE_V1_129.md#roteiro-curto-de-apresentação).

A escuta humana da mixagem e dos mecanismos, as variações por área e os testes com jogadores continuam pendentes. [Percentuais da reestruturação](STATUS.md#quanto-falta-na-reestruturação)
