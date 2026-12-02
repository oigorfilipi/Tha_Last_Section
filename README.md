<p align="center">
  <img src="Assets/Logos/Logo%20do%20Jogo.png" alt="Logo do jogo The Last Section" width="220">
</p>

# The Last Section

**The Last Section** é um jogo 3D de exploração e quebra-cabeças em primeira pessoa. Lia volta ao Cine Aurora com um ingresso deixado pela mãe. Um projetor alterna os lugares entre Passado e Presente. Use os caminhos, objetos e documentos de cada época para recuperar as dez memórias e descobrir por que o filme da última sessão foi substituído.

Projeto de **Jogos Digitais II da UNITRI**, desenvolvido pela equipe **InFyx** em Unity.

## Começar uma partida

1. Escolha **Novo Jogo** e confirme. A tomada de entrada leva ao ingresso de Helena.
2. Explore a Cabine. Mire no projetor e pressione **E** para trocar de época quando houver espaço na outra versão da sala.
3. Recupere a chave e os fragmentos. Use o carrinho na placa para abrir a grade e iniciar os três minutos da Cabine.
4. Cruze o programa com os símbolos do painel, restaure a projeção e encontre a saída. A vitória registra a memória e abre a Bilheteria.
5. Use **Continuar** para retomar o primeiro capítulo pendente. **Memórias** reúne as descobertas da campanha e **Conquistas → Coleção** registra itens opcionais.

## Controles

| Entrada | Ação |
| --- | --- |
| **W, A, S, D** ou setas | Mover |
| **Mouse** | Olhar e mirar |
| **Shift esquerdo** | Correr |
| **Espaço** | Pular |
| **C** | Agachar |
| **E** | Interagir, trocar a época, avançar leitura opcional ou levantar |
| **1 a 5**, **Q/0**, **F** | Equipar, guardar e ligar/desligar a lanterna |
| **J / H** | Consultar a pista / abrir dicas, quando disponíveis |
| **Enter / Esc** | Confirmar, passar a leitura ou pausar e voltar |
| **PgUp / PgDn / Tab** | Navegar nos arquivos e alternar Conquistas/Coleção |

## Sistemas do jogo

- **Duas épocas.** Os acessos, documentos e recursos mudam com a sala. O projetor verifica se Lia cabe na época de destino.
- **Física e puzzles.** Empurre carrinho e caixas, use placas e símbolos, acompanhe a lanterna e combine as fontes da investigação.
- **Campanha.** Dez capítulos com memórias, retomada pelo menu e epílogo. A Cabine tem vitória, derrota e reinício.
- **Exploração opcional.** Converse no Passado, examine objetos, use assentos e reúna as seis relíquias, três notas e três referências da Coleção. Há 14 conquistas.
- **Perfil.** Novo Jogo reinicia campanha e inventário. Coleção, conquistas e preferências permanecem.

## Abrir no Unity ou no Windows

Use **Unity 6000.6.6f1** e abra a pasta que contém `Assets`, `Packages` e `ProjectSettings`. A cena de entrada é `Assets/Scenes/Menu Principal.unity`. Em **Build Profiles**, escolha **Windows x64**. A lista tem o menu e as dez fases.

Para a versão empacotada, extraia o ZIP completo e abra **The Last Section.exe**. A pasta de dados e as bibliotecas ficam ao lado do executável. [Releases no GitHub](https://github.com/oigorfilipi/Tha_Last_Section/releases)

## Organização

| Pasta | Conteúdo |
| --- | --- |
| `Assets/Scenes/` | Menu, campanha e protótipos |
| `Assets/Scripts/` | C# por sistema e capítulo |
| `Assets/Prefabs/` | Jogador, mecanismos, personagens, atmosfera e interface |
| `Assets/Art/`, `Assets/Animations/`, `Assets/Audio/` | Modelos, timelines, clipes, trilha e efeitos |
| `Assets/Content/`, `Assets/Resources/`, `Assets/Settings/` | Definições, catálogos, renderização e Windows |
| `Assets/Logos/`, `Arte/` | Marca e fontes editáveis. Os modelos e as projeções desta revisão ficam em `Arte/Acabamento/`. |
| `Documentacao/`, `Docs/` | Design, guia de estudo, inventários, decisões e testes |

## Documentação

- [GDD completo](Documentacao/GDD.md) · [PDF](Documentacao/GDD%20-%20The%20Last%20Section.pdf)
- [Documento técnico e roteiro de apresentação](Documentacao/Tecnica.md) · [Word](Documentacao/Documento%20T%C3%A9cnico%20-%20The%20Last%20Section.docx)

Veja as capturas dos ambientes, a origem dos fotogramas e os testes desta revisão. [Revisão artística](Docs/VALIDACAO_ARTE_V1_146.md)

## Autoria

**Igor Filipi**, **Heloisa**, **Isaac** e **Amanda**. A logo é de Igor Filipi. As responsabilidades, origens dos recursos e licenças constam no [GDD](Documentacao/GDD.md#equipe-fontes-e-créditos).
