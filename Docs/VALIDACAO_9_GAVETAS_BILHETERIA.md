# Bilheteria · Gavetas e registro de retirada

A v1.118 revisa as três gavetas do arquivo da fila B no Presente. As etiquetas C-26, C-42 e C-17 identificam as séries. A tentativa errada mantém as folhas fechadas e orienta a releitura das pistas.

| Recurso | Edição |
|---|---|
| [Prefab Gaveta de bilheteria](../Assets/TheLastSection/Prefabs/Gaveta%20de%20bilheteria.prefab) | A **Folha** leva quatro BoxColliders. A frente cobre a região do puxador, e os outros três cobrem o fundo e as laterais. |
| [AbrirGavetaBilheteria.anim](../Assets/TheLastSection/Animations/AbrirGavetaBilheteria.anim) | Seis chaves a 60 fps nos quadros **0, 3, 10, 22, 33 e 42**. O curso de **46 cm em 0,70 s** combina partida suave, movimento contínuo e desaceleração no batente. |
| [GavetasDaBilheteria.overrideController](../Assets/TheLastSection/Animations/GavetasDaBilheteria.overrideController) | As três instâncias usam o novo clipe. A Administração recebeu a própria variante na v1.119. [Gaveta da Administração](VALIDACAO_9_GAVETA_ADMINISTRACAO.md) |
| [Gaveta da bilheteria.wav](../Assets/TheLastSection/Audio/Gaveta%20da%20bilheteria.wav) | Efeito original sintetizado, mono de 32 kHz e 0,65 s. O evento do quadro 3 aciona o áudio 3D pelo grupo **Efeitos**. O som tem destrave, atrito e batida de fim de curso. |

A pasta fica inclinada e apoiada na bandeja da gaveta escolhida em **CasoBilheteria**. O ponto de leitura acompanha a pasta e se ativa quando **Abrir** chega ao fim. A troca de época conserva a posição da folha. No Passado, o HUD manda voltar ao Presente para recuperar o registro.

[Gaveta C-42 aberta em Play Mode](Bilheteria_Gaveta_C42.png)

## Verificações na Unity

- O raio acertou o canhoto, o mapa e as três gavetas. Sem as duas pistas ou com um código incorreto, a abertura e o som permaneceram inativos.
- Durante a abertura, a frente, a caixa de colisão e a pasta tiveram **16,2 cm** de deslocamento na mesma amostra. O áudio tocava e o ponto de leitura permanecia inativo. Passaram a tentativa de reacionar, a pausa e a troca de época durante o movimento.
- Com os **46 cm** concluídos, o raio alcançou a pasta e abriu o registro das 22h17. O Passado bloqueou a leitura. Reiniciar restaurou as três folhas fechadas e conservou a memória. Um ensaio com a solução ajustada para a esquerda conferiu a pasta na gaveta correspondente.
- Dois percursos automatizados, com e sem dicas, concluíram a Bilheteria, avançaram à Manutenção e chegaram ao epílogo com **Memórias 10/10**.

O indexador de pesquisa do Editor registrou uma exceção na inicialização. O ensaio de Play Mode e os percursos terminaram.

## Build Windows

A build Windows x64 empacotou **11 cenas**, com **zero erros** e **128.475.590 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Layout editado em 02/12/2026

O colisor da instância **Guichê 1** termina no tampo, a 1,139 m do piso. Assim, a mira alcança o canhoto no Presente. O **Carimbo de sessão** fica no Passado, em uma prateleira na parede esquerda, a 1,05 m da posição anterior ao longo da parede para livrar a mira da carcaça do projetor. O grupo **Segredos - Bilheteria** tem um ponto vazio no Presente e um coletável no Passado.

A **Gaveta de apoio** é uma interação de cenário. A **C-42** pertence ao arquivo da fila B e revela o registro das 22h17 após a leitura do canhoto e do mapa e o fim da abertura.

O ensaio isolado em Play Mode verificou três ângulos do canhoto, a troca de época para ler o mapa, a circulação até a prateleira, a coleta do carimbo na Coleção e a conclusão da fase pela leitura do registro. O ensaio usou o raio da câmera e o método de interação do jogador.

## Conferência manual

1. Abra **Bilheteria**, leia o canhoto no Presente e o mapa no Passado. Consulte as duas pistas com **J**.
2. No arquivo da fila B, tente uma série incorreta. Abra a gaveta correta e observe o curso, o som e a pasta em movimento. Pause durante a abertura com **Esc** e retome.
3. Mire na pasta depois do batente e abra o registro das **22h17**. Avance à Manutenção e retorne à Bilheteria para conferir as pistas pendentes e as três gavetas fechadas.
4. O enquadramento em movimento e o volume espacial ainda aguardam a conferência com teclado e mouse no executável.
