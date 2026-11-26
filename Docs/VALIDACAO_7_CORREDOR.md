# Corredor de Serviço ampliado do Cine Aurora

A v1.97 amplia a quinta fase em `Assets/TheLastSection/Scenes/CorredorServico.unity`. O trajeto de referência pelo eixo, da chegada ao registro, passou de cerca de **19 m para 33 m**. O trecho principal mede **2,66 m entre paredes**, com o teto a **2,68 m** do piso. O vestíbulo depois da grade abre espaço para consultar o registro e reconhecer a porta da **Sala 2**.

A v1.106 revisa a ordem, os símbolos e a sinalização da ficha de ronda. Para jogar a revisão atual, use o [roteiro de pistas e dicas do Corredor](VALIDACAO_8_DICAS_CORREDOR.md).

## Percurso e luz

| Trecho | Função |
|---|---|
| Chegada | O projetor fica na entrada. No Passado, o rádio e a caixa de chaves identificam o posto de vigia e a lanterna fica na bancada. A porta principal do Passado delimita a área explorável. |
| Corredor principal | A luz de emergência ilumina um trecho curto na entrada. A faixa discreta no chão acompanha o corredor escuro até a curva. As duas primeiras marcas de Inês estão nos rodapés opostos. |
| Curva e saída lateral | A terceira marca fica no rodapé esquerdo após virar. O fim do corredor reto é sinalizado como interditado. A grade só abre após registrar as três marcas. |
| Vestíbulo | A luz mais forte indica o fim da rota. O registro das **22h19** confirma a passagem de Inês para a Sala 2. |

A luminária de emergência tem um clip nativo de **4,50 s** com seis keyframes. A intensidade oscila suavemente entre **0,66 e 1,06**. O clip original **AbrirGrade**, de **0,85 s**, continua controlando a travessia. A altura útil sob a folha aberta é de cerca de **2,48 m**.

## Recursos editáveis

A [fonte Blender](../Arte/Corredor/Corredor_Aurora.blend) reúne **bancada do vigia**, **armário de serviço**, **luminária de emergência**, **caixa de chaves** e **conjunto de eletrodutos**. O Blender 5.2.2 reabriu a fonte e conferiu as UVs das **97 malhas**. Os cinco FBX ficam em `Assets/TheLastSection/Arte/Corredor` e os cinco prefabs em `Assets/TheLastSection/Prefabs/Corredor`. [Modelos no Blender](Modelos_Corredor_Blender.png)

Na Hierarchy, **Estrutura do corredor** agrupa a chegada, o corredor principal, a rota lateral e o vestíbulo. Os materiais escuros da fase ficam em `Assets/TheLastSection/Materials/Corredor`. O clip **OscilarLuzEmergencia** e o Animator Controller **Luz de emergência** ficam em `Assets/TheLastSection/Animations/Corredor`. O Inspector permite editar os materiais, a curva da luminária e o posicionamento dos objetos por época.

A mira de interação e o feixe agora ignoram os colisores do próprio jogador. O primeiro colisor do cenário continua definindo a visada. Isso corrige a obstrução da cápsula ao apontar para o rodapé e preserva o bloqueio por paredes e volumes sólidos.

## Verificações executadas

- No Unity 6000.6.6f1, a cápsula passou pelos trajetos previstos com amostras de 5 cm. A porta bloqueou o Passado. No Presente, a grade fechada interrompeu a rota e a última pose do clip permitiu atravessar.
- Em Play Mode, o ensaio coletou a lanterna, guardou e equipou o objeto, testou o cone e a obstrução do feixe e tentou registrar uma marca fora de ordem. As três confirmações em sequência abriram a grade. A leitura gravou a memória e **Próxima fase** abriu **Sala 2**. Reabrir o corredor manteve a lanterna no inventário, iniciou com mãos vazias e restaurou a grade fechada e as marcas a **0/3**.
- As capturas em Direct3D 11 compararam o mesmo ponto com e sem feixe, em **Padrão** e **Econômica**, com os efeitos opcionais ligados e desligados. O posto no Passado ficou monocromático. [Chegada](Corredor_Chegada.png) · [Posto no Passado](Corredor_Posto_Passado.png) · [Lanterna desligada](Corredor_Sem_Lanterna.png) · [Lanterna ligada](Corredor_Com_Lanterna.png) · [Econômica com lanterna](Corredor_Economica_Com_Lanterna.png) · [Curva](Corredor_Curva.png) · [Vestíbulo](Corredor_Vestibulo.png).

Os ensaios de regressão da Cabine e do Depósito passaram com a consulta de mira compartilhada.

A média de luma na região central das capturas passou de **0,070 para 0,213** com os efeitos ligados nos dois perfis. Com os efeitos desligados, passou de **0,071 para 0,216**.

A build Windows x64 empacotou as 11 cenas com zero erros. O executável carregou a primeira cena em Direct3D 11 no perfil isolado. Os registros foram `CORREDOR_WINDOWS_OK` e `CORREDOR_PLAYER_BOOT_OK`.

O indexador de busca do Unity Editor registrou uma exceção na cópia de teste. O ensaio terminou com sucesso.

## Roteiro manual

1. Abra **CorredorServico**. Sem a lanterna no inventário, alterne para o Passado e pegue-a no posto. Se já estiver no inventário, equipe com **1**.
2. No Presente, use **F** e compare o trecho escuro com a luz ligada e desligada. Mire no rodapé e use **E** nas marcas, na ordem indicada no objetivo.
3. Após **3/3**, espere a folha levantar e atravesse. Leia o registro das **22h19** e siga para **Sala 2**.
4. Repita em **Padrão** e **Econômica**. Confira a leitura das placas em movimento e escute a ambiência nos trechos do posto, da curva e da grade.
