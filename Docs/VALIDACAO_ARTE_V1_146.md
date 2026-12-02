# Revisão artística do Cine Aurora — v1.146

O ponto de restauração preserva a v1.145 no commit `eb76f29`. Foram conferidos 9.053 arquivos e a integridade do histórico. A campanha continua nas dez fases existentes. [Recuperação](BACKUP_E_RECUPERACAO.md)

## Manutenção e Corredor de Serviço

A agulha de alinhamento ficava baixa, afastada do abajur, com pouco contraste contra a parede. O estojo agora repousa na bancada. Latão, feltro escuro e aço separam visualmente a relíquia do suporte. A mira de pé encontrou o colisor a 1,08 m. No Windows, recolher com **E** gravou a descoberta e retirou a peça da cena nos perfis Padrão e Econômico. Um segundo processo confirmou a persistência da Coleção após Novo Jogo.

No corredor da captura, a luminária de emergência aparecia solta de um lado, os dutos atravessavam o vão e a faixa seguia até uma parede. A luminária agora se apoia na face interna, as calhas usam trechos com suportes e a faixa vira na abertura. A luz do registro aponta para baixo e o orçamento local reserva 512 px para o feixe da lanterna e 256 px por foco auxiliar. O perfil Econômico limita também o maior mapa de sombra auxiliar a 512 px, para que um foco só não preencha o atlas inteiro de 1024 px. O corredor mantém as 30 células e as três marcas de Inês. Em Play Mode, o trecho medido saiu de luminância 0,008 para 0,118 ao ligar a lanterna no perfil Padrão, numa escala de 0 a 1.

[Comparação da bancada e capturas de Play Mode](Arte146-Comparacoes.jpg) · [Vistas de inspeção das dez fases](Arte146-Inspecao.jpg)

## Inspeção por ambiente

| Ambiente | Conjuntos de referência | Colisores de construção na amostra | Resultado do passe |
|---|---:|---:|---|
| Cabine | 32 | 28 | Bancadas e armário de arquivo com frentes, ferragens e recuo. Projetor e carretéis compartilhados. Grade e placa testadas pelo carrinho. |
| Bilheteria | 9 | 8 | Base do arquivo com portas e pés. Gavetas conservam as frentes equivalentes e revelam a pasta só na abertura correta. |
| Manutenção | 13 | 11 | Abajur e refletor com materiais próprios. Agulha acessível no tampo, com estojo baixo e colisor centrado. |
| Depósito | 15 | 11 | Caixas azul e âmbar com travessas, alças e fechos. Física e pontos de encaixe atualizam com a mesma raiz. |
| Corredor de Serviço | 6 | 59 | Montagens da emergência e do teto ajustadas. Faixa acompanha a entrada da ala. Penumbra e leitura das marcas conferidas. |
| Sala 2 | 25 | 10 | Caixilho de consulta e três imagens distintas para os resultados de projeção. |
| Saguão | 9 | 15 | Caixilho do relatório e duas poltronas de espera novas. A bomboniere orientou a paleta de metal, madeira e latão. |
| Administração | 8 | 9 | Moldura da fonte de encerramento, com o ponto de consulta e as transições preservados. |
| Arquivo Fechado | 6 | 8 | Latas identificáveis por tampa, junta, ficha e presilhas. Os pontos de seleção e a tampa do rolo B continuam acessíveis. |
| A Última Sessão | 52 | 10 | Latas dos rolos montados e quatro planos encenados com o elenco do Aurora. |

A varredura procurou inclinações em paredes e elementos estruturais e encontrou zero desvios nos colisores da amostra. As 40 capturas de inspeção cobrem enquadramentos de entrada e detalhe com os conjuntos de cada época. Essas imagens de cena usam a câmera de auditoria. Consulte as capturas de Play Mode para a iluminação, a lanterna e as projeções em operação.

## Modelos e animação

A oficina Blender guarda nove coleções editáveis. Os FBX estão em `Assets/Art/Acabamento`, os materiais Toon em `Assets/Materials/Acabamento` e as montagens em `Assets/Prefabs/Acabamento`. A fonte preserva as partes do projetor, carretéis, caixa reforçada, fichário, abajur, canaleta, caixilho, lata e poltrona. Os mecanismos mantêm os identificadores de asset e as referências nativas.

