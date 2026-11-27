# Bilheteria ampliada do Cine Aurora

A v1.94 amplia a segunda fase em `Assets/TheLastSection/Scenes/Bilheteria.unity`. O piso passou de **11,24 × 13,34 m** para **16,40 × 18,60 m**, de cerca de 150 m² para 305 m². O salão tem **4,65 m** de pé-direito; o arquivo de serviço tem forro próprio e iluminação mais baixa.

## Circulação e investigação

| Área | Função |
|---|---|
| Chegada e fila | As poltronas ficam a oeste, o quadro de sessões a leste e os divisores organizam a aproximação ao projetor. Há desvio nos dois lados da fila. |
| Guichê 1 | No Presente, o canhoto da última sessão identifica **Fila B, assento 04**. |
| Guichê 2 | No Passado, o mapa associa os assentos **03 e 04** à gaveta central. As grades ficam visíveis nessa época. |
| Passagem de serviço e arquivo | O pórtico central dá acesso às estantes e às três gavetas. A leitura do registro da gaveta central grava a memória e libera a Manutenção. |

Na v1.118, a pasta acompanha o curso de 46 cm e a leitura só é liberada ao terminar **AbrirGavetaBilheteria**, de 0,70 s. Os vínculos do Animator e do caso ficam disponíveis no Inspector. [Gavetas e registro](VALIDACAO_9_GAVETAS_BILHETERIA.md)

## Modelos editáveis

O [arquivo-fonte Blender](../Arte/Bilheteria/Bilheteria_Aurora.blend) reúne o guichê envidraçado, a persiana, o divisor de fila, o quadro de sessões e a estante de canhotos. Cada modelo tem um FBX em `Assets/TheLastSection/Arte/Bilheteria` e um prefab em `Assets/TheLastSection/Prefabs/Bilheteria`. A cena organiza os objetos sob **Estrutura da bilheteria → Fila e espera**, **Guichês e acesso de serviço** e **Arquivo de atendimento**.

O Blender 5.2.2 reabriu a fonte e confirmou cinco módulos e 113 malhas com UVs. Conferi os modelos em duas vistas. [Modelos no Blender](Modelos_Bilheteria_Blender.png)

O texto do quadro de sessões usa placas Unity independentes sobre a moldura. Para alterá-lo, abra o quadro na Hierarchy, selecione a placa e edite o campo **Text**. O conteúdo do canhoto, do mapa e do registro fica no asset `CasoBilheteria`.

## Verificações executadas

- A Unity 6000.6.6f1 conferiu seis trechos por época com a cápsula do jogador em passos de 5 cm. Passaram a chegada, os dois desvios, a aproximação do quadro de sessões, a passagem de serviço e o corredor das estantes.
- O ensaio em Play Mode atravessou a fila e o acesso de serviço com o controlador nativo. Conferiu a mira para as fontes, o acesso às notas, as duas ordens de leitura, as gavetas laterais, o registro depois da animação e o retorno de época. Interromper o tempo durante a abertura manteve o registro oculto até a retomada do clip.
- Em um perfil isolado com a memória da Cabine, a leitura do registro liberou a Manutenção. Ao recarregar a Bilheteria, o teste encontrou as pistas zeradas, a gaveta fechada e a memória gravada. O Editor registrou `BILHETERIA_LAYOUT_OK`, `BILHETERIA_PROGRESSAO_OK` e `BILHETERIA_PLAY_OK`.
- As capturas em Direct3D 11 confirmaram o Presente em cor e o Passado em preto e branco nos perfis PC e Mobile. A visada dos três rótulos do quadro de sessões passou após o reposicionamento entre as pilastras. [Presente](Bilheteria_Presente.png) · [Passado](Bilheteria_Passado.png) · [Fila](Bilheteria_Fila.png) · [Quadro de sessões](Bilheteria_Horarios.png) · [Arquivo](Bilheteria_Arquivo.png) · [Registro revelado](Bilheteria_Gaveta.png)

O indexador de busca do Editor registrou uma exceção na cópia temporária durante a inicialização. O ensaio terminou normalmente. O percurso completo com teclado e mouse, a escuta e a build Windows seguem para validação.

## Roteiro manual

1. Abra **Bilheteria**, feche a introdução e percorra a fila, os dois desvios e o pórtico do arquivo. Examine o quadro de sessões, as placas e o vidro dos guichês.
2. Leia o canhoto no Presente e o mapa no Passado. Use **J** depois de cada leitura e compare a informação do assento.
3. Volte ao Presente, teste uma gaveta lateral e abra a central. Pause durante a abertura e retome. Leia o registro após o fim do movimento.
4. Escolha **Próxima fase**. Ao reabrir a Bilheteria, confira as pistas pendentes, a gaveta fechada e a memória gravada.

A v1.103 revisa a dedução do registro. O mapa passou a usar séries de canhotos, e o arquivo recebeu etiquetas com os mesmos códigos. Consulte o [roteiro atual](VALIDACAO_8_DICAS_BILHETERIA.md).
