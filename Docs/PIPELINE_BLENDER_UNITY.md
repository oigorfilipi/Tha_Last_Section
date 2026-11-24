# Fluxo Blender → Unity

A prova da etapa 3 usa uma alavanca de bancada low-poly. O Blender 5.2.2 LTS foi executado no PowerShell do Windows e gerou os dois arquivos. A Unity 6000.6.6f1 importou o FBX e aprovou a prova no Editor em 23/11/2026.

| Arquivo | Função |
|---|---|
| [AlavancaDeProva.blend](../Arte/BlenderUnity/AlavancaDeProva.blend) | Fonte editável com malhas, materiais, pivô e Action. |
| [AlavancaDeProva.fbx](../Assets/TheLastSection/Provas/BlenderUnity/AlavancaDeProva.fbx) | Modelo com animação para importar na Unity. |
| [gerar_prova.py](../Arte/BlenderUnity/gerar_prova.py) | Gera e exporta a prova a partir de uma sessão nova do Blender. |
| [BlenderProofValidator.cs](../Assets/TheLastSection/Editor/BlenderProofValidator.cs) | Comando do Editor que confere dimensões, hierarquia, pivô, materiais e poses do clip importado. |

## Fonte e exportação

- Modele em metros, com escala de unidade 1, origem da Base no plano de montagem e pivôs nomeados nos eixos mecânicos. As dimensões da Base são **26 × 18 × 3 cm** no Blender em X, Y e Z. O pivô **Eixo** fica **6,5 cm** acima do plano, e **Haste** e **Pegador** são seus filhos.
- A Action **AcionarAlavanca** grava três chaves no eixo X, nos frames **1**, **13** e **25**, com ângulos **−35°**, **35°** e **−35°**. A duração é 1 s a 24 fps. No Blender, selecione **Eixo** e abra **Dope Sheet → Action Editor** para editar as chaves.
- Guarde o `.blend` em **Arte**. Exporte o `.fbx` para **Assets**, com escala global 1, unidades aplicadas, **Forward −Z**, **Up Y** e animação amostrada a cada frame. O Blender conserva as três chaves editáveis e o FBX guarda as 25 amostras da exportação. [Opções do exportador FBX](https://docs.blender.org/api/5.2/bpy.ops.export_scene.html)
- Mantenha a malha de cada parte com origem coerente e os nomes dos filhos estáveis ao atualizar o modelo. Configure os materiais finais e os componentes de gameplay no prefab Unity. Para uma máquina maior, valide primeiro o pivô e o volume em movimento com uma cópia de cena.

## Gerar a prova

Os arquivos da tabela já existem. Caso seja necessário gerar novamente, use um checkout separado em que os dois arquivos de saída ainda não existam. O gerador recusa sobrescrever uma prova existente.

```powershell
& 'I:\Aplicativos\Blender\blender.exe' --background --factory-startup --offline-mode --python-exit-code 1 --python 'I:\1 - Projetos Pessoais\Jogos\ProvaGabriel-V2\My project\Arte\BlenderUnity\gerar_prova.py'
```

Na execução bem-sucedida, o Blender informa **BLEND_OK** e **FBX_OK**. O acesso direto ao Blender a partir do Codex retornou **0xC0000022**. Para a execução local, use o PowerShell do Windows.

## Conferir no Editor

1. Abra o projeto com a Unity 6000.6.6f1 e aguarde a importação. Na janela **Project**, selecione **Assets → TheLastSection → Provas → BlenderUnity → AlavancaDeProva**. Expanda o FBX para conferir a malha e o clip.
2. No Inspector confira **Scale Factor 1**, **Convert Units** e a importação de materiais. Na aba **Animation**, habilite **Import Animation** se estiver desligado. Use **Apply** se alterar alguma opção. [Importação de modelos](https://docs.unity3d.com/kr/current/ScriptReference/ModelImporter.html)
3. Escolha **Tools → The Last Section → Validar prova Blender**. A opção testa o asset em uma cena de prévia temporária. O Console e `Logs/BlenderUnity-Prova.log` mostram o tamanho em X/Y/Z, a duração, a rotação entre as poses e os materiais quando o resultado começa com **PROVA_BLENDER_OK**.
4. Para conferir a aparência, arraste o modelo para uma cena de teste e abra a prévia do clip. O suporte deve ficar fixo, a alavanca deve girar cerca de 70° em torno da articulação e retornar à pose inicial.

## Verificações registradas

- O Blender gerou os arquivos finais. A leitura do FBX binário 7400 confirmou unidades em metros, a Base com 0,26 × 0,18 × 0,03 m, a relação Eixo → Pegador, o pivô a 0,065 m e as três marcas de material.
- A curva exportada contém 25 amostras. As poses nos frames inicial, intermediário e final são −35°, 35° e −35°.
- O código do validador compilou em C# com 367 referências do Editor. Em 23/11/2026, às 21:44 no horário de São Paulo, o usuário executou o comando na Unity e o arquivo `Logs/BlenderUnity-Prova.log` registrou `PROVA_BLENDER_OK`. O modelo importado mediu **26 × 3 × 18 cm** em X, Y e Z. O clip durou **1,00 s**, girou **70°** em torno do pivô, retornou à pose inicial e manteve **três materiais**. A verificação ocorreu em cena de prévia do Editor.
