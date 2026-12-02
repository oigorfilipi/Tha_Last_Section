# Etapa 5 · Inventário e ferramentas

Entrega v1.88 com correção v1.88.1. O inventário acompanha a campanha nas dez fases. A barra e o equipamento da lanterna são editáveis no Inspector.

| Comando | Ação |
|---|---|
| 1 a 5 | Equipar o item do slot. Pressionar o mesmo número de novo guarda o item. Um slot vazio deixa Lia de mãos vazias. |
| Q ou 0 | Guardar a ferramenta atual. A tecla 0 funciona na fileira superior e no teclado numérico. |
| F | Ligar ou desligar o feixe quando a lanterna está equipada. |
| E | Coletar a lanterna na bancada do posto de vigia no Passado. |

O primeiro slot é reservado à lanterna. Os quatro restantes comportam ferramentas opcionais cadastradas no prefab `Jogador`. A coleta equipa o item. Se os slots de uso geral estiverem cheios, uma coleta opcional falha e a lanterna ainda cabe no primeiro slot. O roteiro de produção usa a lanterna como primeiro item.

O conteúdo é gravado ao coletar. Cada fase abre com as mãos vazias. Guardar apaga o feixe e esconde o modelo. Em uma campanha nova, a lanterna é coletada no Corredor de Serviço. Um save que já possui a ferramenta mantém a propriedade, com o slot 1 disponível do Corredor em diante. Ao revisitar Cabine, Bilheteria, Manutenção ou Depósito, o slot aparece vazio. Um registro antigo do Corredor recupera a ferramenta guardada. Confirmar **Novo Jogo** limpa o inventário junto com a campanha.

## Testes executados

- Os 100 scripts do jogo compilaram para Editor e Player com as referências da versão Unity do projeto.
- Em ensaios isolados, passaram 30 casos do inventário, 29 do Corredor, 36 da Cabine, 11 de reposição do carrinho, 12 da gaveta e 53.367 asserções da campanha. Os casos novos cobriram lotação da barra, espaço para a ferramenta obrigatória, seleção, comandos durante pausa e leitura, atualização do HUD, dados antigos, dados inválidos e reinício da campanha.
- A inspeção conferiu as sete ações do Input System, os cinco slots no prefab e as referências nas dez cenas. O feixe, o modelo em mãos e a coleta de bancada foram comparados com a versão anterior.
- Na v1.88.1, os 100 scripts compilaram com as referências da Unity. Passaram oito verificações de capítulos e saves, 32 de inventário, 29 do Corredor, 36 da Cabine e a regressão isolada da campanha. A inspeção conferiu os atalhos e a configuração do prefab nas dez cenas.

## Roteiro no Play Mode

1. Com um save que já possui a lanterna, abra **Cabine** (`CinemaPrototipo`) e inicie o Play Mode. O slot 1 deve aparecer vazio, e pressionar **1** ou **F** mantém as mãos vazias.
2. Abra `CorredorServico` e feche a abertura. Na primeira visita com um perfil novo, mude para o Passado, encontre o **Posto de vigia** e colete na bancada com **E**. Se o slot 1 já tiver a lanterna do save, use **1** para equipá-la.
3. Volte ao Presente. Aperte **1** para guardar. A lanterna e o feixe devem sumir. Use **1** para equipar e repita o teste com **Q**, **0** e **F**. **F** alterna só o feixe quando a lanterna está em mãos. Confira também que **Esc** bloqueia os atalhos enquanto o jogo está pausado.
4. Registre as três marcas, atravesse a grade e leia o registro. Na **Sala 2**, a lanterna deve aparecer no primeiro slot com as mãos vazias. Ao repetir o Corredor, confira se a bancada evita duplicação e as marcas recomeçam em **0/3**.

A v1.137 conferiu o feixe e a barra nos dois presets, além dos atalhos F, 0 e 1 no executável. A fonte da lanterna tem cinco peças editáveis, com as mesmas referências de empunhadura e feixe no prefab. [Resultados e captura](FECHAMENTO_V1_137.md)
