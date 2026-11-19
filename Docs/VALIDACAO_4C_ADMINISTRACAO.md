# Validação 4C · Kit Low-Poly na Administração

A v1.74 integra o kit em `Assets/TheLastSection/Scenes/Administracao.unity`.

| Área | Integração | Verificação |
|---|---|---|
| Cronologia | Pórtico no Presente, atrás do quadro. | Cerca de 2,75 m de altura livre. A simulação confirmou a passagem e a mira ao quadro. |
| Escritório no Passado | Rebobinadeira apoiada no tampo. | O modelo ficou sobre a mesa e fora da mira à ordem de recolhimento. |
| Lateral direita | Cartaz e poltrona presentes nas duas épocas. | A simulação comparou a circulação com a v1.73 e manteve o acesso às estações. |
| Armário de protocolos | Gaveta com os keyframes e a condição de revelação existentes. | Cinco linhas de mira na faixa de leitura atingem a folha após a abertura. |
| Contraste temporal | Presente azulado, Passado monocromático e materiais Toon compartilhados. | Conferidos 112 MeshRenderers da cena, 28 slots de prefabs, as ligações da câmera e as referências do efeito nas duas qualidades. |

A navegação em grade de 5 cm comparou o Passado inicial, o Presente inicial e o Presente com a cópia revelada. Os 95 scripts compilaram com referências da Unity para Player e Editor. Passaram 26 ensaios isolados da Administração, 29 do Saguão e 53.367 asserções de regressão da campanha com APIs substitutas.

## Validação no Editor

O Editor em modo de lote registrou um erro de licenciamento em uma cópia do projeto. A revisão automática bloqueou a continuação pelo risco de envio de identificadores da máquina, do projeto ou da licença a um serviço externo. A aparência, os controles, a animação e o avanço em jogo seguem para conferência no Editor.

1. Abra **Administração** pelo seletor, se já estiver liberada, ou avance a partir do Saguão. Confira o pórtico da cronologia, a poltrona e o cartaz. O percurso até as mesas e o armário deve estar livre.
2. No **Presente**, use **E** para ler o controle da rede à esquerda e o relatório de encerramento à direita. Use **E** no projetor para ir ao **Passado**. Leia a ordem de recolhimento no escritório, perto da rebobinadeira. Confira os documentos com **J**.
3. Volte ao Presente e use o quadro. Escolha **Ordem de recolhimento → Controle da rede → Relatório de encerramento**. Aproxime-se pela faixa do armário direito. A cópia só deve aparecer após a abertura, e **E** deve permitir a leitura quando você mirar na folha acima da gaveta.
4. Confirme que o resultado destaca **Próxima fase** e abre **Arquivo Fechado**. Repita a leitura das pistas e a alternância em **Padrão** e **Econômica**, com os efeitos opcionais ligados e desligados.

O [roteiro do mapa](VALIDACAO_3H_ADMINISTRACAO.md) detalha a aproximação à gaveta.
