# Validação 4C · Kit Low-Poly no Corredor de Serviço

A v1.71 integra o kit em `Assets/TheLastSection/Scenes/CorredorServico.unity`.

| Área | Integração | Verificação |
|---|---|---|
| Saída lateral no Presente | Pórtico depois da grade. | A abertura útil mantém 2,74 m de largura e 2,48 m de altura. O pórtico fica fora do percurso da folha. |
| Posto de vigia no Passado | Rebobinadeira sobre a bancada. | A peça fica atrás do volume de seleção da lanterna. |
| Entrada | Cartaz na parede direita. | A moldura fica entre o fundo do posto e o armário. |
| Contraste temporal | Materiais Toon, preenchimento frio no Presente e passe monocromático no Passado. | 74 MeshRenderers da cena e 27 slots de prefabs receberam materiais compartilhados. A câmera referencia o projetor da fase. |

A comparação em grade de 5 cm manteve a circulação no Passado e no Presente com a grade fechada e aberta. A simulação encontrou pontos alcançáveis para mirar a lanterna, as três marcas e o registro. Nas marcas avaliadas, a estimativa por volume dos renderers encontrou espaço para o feixe no limite de quatro luzes adicionais. As seis placas mantiveram a montagem e a linha de visão nos pontos amostrados.

Os 95 scripts compilaram para Editor e Player. Passaram 29 ensaios isolados com substitutos das APIs de Unity, incluindo ordem das marcas, abertura da grade e avanço para a Sala 2.

## Play Mode pendente

O ambiente de desenvolvimento apresentou erro de licença ao iniciar o Unity em modo de lote. A renderização e a abertura da grade seguem para confirmação no Editor.

1. Em `CorredorServico`, alterne para o Passado e pegue a lanterna no **Posto de vigia**. Confira o cartaz, a bancada e a leitura em preto e branco.
2. Volte ao Presente. Ligue a lanterna com **F**, siga a curva e registre as três marcas na ordem indicada. Desligue o feixe antes de registrar uma marca pendente e confira que ela fica oculta.
3. Aguarde a grade abrir. Atravesse o pórtico, leia o registro das 22h19 e confirme que **Próxima fase** carrega a **Sala 2**.
4. Repita a verificação das marcas em **Padrão** e **Econômica**, com efeitos opcionais ligados e desligados.

O [roteiro de percurso do Corredor](VALIDACAO_3E_CORREDOR.md) detalha as interações e o reinício.
