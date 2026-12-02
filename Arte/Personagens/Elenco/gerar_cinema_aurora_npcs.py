"""Varia o rig do Cine Aurora e exporta as fontes e os modelos dos seis NPCs."""

import argparse
import sys
from pathlib import Path

import bpy

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
from gerar_equipe_aurora import accessory, gesture, reshape


CHARACTERS = {
    "Orlando": (1.025, 1.12, 1.24, .50, (.24,.28,.32), (.60,.57,.51), (-.38,.91,.15), "Conferir a objetiva"),
    "Raul": (1.06, 1.14, 1.34, .42, (.44,.30,.20), (.20,.23,.25), (-.32,.70,.28), "Conferir a ferramenta"),
    "Joana": (.94, 1.02, 1.01, 1.28, (.61,.29,.30), (.74,.62,.50), (-.50,.54,.12), "Mostrar a ficha"),
    "Davi": (1.085, 1.13, 1.31, .49, (.13,.21,.28), (.41,.46,.50), (-.27,.69,.20), "Conferir o chaveiro"),
    "Samuel": (1.01, 1.17, 1.13, .60, (.30,.36,.32), (.57,.53,.49), (-.32,.95,.23), "Consultar o protocolo"),
    "Nora": (.975, .94, .94, 1.55, (.68,.56,.33), (.35,.22,.18), (-.56,.74,.14), "Comentar a sessão"),
}


def props(name, rig, height):
    def piece(label, bone, at, size, tint, round_shape=False):
        position = tuple(value * height for value in at)
        return accessory(label, rig, bone, position, size, tint, round_shape)

    dark = (.105,.13,.15)
    gold = (.66,.49,.23)
    ivory = (.75,.70,.58)
    match name:
        case "Orlando":
            return [piece("Faixa do fone","Head",(0,.018,1.686),(.225,.10,.050),dark,True),
                    *[piece("Cápsula do fone","Head",(side*.116,.015,1.61),(.045,.085,.114),dark,True) for side in (-1,1)],
                    piece("Pano para a lente","Chest",(.08,-.12,1.30),(.074,.023,.089),ivory)]
        case "Raul":
            return [piece("Capacete da oficina","Head",(0,.015,1.68),(.26,.237,.106),gold,True),
                    piece("Lanterna de inspeção","Chest",(.086,-.13,1.30),(.066,.032,.110),dark),
                    piece("Bolso da roupa de trabalho","Chest",(-.084,-.117,1.22),(.086,.035,.106),ivory)]
        case "Joana":
            return [piece("Avental","Chest",(0,-.126,1.215),(.256,.028,.27),ivory),
                    piece("Fita do cabelo","Head",(0,.004,1.684),(.219,.224,.034),(.68,.32,.28),True),
                    piece("Broche do balcão","Chest",(.09,-.149,1.31),(.026,.013,.027),gold,True)]
        case "Davi":
            return [piece("Quepe","Head",(0,.003,1.68),(.220,.234,.075),dark,True),
                    piece("Viseira","Head",(0,-.112,1.667),(.201,.125,.029),dark,True),
                    piece("Identificação da ronda","Chest",(.085,-.128,1.33),(.055,.025,.045),gold)]
        case "Samuel":
            return [*[piece("Aro dos óculos","Head",(side*.046,-.104,1.610),(.078,.013,.030),dark) for side in (-1,1)],
                    piece("Ponte dos óculos","Head",(0,-.116,1.613),(.034,.016,.010),dark),
                    piece("Gravata","Chest",(0,-.120,1.26),(.042,.02,.155),dark)]
        case "Nora":
            return [piece("Cachecol","Neck",(0,-.012,1.452),(.185,.169,.080),(.33,.20,.15),True),
                    piece("Ponta do cachecol","Chest",(-.041,-.126,1.323),(.069,.035,.175),(.33,.20,.15)),
                    piece("Presilha","Head",(.081,-.046,1.677),(.046,.028,.035),gold,True)]


def build(name, base, destination):
    bpy.ops.wm.open_mainfile(filepath=str(base.resolve()))
    height, face, shoulders, hair, coat, shirt, pose, animation = CHARACTERS[name]
    style = {
        "height": height, "face": face, "coat": shoulders, "hair": hair,
        "colors": {"Jaqueta": coat, "Jaqueta_Sombra": tuple(x*.55 for x in coat), "Malha": shirt,
                   "Costura": tuple(min(1, x*1.35) for x in coat), "Calca": (.20,.21,.23),
                   "Cabelo": (.15,.11,.08), "Cabelo_Sombra": (.075,.051,.038), "Cabelo_Luz": (.29,.21,.15)},
        "pose": pose, "gesture": animation,
    }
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
    bpy.context.view_layer.update()
    pieces = body + props(name, rig, height)
    for obj in pieces:
        obj.name = f"{name} · {obj.name}"
    gesture(rig, style)
    bpy.context.scene.name = f"{name} · Cine Aurora"
    bpy.context.preferences.filepaths.save_version = 0
    bpy.ops.object.select_all(action="DESELECT")
    for obj in [rig,*pieces]:
        obj.select_set(True)
    bpy.context.view_layer.objects.active = rig
    bpy.data.orphans_purge(do_recursive=True)
    bpy.ops.wm.save_as_mainfile(filepath=str((destination / f"{name}.blend").resolve()), compress=True)
    bpy.ops.export_scene.fbx(
        filepath=str((destination / f"{name}.fbx").resolve()), use_selection=True,
        object_types={"ARMATURE", "MESH"}, add_leaf_bones=False, apply_unit_scale=True,
        apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y",
        bake_anim=True, bake_anim_use_nla_strips=False, bake_anim_use_all_actions=False,
        bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0,
    )
    print("NPC140_BLENDER_OK", name, len(rig.data.bones), len(pieces), animation)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("base", type=Path)
    parser.add_argument("destination", type=Path)
    options = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    options.destination.mkdir(parents=True, exist_ok=True)
    for name in CHARACTERS:
        build(name, options.base, options.destination)


if __name__ == "__main__":
    main()