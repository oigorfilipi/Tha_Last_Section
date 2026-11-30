# The Last Section · Lote de apresentação v1.124

O lote reúne a abertura do compartimento na Cabine, a projeção em A Última Sessão e um pacote Windows x64 das dez fases.

## Cabine

A tampa de Helena sobe **1,16 m** em duas guias. A chapa e o puxador levam colisores próprios. A frente do alojamento fica recuada para liberar a passagem e o tampo tem espaço para a folha subir. A tampa para no quadro **52** e o fragmento fica disponível por contato no quadro **55**. O som começa no quadro **7**.

- [Prévia do compartimento no Editor](Cabine_Compartimento_Helena.gif)
- [Cena da Cabine](../Assets/TheLastSection/Scenes/CinemaPrototipo.unity)
- [Clipe da tampa](../Assets/TheLastSection/Animations/AbrirCompartimento.anim)

## A Última Sessão

O obturador sobe **34 cm** entre duas guias. Na amostragem a 240 Hz, a objetiva ficou livre em **0,325 s** e a imagem começou a aparecer em **0,379 s**. A contagem da duração do primeiro depoimento começa quando a tela está visível. O som do projetor toca no quadro **5** da abertura.

- [Prévia do obturador no Editor](Ultima_Sessao_Obturador.gif)
- [Prefab do projetor](../Assets/TheLastSection/Prefabs/Projetor%20de%20fotogramas.prefab)
- [Clipe do obturador](../Assets/TheLastSection/Animations/AbrirObturador.anim)
- [Entrada da imagem](../Assets/TheLastSection/Animations/RevelarProjecaoFinal.anim)
- [Temporizador dos depoimentos](../Assets/TheLastSection/Scripts/UltimaSessao/FinaleScreening.cs)

## Verificações

- **Cabine.** A cápsula passou pela rota entre painel, compartimento e saída. Em Play Mode, a aproximação antes da parada deixou o fragmento protegido. Após a parada, o fragmento pôde ser recolhido por contato, a vitória abriu a Bilheteria e a nova tentativa repôs o cronômetro em **03:00**, a coleta em **0/2** e a ajuda no primeiro nível.
- **A Última Sessão.** A pausa congelou o obturador, o áudio e a entrada da imagem. A objetiva abriu antes de a tela acender. O primeiro depoimento manteve seu tempo definido no caso, e a exibição percorreu os quatro depoimentos antes do epílogo.
- **Campanha.** Os percursos automatizados com e sem dicas chegaram ao epílogo com **10/10 memórias**. Outro processo da Unity reabriu o perfil e conferiu a conclusão, as memórias e o acesso às dez fases.
- **Windows.** A build de apresentação contém **11 cenas** e compilou com **zero erros**. A build de teste inicializou em Direct3D 11 no perfil isolado. O código de gameplay das duas builds tem o mesmo SHA-256. O pacote Windows contém **217 arquivos**, conferidos por SHA-256 dentro do ZIP. O teste manual de leitura e escuta no executável continua pendente.

## Roteiro curto de apresentação

1. Extraia `TheLastSection-v1.124-Windows.zip` e execute **The Last Section.exe** na pasta extraída. Em **Configurações**, ajuste a resolução, a qualidade e o volume.
2. Abra **Novo Jogo**. Mostre **E** no projetor e o contraste das duas épocas. Na Cabine, consulte o programa, abra a porta técnica e empurre o carrinho até a placa.
3. Use a sequência do programa. Mostre o som e a subida da tampa. Aproxime-se do fragmento e use a saída. Abra **Memórias** para mostrar o registro e **Continuar** para conferir a próxima fase.
4. Em um perfil que já liberou **A Última Sessão**, mostre o encaixe dos dois rolos, a entrada da imagem, a pausa durante o depoimento e o epílogo. Confira a leitura de texto, a mira e o som com teclado e mouse antes da apresentação.

[Controles e percursos das fases](../README.md) · [Roteiro presencial e rubrica](../Documentacao/Projeto.md#roteiro-da-apresentação-presencial)
