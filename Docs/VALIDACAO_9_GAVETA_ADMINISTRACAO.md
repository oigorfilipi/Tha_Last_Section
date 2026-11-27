# Administração · Gaveta do protocolo

A v1.119 revisa o gabinete do Presente. A hipótese sustentada pelos documentos aciona a gaveta. A pilha de processos acompanha a bandeja, apoiada sobre o fundo. Ao fim da abertura, aparece a faixa de aproximação no piso e a mira na cópia libera a leitura que conduz ao Arquivo Fechado.

| Recurso | Edição |
|---|---|
| [Gaveta de protocolo.prefab](../Assets/TheLastSection/Prefabs/Gaveta%20de%20protocolo.prefab) | **Folha** leva o colisor da frente, o fundo e as duas laterais. Na cena, a pilha e a **Cópia do protocolo** são filhas da folha. |
| [AbrirGavetaAdministracao.anim](../Assets/TheLastSection/Animations/AbrirGavetaAdministracao.anim) | Seis chaves a 60 fps nos quadros **0, 4, 13, 27, 37 e 48**. A folha percorre **46 cm em 0,80 s**, com aceleração contínua e frenagem até o batente. |
| [GavetaDaAdministracao.overrideController](../Assets/TheLastSection/Animations/GavetaDaAdministracao.overrideController) | Aplica o clipe à Administração. O quadro aciona o estado **Abrir**. |
| [Efeito da gaveta](../Assets/TheLastSection/Audio/Gaveta%20da%20bilheteria.wav) | O quadro 4 dispara o efeito 3D no grupo **Efeitos**. A afinação de **0,88** deixa a mesma amostra mais grave e alonga a batida para acompanhar o curso da gaveta. |

**Esc** congela a abertura. Trocar de época conserva a pose. O HUD orienta a voltar ao Presente se a gaveta estiver abrindo ou aberta. A faixa permanece presa ao gabinete no piso, e a cópia só aceita leitura com o estado **Abrir** concluído.

[Protocolo na bandeja aberta em Play Mode](Administracao_Gaveta_Protocolo.png)

## Verificações na Unity

- A amostragem a 240 Hz conferiu as tangentes de aceleração e frenagem e o curso de 46 cm sem recuo.
- Em Play Mode, o colisor da frente, a pilha e a caixa de leitura avançaram juntos. Na amostra de **15,6 cm**, o efeito tocava e a leitura permanecia inativa. A pausa congelou a posição e suspendeu o áudio. A troca de época durante o curso conservou a pose e retomou o movimento ao voltar ao Presente.
- Na posição final, a cápsula encostou na frente móvel e a mira alcançou o protocolo por cima da borda. A faixa apareceu na mesma posição do piso. No Passado, o protocolo e a faixa ficaram inacessíveis.
- Duas campanhas, com e sem dicas, passaram pelas recusas do quadro, leram o protocolo, avançaram ao Arquivo Fechado e chegaram ao epílogo com **Memórias 10/10**.
- Em outro processo, o perfil manteve as dez memórias. A nova visita começou com a gaveta fechada, a faixa oculta e **0/3** documentos.

## Build Windows

A build Windows x64 empacotou **11 cenas**, com **zero erros** e **128.479.588 bytes**. O executável abriu o menu inicial em Direct3D 11 no perfil isolado.

## Conferência manual

1. Leia os três documentos e abra o quadro no Presente. Teste uma ordem e uma hipótese incorretas. Confirme a hipótese sustentada pelas fontes.
2. Pause durante a abertura, retome e aproxime-se pela faixa. Mire para baixo na cópia, por cima da frente da gaveta. Use **E** para ler.
3. Avance ao **Arquivo Fechado**. Depois, abra a Administração novamente para conferir a gaveta fechada, a faixa oculta e a memória que foi gravada.
4. A mira em movimento, a aproximação pelo corredor e a escuta do efeito aguardam a conferência com teclado e mouse no executável.
