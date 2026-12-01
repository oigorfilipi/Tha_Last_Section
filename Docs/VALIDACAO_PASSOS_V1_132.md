# The Last Section · Passos e aterrissagens v1.132

## Superfícies

Lia usa quatro sequências de passos, com quatro amostras por superfície. Madeira, passadeira e metal também têm aterrissagens próprias, totalizando 15 WAV novos. A impulsão usa o som do salto. Os impactos mantêm a intensidade proporcional à velocidade de chegada.

| Material | Onde conferir | Amostras |
|---|---|---:|
| Concreto | Manutenção, Depósito, Corredor de Serviço e pisos principais sem marcação | 4 passos e 1 impacto originais |
| Madeira | Chegada da Cabine, arquivo da Bilheteria e piso de consulta de Helena na Sala 2 | 4 passos e 1 impacto novos |
| Passadeira | Cabine, Bilheteria, Sala 2, Saguão, Administração, Arquivo Fechado e A Última Sessão | 4 passos e 1 impacto novos |
| Metal | Piso da montagem na Última Sessão | 4 passos e 1 impacto novos |

O mixer recebe esses sons em **Efeitos sonoros**. No prefab **Jogador**, os campos **Wood**, **Carpet** e **Metal** recebem os clipes. As amostras novas foram sintetizadas para o projeto em PCM mono de 16 bits a 32 kHz. Os passos duram de 0,167 s a 0,194 s. Cada impacto dura 0,280 s. O pico medido ficou entre 0,360 e 0,640 da escala digital. [Fonte editável dos WAV](../Arte/Audio/gerar-passos.cjs)

## Apoio e revestimentos

As fases têm 17 marcações de superfície em sete cenas. A marcação no piso de madeira da Cabine usa o colisor já existente. As outras 16 usam o tamanho horizontal da própria malha decorativa. Ao emitir um passo ou aterrissar, o **FootstepSurface** aplica um revestimento quando ele está até 10 cm acima do contato. Isso permite passar do piso para uma passadeira no mesmo plano da cápsula. Áreas altas ficam fora da seleção e cenas sem marcação usam concreto. Nenhum colisor precisou ser criado ou redimensionado.

## Verificações

- **Movimento.** Em Play Mode, a cápsula percorreu uma pista isolada com madeira, passadeira, metal e concreto. O ensaio injetou comandos no método de movimento do controlador e verificou as amostras escolhidas, o deslocamento e a reprodução. Foram conferidos caminhada, corrida, agachamento e o descarte de um revestimento suspenso a 45 cm.
- **Salto e pausa.** O ensaio registrou uma impulsão e uma aterrissagem no metal, com o contador de passos estável durante o salto. A pausa bloqueou reprodução e deslocamento.
- **Geometria.** A comparação das sete cenas com a v1.131 mostrou somente as 17 marcações e seus vínculos em GameObjects. A geração em pasta isolada reproduziu por SHA-256 os 15 WAV.
- **Campanha.** As rotas sem dicas em Padrão e com dicas em Econômica concluíram as dez fases e chegaram ao epílogo com 10/10 memórias.

## Windows

As duas compilações Windows x64 incluíram 11 cenas com zero erros. O executável de teste iniciou em Direct3D 11 com Windows.Gaming.Input. A reabertura do perfil no Editor confirmou as dez memórias e as preferências. Os 225 arquivos do ZIP foram conferidos individualmente por SHA-256. O pacote tem 58.167.077 bytes e SHA-256 `85a94bec36d4492a887f4b76fc8b3362c526c39b8d4fd7137b7c2484e4bbbb02`.

## Roteiro de escuta

1. Na Cabine, caminhe pela madeira da entrada ao lado da passadeira e atravesse para o centro. Compare os timbres caminhando e em movimento agachado.
2. No Corredor de Serviço, corra alguns metros em um trecho livre e pule antes do posto. Ouça a impulsão, o intervalo no ar e a batida no retorno ao concreto.
3. Em A Última Sessão, compare o piso de montagem com a passadeira próxima. Pause no meio de um salto e continue antes de tocar o piso.

A escuta humana e a reprodução desses percursos com teclado e mouse no executável seguem pendentes. [Status e percentuais](STATUS.md#quanto-falta-na-reestruturação)
