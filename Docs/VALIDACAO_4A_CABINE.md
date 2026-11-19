# Validação da prova visual na Cabine

## Resultado na v1.65

A prova usa a cena `Assets/TheLastSection/Scenes/CinemaPrototipo.unity`. Onze materiais Toon cobrem a arquitetura, as poltronas, as mãos, o projetor, a chave, os fragmentos, o carrinho, a placa de pressão e o painel. Os materiais têm três faixas de iluminação. O preenchimento e a emissão dos itens claros ajudam a distinguir as pistas nas áreas de sombra. As luzes principais da cena estão configuradas com sombras duras.

O Presente usa a paleta azulada. No Passado, o passe **Preto e branco da Cabine** converte a imagem da câmera para tons de cinza. A opção de pós-processamento continua controlando os efeitos opcionais. O cartão **PASSADO** tem sua própria variante em cinza. O foco do Passado usa uma luz Spot de 66° como amostra do tipo de feixe da lanterna.

## Verificações executadas

| Verificação | Resultado |
|---|---|
| Materiais e cena | Foram conferidos 59 slots de malha da cena e 123 overrides de materiais em instâncias. A placa de pressão aponta para o material Toon de estado ativo. A inspeção preservou os vínculos do puzzle, os volumes de colisão e os arquivos das outras cenas. |
| Renderers | O passe está registrado em `PC_Renderer` e `Mobile_Renderer`. Seu componente está ligado apenas à câmera de jogo da Cabine e consulta a época do projetor. |
| Compilação C# | Os 95 scripts compilaram para Player e Editor com referências locais da Unity. |
| Compilação HLSL | Passaram 20 estágios de vértice e fragmento em Direct3D 11 com os includes da URP 17.6 instalada. A matriz cobriu Forward, Forward+, sombras, profundidade, normais, névoa e o passe monocromático. O teste foi feito fora do Editor. |
| Lógica de jogo | Passaram 36 verificações isoladas da Cabine e 53.367 asserções de regressão da campanha com substitutos das APIs da Unity. |
| Editor | A consulta a WMI retornou erro de acesso a CIM nesta sessão. A última execução em lote encerrou com a falha `wmiOpened` durante a inicialização. Importação, imagem em jogo, legibilidade e tempo de GPU seguem pendentes. |

## Teste em jogo

Abra **MenuPrincipal** e selecione **Cabine**. Para conferir só esta fase, também é possível abrir `CinemaPrototipo.unity` e pressionar Play. Use **E** com a mira no projetor para alternar de época.

| Configuração | Conferência esperada |
|---|---|
| Padrão com efeitos ligados | O Presente fica azulado. O mundo e o cartão do Passado aparecem em cinza. As sombras da luz principal e dos focos destacam as faixas de tom. |
| Padrão com efeitos desligados | O Presente conserva a paleta e o Passado continua em preto e branco. Confira superfícies, névoa e placas de mundo. |
| Econômica com efeitos ligados | As três faixas e o preto e branco continuam visíveis. A sombra principal é mantida e os focos continuam iluminando os objetos. |
| Econômica com efeitos desligados | As duas épocas seguem distintas. Nenhum material fica rosa e os símbolos continuam fáceis de reconhecer. |

Em cada configuração, confira se a chave e o fragmento continuam distinguíveis no Passado. No Presente, empurre o carrinho até a placa, observe a mudança de material e confira estrela, círculo e lua no painel. Conclua uma tentativa para testar a passagem à Bilheteria e repare se a Bilheteria mantém sua própria direção visual.

### Enquadramento e custo

Compare as quatro configurações no mesmo ângulo da câmera e na mesma resolução. Use o **Frame Debugger** para localizar o passe **Preto e branco da Cabine** no Passado e conferir o retorno à renderização colorida no Presente. Use o **Profiler** para registrar os tempos de CPU e GPU. Para comparar o custo total da entrega, use o mesmo percurso na v1.64 e na v1.65. Registre o equipamento, a resolução, a qualidade e o estado dos efeitos em cada captura.

A v1.66 faz o passe solicitar a cópia da cor da câmera do Passado. Isso cobre o caso em que a migração do Full Screen Pass desliga `fetchColorBuffer` nos assets. Repita a verificação das quatro combinações na versão atual. O [roteiro da integração 4C](VALIDACAO_4C_CABINE.md) inclui as peças e o percurso da Cabine após a aplicação do kit.

## Referências técnicas

- [Iluminação adicional no Forward e no Forward+](https://docs.unity3d.com/6000.0/Documentation/Manual/urp/use-built-in-shader-methods-additional-lights-fplus.html)
- [Full Screen Pass Renderer Feature da URP](https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@17.0/manual/renderer-features/renderer-feature-full-screen-pass.html)
