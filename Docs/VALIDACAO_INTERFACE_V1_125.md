# The Last Section · Interface v1.125

## Menu principal e seleção de fases

O menu apresenta a identidade do Cine Aurora à esquerda e as ações à direita. **Continuar** mostra o destino do perfil atual. **Selecionar fase** abre uma grade com as dez fases e informa o requisito de cada bloqueio. Clique ou pressione Enter para abrir a seleção. Esc ou **Voltar** fecha a grade e devolve o foco a **Selecionar fase**.

A interface continua editável em **MenuPrincipal → Menu principal** na Hierarchy. O Canvas usa referência de **1920 × 1080** e os títulos, comandos principais, destino e avisos de bloqueio usam TextMeshPro. [Cena do menu](../Assets/TheLastSection/Scenes/MenuPrincipal.unity) · [Seleção e foco](../Assets/TheLastSection/Scripts/UI/MainMenuPhases.cs)

| Menu em 720p | Seleção em 720p |
|---|---|
| ![Menu principal](Interface_Menu_720p.png) | ![Grade das dez fases](Interface_Fases_720p.png) |

## Cabine

Em **CinemaPrototipo → Interface da partida**, época, objetivo, cronômetro, coleta, comando e resultado usam TextMeshPro. O comando ganhou contorno e a faixa inferior ganhou fundo escuro. A legenda de Esc informa que a tecla abre a pausa. O atlas do Liberation Sans usa a fonte já incluída no projeto e traz os acentos do português. [Cena da Cabine](../Assets/TheLastSection/Scenes/CinemaPrototipo.unity) · [Atlas](../Assets/TheLastSection/Fonts/LiberationSans%20SDF.asset)

| Presente em 720p Econômica | Passado em 720p Econômica |
|---|---|
| ![HUD da Cabine no Presente](Interface_Cabine_Economica_720p.png) | ![HUD da Cabine no Passado](Interface_Cabine_Passado_720p.png) |

## Verificações

| Texto em 720p | v1.124 | v1.125 |
|---|---:|---:|
| Aviso de bloqueio na seleção | 13 px | 17 px |
| Objetivo na Cabine | 18 px | 23 px |
| Cronômetro na Cabine | 29 px | 36 px |

- **Resolução e qualidade.** Foram capturados menu, seleção e HUD em 1280 × 720, 1920 × 1080 e 3840 × 2160 nos modos Padrão e Econômica. Uma captura adicional registrou o HUD no Passado. A captura usou o cenário no fator de renderização da qualidade e o Canvas na resolução final, como no Overlay em jogo.
- **Navegação.** Os testes em Play Mode conferiram perfil novo, clique, Enter e Esc, avisos de bloqueio, Configurações, Memórias, troca de época e início em 03:00. Nas duas passagens automatizadas, com e sem dicas, a campanha chegou ao epílogo com 10/10 memórias.
- **Perfil concluído.** Outro processo do Editor reabriu o perfil com 10/10 memórias e conferiu o foco em **Selecionar fase**, os dez acessos disponíveis e o retorno à Administração com quadro, faixa e gaveta reiniciados.
- **Windows.** As duas compilações Windows x64 contêm 11 cenas e registraram zero erros. A versão de teste abriu com Direct3D 11 e Windows.Gaming.Input em um perfil isolado. O SHA-256 de Assembly-CSharp.dll coincide nas duas. O teste de inicialização registrou os mesmos avisos de pós-processamento de profundidade de campo e Panini da v1.124.
- **Distribuição.** O ZIP local em `Builds/TheLastSection-v1.125-Windows.zip` soma 48.488.116 bytes. Os 217 arquivos foram conferidos por SHA-256 dentro do ZIP. Extraia a pasta inteira e abra **The Last Section.exe**. O SHA-256 do ZIP é `60d94bab3f129037125c889b707c1066465a91024ff802759894ea048478cca5`.

A próxima revisão prioriza as telas de leitura, pausa e resultado e os HUDs das demais fases. A leitura, o som e os controles ao longo de um percurso manual no executável seguem pendentes. [Pendências da reestruturação](STATUS.md#quanto-falta-na-reestruturação)
