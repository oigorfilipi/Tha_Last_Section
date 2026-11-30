# The Last Section · Leitura, pausa e resultado v1.126

## Leitura e resultado da Cabine

O cartão de leitura tem texto de 24 px na referência de 1280 × 720, quebra de linha e mais espaço entre parágrafos. A apresentação de Helena, o programa, a ficha de ocorrência e as dicas usam o mesmo cartão. Ao abrir, o teclado foca **Continuar**. Durante uma dica, **H** ou a ação **Próxima dica [H]** revela o próximo nível, e Enter aciona o botão em foco.

Na vitória, o quadro apresenta a memória recuperada e foca **Ir à Bilheteria**. Na derrota, mostra a contagem de fragmentos e foca **Tentar novamente**. A fileira centraliza as ações disponíveis em cada resultado. O botão compartilhado **Próxima fase** usa o mesmo atlas nas demais instâncias. [Cena editável da Cabine](../Assets/TheLastSection/Scenes/CinemaPrototipo.unity)

| Abertura da leitura | Pausa da campanha |
|---|---|
| ![Leitura da abertura](Interface_Leitura_Cabine.png) | ![Tela de pausa](Interface_Pausa_Campanha.png) |

| Vitória | Derrota |
|---|---|
| ![Resultado de vitória](Interface_Vitoria_Cabine.png) | ![Resultado de derrota](Interface_Derrota_Cabine.png) |

## Pausa das dez fases

O prefab **Menu de pausa** aplica o cartão, os três comandos e a fonte SDF às dez cenas. **Esc** abre a pausa e seleciona **Continuar**. **Configurações** fica disponível durante a pausa. Ao voltar das configurações, o foco retorna a esse botão. Ao retomar, voltam o cursor e a seleção que estavam ativos antes da pausa. Nesse estado, a leitura mantém o documento e o relógio congelados. [Prefab da pausa](../Assets/TheLastSection/Prefabs/Menu%20de%20pausa.prefab)

## Verificações

- **Resolução e qualidade.** Foram conferidas 42 capturas de abertura, programa, ficha, dica, pausa, vitória e derrota em 720p, 1080p e 4K, nos modos Padrão e Econômica. A rotina conferiu a área de cada texto e as margens das ações do resultado.
- **Controles.** Esc e Enter passaram na pausa das dez fases. Na Cabine, os testes cobriram Configurações dentro da pausa, retorno à mesma leitura, seleção da dica pelas setas, retomada do cronômetro, nova tentativa em 03:00 e 0/2 e avanço à Bilheteria.
- **Campanha.** As duas passagens automatizadas, com e sem dicas, chegaram ao epílogo e a Memórias 10/10. A reabertura em outro processo conferiu dez memórias e dez fases liberadas.
- **Windows.** As duas compilações Windows x64 incluíram 11 cenas sem erros. A edição de teste abriu em Direct3D 11 e inicializou Windows.Gaming.Input em perfil isolado. O ZIP local em `Builds/TheLastSection-v1.126-Windows.zip` contém 217 arquivos conferidos por SHA-256. Extraia a pasta e abra **The Last Section.exe**. O SHA-256 do ZIP é `070b0aeba3d96ed0a4d2ceb284791007636eb3aa1d4b9766778f9a99b2f87dd0`. Os avisos de pós-processamento no teste de inicialização coincidem com os da v1.125.

A próxima revisão estende a tipografia e os testes de leitura aos HUDs das demais fases. A conferência manual de áudio, leitura e controles no executável segue pendente. [Percentuais e pendências](STATUS.md#quanto-falta-na-reestruturação)
