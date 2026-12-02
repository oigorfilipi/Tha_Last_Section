# The Last Section · Lote de fechamento v1.137

Em 02/12/2026, o usuário priorizou o que faltava concluir nas frentes abaixo de 40%. A lista ativa exclui o mapa interligado. Os hashes das onze cenas e suas configurações de progressão foram conferidos contra a cópia anterior ao lote. [Recuperação](BACKUP_E_RECUPERACAO.md#cópia-anterior-ao-fechamento-das-frentes-abaixo-de-40)

## Arte e componentes editáveis

- **Lanterna e Lia.** Corpo, empunhadura, aro, lente e interruptor têm malhas novas. O prefab usa os mesmos encaixes da mão e a luz original. A fonte Blender conserva as cinco peças separadas. A build conferiu coleta, F, 0, 1, guarda, pausa e retomada nos dois presets. [Fonte Blender](../Arte/Lanterna/Lanterna.blend)
- **Cabine piloto.** A fonte Blender reabriu com duas cenas, 494 objetos e uma câmera por época. As quatro capturas atuais da Unity mostraram a paleta em cor no Presente e 0% de pixels cromáticos no Passado. A captura aguarda a estabilização da iluminação após a troca de preset. [Fonte Blender](../Arte/CabinePiloto/CabinePiloto.blend)
- **Helena e Inês.** As duas fontes partem do rig de 51 juntas do projeto, com silhuetas, roupas, cabelo e adereços próprios. A Unity importou quatro malhas deformáveis em cada prefab e amostrou o movimento da mão nos dois gestos de 1,57 s. Os controllers ficam em repouso até receber **Gesticular**. [Fonte da Helena](../Arte/Personagens/Helena.blend) · [Fonte da Inês](../Arte/Personagens/Ines.blend) · [Prefabs editáveis](../Assets/TheLastSection/Prefabs/Personagens)
- **Bomboniere.** Os cinco equipamentos ganharam sons espaciais de abertura, fechamento ou acionamento. Cada áudio de movimento é chamado por um evento no clip e passa pelo grupo Efeitos. O Windows detectou os nove sinais e percorreu fisicamente o trajeto entre as passagens nas duas épocas. [Modelos, mecanismos e controles](VALIDACAO_7_BOMBONIERE.md)

| Helena | Inês |
|---|---|
| ![Helena no Blender](Fechamento137-Helena.png) | ![Inês no Blender](Fechamento137-Ines.png) |

| Presente | Passado |
|---|---|
| ![Cabine piloto no Presente](Fechamento137-Cabine-Presente.png) | ![Cabine piloto no Passado](Fechamento137-Cabine-Passado.png) |

![Lanterna equipada em primeira pessoa na compilação Windows](Fechamento137-Lanterna.png)

## Gameplay, interface e progressão

Duas passagens em Play Mode concluíram as dez fases, em Padrão sem dicas e em Econômica com dicas, com **10/10 memórias** em cada rota. Outro processo reabriu a campanha concluída. No executável, foram conferidos marcha, corrida, agachamento, salto, aterrissagem, mira, validação de foco, derrota, reposição do carrinho, vitória, avanço e abandono da Bilheteria com a memória anterior preservada.

O percurso automatizado usa estados e componentes reais do jogo, com posicionamento entre algumas estações. A conferência contínua com jogadores, o equilíbrio do som nos alto-falantes e a resposta dos periféricos do local ficam pendentes no polimento. [Status](STATUS.md#quanto-falta-na-reestruturação)

## Perfil de desempenho

Medido no Windows em Direct3D 11, na Intel Iris Xe, em janelas de 1280 × 720. Cada caso usa 60 quadros de aquecimento e 120 quadros amostrados. O carregamento mede o intervalo da solicitação de cena até o início do ensaio. P95 é o tempo abaixo do qual ficaram 95% dos quadros da amostra.

| Cena | Padrão · P95 (ms) | Econômica · P95 (ms) | Carregamento Padrão / Econômica (ms) |
|---|---:|---:|---:|
| Cabine | 5,35 | 2,35 | 772 / 39 |
| Bilheteria | 6,08 | 3,79 | 95 / 61 |
| Manutenção | 6,27 | 2,90 | 104 / 38 |
| Depósito | 6,72 | 3,49 | 114 / 44 |
| Corredor de Serviço | 5,04 | 2,85 | 77 / 29 |
| Sala 2 | 6,66 | 3,95 | 332 / 141 |
| Saguão | 6,34 | 3,87 | 109 / 82 |
| Administração | 7,05 | 4,08 | 124 / 49 |
| Arquivo Fechado | 6,97 | 4,92 | 109 / 38 |
| A Última Sessão | 6,39 | 4,37 | 117 / 59 |

A captura mediu o começo das cenas com enquadramento fixo. O primeiro carregamento da Cabine ocorreu a frio. O total alocado rastreado pela Unity no menu foi **312,03 MiB** inicialmente e **308,28 / 314,53 / 310,84 MiB** após três ciclos Cabine → Corredor → A Última Sessão → menu.

## Pacote de jogo

A build Windows de distribuição e a de ensaio contêm 11 cenas e foram compiladas com zero erros. O atalho de ensaio prepara os dez capítulos em um perfil separado. O aplicativo conserva a identificação InFyx e a versão 1.0 do projeto acadêmico.

| Arquivo em Builds | Entradas | SHA-256 |
|---|---:|---|
| `TheLastSection-v1.137-Windows.zip` | 226 | `88b953c1cace6958413ce61996b423beb0054284e2f6271945ffc739cc1dba6a` |
| `TheLastSection-v1.137-Ensaio-Windows.zip` | 227 | `333ff5428116961786c68774d9c0e03c40cfc8c1cd80f15e56fbf504560c27e9` |
