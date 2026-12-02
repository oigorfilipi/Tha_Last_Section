"""Recria os fotogramas do filme restaurado usando o elenco e os adereços do projeto."""

from math import radians
from pathlib import Path
import sys

import bpy
from mathutils import Euler, Matrix, Vector


project = Path(sys.argv[sys.argv.index("--") + 1]).resolve()
workshop = Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.preferences.filepaths.save_version = 0

actors = {
    "Orlando": "Elenco/Orlando.fbx",
    "Marta": "Marta/Marta.fbx",
    "Ines": "Personagens/Ines.fbx",
    "Helena": "Personagens/Helena.fbx",
}
scenes = []


def paint(name, gray, roughness=.72, metallic=0):
    material = bpy.data.materials.new(name)
    material.use_nodes = True
    surface = material.node_tree.nodes.get("Principled BSDF")
    surface.inputs["Base Color"].default_value = (gray, gray, gray, 1)
    surface.inputs["Roughness"].default_value = roughness
    surface.inputs["Metallic"].default_value = metallic
    material.diffuse_color = (gray, gray, gray, 1)
    return material


plaster = paint("Reboco do Aurora", .29)
wood = paint("Madeira escurecida", .085)
counter = paint("Bancada com verniz gasto", .18)
steel = paint("Aço oxidado", .31, .42, .65)
dark = paint("Aço pintado", .036)
caption = paint("Letras impressas no negativo", .68)
caption_shader = caption.node_tree.nodes.get("Principled BSDF")
caption_shader.inputs["Emission Color"].default_value = (.60, .60, .60, 1)
caption_shader.inputs["Emission Strength"].default_value = .45


def new_scene(name):
    scene = bpy.data.scenes.new(name)
    bpy.context.window.scene = scene
    scene.world = bpy.data.worlds.new(f"Interior · {name}")
    scene.world.use_nodes = True
    scene.world.node_tree.nodes.get("Background").inputs["Color"].default_value = (.23, .23, .23, 1)
    scene.world.node_tree.nodes.get("Background").inputs["Strength"].default_value = .18
    scene.render.engine = "BLENDER_EEVEE"
    scene.render.resolution_x = 960
    scene.render.resolution_y = 540
    scene.render.resolution_percentage = 100
    scene.render.image_settings.file_format = "PNG"
    scene.render.image_settings.color_mode = "RGB"
    scene.view_settings.view_transform = "AgX"
    scene.view_settings.look = "AgX - Medium High Contrast"
    tree = bpy.data.node_groups.new(f"Monocromia · {name}", "CompositorNodeTree")
    scene.compositing_node_group = tree
    tree.interface.new_socket(name="Image", in_out="OUTPUT", socket_type="NodeSocketColor")
    layers = tree.nodes.new("CompositorNodeRLayers")
    grayscale = tree.nodes.new("CompositorNodeRGBToBW")
    result = tree.nodes.new("NodeGroupOutput")
    tree.links.new(layers.outputs["Image"], grayscale.inputs["Image"])
    tree.links.new(grayscale.outputs[0], result.inputs["Image"])
    scenes.append(scene)
    return scene


def box(name, at, size, material, bevel=.015):
    bpy.ops.mesh.primitive_cube_add(size=1, location=at)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = size
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(material)
    if bevel:
        edge = obj.modifiers.new("Aresta de montagem", "BEVEL")
        edge.width = bevel
        edge.segments = 1
        obj.modifiers.new("Normais planas", "WEIGHTED_NORMAL")
    return obj


def aim(obj, point):
    obj.rotation_euler = (Vector(point) - obj.location).to_track_quat("-Z", "Y").to_euler()


def camera(scene, at, point, lens):
    bpy.ops.object.camera_add(location=at)
    obj = bpy.context.object
    obj.data.lens = lens
    aim(obj, point)
    scene.camera = obj
    return obj


def area(name, at, point, power, width, height=None):
    source = bpy.data.lights.new(name, "AREA")
    source.energy = power
    source.shape = "RECTANGLE"
    source.size = width
    source.size_y = height if height else width
    obj = bpy.data.objects.new(name, source)
    bpy.context.scene.collection.objects.link(obj)
    obj.location = at
    aim(obj, point)


def actor(name, at, angle=0):
    bpy.ops.import_scene.fbx(
        filepath=str(project / "Assets" / "Art" / actors[name]),
        use_anim=False,
    )
    imported = tuple(bpy.context.selected_objects)
    bpy.ops.object.empty_add(type="PLAIN_AXES")
    placement = bpy.context.object
    placement.name = f"Marcação · {name}"
    points = [
        obj.matrix_world @ Vector(corner)
        for obj in imported if obj.type == "MESH"
        for corner in obj.bound_box
    ]
    if not points:
        raise RuntimeError(f"Malha ausente para {name}")
    minimum = min(point.z for point in points)
    height = max(point.z for point in points) - minimum
    centered = Vector(tuple((min(p[i] for p in points) + max(p[i] for p in points)) * .5 for i in range(2)) + (minimum,))
    imported_set = set(imported)
    for obj in imported:
        if obj.parent in imported_set:
            continue
        matrix = obj.matrix_world.copy()
        obj.parent = placement
        obj.matrix_world = matrix
        obj.location -= centered
    placement.scale = (1.68 / height,) * 3
    placement.location = at
    placement.rotation_euler.z = radians(angle)
    bpy.context.view_layer.update()
    return next(obj for obj in imported if obj.type == "ARMATURE")


