# The Last Section · Telas, inventário e transições v1.128

## Configurações

O prefab **Configuracoes** usa duas colunas. A esquerda reúne resolução, modo de exibição, qualidade e pós-processamento. A direita reúne os três volumes. As setas percorrem o vídeo, entram na coluna de áudio e ajustam o volume com o slider selecionado. **Aplicar** grava as alterações. **Esc** retorna ao menu ou à pausa com o foco no botão de origem.

| Menu principal | Dentro da pausa |
|---|---|
| ![Configurações no menu](Interface_Configuracoes.png) | ![Configurações na pausa](Interface_Configuracoes_Pausa.png) |

## Memórias e Créditos

Memórias usa um cartão mais largo, com o título de cada registro em negrito. As páginas com fotograma têm espaço para a imagem e a legenda. **PgUp** e **PgDn** trocam de página, e **Esc** devolve o foco a **Memórias**. Créditos apresenta os quatro nomes e suas funções em colunas.

| Memória com fotograma | Créditos |
|---|---|
| ![Fotograma no acervo](Interface_Memorias.png) | ![Créditos do jogo](Interface_Creditos.png) |

## Troca de época e inventário

O prefab **Transição de época** usa TextMeshPro no título do aviso. O Animator e o Canvas Group conduzem a entrada, a permanência e a saída. O prefab **InventarioHUD** usa o mesmo atlas nos cinco slots e no atalho de guardar. Os rótulos ajustam o tamanho ao espaço de cada item.

| Aviso no Passado | Lanterna no primeiro slot |
|---|---|
| ![Troca para o Passado](Interface_Transicao_Passado.png) | ![Inventário com lanterna](Interface_Inventario.png) |

## Verificações

- **Legibilidade.** Foram conferidas 54 capturas de painéis em 720p, 1080p e 4K, nas qualidades Padrão e Econômica. O acervo vazio também foi conferido em uma execução com perfil novo. A revisão migrou 43 textos e acrescentou os dois cabeçalhos de Configurações.
- **Navegação e preferências.** Foram testados o foco, as setas, os sliders, a saída com alterações pendentes e a aplicação por Enter. Outro processo reabriu o perfil e conferiu resolução, janela, qualidade, pós-processamento e os três volumes. No Editor, a resolução e o modo são registrados no perfil. A mudança física da janela segue para conferência no executável.
- **Campanha.** As duas passagens automatizadas alcançaram Memórias 10/10. O teste percorreu as dez páginas com PgUp e PgDn, conferiu as duas ilustrações, verificou a pausa durante o aviso de época e conferiu o preenchimento e o realce dos slots. As ações de Q e 1 foram conferidas no mapa de controles. A resposta com o cursor travado segue para teste manual no executável.
- **Windows.** As duas compilações incluíram 11 cenas sem erros. O executável de teste iniciou em Direct3D 11 no perfil isolado. Os 217 arquivos do pacote local em `Builds/TheLastSection-v1.128-Windows.zip` foram conferidos por SHA-256. O SHA-256 do ZIP é `f5d7ab4075dc8b198f18ba936fc1d680e8041749881ce2b2937fdd8b29a7b1e1`. O teste de inicialização registrou os avisos de pós-processamento já observados na v1.127.

O teste manual da campanha no executável segue pendente. A próxima revisão prioriza a confirmação de Novo Jogo e a navegação final do menu. [Percentuais e pendências](STATUS.md#quanto-falta-na-reestruturação)
