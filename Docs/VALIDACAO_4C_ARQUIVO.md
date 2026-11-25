# Validação 4C · Kit Low-Poly no Arquivo Fechado

A v1.75 integra o kit em `Assets/TheLastSection/Scenes/ArquivoFechado.unity`.

| Área | Integração | Verificação |
|---|---|---|
| Entrada | Pórtico entre o projetor e as estantes, com cartaz e poltrona à direita. | Vão de cerca de 2,75 m de altura. O centro e os desvios laterais continuam acessíveis. |
| Catálogo no Passado | Rebobinadeira apoiada no tampo atrás da ficha de Helena. | A ficha e a placa ficam visíveis a partir da faixa de consulta. |
| Estantes e leitor | Materiais Toon e focos de luz por época. | Os números e os símbolos geométricos dos porta-rolos permanecem vinculados às suas posições e estados. |
| Compartimento | Leitura e coleta mantidas sob o evento `RevealContents`. | Quatro posições na faixa permitem mirar no rolo B no quadro de revelação e no fim da abertura. |

A simulação em grade de 5 cm comparou Passado, Presente com a tampa fechada, momento de revelação e fim da abertura. A inspeção conferiu 106 MeshRenderers, 83 slots Toon de prefabs, 13 placas e a configuração do efeito preto e branco nos dois renderers. Compilaram os 95 scripts para Editor e Player. Passaram 33 ensaios do Arquivo Fechado, 26 da Administração e 53.367 asserções da campanha com APIs substitutas.

## Validação em jogo

O Play Mode segue pendente. A sessão anterior registrou erro de licenciamento e a revisão automática bloqueou a continuação do Unity em lote pelo risco de envio de identificadores a um serviço externo.

1. Entre em **Arquivo Fechado** pelo seletor ou pelo resultado da Administração. Passe pelo pórtico e verifique o acesso aos corredores das estantes.
2. Use **E** no projetor e confira o Passado em preto e branco. Siga até o **Catálogo**, leia a ficha de Helena com **E** e consulte o diário com **J**. Confirme que consegue distinguir os três símbolos pelas formas.
3. Troque as posições para **Triângulo → Círculo → Barra**. Volte ao Presente e use **E** no **Leitor**. A tampa deve liberar o rolo, a faixa e a placa **Rolo B**.
4. Pela faixa à direita, mire na lata e use **E**. Confira se **Próxima fase** abre **A Última Sessão**. Repita a leitura nas qualidades **Padrão** e **Econômica**, com e sem os efeitos opcionais.

O [roteiro do mapa](VALIDACAO_3I_ARQUIVO.md) inclui cancelamento de seleção, pausa e repetição.

A ampliação da v1.100 e o ensaio nativo da coleta e da progressão estão no [roteiro atual do Arquivo Fechado](VALIDACAO_7_ARQUIVO.md).
