# The Last Section · Reorganização e entrega V2 v1.143

A configuração jogável usada no PC foi registrada separadamente na v1.142, com as onze cenas, a identidade visual, o perfil Windows e os ajustes locais de renderização. A v1.143 organiza a abertura no Unity e a documentação da apresentação.

## Inventário conferido

| Item | Total |
|---|---:|
| Arquivos de projeto em Assets, Arte, Packages e ProjectSettings | 2.031 |
| GUIDs Unity em arquivos .meta | 1.036 |
| Cenas abertas no Editor | 15 |
| Cenas da build | 11 |
| Objetos registrados na Hierarchy | 12.005 |
| Prefabs nativos examinados | 155 |
| Scripts C# indexados | 136 |
| Clipes .anim, controllers e modelagens .blend | 94, 40 e 29 |

O Unity carregou as 15 cenas e os 155 prefabs sem componentes de script ausentes. Foram comparados os arquivos de cada transferência por SHA-256. A varredura de referências encontrou quatro IDs de parâmetros internos em Mixagem.mixer, identificados pelos nomes MasterVolume, MusicVolume, EffectsVolume e AmbienceVolume. Eles pertencem ao mixer. As referências externas continuaram resolvidas pelos GUIDs do projeto e dos pacotes.

## Organização e nomes

- `Assets/TheLastSection` foi distribuído pelas pastas nativas de tipo em `Assets`. O projeto preserva todos os arquivos de conteúdo e os GUIDs dos assets móveis. O [mapa de migração](../Documentacao/Inventarios/Migracao.tsv) liga cada caminho anterior ao destino.
- As cenas jogáveis usam os nomes mostrados no menu. Os perfis e o código de navegação apontam para os nomes novos. Os clipes ambientais usam o nome do próprio capítulo. Os nomes da ficha e das demais chaves de perfil conservam seus IDs.
- As raízes das cenas jogáveis se agrupam por cenário e épocas, gameplay, apresentação, interface e exploração opcional. Os GameObjects mantiveram suas transformações mundiais durante a movimentação. As quatro cenas de prova constam na área de protótipos. [Inventário da Hierarchy](../Documentacao/Inventarios/Hierarquias.tsv)
- O sprite criado por Igor foi colocado no Canvas do Menu Principal, no topo do README e na capa do GDD. A versão usada como ícone de aplicativo conserva suas configurações.
- A pasta de trabalho continua em `My project`. Há 54 cópias de recuperação em `Backups`, com os caminhos e os commits enumerados em `Indice.csv`. O último ponto de retorno antes da reorganização é `TheLastSection-Restore-v1.141.1-Pre-Organizacao`.

![Menu principal com a logo do jogo](Organizacao-v143-Menu.png)

## Documentos da apresentação

- [GDD completo](../Documentacao/GDD.md) · [PDF](../Documentacao/GDD%20-%20The%20Last%20Section.pdf)
- [Guia técnico](../Documentacao/Tecnica.md) · [Word](../Documentacao/Documento%20T%C3%A9cnico%20-%20The%20Last%20Section.docx)

O documento técnico liga as 20 verificações do guia UNITRI a ações observáveis, arquivos e componentes do Inspector. O apêndice de código dá a localização e as entradas para leitura de cada script. O apêndice histórico enumera os commits até a base v1.142. O GDD descreve o jogo, as decisões, os percursos, as regras da campanha e a origem dos recursos.


## Execução confirmada

As duas builds Windows x64 compilaram as onze cenas com zero erros. Duas rotas em Play Mode chegaram a 10/10 memórias nos presets Padrão sem dicas e Econômica com dicas. Outro processo restaurou o perfil completo. O ensaio Windows confirmou Novo Jogo, a abertura, a derrota, o reinício, a vitória e a passagem à Bilheteria. Também confirmou o perfil reaberto, teclado, mouse, pausa e cancelamento da saída. As doze descobertas e as interações opcionais passaram nos dois presets no Windows. O perfil reaberto conservou a Coleção após Novo Jogo. O menu de ensaio exibiu a logo e liberou as dez fases. Os testes instrumentados usam componentes reais do jogo e colocam Lia entre estações. O ensaio presencial com jogadores e o equipamento da sala continua registrado em [Quanto falta](STATUS.md#quanto-falta-na-reestruturação).

Os downloads públicos da versão ficam na [release v1.143](https://github.com/oigorfilipi/Tha_Last_Section/releases/tag/v1.143).