def aim_bone(rig, bone, following, desired):
    target = rig.matrix_world.inverted() @ desired
    rotation = (following.head - bone.head).rotation_difference(target - bone.head)
    pivot = Matrix.Translation(bone.head)
    bone.matrix = pivot @ rotation.to_matrix().to_4x4() @ pivot.inverted() @ bone.matrix
    bpy.context.view_layer.update()


def hand_pose(rig, side, target):
    upper, forearm, hand = (rig.pose.bones[side + bone] for bone in ("UpperArm", "LowerArm", "Hand"))
    pivot, elbow, wrist = (rig.matrix_world @ bone.head for bone in (upper, forearm, hand))
    a, b = (elbow - pivot).length, (wrist - elbow).length
    reach = Vector(target) - pivot
    axis = reach.normalized()
    distance = min(reach.length, a + b - .01)
    drop = Vector((0, 0, -1))
    pole = (drop - axis * drop.dot(axis)).normalized()
    along = (distance*distance + a*a - b*b) / (2*distance)
    height = max(0, a*a - along*along)**.5
    aim_bone(rig, upper, forearm, pivot + axis*along + pole*height)
    aim_bone(rig, forearm, hand, pivot + axis*distance)


def furnishing(name, at, angle=0, scale=1):
    with bpy.data.libraries.load(str(workshop / "Oficina do Cine Aurora.blend")) as (original, local):
        if name not in original.collections:
            raise ValueError(name)
        local.collections = [name]
    obj = bpy.data.objects.new(name, None)
    bpy.context.scene.collection.objects.link(obj)
    obj.instance_type = "COLLECTION"
    obj.instance_collection = local.collections[0]
    obj.instance_collection.hide_render = False
    obj.instance_collection.hide_viewport = False
    obj.location = at
    obj.rotation_euler.z = radians(angle)
    obj.scale = (scale,) * 3
    return obj


def text_on_camera(cam, name, value, offset, size):
    font = bpy.data.curves.new(name, "FONT")
    font.body = value
    font.size = size
    font.space_character = 1.12
    font.materials.append(caption)
    obj = bpy.data.objects.new(name, font)
    bpy.context.scene.collection.objects.link(obj)
    obj.parent = cam
    obj.location = offset
    obj.rotation_euler = (0, 0, 0)
    return obj


def panel_wall(x, y, height):
    box("Rodapé de madeira", (x, y, .143), (4.4, .07, .28), wood)
    box("Friso", (x, y, height), (4.4, .095, .042), counter)


def transfer_scene(name, delivery, soft=False):
    scene = new_scene(name)
    box("Piso de granilite", (0, .07, -.07), (7, 5, .14), counter)
    box("Parede lateral da cabine", (-2.48, .28, 1.41), (.13, 5, 2.82), plaster)
    box("Parede inferior e peitoril", (.15, 1.80, .52), (5.2, .20, 1.04), plaster)
    box("Bandeira acima da janela", (.15, 1.80, 2.45), (5.2, .20, .80), plaster)
    box("Enchimento à esquerda da janela", (-1.43, 1.80, 1.54), (2.02, .20, 1.03), plaster)
    box("Enchimento à direita da janela", (1.96, 1.80, 1.54), (1.51, .20, 1.03), plaster)
    for x in (-.41, 1.19):
        box("Montante de ferro da janela", (x, 1.69, 1.56), (.09, .15, 1.12), dark)
    for z in (1.08, 2.06):
        box("Travessa da janela", (.39, 1.69, z), (1.69, .15, .085), dark)
    box("Rebaixo atrás do vidro", (.32, 2.94, 1.50), (4.0, .12, 3.0), wood)
    panel_wall(-.15, 1.65, .85)
    box("Tampo de conferência", (-.37, .02, 1.047), (1.36, .52, .105), counter)
    for x in (-.97, .22):
        for y in (-.19, .22):
            box("Pé da bancada", (x, y, .50), (.065, .065, 1.0), wood)
    if delivery:
        furnishing("Estojo de rolo de 35 mm", (-.37, -.01, 1.10))
        helena = actor("Helena", (-1.05, .22, 0), 59)
        ines = actor("Ines", (.27, .20, 0), -63)
        actor("Marta", (.93, 2.14, .03), -19)
        hand_pose(helena, "Left", (-.60, -.015, 1.17))
        hand_pose(ines, "Right", (-.14, .045, 1.18))
    shot = camera(scene, (-.45, -3.46, 1.89), (-.24, .52, 1.29), 40)
    if soft:
        shot.data.dof.use_dof = True
        shot.data.dof.focus_distance = .95
        shot.data.dof.aperture_fstop = .45
    area("Luz da cabine", (-1.90, -.74, 2.64), (-.34, .17, 1.23), 185, .73, 1.32)
    area("Luz atrás do visor", (.93, 1.98, 2.63), (.88, 2.18, 1.46), 105, .47)
    area("Reflexo do piso", (1.65, -.72, .98), (-.27, .21, 1.27), 33, 1.05)
    suffix = "22h17   ·   017" if delivery and not soft else "CINE AURORA"
    text_on_camera(shot, "Marcação do rolo", suffix, (-.445, -.215, -1), .021)
    area("Rebate das inscrições", (-.20, -3.15, 1.65), (-.30, -2.70, 1.50), 6, .80)
    return scene


