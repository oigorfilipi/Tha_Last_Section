# Layout editável da Cabine ampliada

O blockout está disponível no projeto Windows para comparação. A v1.91 usa a planta e os mecanismos da campanha em `CinemaPrototipo.unity`. Abra [o roteiro integrado](VALIDACAO_7_CABINE.md#cabine-ampliada-na-campanha) para testar o puzzle.

Entrega da etapa 7, em 24/11/2026. A cena de ensaio é `Assets/TheLastSection/Scenes/CabineAmpliada/CabineAmpliada.unity`. Ela reaproveita o jogador, o carrinho, as poltronas Aurora e os materiais do projeto. A circulação usa paredes, pisos, vãos e colisores gravados na própria cena.

| Área | Função no percurso |
|---|---|
| Chegada | Um hall de 10 × 4,5 m conduz ao pórtico central. O projetor fica perto da última fileira e fora do caminho de entrada. |
| Sala de projeção | A sala de 15,6 × 11,4 m distribui 24 poltronas em quatro fileiras. O corredor central orienta para a tela, e as laterais levam aos acessos de cada época. |
| Área técnica | O setor tem espaço para contornar e empurrar o carrinho, bancadas junto às paredes e uma faixa entre a grade e a saída. O lado oeste recebe os pontos de investigação do Passado. |

No **Passado**, o acesso oeste leva aos pontos do programa, da chave e do primeiro fragmento. No **Presente**, o acesso leste passa pela porta técnica e pelo carrinho. A grade divide a área de manobra da bancada do painel e da saída. Os marcadores indicam a posição prevista dos elementos do puzzle.

A bancada de rebobinagem fica junto à divisória, com espaço livre à frente da porta técnica. O carrinho percorre os mesmos **1,90 m** até o marcador da placa. A folga lateral à direita na posição inicial passa de aproximadamente **1,06 m** na referência anterior para **1,93 m** no protótipo.

## Importar no projeto principal

1. Extraia `Cabine_Ampliada_Unity.zip` na raiz de `My project`, no mesmo nível de `Assets` e `ProjectSettings`. Mantenha os arquivos `.meta` junto à cena. Os caminhos do pacote são novos.
2. Abra **Assets → TheLastSection → Scenes → CabineAmpliada → CabineAmpliada**. O grupo **Arquitetura compartilhada** contém as três áreas. O ícone do olho ao lado de **Coberturas** oculta o teto na Scene View para revisar a planta.
3. Entre em **Play Mode** para caminhar e empurrar o carrinho com o controlador do projeto. O Presente inicial deixa as duas passagens abertas. Contorne o carrinho à direita e empurre à esquerda até o marcador da placa. A cena é um ensaio de circulação, com a placa, os itens e a saída representados por marcadores.
4. Para verificar os bloqueios, saia do Play Mode e ative **Porta técnica · ative para testar fechada** ou **Grade · ative para testar fechada**, dentro de **Presente**. Execute o ensaio novamente. Para testar o Passado, desligue **Presente** e ligue **Passado** na Hierarchy antes de apertar Play.

O pacote adiciona a cena de ensaio à pasta de cenas. A integração com os mecanismos, os clips e os gatilhos da campanha ocorre a partir da cópia funcional mais recente, após conferir este layout na Unity.

## Evidências

A cena passou na inspeção de **518 objetos serializados**, incluindo os vínculos de hierarquia, os arquivos de origem dos prefabs e os colisores. A simulação de 5 cm usou a altura de **1,78 m**, o raio de **0,34 m** e o volume do carrinho. Os oito casos cobriram chegada nas duas épocas, acesso à chave, isolamento do setor técnico no Passado, bloqueios com porta ou grade fechada, acesso ao carrinho e rota de saída após o deslocamento. A varredura de 1,90 m do carrinho passou.

A entrega do ZIP usou a `main` publicada, commit `92a4367`, e o registro de circulação da v1.90. Na v1.91, a Unity 6000.6.6f1 abriu o blockout em uma cena temporária na cópia Windows e confirmou os grupos e os componentes. Os testes da campanha usam `CinemaPrototipo`. [Roteiro integrado](VALIDACAO_7_CABINE.md#cabine-ampliada-na-campanha)
