# The Last Section · Lote de abertura e apresentação v1.129

## Menu e confirmação

**Novo Jogo** apresenta uma mensagem para o perfil sem progresso. Quando há uma campanha salva, o aviso informa que memórias, desbloqueios e itens da campanha serão apagados. **Cancelar** recebe a seleção inicial. Enter confirma a ação que está em foco, e Esc retorna a **Novo Jogo**. No menu principal, as setas percorrem os comandos e a seleção inicial corresponde ao estado do perfil.

| Perfil novo | Campanha salva |
|---|---|
| ![Iniciar em perfil novo](Interface_Novo_Jogo_Perfil_Novo.png) | ![Confirmação com campanha salva](Interface_Novo_Jogo.png) |

## Abertura no Cine Aurora

Ao confirmar **Novo Jogo**, um plano de **4,6 s** percorre a entrada da Cabine no Presente e apresenta o projetor. Os keyframes da câmera ficam em **PlanoEntradaCabine**. Enter ou **Pular** abre a leitura do ingresso. Esc pausa o plano e a ação **Continuar** do menu de pausa retoma o movimento. Tanto ao assistir quanto ao pular, o ingresso abre com **03:00**, **0/2 fragmentos** e foco em **Continuar**. [Clipe editável](../Assets/TheLastSection/Animations/PlanoEntradaCabine.anim)

| Entrada | Aproximação do projetor |
|---|---|
| ![Entrada do Cine Aurora](Abertura_Cabine_Entrada.png) | ![Plano do projetor](Abertura_Cabine_Projetor.png) |

## Verificações

- **Menu e fluxo.** O teste percorreu o menu com as setas, confirmou a seleção inicial em Cancelar e comparou o progresso antes e depois de sair da confirmação. Também testou assistir, pular, pausar e sair do plano, além de Continuar e a nova tentativa da Cabine.
- **Campanha.** Duas passagens automatizadas chegaram ao epílogo com **10/10 memórias**. Outro processo reabriu o perfil e conferiu os acessos e as preferências.
- **Imagem.** Foram verificadas **24 capturas** em 720p, 1080p e 4K, em Padrão e Econômica. As capturas incluem as duas confirmações e dois momentos do plano. O ensaio conferiu a pausa do Animator e do áudio.
- **Recuperação.** Uma cópia isolada do backup da v1.80 abriu as onze cenas no Unity 6000.6.6f1. A versão jogável nessa cópia é a 1.76.1. [Registro de recuperação](BACKUP_E_RECUPERACAO.md#verificações)
- **Windows.** As compilações de teste e de distribuição incluíram 11 cenas com zero erros. A versão de teste iniciou em Direct3D 11. Os 217 arquivos de `Builds/TheLastSection-v1.129-Windows.zip` foram conferidos por SHA-256. O SHA-256 do ZIP é `18afba57906b967b68823cce3b6efd1c06e9e95dfd2ec63e4ccefdd593df001c`.

## Roteiro curto de apresentação

1. Abra **The Last Section.exe**. No perfil reservado à apresentação, mostre **Novo Jogo**, o plano de entrada e o ingresso. Use Enter para demonstrar o atalho. Em seguida, use **E** no projetor para mostrar a troca de época.
2. Na Cabine, mostre o programa e a relação entre a placa, o carrinho e a grade. Mostre **Continuar** e **Memórias** depois de concluir a fase.
3. Com a fase final já disponível em um perfil concluído, abra **Selecionar fase → A Última Sessão**. Mostre os rolos, a projeção e as legendas, a pausa durante a exibição e o epílogo. Retorne ao acervo para mostrar o último registro.

O percurso manual completo, a escuta e os atalhos com o cursor travado seguem para o ensaio no executável. [Percentuais e pendências](STATUS.md#quanto-falta-na-reestruturação)
