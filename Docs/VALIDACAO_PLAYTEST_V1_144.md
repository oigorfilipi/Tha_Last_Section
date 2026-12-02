# Validação do playtest v1.144

Base da revisão `fd667ba` (v1.143). Cópia de recuperação em `../Backups/TheLastSection-Restore-v1.143-Pre-Playtest`, com 8.907 hashes conferidos e histórico íntegro.

## Elenco e personagem jogável

- Os clipes de repouso e caminhada de oito NPCs agora usam o referencial do próprio esqueleto. A causa da invisibilidade era a pose sob o piso. O gesto de conversa usava rotações válidas. O ensaio de autoria abriu os oito prefabs e avaliou a altura do rosto em quatro instantes de cada clipe corrigido.
- No executável Windows, os oito NPCs tiveram a malha verificada antes de abrir o diálogo. As caminhadas de Raul e Joana também foram medidas. Em Padrão e Econômica, o teste abriu os oito diálogos e fez as 21 ações opcionais. O depoimento obrigatório de Marta abriu pela mira.
- No prefab `Assets/Prefabs/Jogador.prefab`, a câmera está no pivô dos olhos e vê as três malhas de roupa, pernas e braços. O rosto e o cabelo ficam fora da câmera local. O modelo da lanterna usa o punho direito do rig. O feixe acompanha a mira e considera paredes junto à lente.
- A lanterna usa o modelo original em proporção menor. Na bancada do Passado, a altura da superfície medida foi 0,985 m, com a base do modelo 3 mm acima. O mesmo recurso aparece quando Lia equipa a lanterna.

## Montagem nas cenas

O ensaio gerou 339 entradas de placas, quadros, Canvas em World Space e elementos próximos, nas dez fases. Conferiu candidatas a montagem por face sólida, quatro cantos apoiados, margem em relação a outras peças e ponto de leitura à frente da parede. Foram ajustadas 14 instâncias, contando cada versão de época que recebeu alteração. As alterações ficam em Cabine, Corredor, Sala 2, Saguão, Administração, Arquivo Fechado e A Última Sessão. Os vínculos de interação acompanharam as peças movimentadas.

O inventário do Editor abriu 15 cenas e 155 prefabs. Foram encontrados zero componentes de script ausentes. A lista completa das cenas, dos componentes e dos GUIDs está em `Documentacao/Inventarios/`. O exame de encaixes concentrou-se nos alvos encontrados pela varredura e no posto da lanterna. A revisão visual presencial dos demais adereços faz parte do polimento.

## Corredor de Serviço

| Ensaio | Resultado |
|---|---|
| Planta executada no Editor | 30 células, 29 ligações internas, portas da ala abertas e atalho antigo vedado por Collider. |
| Percurso obrigatório | 59,34 m entre os centros da entrada, das marcas na ordem da ficha e da saída da ala. |
| Capturas Padrão, com efeitos | Luma central de 0,008 com lanterna apagada e 0,118 com lanterna ligada. |
| Capturas Econômica, com efeitos | Luma central de 0,009 com lanterna apagada e 0,118 com lanterna ligada. |
| Capturas sem pós-processamento | Luma central de 0,009 com lanterna apagada e 0,120 com lanterna ligada em ambos os presets. |
| Colisores e interação | A cápsula percorreu as curvas, encontrou a grade fechada com duas marcas e cruzou para ler o registro e avançar à Sala 2 após registrar a terceira. A tinta ficou oculta com luz desligada, fora do cone ou atrás de obstáculo. |

O jogo conserva Posto de Vigia no Passado, ficha, três símbolos e registro na saída. Localize os materiais de inspeção e as luzes individuais em **Estrutura do corredor → Ala de inspeção · labirinto** e no conjunto **Presente**. O GDD tem a planta e a sequência de navegação, com spoilers.

O ensaio do Editor completou a campanha nas rotas com e sem dicas. Cada rota terminou no menu com 10/10 memórias. As duas compilações Windows saíram com as onze cenas habilitadas e zero erros de build.

No executável Windows, o teste usou E para pegar a lanterna apoiada na bancada, F para apagar e acender o feixe, E para confirmar as marcas e E para gravar a memória no registro. A marca escura e a tentativa fora da ordem foram recusadas, e os três pontos de luz locais acenderam após as confirmações válidas.

- [Visão de Lia olhando para baixo](Playtest144-Lia-Corpo.png)
- [Ala com o feixe apagado](Playtest144-Corredor-SemLanterna.png)
- [A mesma posição com o feixe ligado](Playtest144-Corredor-ComLanterna.png)

## Conferência em uma partida

1. Abra o Corredor de Serviço no menu de capítulos se a fase estiver liberada. No posto, alterne para o Passado. Observe Davi antes de conversar, pegue a lanterna na bancada e leia a ficha.
2. Volte ao Presente. Olhe para baixo com e sem a lanterna. Confira a posição da manga, do punho, da roupa e das botas. Compare o trecho da ala com o feixe ligado e desligado. Registre as três marcas e atravesse a grade.
3. Compare os quadros e avisos remontados nas duas épocas. Em uma sessão presencial, registre local, época e captura de qualquer interferência visual adicional.
