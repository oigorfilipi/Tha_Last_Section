# Pistas e dicas do Corredor de Serviço

A v1.106 revisa a quinta fase. No Passado, a **Ficha de ronda** registra a ordem usada por Inês. No Presente, o jogador encontra os símbolos com a lanterna e usa a ficha para decidir em que ordem registrá-los.

## Ficha, símbolos e saída

O posto de vigia fica à esquerda da chegada. No Passado, a ficha e a lanterna podem ser encontradas na mesma visita. **J** consulta a ficha depois da primeira leitura em qualquer época. A ferramenta pode vir do inventário de um save anterior.

No Presente, os rodapés guardam **duas faixas**, uma **cruz** e um **V**. O feixe revela a tinta quando ilumina a marca. Mire e use **E** para registrá-la. A ficha pede retornar à marca mais próxima do posto depois de registrar a primeira. Uma tentativa fora de ordem produz um aviso, e o contador conserva as marcas confirmadas. A terceira confirmação inicia a abertura da grade. Atrás dela, o registro das **22h19** libera a Sala 2.

## Ajuda opcional

**H** abre a primeira dica da meta atual. O segundo nível aponta a fonte ou o mecanismo e o terceiro orienta a ação. Solicite mais ajuda com **H**, com um clique em **Revelar próxima dica** ou com a seta esquerda seguida de **Enter**. A seta direita seleciona **Continuar**. **Esc** preserva a dica durante a pausa. O mesmo objetivo retoma o nível revelado naquela tentativa.

`CasoCorredor.asset` reúne a ficha, a memória e três dicas para cada uma das quatro metas. Em **Investigação do corredor → Route**, a ordem das referências deve acompanhar a ficha. Em **Presente**, cada marca tem um collider e duas versões editáveis do símbolo. Em **Passado**, **Ficha de ronda** tem o collider de leitura e a placa de identificação é uma instância de **Placa de orientação**.

## Verificações na Unity

- O ensaio de circulação usou a cápsula em amostras de 5 cm. A porta bloqueou o Passado, e o collider da folha bloqueou a saída no Presente até a terceira confirmação. A travessia passou depois do último keyframe da grade.
- Em Play Mode, uma partida coletou a lanterna e usou as dicas. A outra começou de mãos vazias com a lanterna já no inventário e resolveu a sequência pela ficha, sem solicitar ajuda. O teste confirmou a primeira leitura no Passado, a consulta da ficha no Presente, a rejeição da cruz antes das duas faixas, a rejeição no escuro, a ação de guardar e equipar e a impossibilidade de contar a mesma marca duas vezes. As duas partidas abriram a Sala 2.
- O feixe respeitou o cone e a obstrução por um colisor. A luma média da região capturada passou de cerca de **0,060 para 0,212** em Padrão e **0,213** em Econômica. Com os efeitos opcionais desligados, passou de **0,061 para 0,216** nas duas qualidades.
- O teclado virtual e o evento de clique conferiram a navegação, o limite de três níveis e o retorno após **Esc**. A nova visita conservou a lanterna e a memória e reiniciou a ficha, as marcas e a grade. O teste conferiu a ancoragem e a visada da placa depois de reabrir a cena. A regravação produziu a mesma serialização nativa. O indexador de busca do Editor registrou uma exceção durante o teste. [Posto](Dicas_Corredor_Posto.png) · [Cruz sob o feixe](Dicas_Corredor_Cruz.png) · [Ajuda](Dicas_Corredor_Ajuda.png) · [Ficha com a ordem](Dicas_Corredor_Ficha.png)

## Build Windows

A build Windows x64 empacotou **11 cenas** com **zero erros** e gerou **126.454.671 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado. As verificações geraram `CORREDOR_DICAS_WINDOWS_OK` e `CORREDOR_DICAS_PLAYER_BOOT_OK`.

## Roteiro manual

1. Abra **CorredorServico** e troque para o Passado no projetor. Leia a **Ficha de ronda** e pegue a lanterna se a bancada ainda a tiver.
2. Volte ao Presente, consulte a ficha com **J**, equipe a lanterna com **1** e use **F** para ligar e desligar a luz. Ilumine o rodapé e registre os símbolos com **E**. Experimente uma marca fora de ordem.
3. Use **H** se quiser testar o cartão de ajuda. Aguarde a grade abrir, atravesse e leia o registro das **22h19**.
4. Abra a Sala 2 pelo resultado e confira a memória. Reabra o Corredor para verificar os estados iniciais e a lanterna no inventário.

O percurso completo no executável com teclado e mouse, a leitura das placas em movimento e a escuta da ambiência seguem para conferência manual.
