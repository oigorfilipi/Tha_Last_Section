"""Monta as duas cenas editáveis da Cabine a partir dos modelos do projeto."""

import argparse
import json
import math
import sys
from pathlib import Path

import bpy
from mathutils import Vector


PASTA = Path(__file__).resolve().parent
MODELOS = PASTA.parents[1] / "Assets/TheLastSection/Arte/CabinePiloto"
PECAS = ("Arquitetura", "Proscenio", "Poltrona", "Arandela", "Projetor")


def ler_paleta():
    paleta = {}
    for linha in (MODELOS / "CabinePiloto.mtl").read_text(encoding="utf-8").splitlines():
        tokens = linha.split()
        if not tokens or tokens[0].startswith("#"):
            continue
        tag, *dados = tokens
        if tag == "newmtl":
            nome = dados[0]
        elif tag == "Kd":
            paleta[nome] = tuple(float(canal) for canal in dados)
    return paleta


def ler_modelo(nome):
    vertices = []
    pecas = []
    for linha in (MODELOS / f"{nome}.obj").read_text(encoding="utf-8").splitlines():
        tokens = linha.split()
        if not tokens or tokens[0].startswith("#"):
            continue
        tag, *dados = tokens
        if tag == "v":
            x, y, z = map(float, dados)
            vertices.append((x, -z, y))
        elif tag == "o":
            pecas.append((dados[0], [], []))
        elif tag == "usemtl":
            pecas[-1][1].append(dados[0])
        elif tag == "f":
            pecas[-1][2].append(tuple(int(indice) - 1 for indice in dados))

    malhas = []
    for nome_peca, materiais, faces in pecas:
        if len(materiais) != 1 or not faces:
            raise ValueError(f"{nome}/{nome_peca} precisa de faces e um material")
        usados = sorted({indice for face in faces for indice in face})
        remapeamento = {original: indice for indice, original in enumerate(usados)}
        malhas.append((
            nome_peca,
            materiais[0],
            [vertices[indice] for indice in usados],
            [tuple(remapeamento[indice] for indice in face) for face in faces],
        ))
    return malhas


def material_toon(nome, cor, passado):
    rotulo = "Passado" if passado else "Presente"
    material = bpy.data.materials.new(f"{rotulo} · {nome}")
    if passado:
        cinza = sum(canal * peso for canal, peso in zip(cor, (0.2126, 0.7152, 0.0722)))
        cor = (cinza,) * 3
    material.diffuse_color = (*cor, 1)
    material.use_nodes = True
    nos = material.node_tree.nodes
    nos.clear()
    difuso = nos.new("ShaderNodeBsdfDiffuse")
    difuso.inputs["Color"].default_value = (1, 1, 1, 1)
    converter = nos.new("ShaderNodeShaderToRGB")
    luminosidade = nos.new("ShaderNodeRGBToBW")
    rampa = nos.new("ShaderNodeValToRGB")
    rampa.color_ramp.interpolation = "CONSTANT"
    escuro, luz_alta = rampa.color_ramp.elements
    meio = rampa.color_ramp.elements.new(0.32 if passado else 0.24)
    escuro.position = 0
    luz_alta.position = 0.69 if passado else 0.54
    fatores = (0.22, 0.61, 1.15) if passado else (0.40, 0.82, 1.35)
    for ponto, fator in zip((escuro, meio, luz_alta), fatores):
        ponto.color = (*(min(1, canal * fator) for canal in cor), 1)

    emissao = nos.new("ShaderNodeEmission")
    saida = nos.new("ShaderNodeOutputMaterial")
    cadeia = (difuso, converter, luminosidade, rampa, emissao, saida)
    for indice, no in enumerate(cadeia):
        no.location = (indice * 210, 0)
    for origem, destino in zip(cadeia, cadeia[1:]):
        material.node_tree.links.new(origem.outputs[0], destino.inputs[0])
    return material


def biblioteca(materiais):
    catalogo = {}
    for nome in PECAS:
        partes = []
        for nome_peca, material, vertices, faces in ler_modelo(nome):
            malha = bpy.data.meshes.new(f"{nome} · {nome_peca}")
            malha.from_pydata(vertices, [], faces)
            malha.update()
            malha.materials.append(materiais[material])
            partes.append((nome_peca, material, malha))
        catalogo[nome] = partes
    return catalogo


def montar_instancia(grupo, nome, partes, materiais, posicao, giro=0.0):
    origem = bpy.data.objects.new(nome, None)
    grupo.objects.link(origem)
    origem.empty_display_size = 0.18
    origem.location = posicao
    origem.rotation_euler.z = giro
    for nome_peca, material, malha in partes:
        objeto = bpy.data.objects.new(nome_peca, malha)
        grupo.objects.link(objeto)
        objeto.parent = origem
        objeto.material_slots[0].link = "OBJECT"
        objeto.material_slots[0].material = materiais[material]


