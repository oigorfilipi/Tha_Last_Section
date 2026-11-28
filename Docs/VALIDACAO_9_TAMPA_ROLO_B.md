# Arquivo Fechado · Tampa do rolo B

A v1.122 revisa o **Compartimento do rolo B** no Presente. A chapa e o puxador sobem entre duas guias e entram num alojamento com espaço para os dois. A lata se apoia no fundo do compartimento. A faixa fica no piso e aparece com o rolo depois que a tampa para.

[Prévia da abertura na cena da Unity](Tampa_Rolo_B.gif)

| Recurso | Edição |
|---|---|
| [ArquivoFechado.unity](../Assets/TheLastSection/Scenes/ArquivoFechado.unity) | **Folha** move a tampa e o puxador com dois BoxColliders. Guias, travessa, fundo do alojamento e apoio da lata têm colisores fixos. |
| [AbrirArquivo.anim](../Assets/TheLastSection/Animations/AbrirArquivo.anim) | A trilha **Folha → Position.y** tem chaves nos quadros **0, 4, 12, 25, 39, 50 e 57** a 60 fps. O curso é de **89 cm** e a posição final é atingida no quadro 50. |
| [Som do mecanismo](../Assets/TheLastSection/Audio/Abertura%20da%20grade.wav) | O quadro 4 toca o efeito existente no alojamento, pelo grupo **Efeitos**, com afinação **1,15** e atenuação linear de **1,15 a 8 m**. |
| [CompartmentRelease.cs](../Assets/TheLastSection/Scripts/Cinema/CompartmentRelease.cs) | O evento **RevealContents**, no quadro 53, ativa o rolo B, o ponto de coleta e a faixa. |

## Verificações na Unity

- A amostragem a **240 Hz** conferiu aceleração, frenagem, os dois colisores móveis e as folgas durante todo o curso. O vão livre mediu **93,4 cm de largura por 60,5 cm de altura**. A tampa parou em **0,833 s**, antes da liberação em **0,883 s**.
- Em Play Mode, a ordem incorreta manteve a tampa fechada e silenciosa. A ordem correta acionou o efeito 3D. Uma linha de mira bloqueada pela chapa no início alcançou a caixa de coleta depois da abertura.
- **Esc** congelou a tampa após **11,4 cm** de curso e suspendeu a escuta. A ida ao Passado conservou a pose. Ao voltar ao Presente, a tampa terminou de subir. O rolo e a faixa ficaram ocultos até após a parada.
- Duas soluções, com e sem dicas, levaram o rolo B a **A Última Sessão**. Revisitar o Arquivo repôs a ordem inicial, a tampa fechada e a ficha pendente, com a memória preservada. O teste também conferiu o contraste entre épocas no modo **Econômica**.

## Campanha e Windows

As duas campanhas automatizadas em Play Mode, com e sem dicas, passaram pelo Arquivo e chegaram ao epílogo com **10/10 memórias**. A cena e o clipe instalados foram comparados por SHA-256 com os arquivos do ensaio. O indexador de busca do Unity registrou uma exceção na inicialização da cópia isolada. O ensaio terminou com sucesso.

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou **128.496.885 bytes**. O executável inicializou em Direct3D 11 com o sistema de entrada ativo no perfil isolado. Ainda falta conferir a aproximação e a escuta jogando com teclado e mouse no executável.

## Conferência manual

1. Leia a ficha de Helena e tente o leitor com a disposição inicial. Confira que a tampa permanece fechada.
2. Acerte a ordem e acione o leitor. Ouça a abertura junto ao compartimento. Pause durante a subida, retome e aproxime-se pela faixa que aparece no piso.
3. Mire na lata e pressione **E**. Avance a **A Última Sessão** e confira o rolo B disponível. Em nova visita ao Arquivo, confira a tampa fechada e a memória preservada.
