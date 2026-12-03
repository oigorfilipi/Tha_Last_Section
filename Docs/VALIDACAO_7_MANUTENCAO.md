# Manutenção ampliada do Cine Aurora

A v1.95 amplia a terceira fase da campanha em `Assets/TheLastSection/Scenes/Manutencao.unity`. A planta passou de **11,80 × 13,34 m** para **16,20 × 19,00 m**, de aproximadamente **157 m² a 308 m²**. O pé-direito é de **4,40 m**.

A v1.123 revisa as guias, os colisores e a posição do registro no nicho. [Tampa da Manutenção](VALIDACAO_9_TAMPA_MANUTENCAO.md)

## Circulação e investigação

| Área | Função |
|---|---|
| Entrada técnica | O projetor fica antes da divisória da oficina. Há espaço para passar pelos dois lados e seguir ao pórtico central. |
| Bancada oeste | A bancada tem torno e gaveteiro. No Passado, o painel de ferramentas e a rebobinadeira marcam a oficina ativa, com o módulo reserva sobre o tampo. |
| Consulta leste | No Passado, o diagrama indica a rota do circuito. No Presente, o porta-diagrama vazio situa o lugar da pista. |
| Galeria do quadro | As linhas do piso conduzem ao quadro no Presente. As placas identificam os comandos e o conduíte liga o quadro ao compartimento do registro. |

A pista indica **Cabine → Corredor**. O teste correto energiza o quadro e aciona o Animator do compartimento. O evento **RevealContents**, no quadro 35 do clip original, libera a leitura. O registro das 22h17 grava a memória e libera o Depósito.

## Recursos editáveis

- A Hierarchy de **Manutencao** agrupa a arquitetura sob **Estrutura da manutenção**, nas áreas **Entrada e passagem de serviço**, **Oficina e consulta** e **Galeria do quadro**. Os objetos exclusivos de cada época ficam sob **Versões da manutenção**.
- A [fonte Blender](../Arte/Manutencao/Manutencao_Aurora.blend) reúne a bancada com torno, o armário de peças, o painel de ferramentas, a caixa de inspeção e o carretel de cabo. São cinco FBX em `Assets/TheLastSection/Arte/Manutencao` e cinco prefabs correspondentes em `Assets/TheLastSection/Prefabs/Manutencao`. O Blender 5.2.2 reabriu a fonte e conferiu as UVs das 108 malhas. [Modelos no Blender](Modelos_Manutencao_Blender.png)
- Os textos de orientação são editáveis no componente **Text** das placas. Os documentos e a combinação ficam no asset **CasoManutencao**. A animação e o evento de abertura continuam editáveis no clip e no Animator do compartimento.

## Verificações executadas

- A Unity 6000.6.6f1 percorreu seis trechos por época com a cápsula do jogador em passos de 5 cm. Passaram a chegada, os dois desvios, o pórtico, as aproximações das pistas e o acesso aos comandos e ao registro.
- Em Play Mode, o ensaio usou o controlador nativo para caminhar e raios de interação do alcance do jogador para acionar as estações. Conferiu as duas ordens de descoberta, a instalação, o bloqueio do teste sem diagrama, a combinação incorreta e a consulta posterior da pista.
- A pausa manteve o registro oculto. Após a retomada, o Animator o revelou no **quadro 35 a 60 FPS**. A troca de época preservou a abertura. Ler as **22h17** gravou a memória e o botão **Próxima fase** abriu **Depósito**. Recarregar a Manutenção reiniciou o puzzle com a memória gravada. O log registrou `MANUTENCAO_LAYOUT_OK`, `MANUTENCAO_PROGRESSAO_OK` e `MANUTENCAO_PLAY_OK`.
- As capturas em Direct3D 11 mostraram Presente em cor e Passado monocromático nos perfis PC e Mobile. [Chegada](Manutencao_Chegada.png) · [Presente](Manutencao_Presente.png) · [Passado](Manutencao_Passado.png) · [Bancada](Manutencao_Oficina.png) · [Consulta](Manutencao_Consulta.png) · [Quadro](Manutencao_Quadro.png) · [Registro](Manutencao_Registro.png)

- A build Windows x64 empacotou as **11 cenas da campanha** com zero erros. O executável inicializou em Direct3D 11 e carregou a primeira cena em um perfil isolado. Os logs registraram `MANUTENCAO_WINDOWS_OK` e `MANUTENCAO_PLAYER_BOOT_OK`.

O indexador de busca do Unity Editor registrou uma exceção na cópia de teste. O ensaio da fase terminou com sucesso.

## Conferência do layout atual

A cena local tinha dois exemplares de Raul no Passado. Uma cópia ficava fora da parede direita. Desativamos essa cópia na instância duplicada e posicionamos o Raul da oficina ao lado da bancada, com espaço livre entre o modelo e o tampo. As duas luminárias continuam acessíveis no Presente. As placas da entrada e do circuito foram ajustadas para leitura a partir do percurso.

O ensaio automatizado em Play Mode usou a cápsula de Lia para percorrer as duas épocas, sem scripts ausentes nas sete estações. No Presente, a **agulha de alinhamento** estava visível no estojo sobre a bancada, junto à luminária, e foi recolhida na Coleção. No Passado, o **Bilhete da oficina** abriu e foi registrado na Coleção, e o Raul da oficina pôde conversar.

O diagrama e o módulo estavam acessíveis no Passado. O quadro no Presente recusou as oito combinações incorretas e liberou o **Registro de continuidade das 22h17** ao fim da abertura. A leitura gravou a memória e **Próxima fase** abriu o **Depósito**. As capturas da câmera de primeira pessoa mostram a posição de Raul e a leitura das duas placas. Este ensaio foi executado no Editor em uma cópia isolada.

### Edição dos colecionáveis

Na cena **Manutenção**, expanda **Exploração opcional → Segredos - Manutenção**. Em **Presente** fica **Apoio · Agulha de alinhamento**, e em **Passado** fica **Bilhete da oficina**. Ambos podem ser selecionados e enquadrados com **F** na Scene View.

O cenário abre na prévia do Presente, e o prefab mantém os dois itens visíveis fora do Play Mode. Ao entrar em jogo, o projetor e **StoryProps** controlam os grupos da época atual. As capturas em Edit Mode mostraram o estojo e o bilhete. O Play Mode confirmou a coleta no Presente, a leitura no Passado e a passagem ao Depósito.

## Roteiro manual

1. Abra **Manutencao** e feche a introdução. Passe pelos dois lados do projetor e leia a placa sobre o pórtico.
2. Troque para o Passado, explore a bancada à esquerda e leia o diagrama à direita. Recolha o módulo e confira a consulta com **J**.
3. Volte ao Presente, instale o módulo, faça um teste incorreto e depois selecione **Cabine → Corredor**. Pause durante a abertura e confirme a leitura das 22h17 ao retomar.
4. Abra o **Depósito** pelo botão **Próxima fase**. Repita a Manutenção pelo seletor e confira o estado inicial e a descoberta em **Memórias**.

O percurso completo com teclado e mouse e a escuta em jogo seguem para validação manual.

A v1.104 reorganiza as pistas do circuito em três ensaios no diagrama e duas placas de códigos no quadro. Consulte o [roteiro atual da Manutenção](VALIDACAO_8_DICAS_MANUTENCAO.md).
