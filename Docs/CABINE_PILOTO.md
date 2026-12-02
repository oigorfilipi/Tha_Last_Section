# Cabine piloto · Etapa 6

O Cine Aurora ganha uma sala em patamares com moldura art déco, quatro fileiras de seis assentos, seis arandelas e uma mesa para o projetor. A comparação usa o mesmo enquadramento nos dois períodos. O Presente combina madeira de tom âmbar e tecidos azulados. O Passado usa a mesma escala de materiais em cinza, com menos preenchimento e faixas de luz mais contrastadas.

Os cinco modelos OBJ, a paleta e a composição em metros ficam em `Assets/TheLastSection/Arte/CabinePiloto`. A composição alimenta a montagem do Blender e a cena de referência da Unity. A v1.89 inclui a cena pronta para abrir, seis malhas Unity compartilhadas pelas duas épocas e 24 materiais Cinema Toon editáveis.

## Blender

O script `Arte/CabinePiloto/montar_cabine.py` prepara duas cenas com objetos editáveis, câmeras e materiais Eevee. O arquivo esperado é `Arte/CabinePiloto/CabinePiloto.blend`. Os materiais do Blender usam uma rampa de três faixas. As duas cenas compartilham as malhas, com materiais definidos por instância.

Com o PowerShell no diretório do projeto, o comando é:

```powershell
& 'I:\Aplicativos\Blender\blender.exe' --background --factory-startup --offline-mode --python-exit-code 1 --python '.\Arte\CabinePiloto\montar_cabine.py'
```

## Unity

1. Na Unity, escolha **The Last Section → Cabine piloto → Abrir comparação**. Também é possível abrir `Assets/TheLastSection/Arte/CabinePiloto/Comparacao/CabinePiloto.unity` pela janela **Project**.
2. Na aba **Game**, use **Ver Presente** e **Ver Passado** no mesmo menu. Compare a moldura da tela, o relevo das poltronas e as sombras das arandelas. Apenas uma época fica ativa por vez, com a mesma câmera e enquadramento.
3. Para validar a leitura nativa, abra pelo menu e confira `CABINE_UNITY_OK` no Console ou em `Logs/CabinePiloto.log`. A cena fica fora da campanha.
4. Use **Testar renderização** no mesmo menu. O ensaio captura as duas épocas em PC e Mobile, mede a faixa de luminância e a proporção de pixels coloridos e restaura a época e o perfil que estavam ativos. As quatro imagens e o resultado ficam em `Logs/CabinePiloto-<data>`.

## Conferência

Foram verificados os índices, as faces e os 12 vínculos de material dos cinco OBJ, bem como as 33 posições na composição. O teste isolado executou o leitor do script Blender e confirmou 131 peças fechadas e 24 poltronas na composição. A verificação geométrica inclui as quatro fileiras em altura e a câmera comum às duas épocas. Uma prévia rasterizada a partir dos próprios modelos permitiu conferir a composição nas duas paletas.

Em 24/11/2026, a cena nativa foi gravada a partir dos OBJ. A conferência do arquivo resolveu as referências locais de hierarquia, os slots de material dos 68 renderizadores e a orientação das faces. Cada época usa 33 posicionamentos, 24 poltronas e 12.776 triângulos. O Passado usa materiais acromáticos, brilho menor e iluminação neutra. O menu e o ensaio de renderização compilaram com as 367 referências do Editor. A abertura pelo menu registrou `CABINE_UNITY_OK` com os 68 renderizadores usando Cinema Toon.

O primeiro ensaio de captura na Unity registrou `CABINE_RENDER_OK` em PC e Mobile. A inspeção mostrou serrilhado nas sombras das poltronas e do proscênio. Foram ajustados o viés das luzes direcionais e o preenchimento dos materiais do piloto. Os retestes de 10:45 e 10:54 registraram `CABINE_RENDER_OK` nos dois perfis com os mesmos resultados. O Presente ganhou luminosidade, com faixa de tons de 11 a 238 e 98,5% de pixels coloridos em PC e 99,4% em Mobile. O Passado registrou 0,0% de pixels classificados como coloridos nos dois perfis. As capturas mais recentes estão em `Logs/CabinePiloto-20261124-105411`. Ainda se veem bordas serrilhadas finas, principalmente em Mobile.

A v1.137 gravou e reabriu `CabinePiloto.blend` no Blender 5.2.2 LTS. O piloto tem duas cenas com câmeras e malhas editáveis. As novas capturas da Unity conferem a cor no Presente e o preto e branco no Passado. [Fonte](../Arte/CabinePiloto/CabinePiloto.blend) · [Capturas](FECHAMENTO_V1_137.md#arte-e-componentes-editáveis)
