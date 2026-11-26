# Lia · Interação, coleta e ferramentas

A v1.115 acrescenta gestos de alcance, pressão de botão, coleta e empurrão ao corpo e às mãos de Lia. A lanterna tem movimentos de erguer, baixar e acionar o interruptor.

| Ação em jogo | Resposta |
|---|---|
| Abrir uma porta, selecionar um porta-rolos ou usar um encaixe | A mão avança quando o mecanismo aceita o comando. |
| Operar um botão ou seletor | Um toque curto acompanha a entrada. Uma combinação errada pode ter um toque válido e ainda receber a recusa do puzzle. |
| Recolher chave, fragmento, módulo, rolo A ou lanterna | O objeto muda de estado imediatamente, com uma reação de coleta. |
| Empurrar carrinho ou caixa | Os braços mantêm a pose de apoio durante o contato com o corpo rígido. |
| Equipar, guardar ou acionar a lanterna | A mão acompanha o modelo. O feixe responde ao inventário e ao interruptor no mesmo quadro. |

Os clipes estão em [Animations → Lia → Gestos](../Assets/TheLastSection/Animations/Lia/Gestos). Os controladores **Lia_Corpo** e **Lia_Maos** receberam a camada **Gestos**. **Lia_Maos** também tem a camada **Lanterna**. Os clipes têm keyframes a 30 fps e podem ser inspecionados na janela **Animation** ao abrir o [prefab Jogador](../Assets/TheLastSection/Prefabs/Jogador.prefab).

O jogador pode acionar outro controle durante uma animação. **Esc** congela a pose e permite retomar. Uma troca de época aceita encerra o gesto anterior. Consultar documentos ou chegar ao resultado limpa a pose pendente. Ao guardar, a lanterna visível baixa antes de devolver a mão direita livre. Reequipar durante a descida cancela a guarda.

## Verificações na Unity

- A inspeção das dez fases confirmou o mesmo prefab, a locomoção da v1.114 e os 11 clipes novos. As curvas atuam no corpo e nas mãos. A câmera e o feixe ficam fora dos clipes.
- Na Cabine, uma porta trancada e uma troca temporal bloqueada conservaram a pose. Uma troca aceita acionou o alcance. A chave e o fragmento foram recolhidos pelo colisor, e a coleta pôde ser pausada e retomada. Ler uma pista ou concluir a fase interrompeu o gesto. [Porta técnica](Lia_Gestos_Porta.png)
- O carrinho foi empurrado com a física da Unity até acionar a placa. A mão se deslocou **11,8 cm** na pose de empurrão. Ao cessar o contato, as mãos voltaram à locomoção. A sequência do painel aceitou acionamentos rápidos e conservou a vitória. [Empurrão na Cabine](Lia_Gestos_Carrinho.png)
- No Corredor de Serviço, passaram coleta, equipamento, interruptor, guarda, pausa durante a descida, troca de época durante a guarda e reequipamento imediato. A origem e a direção do feixe ficaram constantes durante as animações. [Demonstração da lanterna](Lia_Gestos_Lanterna.gif)
- Dois percursos automatizados chegaram da Cabine ao epílogo pelo comando de interação, com e sem dicas. Ambos registraram **Memórias 10/10**. O indexador de busca da Unity registrou uma exceção na inicialização. Os ensaios chegaram ao fim.

## Build Windows

A build Windows x64 incluiu **11 cenas**, registrou **zero erros** e gerou **127.780.723 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Conferência manual

1. Na **Cabine**, tente a porta sem chave. No Passado, recolha a chave e um fragmento. Pause durante a coleta e retome. Volte ao Presente, abra a porta e empurre o carrinho até a placa.
2. No painel da Cabine, pressione os controles em sequência e compare o gesto com a resposta do painel. Ao recolher o último fragmento, siga para a saída e confira o retorno do controle ao reiniciar.
3. No **Corredor de Serviço**, recolha a lanterna, use **1** para guardar e reequipe antes de a mão sumir. Use **F** para testar o interruptor. Troque de época durante uma guarda.
4. Na **Manutenção**, recolha e instale o módulo. Na **Sala 2** e no **Arquivo Fechado**, confira os seletores e o leitor. Observe a mão ao usar mecanismos próximos.

A conferência visual com teclado e mouse no executável cobre os encaixes, os gestos em movimento e o ritmo das respostas.
