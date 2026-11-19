# Validação 4B · Kit Low-Poly do Cine Aurora

As peças têm geometria original do projeto. As fontes OBJ e o arquivo de materiais MTL ficam em `Arte/KitCinema/`. As malhas nativas ficam em `Assets/TheLastSection/Arts/KitCinema/` e os prefabs em `Assets/TheLastSection/Prefabs/KitCinema/`. As peças compartilham os materiais Toon da Cabine.

| Peça | Largura × altura × profundidade | Triângulos | Pivô e montagem |
|---|---|---:|---|
| Pórtico Aurora | 3,28 × 3,08 × 0,54 m | 956 | Centro do vão ao nível do piso. A abertura mede 2,44 × 2,62 m entre os três BoxColliders. |
| Poltrona Aurora | 0,92 × 1,10 × 0,83 m | 868 | Base no piso, assento voltado para +Z. |
| Rebobinadeira Aurora | 1,03 × 0,59 × 0,49 m | 2.012 | Base no tampo da bancada e pivôs independentes nos eixos das bobinas. |
| Moldura Aurora | 1,06 × 1,31 × 0,21 m | 952 | Centro na face de montagem, com painel e moldura em renderers separados. |

## Verificações executadas

A inspeção estática confirmou 13 malhas e 4.788 triângulos, com índices, normais, materiais, pivôs e colisores coerentes com os prefabs. A projeção geométrica confirmou as quatro peças no enquadramento 16:9. Os 95 scripts compilaram para Editor e Player. Um teste isolado confirmou que a cópia de cor é solicitada somente quando o passe do Passado é enfileirado.

## Inspeção no Editor

1. Abra `Assets/TheLastSection/Scenes/KitCinema.unity`. Use a aba **Scene** para inspecionar as quatro peças e a aba **Game** em 16:9 para conferir o enquadramento.
2. Abra cada peça em **Prefab Mode**. Confira os materiais e os BoxColliders. Na rebobinadeira, gire cada bobina no próprio eixo e desfaça a edição.
3. Confira as faixas de luz e a leitura das silhuetas nas qualidades **Padrão** e **Econômico**. A cena de inspeção contém apenas os modelos. Teste a travessia do pórtico e o acesso aos objetos durante a integração de cada fase.
4. Abra `CinemaPrototipo` e repita a verificação da imagem em ambas as épocas, com efeitos opcionais ativados e desativados. No Passado, espere uma imagem 3D em preto e branco. [Roteiro da Cabine](VALIDACAO_4A_CABINE.md)

A tentativa de importar a cena e os prefabs em uma cópia pelo Unity em modo de lote foi interrompida por falha de comunicação com o Unity Licensing Client. A importação, a confirmação na aba **Game**, o Play Mode da Cabine e as medições no Profiler seguem pendentes. A v1.67 integrou o kit na Cabine. [Roteiro da integração](VALIDACAO_4C_CABINE.md)
