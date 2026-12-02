# NPCs, montagem e Bilheteria na v1.145

A revisão parte de `b2695e5` (v1.144). O backup em `../Backups/TheLastSection-Restore-v1.144-Pre-Cenario` passou na conferência de 8.981 arquivos e na verificação do histórico Git.

## Personagens

Helena, Inês, Raul, Davi, Orlando, Joana, Nora, Samuel e Marta permanecem nas suas estações. Os prefabs guardam a pose parada, com os braços relaxados. O giro pode começar quando Lia abre o diálogo. A posição do personagem e a pose de cada osso permanecem fixas. Ao terminar o giro, o modelo mantém a orientação até a próxima conversa.

O componente `NpcRoutine` guarda o pivô do modelo, seu eixo local de frente e a velocidade do giro. `PlayerOptionalActions` chama o componente ao abrir uma conversa opcional. `LobbyRun` faz o mesmo para Marta. O depoimento no Saguão continua integrado à coleta das três fontes.

## Montagem e circulação

| Local | Correção |
|---|---|
| Cabine, hall | A ficha fica presa à parede. O balcão ganhou tampo, friso e rodapé de um prefab do cinema. A moldura decorativa tem uma parede própria e área livre em torno da leitura opcional. |
| Cabine, área técnica | A rebobinadeira tem bancada própria. A estrutura da tampa de Helena recebeu acabamento lateral e superior ao redor das guias. |
| Bilheteria | O aviso foi colocado no Guichê 2. A gaveta auxiliar ficou na área de serviço, com a abertura voltada para a circulação. |
| Saguão | O relatório está fixado na parede. O cartaz decorativo saiu da área dos avisos. As lixeiras foram encostadas em trechos livres, fora dos batentes e pilares. |
| Dez fases jogáveis | As dez molduras do kit foram conferidas contra os colisores das paredes por quatro pontos, com profundidade reduzida. As dez rebobinadeiras foram conferidas com raios verticais até as superfícies de apoio. |

## Bilheteria

A pasta de C-42 continha um papel visível mesmo com a interação inativa. `TicketOfficeRun.Awake` oculta o conjunto visual e a leitura. O `TicketOfficeDrawer` chama `RevealRecord` quando a abertura da gaveta correta chega ao fim. A pasta e a leitura aparecem juntas. As três etiquetas permitem cruzar o código com o canhoto e o mapa.

## Conferência em jogo

- No Saguão, leia o relatório montado na parede, mude de época e converse com Marta.
- Na Bilheteria, pare diante do arquivo antes de ler as duas pistas. Consulte as duas fontes, tente uma gaveta errada e abra a correta. A pasta aparece só depois do curso de abertura.
- Na Cabine, leia a ficha na parede do hall e recupere o fragmento no compartimento de Helena. A bancada da rebobinadeira fica no fundo da área técnica, fora das guias.

O Play Mode concluiu as duas campanhas, com e sem dicas, com 10/10 memórias. O inventário abriu 15 cenas e 155 prefabs sem scripts ausentes. As duas compilações Windows incluíram as onze cenas jogáveis e terminaram com zero erros de build.

No Windows, cada um dos nove personagens permaneceu em repouso por 312 quadros de teste, cerca de 5,2 segundos a 60 quadros por segundo. As duas qualidades passaram na comparação de posição, orientação e pose antes da conversa. Depois de E, o personagem se voltou para Lia sem deslocar os pés nem mudar a pose. As 21 ações opcionais e o depoimento de Marta foram concluídos em Padrão e Econômica.

- [Arquivo antes das pistas](Cenario145-Gavetas-fechadas.png)
- [Registro depois da abertura](Cenario145-Registro-revelado.png)
- [Relatório do Saguão montado na parede](Cenario145-Relatorio-na-parede.png)
- [Marta voltada para Lia durante o depoimento](Cenario145-Marta.png)
