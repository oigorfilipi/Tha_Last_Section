# Validação 4C · Kit Low-Poly em A Última Sessão

A v1.76 integra o kit em `Assets/TheLastSection/Scenes/UltimaSessao.unity` e encerra a aplicação visual 4C nas dez fases.

| Área | Integração | Verificação |
|---|---|---|
| Entrada | Pórtico Aurora com a placa **Sala principal** e cartaz lateral. | Vão de cerca de 3,35 m por 3,01 m e placa visível a partir da entrada. |
| Poltronas | 24 instâncias do prefab Poltrona Aurora. | Posições e volumes de colisão equivalentes aos da v1.75. Os dois corredores laterais continuam acessíveis. |
| Bancada e montagem | Rebobinadeira apoiada na bancada do rolo A. Iluminação cinza no Passado e azul no Presente. | A bancada, o alinhamento, os dois encaixes e o botão **Exibir** passaram na simulação de acesso e mira. |
| Projeção e epílogo | Câmera de exibição, quatro fotogramas, animações e os comandos de encerramento preservados. | Os cantos da imagem e do letreiro **Cine Aurora** ficam livres no enquadramento 16:9. Os depoimentos somam 23 s. |

A inspeção confirmou 70 MeshRenderers, 29 slots Toon de prefabs e as referências do efeito monocromático nas duas qualidades. A grade de 5 cm cobriu as duas épocas antes e depois da preparação. Compilaram os 95 scripts para Editor e Player. Passaram 57 ensaios de A Última Sessão, 33 do Arquivo Fechado e 53.367 asserções da campanha com APIs substitutas.

## Validação em jogo

A verificação em Play Mode ainda está pendente. O Editor em lote do ambiente registrou falha de licença em uma tentativa anterior, e a revisão automática bloqueou a continuação pelo risco de envio de identificadores a um serviço externo.

1. Entre em **A Última Sessão** pelo resultado do Arquivo Fechado, com o **rolo B** recolhido. Alterne as épocas com **E** no projetor. Confira a placa no pórtico, os dois corredores e o acesso às bancadas.
2. No Passado, use **E** para recolher o **rolo A** à direita e alinhar o projetor à esquerda. No Presente, encaixe **A** à esquerda e **B** à direita. Use **E** em **Exibir**.
3. Em 1920 × 1080, confira a imagem e o letreiro em 16:9. Os depoimentos seguem **Orlando → Marta → Inês → Helena**. Repita a troca de época em **Padrão** e **Econômica**, com e sem os efeitos opcionais.
4. No epílogo, confirme **Encerrar campanha**. No menu, confira o estado **Campanha concluída** e a memória final em **Memórias**.

O [roteiro de conclusão da campanha](VALIDACAO_2C3_ULTIMA_SESSAO.md) inclui pausa, repetição e persistência.
