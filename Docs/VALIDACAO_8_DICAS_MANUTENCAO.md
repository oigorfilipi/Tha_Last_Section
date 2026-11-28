# Pistas e dicas da Manutenção

A v1.104 revisa o puzzle da terceira fase. O horário indicado pelo registro de Inês identifica qual ligação deve ser reproduzida no quadro de serviço.

A v1.123 desloca o registro para dentro do nicho. A leitura fica disponível quando a tampa para. [Tampa da Manutenção](VALIDACAO_9_TAMPA_MANUTENCAO.md)

## Do horário ao circuito

| Fonte | Informação disponível |
|---|---|
| Registro de Inês e abertura da fase | A retirada aconteceu às **22h17**. |
| Diagrama na área de consulta do Passado | Três ensaios registram horários diferentes e o par de códigos usado em cada teste. |
| Placas do quadro no Presente | A placa **Entradas** traduz os códigos do seletor **Origem**. A placa **Saídas** traduz os códigos do seletor **Destino**. |

A bancada do Passado guarda o módulo reserva. O jogador pode encontrar a peça ou o diagrama primeiro. O módulo acompanha a troca de época e é instalado no encaixe do quadro. Depois de ler o diagrama e instalar a peça, o jogador pode testar a continuidade. Um teste incorreto permite ajustar os seletores e tentar novamente.

**J** reabre o diagrama já encontrado. O HUD mostra os seletores enquanto a linha aguarda o teste e exibe **Linha ativa** depois do acerto. O registro só fica acessível quando a tampa libera a leitura. A descoberta continua levando ao **Depósito**.

## Ajuda opcional

**H** abre a dica da meta atual. Um segundo pedido indica que fonte consultar ou que ação experimentar. O terceiro orienta diretamente a operação. Na etapa do quadro, ele informa a combinação.

Use **H** ou **Revelar próxima dica** para avançar um nível. O botão também pode ser selecionado com a seta esquerda e acionado por **Enter**. **Esc** preserva a dica durante a pausa. Reabrir a ajuda do mesmo objetivo retoma seu último nível nesta tentativa.

**CasoManutencao** reúne o diagrama, a solução e seis objetivos com três dicas cada. A espera pela tampa tem uma mensagem de estado. As placas **Entradas** e **Saídas** são instâncias editáveis de **Placa de orientação**, filhas de **Quadro do circuito**.

## Verificações na Unity

- Duas partidas automatizadas resolveram a fase e chegaram ao Depósito. Uma começou pelo módulo e usou a ajuda. A outra começou pelo diagrama e deduziu a solução comparando o horário, os códigos e as placas.
- O ensaio percorreu as aproximações com a cápsula do jogador e usou os raios de interação para operar o quadro. As oito combinações incorretas foram recusadas. A rota das 22h17 passou. O quadro exigiu a instalação do módulo e a leitura do diagrama.
- O teclado virtual e o clique no botão conferiram os três níveis, a pausa, a reabertura da dica e a volta à exploração. O registro ficou oculto enquanto a tampa estava pausada. Depois da abertura, a troca de época conservou o estado do compartimento.
- Na nova visita, o módulo, o diagrama e o quadro voltaram ao estado inicial e a memória permaneceu gravada.

O reteste conferiu os textos e a visada das duas placas depois de posicioná-las à frente do friso. A Unity regravou a cena enxuta com serialização idêntica à cena testada. O indexador de busca do Editor registrou uma exceção durante o ensaio, que concluiu as duas partidas. [Quadro](Dicas_Manutencao_Quadro.png) · [Diagrama](Dicas_Manutencao_Diagrama.png) · [Cartão de ajuda](Dicas_Manutencao_Ajuda.png)

## Build Windows

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou 126.444.949 bytes. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. O Editor registrou `MANUTENCAO_DICAS_WINDOWS_OK` e a inicialização gerou `MANUTENCAO_DICAS_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra **Manutencao** e entre no Passado. Visite a bancada e a consulta em qualquer ordem. Confira a leitura do diagrama e use **J**.
2. No Presente, instale o módulo. Cruze o horário das 22h17 com as placas do quadro, selecione a origem e o destino e faça um teste incorreto antes de testar a ligação deduzida.
3. Abra **H** quando quiser ajuda. Confira a progressão dos níveis e a pausa. Ao energizar o quadro, espere a tampa liberar a folha à direita e leia o registro.
4. Abra o **Depósito** pelo resultado. Volte à Manutenção para conferir o estado inicial e a memória gravada.

A leitura no executável com teclado e mouse e a escuta do quadro seguem para conferência manual.
