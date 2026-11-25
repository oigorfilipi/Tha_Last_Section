# Validação da campanha 2C.3 · A Última Sessão

## Resultado na v1.53

Depois dos quatro depoimentos, o epílogo abria sem um botão selecionado. Agora **Encerrar campanha** recebe foco visível. **←** seleciona **Jogar novamente**, **→** volta para **Encerrar campanha** e **Enter** confirma. O mouse continua disponível. Pausar respeita a seleção do menu de pausa.

| Verificação | Resultado |
|---|---|
| Compilação | 93 scripts compilados nas configurações Player e Editor com as referências instaladas da Unity. |
| Lógica de A Última Sessão | 57 verificações isoladas passaram. Cobriram anotação, requisitos dos rolos, montagem, alinhamento, câmera, legendas, quatro pausas, gravação, foco, memória final, menu e repetição. |
| Regressão | Passaram os testes isolados das nove fases anteriores e das 1.024 combinações de progresso da campanha. |
| Cena e recursos | 569 objetos serializados lidos. Conferidos os cinco pontos de interação por época, as câmeras, o obturador, a animação de opacidade, quatro PNGs com as legendas e durações de 5,5 s, 5,5 s, 6 s e 6 s, além dos botões do epílogo e da ordem de build. |
| Unity 6000.6.6f1 | Play Mode pendente. Na tentativa anterior, o licenciamento impediu o teste e a revisão automática bloqueou a consulta final ao processo pelo risco de envio de metadados à telemetria. Nesta revisão, os testes usaram compilação, inspeção da cena e APIs substitutas. |

## Validação em jogo

Abra **MenuPrincipal** na Unity 6000.6.6f1. Entre em **A Última Sessão** pelo resultado do Arquivo Fechado, depois de pegar o rolo B. Para confirmar a primeira gravação, use um save de teste com as nove primeiras fases completas e o final ainda pendente.

| Caso | Como testar e o que esperar |
|---|---|
| Preparação | Use **J** para ler a anotação de Helena. No Presente, mire no botão central e confirme que não inicia. Vá ao Passado, pegue o rolo A na bancada à direita e acione o painel de alinhamento à esquerda. Confirme o indicador antes e depois da troca de época. |
| Montagem | No Presente, tente montar B primeiro. O encaixe deve pedir A. Instale **A** à esquerda e **B** à direita. O HUD deve indicar dois rolos montados. |
| Projeção e pausa | Pressione **E** no botão central. A câmera da exibição mostra Orlando, Marta, Inês e Helena, nessa ordem. Nova interação com o botão não reinicia a sessão. Em cada depoimento, teste **Esc** e retome. A pausa deve manter o mesmo fotograma e a legenda. |
| Epílogo e retorno | Ao final, **Encerrar campanha** deve aparecer em destaque. Use **←** para selecionar **Jogar novamente** e **→** para voltar. Pressione **Enter**. No menu, **Continuar** fica desativado com o aviso **Campanha concluída**. |
| Persistência e repetição | Abra **Memórias → 10/10** e confira a imagem de Helena. Feche e reabra o jogo para checar a persistência. Em outra tentativa, escolha **Jogar novamente** e confirme que o alinhamento e a montagem reiniciam. A memória já gravada continua disponível. |

A próxima frente prevista no roteiro é **2D · Integridade gráfica da base**, após autorização. A validação em jogo das dez fases permanece registrada nos roteiros de 2C.3.

A ampliação da v1.101, o ensaio nativo da projeção e a confirmação de Memórias 10/10 estão no [roteiro atual de A Última Sessão](VALIDACAO_7_ULTIMA_SESSAO.md).