def interview(name, alias, reel, role, offset, angle):
    scene = new_scene(f"{reel} · {alias}")
    box("Fundo do posto de trabalho", (0, 1.15, 1.60), (5, .17, 3.2), plaster)
    box("Painel de madeira", (0, .96, .58), (5.0, .11, 1.15), wood)
    panel_wall(0, .88, 1.19)
    box("Chão", (0, 0, -.07), (5, 4, .14), counter)
    subject = actor(name, (offset, .05, 0), angle)
    side = -1 if offset > 0 else 1
    if role == "operação":
        machine = furnishing("Projetor temporal 16 mm", (side*.70, .49, 0), 162, .82)
        for x, twist in ((-.27, 17), (.27, -9)):
            reel_mount = furnishing("Carretel com três raios", (x, .06, 1.748))
            reel_mount.parent = machine
            reel_mount.rotation_euler = Euler((radians(90), 0, radians(twist)), "XYZ")
        hand_pose(subject, "Left", (offset+.27, -.19, 1.04))
    if role == "plateia":
        furnishing("Poltrona de espera do Aurora", (side*.90, .39, 0), 165)
        box("Vão da sala de projeção", (side*1.30, .97, 1.93), (1.1, .17, 1.01), dark)
    if role == "bilheteria":
        furnishing("Base de fichário", (side*.91, .58, 0), 180)
        box("Moldura de guichê", (side*.91, .91, 1.37), (.82, .17, .66), dark)
        box("Vidro opaco do guichê", (side*.91, .814, 1.38), (.73, .025, .53), steel)
        box("Peitoril do guichê", (side*.91, .84, 1.052), (.87, .28, .045), counter)
        hand_pose(subject, "Right", (offset-.20, -.16, .99))
    if role == "projeção":
        box("Mesa de inspeção", (side*.93, .54, .85), (.93, .47, .09), wood)
        furnishing("Estojo de rolo de 35 mm", (side*.91, .43, .90))
        furnishing("Luminária de bancada", (side*1.10, .62, .90), -15, .54)
        for x in (side*.60, side*1.26):
            box("Pé da bancada", (x, .38, .40), (.065, .065, .82), wood)
        hand_pose(subject, "Right", (offset-.20, -.20, 1.05))
    cam = camera(scene, (side*.08, -3.24, 1.55), (0, .10, 1.28), 47)
    area("Janela alta", (side*1.54, -.69, 2.59), (offset, .08, 1.50), 126, .78, 1.10)
    area("Rebate no lado escuro", (-side*1.05, -1.30, 1.59), (offset, 0, 1.42), 28, 1.2)
    area("Contorno contra o fundo", (-side*.59, .93, 2.16), (offset, .13, 1.52), 61, .39)
    text_on_camera(cam, "Código de montagem", f"CINE AURORA    /    ROLO {reel}", (-.350, -.181, -1), .015)
    return scene


def render(scene, folder, filename):
    bpy.context.window.scene = scene
    path = project / "Assets" / "Textures" / folder / filename
    scene.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)
    print("BLENDER146_FOTOGRAMA", filename, flush=True)


delivery = transfer_scene("017 · Entrega às 22h17", True)
corridor = transfer_scene("Outro fotograma · Corredor antes da entrega", False)
blurred = transfer_scene("017 · Lente fora de foco", True, True)

portraits = [
    (interview("Orlando", "Orlando", "A", "operação", -.43, 12), "Orlando.png"),
    (interview("Marta", "Marta", "A", "plateia", .39, -14), "Marta.png"),
    (interview("Ines", "Inês", "B", "bilheteria", -.41, 9), "Ines.png"),
    (interview("Helena", "Helena", "B", "projeção", .26, -10), "Helena.png"),
]

bpy.context.window.scene = delivery
bpy.ops.wm.save_as_mainfile(filepath=str(workshop / "Filme restaurado do Cine Aurora.blend"), compress=True)
render(delivery, "Sala2", "FotogramaEntrega.png")
render(corridor, "Sala2", "FotogramaCorredor.png")
render(blurred, "Sala2", "FotogramaDesfocado.png")
for portrait, filename in portraits:
    render(portrait, "UltimaSessao", filename)
