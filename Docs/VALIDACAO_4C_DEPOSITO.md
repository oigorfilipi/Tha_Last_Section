# Validação 4C · Kit Low-Poly no Depósito

A v1.70 integra o kit em `Assets/TheLastSection/Scenes/Deposito.unity`.

| Área | Integração | Verificação |
|---|---|---|
| Passagem no Presente | Pórtico atrás da placa existente. | As paredes mantêm o vão de 2 m. Sob a malha do pórtico há cerca de 2,72 m de altura livre. |
| Estante esquerda no Passado | Rebobinadeira no topo da estante antiga. | Fica acima da placa **Vaga Quadrado** e fora da rota da caixa. |
| Entrada | Cartaz na parede direita, entre duas pilastras. | A moldura fica junto à face interna da parede. |
| Contraste temporal | Materiais Toon, luz fria no Presente e câmera monocromática no Passado. | 71 MeshRenderers da cena e 57 slots de prefabs receberam materiais compartilhados. Os dez marcadores de quadrado e círculo mantêm as formas associadas às caixas e vagas. |

A grade de 5 cm cobriu oito cenários de navegação, correspondentes aos quatro estados de encaixe em cada época. A simulação percorreu 232 posições ao longo dos dois deslocamentos, com acesso ao lado de empurrar, ao projetor, ao mapa, ao comando de reposição e à etiqueta nos estados correspondentes. No Presente, o fim da passagem ficou acessível apenas com os dois encaixes. Os 95 scripts compilaram para Player e Editor.

## Play Mode pendente

O ambiente de desenvolvimento apresentou erro de licença ao iniciar o Unity em modo de lote. A física real, a renderização e a leitura das placas seguem para confirmação no Editor.

1. Abra `Deposito`, confira a **Triagem** e alterne as épocas no projetor. Observe o Passado em preto e branco e o Presente azulado em **Padrão** e **Econômica**, com os efeitos opcionais ligados e desligados.
2. No Passado, confira **Mapa de carga** e **Reposição**. Identifique quadrado e círculo nas frentes, nos tampos e nas vagas. Empurre as caixas nas duas ordens e confira a contagem do HUD.
3. Teste a reposição com uma e com duas caixas encaixadas. No Presente, confirme que a passagem fica bloqueada com **0/2** e **1/2** e que dá para atravessar com **2/2**.
4. Leia a etiqueta e use **Próxima fase**. O destino esperado é o **Corredor de Serviço**.

O [roteiro do mapa do Depósito](VALIDACAO_3D_DEPOSITO.md) detalha a manobra e os casos de reposição.
