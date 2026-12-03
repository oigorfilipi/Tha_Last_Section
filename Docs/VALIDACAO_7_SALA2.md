# Sala 2 ampliada do Cine Aurora

A v1.98 amplia a sexta fase em `Assets/TheLastSection/Scenes/Sala2.unity`. A planta passou de **12,90 × 15,35 m** para **17,60 × 20,40 m**, de cerca de **198 m² para 359 m²**, com **5,55 m** de pé-direito.

A v1.107 revisa a ficha, as tabelas e o HUD. Para jogar a revisão atual, use o [roteiro de pistas e dicas da Sala 2](VALIDACAO_8_DICAS_SALA2.md).

## Percurso e projeção

| Área | Função |
|---|---|
| Chegada e consulta | A entrada reúne o projetor temporal e a mesa de consulta. No Passado, a ficha de Helena fica na bancada do lado direito. |
| Operação | O console fica à esquerda após o pórtico. **Lente**, **Projetar** e **Fotograma** identificam os comandos. Os dois rolos e o obturador se movem ao projetar. |
| Auditório | São **18 poltronas** em três fileiras, com corredor central e corredores laterais. A marcação de observação fica a **4,40 m** da tela de **7,04 m de largura**, em **16:9**. |
| Proscênio e registro | A imagem se revela na tela entre as cortinas. O registro e sua sinalização aparecem à direita, junto ao fim da passadeira. |

A projeção exige ler a ficha. Um fotograma diferente de **17** mostra o corredor vazio. Com **17** e a lente incorreta, a imagem fica desfocada. **50 mm e fotograma 17** revelam a entrega da lata e liberam o registro das **22h17**.

## Recursos editáveis

A [fonte Blender](../Arte/Sala2/Sala2_Aurora.blend) reúne a **poltrona**, a **mesa de consulta**, o **console**, o **projetor de fotogramas** e o **painel acústico com arandela**. O Blender 5.2.2 reabriu o arquivo e verificou as UVs das **112 malhas**. As cinco exportações FBX estão em `Assets/TheLastSection/Arte/Sala2` e os cinco prefabs em `Assets/TheLastSection/Prefabs/Sala2`. [Modelos no Blender](Modelos_Sala2_Blender.png)

Na Hierarchy, a arquitetura agrupa **Chegada e consulta de Helena**, **Auditório e observação** e **Proscênio**. O console e o registro pertencem ao Presente, e a ficha, ao Passado. O clip **ProjetarFotogramaSala2** mantém os keyframes do obturador e acrescenta quatro poses aos dois rolos. O Animator Override Controller reutiliza os estados do obturador. O clip original **RevelarFotogramaSala2** continua liberando o registro pelo evento **CompleteReveal** no quadro 53.

## Verificações executadas

- Na Unity 6000.6.6f1, a cápsula do jogador passou por cinco trechos em cada época. A verificação em **16:9** encontrou os quatro cantos da tela visíveis em três posições da área de observação e uma linha de visão até o centro a partir do console.
- O ensaio em Play Mode conferiu a ficha obrigatória e as **nove combinações** de lente e fotograma. Confirmou as duas imagens de diagnóstico, o movimento dos rolos e do obturador e o bloqueio do registro enquanto a imagem está aparecendo.
- A pausa congelou a revelação. O evento do Animator liberou o registro perto do fim do clip. Após a troca de época, a imagem e o registro continuaram disponíveis no Presente. Ler o registro gravou a memória ilustrada, **Próxima fase** abriu o **Saguão** e reabrir a Sala 2 restaurou **35 mm**, **fotograma 12** e a ficha pendente.
- As capturas em Direct3D 11 mostram o contraste das épocas e as três respostas da projeção. O fotograma completo apareceu também em Econômica, com os efeitos opcionais desligados. [Chegada](Sala2_Chegada.png) · [Consulta no Passado](Sala2_Consulta_Passado.png) · [Auditório](Sala2_Auditorio.png) · [Console](Sala2_Console.png) · [Corredor vazio](Sala2_Corredor_Vazio.png) · [Desfoque](Sala2_Desfoque.png) · [Fotograma recuperado](Sala2_Fotograma.png) · [Econômica](Sala2_Economica.png) · [Registro](Sala2_Registro.png)

A build Windows x64 empacotou as 11 cenas com zero erros. O executável carregou a primeira cena em Direct3D 11 no perfil isolado. Os registros foram `SALA2_WINDOWS_OK` e `SALA2_PLAYER_BOOT_OK`.

O indexador de busca do Unity Editor registrou uma exceção na cópia de teste. O ensaio terminou com sucesso.

## Conferência do layout atual

No redesenho do auditório, o ponto de levantar da **Poltrona A04** caiu dentro da fileira seguinte. O encaixe foi alinhado à poltrona e a saída agora fica no corredor central. O ensaio confirmou sentar e levantar nas duas épocas.

O percurso em Play Mode conferiu a conversa com Orlando e o anel da objetiva com a lanterna. A ficha de Helena pôde ser lida, os comandos mostraram as respostas de fotograma errado e lente errada, e a projeção correta liberou a placa **REGISTRO**. A mira alcançou o registro à direita da tela e **Próxima fase** carregou o Saguão. As capturas mostraram a imagem projetada e a vista da poltrona. A inspeção do Editor encontrou zero componentes com scripts ausentes.

## Roteiro manual

1. Abra **Sala2**, feche a introdução e use o projetor temporal. No Passado, leia a ficha à direita e reabra a consulta com **J**.
2. No Presente, localize o console à esquerda. Teste um fotograma errado e uma lente errada e observe o retorno na tela.
3. Use **50 mm** e **17**. Observe os rolos e o obturador. Vá até a marcação na passadeira e veja a imagem aparecer. Quando a placa **Registro** surgir, siga até a direita da tela e leia com **E**.
4. Escolha **Próxima fase**. No menu, confira o fotograma em **Memórias**. Em nova visita, confirme os controles iniciais e repita a leitura em **Padrão** e **Econômica**.

O percurso completo com teclado e mouse e a escuta em jogo seguem para conferência manual.
