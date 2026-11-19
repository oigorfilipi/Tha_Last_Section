# Validação 4C · Kit Low-Poly na Sala 2

A v1.72 integra o kit em `Assets/TheLastSection/Scenes/Sala2.unity`.

| Área | Integração | Verificação |
|---|---|---|
| Entrada | Pórtico antes do projetor temporal e cartaz na parede esquerda. | Cerca de 2,78 m sob o pórtico. A grade de 5 cm confirmou as passagens central e laterais. |
| Fileiras | 18 poltronas Aurora em três fileiras. | Posições e volumes de colisão conferidos. |
| Mesa de conferência | Rebobinadeira sobre o tampo no Presente. | A peça fica atrás da área do console e fora das linhas de visão da tela. |
| Contraste temporal | Materiais Toon, Presente azulado e Passado monocromático. | 63 MeshRenderers da cena e 29 slots de prefabs receberam materiais Toon. A câmera referencia o projetor temporal da entrada. |

O centro da tela ficou visível a partir do console. Os quatro cantos do fotograma ficaram no enquadramento 16:9 em três pontos amostrados da área de observação. A simulação verificou a mira da ficha, dos três comandos e do registro revelado. Os 95 scripts compilaram. Passaram 57 ensaios isolados com substitutos das APIs da Unity, incluindo as nove combinações de lente e fotograma.

## Play Mode pendente

O ambiente de desenvolvimento apresentou erro de licença ao iniciar o Unity em modo de lote. A renderização, a revelação e a leitura do registro seguem para confirmação no Editor.

1. Em `Sala2`, use o projetor da entrada para ir ao Passado. Siga a faixa até a **Ficha de Helena** e confira a leitura em preto e branco.
2. No Presente, confira os comandos **Lente**, **Projetar** e **Fotograma**. Teste uma combinação incorreta e observe o retorno na tela a partir da passadeira.
3. Use **50 mm** e **fotograma 17**. Confira a imagem em 16:9 e aguarde a revelação. Siga até o registro depois que a placa aparecer. **Próxima fase** deve abrir o **Saguão**.
4. Confira a leitura em **Padrão** e **Econômica**, com os efeitos opcionais ligados e desligados.

O [roteiro do mapa da Sala 2](VALIDACAO_3F_SALA2.md) detalha o percurso, as tentativas incorretas e o reinício.
