# The Last Section · Relatório da entrega v1.147

03/12/2026 · Equipe InFyx · Jogos Digitais II, UNITRI

## Preservação

O commit `a7b437a` conserva as mudanças manuais das dez fases, prefabs, arte editável e correções locais anteriores. Ele é o ponto de restauração `backup-entrega-2026-12-03`. O código e a distribuição desta edição seguem a série v1.14x do histórico. O relatório distingue execução corrente, inventário e evidência histórica.

## Verificações

| Verificação | Escopo e evidência |
|---|---|
| Configuração da Unity | Unity 6000.6.6f1; Menu Principal e dez fases em ordem na configuração Windows. |
| Auditoria de cenas | 15 cenas abertas pela Unity, das quais 11 entram na distribuição. Zero scripts e instâncias de prefab ausentes. Grupos de interface ativos nas 11 cenas de distribuição. |
| Prefabs | 265 carregados pelo Editor, 211 no fecho das cenas de distribuição. A auditoria contou 914 dependências e zero falhas bloqueantes nesse fecho. |
| Scripts e recursos | 138 scripts próprios inventariados, incluindo ferramentas do Editor; 152 modelos, 94 clipes nativos, 61 áudios, 13 imagens de pôster e 37 fontes Blender. [Inventários](../Documentacao/Inventarios/) |
| Coletáveis e conquistas | 12 segredos e 14 conquistas recatalogados pelos assets e gatilhos. O Windows da v1.141.1 conferiu os 12 segredos em ambos os presets e a persistência. Os capítulos editados têm ensaios recentes pela mira, por exemplo agulha e bilhete, proposta do Depósito, anel, ficha de cortesia, conteúdo do Arquivo e Ensaios do Aurora. [Colecionáveis](../Documentacao/Inventarios/Colecionaveis.tsv) · [Conquistas](../Documentacao/Inventarios/Conquistas.tsv) |
| Fase final e retorno | A revisão da cena atual conferiu a produção dos dois rolos, os quatro depoimentos, pausa, retomada, opção de pular, epílogo, repetição e menu com Memórias 10/10 em perfil preparado. A tela ficou enquadrada em 16:9 e 16:10. [Play Mode](VALIDACAO_7_ULTIMA_SESSAO.md#conferência-do-layout-atual) |

## Campanha contínua na edição

A regressão em **Play Mode** abriu Novo Jogo, atravessou os dez capítulos do layout atual e voltou ao menu com **Campanha concluída** e **Memórias 10/10**. O ensaio usou a física, a mira, os Animation Clips, a aplicação dos estados e os botões de avanço da própria campanha. A escolha da posição no ensaio é automatizada. A execução do Player Windows sob teste controlado confirmou inicialização e carregamento inicial. O percurso humano de uma sessão completa no executável ainda depende de playtest. Outro processo reabriu o perfil de ensaio e conferiu os dez registros, o estado concluído no menu e a décima memória ilustrada.

O percurso da Cabine conferiu a posição atual do programa, os gatilhos da chave e dos dois fragmentos, a placa e o carrinho. O Corredor conferiu a laje do labirinto, as três marcas com feixe real, a abertura da rota lateral e o registro. O teste por etapas revalidou os segredos principais situados no percurso. Os históricos e o inventário distinguem cobertura corrente e anterior.

## Ajustes no layout

- A porta da Cabine voltou a mover a folha depois de destrancar, com a referência de animação ajustada ao nome atual da peça.
- A mira do Guichê 1 da Bilheteria voltou a alcançar o canhoto. O carimbo recebeu apoio acessível.
- A Manutenção mostra as peças no Editor e preserva as épocas no jogo. As luzes, Raul e as estações passaram na revisão do percurso local.
- O Depósito alinha mapa e pistas às vagas numeradas. Sala 2 e Saguão ajustam as saídas de assento e o acesso ao refrigerador.
- Administração, Arquivo Fechado e A Última Sessão foram percorridos nas duas épocas. A Última Sessão reativa a interface necessária para a introdução receber Enter.
- Os pôsteres novos mantêm proporção usando uma textura por instância. A origem e as permissões individuais das imagens que vieram sem ficha de procedência precisam de confirmação da equipe.

## Build Windows x64

A Unity compilou as onze cenas com zero erros, dois avisos de uso de sobrecarga de API obsoleta em PlayerOptionalActions e sem Development Build nem Script Debugging. O executável PE é x64. A configuração serializada do Player registra InFyx, The Last Section e 1.147.0. O teste abriu o Player em Direct3D 11, inicializou o Input System e carregou a cena inicial sem exceção de execução no trecho observado.

Na comparação da fonte com a cópia de compilação, 2.498 dos 2.500 arquivos coincidiram byte a byte. As diferenças foram a configuração isolada de produto em ProjectSettings e o campo de prefiltragem de sombras do preset Econômica gravado automaticamente pelo preprocessador de shaders da URP. O Player final usa o nome e a versão oficiais.

A pasta pronta contém 228 arquivos e 208.182.400 bytes. O ZIP Windows tem 87.399.417 bytes. Uma comparação SHA-256 conferiu o conteúdo de cada arquivo dentro do ZIP. Os símbolos descartáveis gerados pelo Unity foram separados da distribuição. SHA-256 do ZIP:

    4712aa6a5f4f797990f8e4c17e15a8b11940e9b52f83019ef5dacd5d01086761

GDD com 17 páginas e manual com 50 páginas, sumários navegáveis e marcadores. Os dois PDFs foram reabertos e renderizados para revisão.

## Arquivos oficiais

- [GDD Markdown](../Documentacao/GDD.md) e [GDD PDF](../Documentacao/GDD.pdf).
- [Documentação Técnica Markdown](../Documentacao/Documentacao_Tecnica.md) e [Documentação Técnica PDF](../Documentacao/Documentacao_Tecnica.pdf).
- [Release no repositório oficial](https://github.com/oigorfilipi/Tha_Last_Section/releases/tag/v1.147).
- Local Windows: pasta `The Last Section` ao lado de `My project`. O executável abre com a pasta `The Last Section_Data` e as DLLs ao lado.
- O PDF de outro projeto foi usado como referência de hierarquia e apresentação. A história, o conteúdo, as tabelas e as imagens do documento entregue são do The Last Section.

## Publicação e limpeza confirmadas

A Release [v1.147](https://github.com/oigorfilipi/Tha_Last_Section/releases/tag/v1.147) recebeu cinco ativos. Os checksums informados pelo GitHub coincidiram com os arquivos locais. Os links públicos testados responderam HTTP 200. O clone da tag trouxe 2.913 arquivos e reproduziu a árvore Git da edição. A tag aponta para `989c68e`. Os commits e as tags v1.144, v1.145 e v1.146 também estão no repositório oficial.

| Item retirado | Motivo verificável | Espaço liberado |
|---|---|---:|
| `Backups/TheLastSection-Restore-v1.143-Pre-Playtest` | Cópia limpa da tag v1.143, confirmada no GitHub e coberta pelo histórico atual | 302,8 MB |
| `Logs/EntregaOficial/Restauracao-GitHub` | Clone temporário criado exclusivamente para provar a recuperação da tag | 329,7 MB |
| `Logs/EntregaOficial/Unity/Library` | Cache regenerável do Editor isolado de auditoria e compilação | 1477,0 MB |

A conferência complementar comparou o nome, o tamanho e o SHA-256 de cada arquivo entre a pasta extraída e seu ZIP. Foram removidas 29 pastas de builds antigas, que somavam 4,04 GB. Os ZIPs correspondentes permitem reproduzir essas pastas.

A verificação complementar confirmou cópias de fonte limpas para as tags v1.144 (307,3 MB), v1.145 (312,0 MB). A remoção ocorreu após confirmar os commits no GitHub e a ausência de alterações e referências locais exclusivas nas cópias.

Foram liberados **6,77 GB** no conjunto das remoções. As pastas medidas em My project somavam 15,04 GB no início e 9,72 GB após a limpeza. Os backups de fonte ficavam fora de My project. O saldo líquido também reflete os novos PDFs, ZIPs e registros adicionados na entrega.

O diretório Backups conserva 54 de 57 cópias com alterações, arquivos locais ou verificação incompleta. O commit de segurança continua recuperável.

[Inventário da limpeza](LIMPEZA_V1_147.tsv) com caminho, motivo, forma de recuperação e tamanho de cada remoção.

## Evidências pendentes de participação humana

1. Extraia o ZIP inteiro e abra o executável no equipamento da apresentação. Teste Novo Jogo e a Cabine com teclado e mouse. Confirme o volume inicial e altere Música, Ambiência e Efeitos separadamente.
2. Ouça um ciclo completo de ambiência e alterne as duas épocas. Compare a escuta com caixas e fones. A comprovação de que o som toca não mede a qualidade percebida.
3. Na Sala 2 e em A Última Sessão, compare a legibilidade das legendas e o contraste no projetor usado na apresentação. Percorra a Cabine sem dica externa e observe onde a orientação depende de assistência do apresentador.
4. A equipe declarou o uso de IA em todo o áudio como experimento acadêmico. Atribuições de modelo, prompts e licenças que não constam dos arquivos precisam de confirmação de quem realizou a geração. [Inventário de áudio](../Documentacao/Inventarios/Audio.tsv)
