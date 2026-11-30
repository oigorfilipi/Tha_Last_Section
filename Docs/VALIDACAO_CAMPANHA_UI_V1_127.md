# The Last Section · Interface da campanha v1.127

## HUDs, documentos e resultados

A Bilheteria, a Manutenção, o Depósito, o Corredor de Serviço, a Sala 2, o Saguão, a Administração, o Arquivo Fechado e A Última Sessão usam TextMeshPro nos HUDs, cartões e ações de resultado. A migração abrange **146 textos e 72 campos serializados**. Os textos são editáveis na Hierarchy e usam o atlas Liberation Sans SDF já aplicado na Cabine.

Os objetivos se ajustam ao espaço do HUD, e o comando de interação reutiliza o contorno da Cabine. Os cartões preservam quebras, parágrafos e estilos. A revisão inclui a comparação de fontes e a fala de Marta no Saguão, a cronologia da Administração e as legendas de A Última Sessão. Os Canvases usam referência de 1280 × 720 com **Expand** e **Pixel Perfect**. As placas e os leitores físicos usam os componentes de seus objetos no cenário. Cinco fases passaram a mostrar **Esc Pausar** na faixa de controles.

| HUD da Bilheteria | Leitura no Corredor de Serviço |
|---|---|
| ![HUD da Bilheteria](Interface_Campanha_Bilheteria.png) | ![Leitura no Corredor de Serviço](Interface_Campanha_Corredor.png) |

| Resultado da Sala 2 | Epílogo |
|---|---|
| ![Resultado da Sala 2](Interface_Campanha_Sala2.png) | ![Epílogo](Interface_Campanha_Epilogo.png) |

[Ver a exibição com legendas em 720p Econômica](Interface_Campanha_Exibicao.png)

## Verificações

- **Visual.** As 64 capturas cobriram os HUDs, as leituras, os resultados e a exibição do filme. Todos os 28 estados foram registrados em 720p nos modos Padrão e Econômica, incluindo o resultado com o depoimento de Marta. Os resultados da Sala 2 e de A Última Sessão também foram renderizados em 1080p e 4K. Os textos ativos foram medidos com o conteúdo dos puzzles no lugar.
- **Campanha.** As passagens com e sem dicas chegaram ao epílogo com 10/10 memórias. A reabertura em outro processo conferiu as dez memórias e os acessos da seleção de fases.
- **Windows.** As duas compilações Windows x64 incluíram 11 cenas sem erros. A versão de teste abriu em Direct3D 11 e inicializou Windows.Gaming.Input em perfil isolado. Os 217 arquivos do pacote local em `Builds/TheLastSection-v1.127-Windows.zip` foram conferidos por SHA-256. O SHA-256 do ZIP é `17562e349dd23761cd8d47c505afa11ec3fcb55d55e57ecd828ba4f27a2ede5b`. O teste de inicialização repetiu os avisos de pós-processamento da v1.126.

A conferência manual da campanha no executável segue pendente. A próxima revisão prioriza Configurações, Memórias, Créditos e transições. [Percentuais e pendências](STATUS.md#quanto-falta-na-reestruturação)