def cena_piloto(passado, catalogo, materiais, composicao):
    era = "Passado · preto e branco" if passado else "Presente · azul e âmbar"
    cena = bpy.data.scenes.new(f"Cine Aurora · {era}")
    for motor in ("BLENDER_EEVEE", "BLENDER_EEVEE_NEXT"):
        try:
            cena.render.engine = motor
            break
        except TypeError:
            continue
    else:
        raise RuntimeError("O Eevee é necessário para a rampa de iluminação.")
    cena.view_settings.view_transform = "Standard"
    cena.render.resolution_x = 1600
    cena.render.resolution_y = 900
    cena.render.resolution_percentage = 100
    mundo = bpy.data.worlds.new(f"Aurora · {era}")
    mundo.use_nodes = True
    mundo.node_tree.nodes["Background"].inputs[0].default_value = (0.04, 0.04, 0.04, 1)
    mundo.node_tree.nodes["Background"].inputs[1].default_value = 0.24
    cena.world = mundo

    def colecao(nome):
        grupo = bpy.data.collections.new(nome)
        cena.collection.children.link(grupo)
        return grupo

    grupos = {nome: colecao(nome) for nome in ("Arquitetura e tela", "Poltronas", "Equipamentos")}
    luzes = colecao("Luzes e câmera")

    def vetor(ponto):
        return Vector((ponto["x"], -ponto["z"], ponto["y"]))

    for item in composicao["items"]:
        montar_instancia(grupos[item["group"]], item["name"], catalogo[item["model"]], materiais,
                        vetor(item["position"]), math.radians(item["yaw"]))

    dados_camera = bpy.data.cameras.new("Câmera de comparação")
    camera = bpy.data.objects.new("Câmera de comparação", dados_camera)
    luzes.objects.link(camera)
    camera.location = vetor(composicao["camera"]["position"])
    alvo = vetor(composicao["camera"]["target"])
    camera.rotation_euler = (alvo - camera.location).to_track_quat("-Z", "Y").to_euler()
    dados_camera.sensor_fit = "VERTICAL"
    dados_camera.angle_y = math.radians(composicao["camera"]["fieldOfView"])
    cena.camera = camera

    def luz(nome, posicao, destino, potencia, tamanho, cor):
        dados = bpy.data.lights.new(nome, "AREA")
        dados.energy = potencia
        dados.shape = "DISK"
        dados.size = tamanho
        dados.color = (1, 1, 1) if passado else cor
        objeto = bpy.data.objects.new(nome, dados)
        luzes.objects.link(objeto)
        objeto.location = posicao
        objeto.rotation_euler = (Vector(destino) - objeto.location).to_track_quat("-Z", "Y").to_euler()

    luz("Luz principal", (-1.8, -1.2, 3.12), (0, 3.2, 1.15), 820 if passado else 670, 0.72, (0.55, 0.72, 1))
    luz("Preenchimento", (2.35, 1.75, 2.88), (-0.9, -0.2, 0.26), 175 if passado else 440, 2.10, (0.45, 0.70, 1))
    for lado in (-1, 1):
        luz(f"Luz lateral {lado:+}", (lado * 3.25, 1.65, 2.15), (lado * 3.57, -0.1, 1.55),
            45 if passado else 96, 0.22, (1, 0.62, 0.32))
    luz("Projetor na bancada", (-1.62, -2.16, 2.28), (-2.94, -2.72, 0.9),
        53 if passado else 95, 0.35, (0.78, 0.86, 1))
    return cena


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("--saida", type=Path, default=PASTA / "CabinePiloto.blend")
    argumentos = parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else [])
    saida = argumentos.saida.resolve()
    if saida.suffix.lower() != ".blend":
        parser.error("--saida deve indicar um arquivo .blend")
    paleta = ler_paleta()
    materiais_presente = {nome: material_toon(nome, cor, False) for nome, cor in paleta.items()}
    materiais_passado = {nome: material_toon(nome, cor, True) for nome, cor in paleta.items()}
    catalogo = biblioteca(materiais_presente)
    composicao = json.loads((MODELOS / "Composicao.json").read_text(encoding="utf-8"))
    cenas_iniciais = tuple(bpy.data.scenes)
    presente = cena_piloto(False, catalogo, materiais_presente, composicao)
    cena_piloto(True, catalogo, materiais_passado, composicao)
    bpy.context.window.scene = presente
    for cena in cenas_iniciais:
        bpy.data.scenes.remove(cena)
    bpy.data.orphans_purge(do_recursive=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(saida), compress=True)
    print(f"CABINE_PILOTO_OK {saida}")


if __name__ == "__main__":
    main()
