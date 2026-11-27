# Sala 2 · Obturador do projetor de fotogramas

Na v1.121, a folha sobe **34 cm** entre duas guias fixas. A chapa corre à frente da objetiva e cobre o vidro em repouso. A tela acende depois de liberar a lente, tanto nas tentativas de diagnóstico quanto na combinação que recupera a entrega.

[Prévia do prefab e do clipe na Unity](Obturador_Sala2.gif)

| Recurso | Edição |
|---|---|
| [Projetor_de_Fotogramas_Sala2.prefab](../Assets/TheLastSection/Prefabs/Sala2/Projetor_de_Fotogramas_Sala2.prefab) | **Folha** carrega a chapa e o rebite. **Guias do obturador** contém os trilhos, suportes e batentes fixos. |
| [ProjetarFotogramaSala2.anim](../Assets/TheLastSection/Animations/Sala2/ProjetarFotogramaSala2.anim) | **Folha → Position.y** anima o curso de **0,22 a 0,56 m** nos quadros **0, 5, 13, 22, 31, 42 e 51**, a 60 fps. A folha chega à posição aberta no quadro 42. O clipe encerra no quadro 51. |
| [RevelarFotogramaSala2.anim](../Assets/TheLastSection/Animations/RevelarFotogramaSala2.anim) | **Canvas Group → Alpha** usa os quadros **0, 22, 28, 39, 50 e 54**. A tela fica transparente até o quadro 22 e chega à opacidade total no 50. |
| [ScreeningProjection.cs](../Assets/TheLastSection/Scripts/Sala2/ScreeningProjection.cs) | Cada tentativa inicia os estados **Abrir** e **Revelar**. O evento **CompleteReveal**, no quadro 53, ativa o registro se os dois ajustes estiverem corretos. |

## Verificações na Unity

- A amostragem a **240 Hz** conferiu a subida sem recuo e a folga de **14 mm** entre a chapa e o anel mais avançado. O vidro ficou totalmente livre em **0,338 s**. A opacidade passou de 0,001 em **0,375 s**. A folha e o rebite passaram entre as guias sem cruzar trilhos, suportes ou batentes.
- O Play Mode passou nas **nove combinações**. Os diagnósticos de fotograma incorreto e de desfoque seguiram a abertura. Mudar um ajuste ocultou a projeção de teste. A tentativa correta iniciada durante um diagnóstico terminou com a liberação do registro apenas depois de acender a tela por completo.
- A pausa por **Esc** congelou a folha, os rolos e a tela. A troca para o Passado durante a abertura suspendeu os dois Animators. Voltar ao Presente retomou a sequência. O teste exibiu o fotograma no modo **Econômica** sem os efeitos opcionais e abriu o Saguão após registrar a memória das **22h17**.
- Reabrir a fase repôs o obturador fechado e os seletores iniciais, com a memória preservada. O indexador de busca registrou uma exceção na inicialização da cópia de teste do Editor. O ensaio de jogo terminou com sucesso.

## Campanha e Windows

Os percursos automatizados em Play Mode, com e sem dicas, chegaram ao epílogo com **10/10 memórias**. O ensaio específico da Sala 2 foi repetido com a cena original verificada por SHA-256, usando os mesmos assets instalados no projeto.

A build Windows x64 empacotou **11 cenas** e **128.492.956 bytes**, com **zero erros**. O executável inicializou os gráficos em Direct3D 11 e o sistema de entrada no perfil isolado. A experiência com teclado e mouse no executável fica para conferência manual.

## Conferência manual

1. Na Sala 2, consulte a ficha no Passado. No Presente, acione **Projetar** com uma lente ou um fotograma incorreto. Observe se a tela acende depois da abertura.
2. Selecione **50 mm** e o **fotograma 17**. Projete de novo e pause com **Esc** durante o curso. Ao retomar, confira a folha, a tela e a placa **Registro**, à direita.
3. Repita o percurso com teclado e mouse no executável. Confira a leitura da abertura junto ao console, o fotograma a partir da passadeira e a escuta na sala.
