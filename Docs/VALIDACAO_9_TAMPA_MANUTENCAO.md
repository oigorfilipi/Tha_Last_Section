# Manutenção · Tampa do compartimento do registro

A v1.123 monta o **Registro de continuidade** dentro do nicho, junto ao fundo do compartimento. A chapa e o friso sobem entre duas guias, com colisores nas duas peças. A tampa para dentro do alojamento e então libera a leitura das **22h17**.

[Prévia da abertura na cena da Unity](Tampa_Manutencao.gif)

| Recurso | Edição |
|---|---|
| [Manutencao.unity](../Assets/TheLastSection/Scenes/Manutencao.unity) | No **Compartimento do registro**, a folha leva **Tampa** e **Friso da tampa**. As guias, a frente do alojamento, o peitoril e o fundo ficam fixos. |
| [AbrirPainelManutencao.anim](../Assets/TheLastSection/Animations/AbrirPainelManutencao.anim) | **Folha → Position.y** usa os quadros **0, 4, 13, 28, 43, 56 e 63**, a 60 fps. O curso é de **1,43 m**. A tampa para no quadro 56 e o clipe termina em **1,05 s**. |
| [Efeito de abertura](../Assets/TheLastSection/Audio/Abertura%20da%20porta%20t%C3%A9cnica.wav) | O quadro 4 aciona o som espacial no alojamento pelo grupo **Efeitos**. A afinação é **0,86** e a atenuação linear vai de **1,25 a 8,5 m**. |
| [CompartmentRelease.cs](../Assets/TheLastSection/Scripts/Cinema/CompartmentRelease.cs) | **RevealContents**, no quadro 59, ativa a folha, o carimbo e o ponto de leitura. |

## Verificações na Unity

- A amostragem a **240 Hz** conferiu a subida sem recuo e as folgas dos dois colisores móveis durante todo o curso. O vão mediu **85,1 cm × 100,9 cm**. A tampa chegou à posição final em **0,933 s**, e o ponto de leitura foi liberado em **0,983 s**.
- Em Play Mode, as oito combinações incorretas mantiveram a tampa fechada e silenciosa. A ligação **Cabine → Corredor** acionou o efeito de abertura. O raio que atingia a chapa fechada alcançou a folha dentro do nicho depois da parada.
- **Esc** congelou a tampa após **23,5 cm** de curso e suspendeu a escuta. A ida ao Passado preservou a pose. Ao voltar ao Presente, o movimento terminou e liberou o registro.
- As duas partidas, com e sem dicas, leram o registro das **22h17** e avançaram ao **Depósito**. A nova visita repôs a tampa fechada, o quadro desligado e o módulo e o diagrama pendentes. A memória permaneceu gravada.

## Campanha e Windows

As duas campanhas automatizadas em Play Mode, com e sem dicas, chegaram ao epílogo com **10/10 memórias**. A cena e o clipe mantiveram os mesmos hashes SHA-256 durante os ensaios. O indexador de busca registrou uma exceção na inicialização da cópia isolada. O ensaio terminou.

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou **128.500.921 bytes**. O executável inicializou o Direct3D 11 e o sistema de entrada no perfil isolado.

## Conferência manual

1. Consulte o diagrama no Passado e instale o módulo no Presente. Faça primeiro uma ligação incorreta e confira que a tampa continua fechada.
2. Use **Cabine → Corredor**. Pause durante a subida e retome. Siga para a direita do quadro e use **E** na folha, dentro do nicho.
3. Avance ao **Depósito**. Em nova visita, confira a tampa fechada e a memória gravada. O percurso com teclado e mouse e a escuta no executável seguem para conferência manual.
