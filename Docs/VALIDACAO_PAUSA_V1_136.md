# The Last Section · Confirmação de saída v1.136

## Voltar ao menu durante a pausa

**Esc → Voltar ao menu principal** abre um cartão que explica como a campanha será retomada. O primeiro foco é **Cancelar**. Enter confirma a ação em foco, e Esc fecha o cartão e devolve o foco a **Voltar ao menu principal**. A confirmação preserva memórias e fases já concluídas. **Continuar** no menu principal retoma do começo da primeira fase incompleta.

O cartão pertence ao prefab **Menu de pausa**, usado pelas dez fases. O Inspector permite editar o título, o aviso e os botões. O controle de pausa continua cuidando do relógio, do áudio, do cursor e do foco anterior. [Prefab](../Assets/TheLastSection/Prefabs/Menu%20de%20pausa.prefab) · [Controle de pausa](../Assets/TheLastSection/Scripts/UI/PauseMenu.cs)

![Confirmação de saída durante a pausa, com Cancelar em foco](Pausa_Voltar_Menu.png)

## Conferência na apresentação

1. No plano de entrada da Cabine, pressione Esc, abra a confirmação e cancele com Enter. Pressione Esc novamente para retomar. Ao pular a abertura, confira o ingresso na tela.
2. Com o ingresso fechado, caminhe, mire e use E no projetor duas vezes. Confira a trilha, a ambiência das duas épocas e o som da troca de rolo no volume da sala.
3. Abra o aviso de saída durante uma leitura. Volte ao menu e use **Continuar**. A Cabine deve começar com **03:00** e **0/2**.

[Roteiro completo da apresentação](VALIDACAO_APRESENTACAO_V1_135.md) · [Status e percentuais](STATUS.md#quanto-falta-na-reestruturação)


## Testes no Windows

- **Entrada e foco.** Eventos de teclado e mouse gerados no Input System passaram pelas ações do jogo. Setas e Enter abriram a confirmação e cancelaram com o foco correto. Esc fechou o cartão e, ao ser pressionado novamente, retomou o plano. Enter pulou o plano mantendo o ingresso aberto. Outro Enter fechou o ingresso. W deslocou a cápsula e o movimento do mouse girou a mira.
- **Saída e retomada.** Confirmar durante a leitura da Cabine normalizou o tempo, o áudio e o cursor. **Continuar** abriu a Cabine em **03:00 e 0/2**, com a pista da tentativa anterior por ler. Em outro processo, depois de concluir a Cabine, abandonar a Bilheteria conservou a primeira memória e reiniciou a pista parcial da Bilheteria.
- **Regressão.** A Cabine voltou a passar por derrota, reposição do carrinho, vitória e avanço à Bilheteria. O perfil de ensaio confirmou os dez capítulos liberados.
- **Interface.** O botão em foco e os textos foram conferidos em janelas de **1280 × 720** e **1920 × 1080**. O prefab compartilhado manteve as referências de cena. O teste de interação foi executado na Cabine e na Bilheteria.

### Áudio da Cabine

O canal 0 da saída do listener foi amostrada em blocos de 1.024 valores. As faixas foram isoladas pelos controles do mixer. O teste observou o progresso das fontes, a pausa na mesma posição da trilha e a retomada. Os valores abaixo são picos absolutos normalizados nos blocos coletados.

| Condição | Pico |
|---|---:|
| Trilha Sala Vazia | 0,116605 |
| Durante a pausa | 0,000000 |
| Trilha após retomar | 0,096934 |
| Ambiência do Presente | 0,049615 |
| Ambiência do Passado | 0,048413 |
| Troca de rolo | 0,187818 |

A mesma ação iniciou o efeito nas duas trocas de época. Ao fim da transição, os ganhos das ambiências correspondiam à época ativa. A conferência dos alto-falantes, do equilíbrio da mixagem e da resposta dos periféricos físicos fica no ensaio presencial.

Os dois executáveis foram compilados no Unity 6000.6.6f1 com 11 cenas e zero erros. O teste usa o executável de ensaio e as opções `-tls-v2-pausa`, `-tls-v2-cabine` e `-tls-v2-reabertura`, nessa ordem. O primeiro e o segundo reiniciam a campanha do perfil isolado. Use `-logFile` para guardar os marcadores `PAUSA136_`.


## Pacotes locais

| Pacote em Builds | Como abrir | Arquivos | SHA-256 |
|---|---|---:|---|
| `TheLastSection-v1.136-Windows.zip` | Extraia e abra **The Last Section.exe**. | 225 | `45a51d41989593cf363ada827d1c5b79b589ddc3b76b94d2f3bc2864dcb0f0cb` |
| `TheLastSection-v1.136-Ensaio-Windows.zip` | Extraia e abra **Abrir ensaio.cmd**. | 226 | `9d8a6eaced2b88b85b4b96731ab7534334fa92c5d965895bc72574a932fdcb47` |

Os arquivos dos ZIPs foram conferidos por hash contra os executáveis compilados. O executável da pasta final de ensaio iniciou com os argumentos do atalho e manteve o menu aberto. A compilação usou as três edições gráficas locais registradas na cópia de segurança. [Recuperação](BACKUP_E_RECUPERACAO.md#cópia-anterior-à-confirmação-de-saída-v1136)
