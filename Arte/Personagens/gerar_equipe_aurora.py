"""Cria as fontes e os FBX de Helena e Inês a partir do rig usado no projeto."""

import argparse
import sys
from pathlib import Path

import bpy


STYLES = {
    "Helena": {
        "height": .985, "face": 1.075, "coat": 1.075, "hair": .72,
        "colors": {"Jaqueta": (.085, .23, .25), "Jaqueta_Sombra": (.033, .11, .13),
                   "Costura": (.32, .52, .55), "Malha": (.25, .23, .21),
                   "Cabelo": (.16, .12, .095), "Cabelo_Luz": (.48, .39, .32),
                   "Cabelo_Sombra": (.09, .067, .059), "Calca": (.12, .14, .15)},
        "pose": (-.34, .76, .19), "gesture": "Conferir a lata",
    },
    "Inês": {
        "height": .96, "face": .96, "coat": .96, "hair": 1.05,
        "colors": {"Jaqueta": (.36, .124, .16), "Jaqueta_Sombra": (.19, .053, .068),
                   "Costura": (.69, .44, .33), "Malha": (.62, .51, .37),
                   "Cabelo": (.078, .038, .024), "Cabelo_Luz": (.29, .15, .077),
                   "Cabelo_Sombra": (.046, .024, .024), "Calca": (.18, .18, .22)},
        "pose": (-.47, .88, .25), "gesture": "Conferir o canhoto",
    },
}


def color_material(material, color):
    rgba = (*color, 1)
    material.diffuse_color = rgba
    if material.node_tree:
        shader = next((node for node in material.node_tree.nodes if node.type == "BSDF_PRINCIPLED"), None)
        if shader:
            shader.inputs["Base Color"].default_value = rgba


def reshape(name, rig, body, style):
    head = bpy.data.objects["Rosto e cabelo"].data
    hair = {index for index, slot in enumerate(head.materials) if "Cabelo" in slot.name}
    hair_vertices = {vertex for face in head.polygons if face.material_index in hair for vertex in face.vertices}
    for index, vertex in enumerate(head.vertices):
        vertex.co.x *= style["face"]
        if index in hair_vertices and vertex.co.z < 1.66:
            vertex.co.z = 1.66 - (1.66 - vertex.co.z) * style["hair"]

    jacket = bpy.data.objects["Jaqueta e gola"].data
    for vertex in jacket.vertices:
        weight = max(0, 1 - abs(vertex.co.z - 1.20) / .29)
        vertex.co.x *= 1 + (style["coat"] - 1) * weight

    materials = {material for obj in body for material in obj.data.materials}
    for material in materials:
        original = material.name.removeprefix("Lia_")
        if original in style["colors"]:
            color_material(material, style["colors"][original])
        material.name = f"{name}_{original}"
    rig.scale *= style["height"]


def accessory(name, rig, bone, position, dimensions, color, round_shape=False):
    if round_shape:
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=1, location=position)
    else:
        bpy.ops.mesh.primitive_cube_add(size=1, location=position)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = dimensions
    bpy.context.view_layer.update()
    matrix = obj.matrix_world.copy()
    obj.parent = rig
    obj.parent_type = "BONE"
    obj.parent_bone = bone
    obj.matrix_world = matrix
    material = bpy.data.materials.new(name)
    color_material(material, color)
    obj.data.materials.append(material)
    return obj


def gesture(rig, style):
    rig.animation_data_clear()
    upper, lower, neck = style["pose"]
    frames = ((1, 0), (16, 1), (31, .90), (48, 0))
    targets = {
        "RightUpperArm": (upper, .2, -.07),
        "RightLowerArm": (lower, -.12, 0),
        "RightHand": (.12, 0, .08),
        "Head": (neck, -.09, .07),
    }
    for frame, amount in frames:
        for name, turns in targets.items():
            bone = rig.pose.bones[name]
            bone.rotation_mode = "XYZ"
            bone.rotation_euler = tuple(amount * turn for turn in turns)
            bone.keyframe_insert("rotation_euler", frame=frame, group=name)
    rig.animation_data.action.name = style["gesture"]
    bpy.context.scene.frame_start = 1
    bpy.context.scene.frame_end = 48
    bpy.context.scene.render.fps = 30
    bpy.context.scene.frame_set(1)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("personagem", choices=STYLES)
    parser.add_argument("saida", type=Path)
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    name = args.personagem
    style = STYLES[name]
    rig = bpy.data.objects["Rig_Lia"]
    rig.name = f"Rig_{name}"
    body = [obj for obj in rig.children if obj.type == "MESH"]
    for obj in tuple(bpy.context.scene.objects):
        if obj != rig and obj not in body:
            bpy.data.objects.remove(obj, do_unlink=True)
    rig.animation_data_clear()
    for bone in rig.pose.bones:
        bone.matrix_basis.identity()

    reshape(name, rig, body, style)
    marker = accessory("Identificação do Cine Aurora", rig, "Chest", (.083, -.101, 1.34),
                       (.072, .012, .026), (.60, .42, .18))
    pieces = [*body, marker]
    if name == "Inês":
        bun = accessory("Coque da bilheteira", rig, "Head", (0, .104, 1.665),
                        (.126, .093, .118), style["colors"]["Cabelo"], round_shape=True)
        pieces.append(bun)
    for obj in pieces:
        obj.name = f"{name} · {obj.name}"
    gesture(rig, style)

    scene = bpy.context.scene
    scene.name = f"{name} · Cine Aurora"
    args.saida.mkdir(parents=True, exist_ok=True)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in [rig, *pieces]:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = rig
    bpy.data.orphans_purge(do_recursive=True)
    basename = name.replace("ê", "e")
    bpy.ops.wm.save_as_mainfile(filepath=str((args.saida / f"{basename}.blend").resolve()), compress=True)
    bpy.ops.export_scene.fbx(
        filepath=str((args.saida / f"{basename}.fbx").resolve()),
        use_selection=True, object_types={"ARMATURE", "MESH"}, add_leaf_bones=False,
        apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y",
        bake_anim=True, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False,
        bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0,
    )
    print("PERSONAGEM_ARTE_OK", name, len(rig.data.bones), len(pieces), style["gesture"])


if __name__ == "__main__":
    main()
