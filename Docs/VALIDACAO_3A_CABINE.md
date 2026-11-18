# Validação 3A · Mapa da Cabine

## Resultado na v1.55

A cobertura começa a 3,50 m do piso nas duas épocas. As vigas marcam a chegada e a divisória técnica. O tapete direciona a chegada para o projetor. A verga da porta passou de 0,29 m para 0,50 m de profundidade visual, com a mesma dimensão anterior no BoxCollider.

O prefab **Placa de orientação** oferece seis rótulos em World Space. **Projeção** e **Cabine** aparecem nas duas épocas. No Presente, **Acesso técnico**, **Corredor técnico**, **Saída** e **Registros** apontam para o percurso físico e a pista opcional. A planta, a descoberta e a recompensa constam do [GDD](../Documentacao/GDD.md#percurso-da-cabine).

| Verificação | Resultado |
|---|---|
| Cena | 571 objetos serializados conferidos. O teto cobre as quatro paredes, fica acima da altura nominal da cápsula no salto e os mecanismos abertos deixam vão para o jogador em pé. |
| Placas | Seis instâncias conferidas com rótulo, posição e época. Letras mediram até 371 px de largura e 40 px de altura fora do Editor, para 392 × 74 px de área de texto. |
| Circulação | Comparação com v1.54 em grade de 5 cm com os BoxColliders amostrados. Foram verificados Passado, Presente fechado, porta aberta e grade aberta. Os pontos livres e bloqueados foram iguais nos quatro casos. |
| Carrinho | A folga do lado direito na posição inicial mede 1,06 m. Na planta, a caixa de colisão percorre 1,90 m em linha reta até a placa sem atingir obstáculos sólidos. Desvios, cantos e empurrão em tempo real ainda precisam de verificação. |
| Código | Os 93 scripts compilaram para Player e Editor. Passaram 36 verificações isoladas da Cabine e os ensaios de regressão da campanha, incluindo 1.024 combinações de progresso. |
| Play Mode | Pendente. A confirmação das placas à distância, da cobertura renderizada e dos contatos físicos depende do Editor. O [roteiro da URP](VALIDACAO_2D.md) continua pendente também. |

## Validação em jogo

Abra **MenuPrincipal** na Unity 6000.6.6f1 e entre na **Cabine**. Use os roteiros da [Cabine 2C.3](VALIDACAO_2C3_CABINE.md) e de [física 2A](VALIDACAO_2A.md) para as condições de vitória, derrota e reinício.

| Caso | Como testar e o que esperar |
|---|---|
| Chegada | Siga o tapete ao projetor. Olhe para o teto em pé, agachado e durante um salto. As placas de Projeção e Cabine devem ser legíveis enquanto se aproxima. |
| Alternância | Use **E** no projetor. No Passado, esteja atento ao teto compartilhado e entre pela passagem indicada por Cabine. Leia o programa e encoste na chave e no primeiro fragmento. No Presente, confirme que Registros aponta para a ficha opcional. |
| Acesso técnico | No Presente, entre pela porta indicada. Mire na fechadura enquanto a porta sobe, dos dois lados e perto do batente. A fechadura deve sumir atrás da verga, e a cápsula deve conseguir passar depois da subida. |
| Carrinho e grade | Contorne pela direita, empurre o carrinho para a placa e confira o relógio. Observe a grade subir dos lados do percurso. A parte acima da verga deve ficar fora de vista sob a cobertura. |
| Desfecho | Acione **Estrela → Círculo → Lua**, recolha o fragmento e atravesse a **Saída** para vencer. Repita e deixe o tempo acabar para conferir a derrota. Use **Tentar novamente** para confirmar que o mapa preserva o percurso nas duas tentativas. |
| Qualidade | Repita a checagem de leitura e iluminação em **Padrão** e **Econômica**, com e sem pós-processamento, conforme 2D. |

A [revisão da Bilheteria](VALIDACAO_3B_BILHETERIA.md) foi autorizada e entregue em v1.56. Os casos da Cabine acima permanecem pendentes no Editor.
