<p align="center">
  <img src="Assets/Logos/Logo%20do%20Jogo.png" alt="Logo do The Last Section, de Igor Filipi" width="210">
</p>

# The Last Section

Lia volta ao Cine Aurora com um ingresso deixado por Helena, sua mãe. Um projetor permite revisitar o Passado e retornar ao Presente. Para descobrir por que o filme da última sessão foi substituído, Lia precisa vasculhar o cinema, cruzar relatos e reunir as duas partes do rolo.

**The Last Section** é um jogo 3D de investigação, exploração e quebra-cabeças em primeira pessoa, com terror psicológico. Projeto da equipe **InFyx** para **Jogos Digitais II, UNITRI**.

[Baixar a edição Windows v1.147](https://github.com/oigorfilipi/Tha_Last_Section/releases/tag/v1.147) · [GDD em PDF](Documentacao/GDD.pdf) · [Documentação Técnica em PDF](Documentacao/Documentacao_Tecnica.pdf)

![Auditório do Cine Aurora](Documentacao/Figuras/Entrega/Auditorio.png)

## Jogar

1. Baixe o ZIP para **Windows x64** e extraia todo o conteúdo.
2. Abra **The Last Section.exe** com sua pasta de dados e as bibliotecas ao lado.
3. Escolha **Novo Jogo**. Mais tarde, **Continuar** reabre o primeiro capítulo que ainda falta. **Memórias** reúne as descobertas principais e **Conquistas → Coleção** mostra os opcionais.

A edição usa teclado e mouse e interface em português. A máquina precisa de Windows x64, GPU compatível com a renderização do Player e espaço para extrair o ZIP. As opções Padrão e Econômica estão em **Configurações**. A equipe ainda não estabeleceu mínimos de CPU, GPU ou RAM por ensaio comparativo.

## Controles

| Entrada | Ação |
|---|---|
| W, A, S, D ou setas; mouse | Mover, olhar e mirar |
| Shift esquerdo; Espaço; C | Correr, pular e agachar |
| E | Interagir, conversar ou trocar de época ao mirar no projetor |
| 1 a 5; Q ou 0; F | Equipar, guardar e ligar ou desligar a lanterna |
| J e H | Consultar pistas e abrir dicas quando disponíveis |
| Enter e Esc | Confirmar, fechar uma leitura ou pausar conforme o painel |
| PgUp, PgDn e Tab | Navegar por Memórias e alternar entre Conquistas e Coleção |

## O Cine Aurora

- **Dez capítulos** com duas épocas, portas, carrinho, pistas, caixas, equipamentos de projeção e investigação por documentos.
- **Doze descobertas opcionais e 14 conquistas**. Conversas, assentos e equipamentos de cenário também podem ser encontrados na exploração.
- **Arte 3D Low-Poly**, materiais Toon e contraste temporal entre o Presente azulado e o Passado monocromático.
- **Exibição final** com os quatro depoimentos recuperados durante a campanha.

![A câmera da exibição enquadra o depoimento de Helena](Documentacao/Figuras/Entrega/Projecao-Helena.png)

## Abrir na Unity

Use **Unity 6000.6.6f1** e adicione ao Unity Hub a pasta que contém `Assets`, `Packages` e `ProjectSettings`. A cena inicial é `Assets/Scenes/Menu Principal.unity`. Em **Build Profiles**, selecione Windows x64. O projeto usa C#, URP, Timeline, Input System, uGUI e TextMeshPro. Os modelos editáveis do Blender ficam em `Arte/`.

- **Game design** — [Markdown](Documentacao/GDD.md) e [PDF](Documentacao/GDD.pdf)
- **Engenharia e estudo** — [Markdown](Documentacao/Documentacao_Tecnica.md) e [PDF](Documentacao/Documentacao_Tecnica.pdf)
- **Evidências da entrega** — [Relatório](Docs/ENTREGA_OFICIAL.md), [inventários](Documentacao/Inventarios/) e [histórico de versões](CHANGELOG.md)

## Equipe e créditos

| Integrante | Responsabilidade no projeto |
|---|---|
| Igor Filipi | Game design, level design, modelagem, animação, logo e áudio |
| Heloisa | Programação, QA e áudio |
| Isaac | Programação e QA |
| Amanda | Produção |

A equipe utilizou ferramentas de IA na geração de **100% dos conteúdos sonoros** para experimentação acadêmica. A documentação técnica identifica os arquivos e seus gatilhos e assinala os dados de ferramentas, prompts e licenças que não puderam ser recuperados.
