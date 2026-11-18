# Validação 2D · Integridade gráfica da URP

## Resultado na v1.54

O perfil global tinha nove subassets fora da lista `components`. Quatro apontavam para GUIDs de script ausentes e cinco tinham `m_Script: {fileID: 0}`. A busca por GUID e fileID confirmou a falta de referências a esses subassets. A remoção preserva a lista e os valores dos 19 componentes usados pelo jogo.

O bloco `probeVolumeResources` de `PC_Renderer.asset` continha os sete GUIDs antigos. O pacote instalado URP 17.6.0 declara o campo obsoleto em `Runtime/Deprecated.cs`. A implementação atual consulta `ProbeVolumeDebugResources` e `ProbeVolumeRuntimeResources` pelas configurações globais. As referências atuais de shaders, mesh, textura e compute shader resolvem. Ambos os Render Pipeline Assets selecionam Legacy Light Probes.

| Verificação | Resultado |
|---|---|
| Perfil padrão | Os 19 componentes registrados e seus parâmetros correspondem à v1.53. Os nove subassets removidos estavam fora dessa lista. |
| Renderers e perfis | Os GUIDs nos sete assets gráficos inspecionados resolvem. Foram conferidos o perfil global, o perfil por qualidade, as configurações globais, os dois URP Assets e seus Renderers. |
| Padrão | O nível PC do Standalone aponta para `PC_RPAsset` e `PC_Renderer`, com escala 1, SSAO ativo e sombras de luzes adicionais. |
| Econômica | O nível Mobile aponta para `Mobile_RPAsset` e `Mobile_Renderer`, com escala 0,8 e sem SSAO ou sombras de luzes adicionais. |
| Pós-processamento | A preferência continua em `GameGraphicsSettings` e chega ao Renderer pela configuração de câmera. Foram conferidas as ligações da câmera do jogador e da câmera de A Última Sessão. |
| Compilação | Os 93 scripts passaram nas configurações Player e Editor com as referências Unity instaladas. |
| Unity 6000.6.6f1 | Importação, Console e Play Mode pendentes. A revisão usou os arquivos locais e a compilação isolada. O bloqueio de licenciamento das tentativas anteriores continua registrado nos roteiros de 2C.3. |

## Validação no Editor

1. Abra o projeto com Unity 6000.6.6f1 e espere a importação dos assets. Em **Project**, selecione **Assets → Settings → DefaultVolumeProfile**. Confira se o Inspector exibe Bloom, Vignette, Color Adjustments e os outros componentes da URP. Confira o Console por ocorrências novas de **Missing Script**, erro de shader ou exceção de volume.
2. Abra **MenuPrincipal**. Em **Configurações**, teste **Padrão** e **Econômica** com o pós-processamento ligado e desligado. Use **Aplicar** a cada troca. Compare a cena na mesma posição e resolução para distinguir efeitos de câmera das diferenças entre os Renderers.
3. Nas duas qualidades, troque de época na **Cabine** e revele as marcas com a lanterna no **Corredor de Serviço**. Verifique as sombras e se a iluminação necessária para o quebra-cabeça permanece legível.
4. Confirme a projeção em **Sala 2** e a transição para a câmera de **A Última Sessão**. Reabra o jogo e confirme a qualidade e o pós-processamento salvos.
5. Registre a cena, o modo gráfico e a mensagem exata para qualquer erro do Console. Junte o resultado à validação em jogo antes de encerrar a etapa 2.

A [revisão do mapa da Cabine](VALIDACAO_3A_CABINE.md) foi autorizada e entregue em v1.55. Os casos gráficos acima permanecem pendentes no Editor.
