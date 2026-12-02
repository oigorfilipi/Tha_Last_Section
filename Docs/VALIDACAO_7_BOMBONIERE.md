# Bomboniere aberta no Saguão

A v1.93 monta os **33 m²** reservados junto à galeria leste da sétima fase. Em `Assets/TheLastSection/Scenes/Saguao.unity`, a entrada fica na ponta sul da fachada, perto do relatório. O corredor público acompanha o balcão e volta ao Saguão pela saída norte. O setor de preparo e estoque tem acesso pela ponta do balcão.

O cardápio marca os três grupos de atendimento. A vitrine de doces e a caixa ficam próximas à entrada. A máquina de pipoca e o dispensador ficam na sequência. O refrigerador, a estante, o armário e as embalagens ficam atrás do balcão.

## Modelos e keyframes

O [arquivo-fonte Blender](../Arte/Bomboniere/Bomboniere_Aurora.blend) reúne nove módulos e cinco pivôs editáveis. Os FBX ficam em `Assets/TheLastSection/Arte/Bomboniere`, os prefabs em `Prefabs/Bomboniere` e os clips e controllers em `Animations/Bomboniere`. A arquitetura e o mobiliário da área ficam sob **Arquitetura do saguão → Bomboniere** na Hierarchy.

O Blender 5.2.2 LTS reabriu o arquivo com 172 malhas e cinco pivôs. Os módulos foram conferidos visualmente em dois ângulos. [Modelos no Blender](Modelos_Bomboniere_Blender.png)

| Equipamento | Movimento gravado | Clips |
|---|---|---|
| Vitrine de doces | O vidro frontal sobe 25 cm. | Abrir e Fechar |
| Caixa registradora | A gaveta desliza 21 cm. | Abrir e Fechar |
| Máquina de pipoca | A porta de vidro sobe 26 cm. | Abrir e Fechar |
| Dispensador de bebidas | A alavanca inclina 31° e volta sozinha. | Acionar |
| Refrigerador | A porta gira 70° no eixo da dobradiça. | Abrir e Fechar |

Cada equipamento tem seu Animator Controller. Para editar uma curva, selecione o equipamento na cena, abra **Window → Animation → Animation** e escolha um clip. A trilha **Modelo → Mecanismo** mostra as propriedades e os keyframes. Os prompts e o tipo de controle são editáveis no componente **Concession Equipment** do prefab.

## Leitura opcional no Passado

A segunda via do caixa registra a reabertura do balcão após o retorno da projeção. Ela menciona uma cliente que procurava as entrevistas, complementando o depoimento de Marta. A leitura reutiliza o painel de investigação e pode ser fechada com **Enter**. A comparação da v1.108 usa o programa, o relatório e o depoimento. [Pistas e dicas do Saguão](VALIDACAO_8_DICAS_SAGUAO.md)

## Verificações executadas

- O Editor da Unity 6000.6.6f1 verificou as rotas com a cápsula original do jogador, em passos de até 5 cm. Passaram entrada, atendimento, saída e acesso ao estoque no Presente e no Passado.
- Em Play Mode, o controlador atravessou fisicamente as duas passagens. O ensaio confirmou a mira aos cinco equipamentos, o bloqueio de um segundo acionamento durante a animação e a volta às poses iniciais. Os nove clips foram lidos pelo Editor, com pelo menos três chaves no eixo animado e curvas para preservar os eixos fixos.
- Em perfil de salvamento isolado, o recibo abriu só no Passado e manteve o contador de fontes. Relatório, Marta, comparação, gravação da memória e avanço à Administração passaram no mesmo ensaio. O log registrou `BOMBONIERE_LAYOUT_OK`, `BOMBONIERE_REGRESSAO_OK` e `BOMBONIERE_PLAY_OK`.
- Renderizei a área em Direct3D 11 nos perfis PC e Mobile. O Presente manteve a paleta em cor e o Passado saiu em preto e branco. [Fachada e acessos](Fachada_Bomboniere_Aberta.png) · [Presente](Bomboniere_Presente.png) · [Passado](Bomboniere_Passado.png) · [Vitrine e gaveta abertas](Bomboniere_Mecanismos.png)

A cópia temporária registrou uma exceção no indexador de busca durante a inicialização do Editor. O ensaio da fase terminou normalmente. Na v1.137, a cápsula do jogador atravessou a Bomboniere no executável no Presente e no Passado. Os nove clips acionaram seus efeitos espaciais. A escuta com os alto-falantes do local entra no ensaio presencial. [Áudio e validação](FECHAMENTO_V1_137.md)

## Roteiro de Play Mode

1. Abra o Saguão e feche a introdução. Passe entre o mural e a fachada, entre pelo vão sul, contorne o balcão e saia pelo vão norte.
2. Com **E**, abra e feche a vitrine, a caixa, a pipoqueira e a geladeira. Acione o dispensador e confira o retorno da alavanca. A interação mostra **Em movimento** enquanto o clip está tocando.
3. Volte ao projetor, vá ao Passado e leia a segunda via ao lado da caixa. Feche a leitura e confira que o contador de fontes permanece no mesmo valor.
4. Faça a investigação original. Leia o relatório no Presente, converse com Marta no Passado e conclua a mesa de comparação. Confirme a abertura da Administração.