O Animator de Lia continua responsável pelas poses base. Alcance, pressão e coleta usam seis chaves de peso do contato por clipe. A pose por cinemática inversa usa o ponto de mira ou a face de colisão e limita a extensão dos braços. O ensaio físico do carrinho mediu de 8,5 a 9,3 cm entre o pulso e o alvo da palma durante o empurrão. A rotação final e a geometria da mão devem ser observadas também com o carrinho de lado e com a lanterna na mão.

[Abrir a oficina Blender](../Arte/Acabamento/Oficina%20do%20Cine%20Aurora.blend) · [Guia técnico de Lia](../Documentacao/Tecnica.md#contato-das-mãos-de-lia)

## De onde vêm as imagens das telas

A Sala 2 e a sequência final usavam painéis ilustrados locais que já representavam acontecimentos da história. A montagem no Blender troca esses desenhos por fotogramas com o elenco e os adereços do jogo.

| Tela | O que é exibido | Função na história e na jogabilidade |
|---|---|---|
| Sala 2, outro fotograma | O corredor vazio | A projeção está em outro trecho do rolo. |
| Sala 2, lente incorreta | O enquadramento da entrega fora de foco | A lente precisa ser corrigida. A imagem perde os contornos das pessoas e da lata. |
| Sala 2, combinação correta | Helena entrega a lata lacrada a Inês. Marta observa atrás do visor. | O fotograma 17, às 22h17 e com lente de 50 mm, comprova a entrega e identifica a testemunha do Saguão. |
| A Última Sessão, rolo A | Orlando, operador, e Marta, espectadora | Os depoimentos registram o trabalho e a importância do Aurora para quem frequentava o cinema. |
| A Última Sessão, rolo B | Inês, bilheteira, e Helena, projecionista | Os dois testemunhos explicam como o filme foi preservado e concluem a busca de Lia. |

Os planos são imagens fixas montadas pela sequência original da Unity, com os mesmos depoimentos, legendas e vínculo ao epílogo. O arquivo editável traz câmeras, luzes, adereços, personagens e lente de profundidade de campo. [Abrir a fonte dos fotogramas](../Arte/Acabamento/Filme%20restaurado%20do%20Cine%20Aurora.blend)

## Validação e retomada

A auditoria nativa abriu 11 cenas jogáveis e 164 prefabs. Os objetos da campanha e os prefabs carregaram com zero componentes ausentes. O ensaio em Unity percorreu as dez fases com e sem dicas e conferiu a lanterna, a combinação da Sala 2, a passagem entre capítulos e o epílogo.

O Windows confirmou a ordem das três marcas de Inês, a rejeição da tentativa inválida, a leitura com a lanterna e o registro da memória do Corredor. As duas rotas da Coleção registraram seis relíquias, três documentos e três referências. O filme final foi conferido integralmente no Padrão e com a opção de pular no Econômico. As duas opções chegaram ao mesmo epílogo e a dez memórias.

### Conferência manual na Unity

1. Abra a **Manutenção** com um perfil separado que ainda não tenha a agulha. No Presente, mire no estojo ao lado do abajur, pressione **E** e abra **Conquistas → Coleção**. Volte depois de reabrir o jogo e confira o registro salvo.
2. No **Corredor**, use a Game View em **Fit** ou 100%. Na entrada da ala, compare o feixe a partir das bordas da porta e confira a fixação da luminária e das calhas. Repita no perfil Econômico. Leia as marcas na ordem e teste a saída.
3. Na **Cabine** e no **Depósito**, empurre de frente e de lado. Observe os pulsos enquanto começa, solta e retoma o empurrão. No Depósito, repita com a lanterna equipada num perfil que já possua o item. Confira as mãos nos botões baixos da Bilheteria e nos seletores da Sala 2.
4. Na **Sala 2**, confira as três imagens a partir da marca na passadeira. Na sequência final, veja se os quatro retratos e as legendas se leem da fileira de observação. Avalie o contraste das duas épocas na tela usada para apresentar.
5. Caminhe pelo perímetro de cada sala e ensaie as interações opcionais fora dos trajetos medidos. Observe pés de móveis, quinas, vãos e transições entre apoios ao mudar a época.
