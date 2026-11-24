"""Generate the editable lever and the matching FBX for the Unity import test."""

import math
from pathlib import Path
from tempfile import TemporaryDirectory

import bpy
from mathutils import Matrix, Vector


def make_material(name, color, metallic):
    material = bpy.data.materials.new(name)
    material.diffuse_color = (*color, 1.0)
    surface = material.node_tree.nodes.get("Principled BSDF")
    surface.inputs["Base Color"].default_value = (*color, 1.0)
    surface.inputs["Metallic"].default_value = metallic
    surface.inputs["Roughness"].default_value = 0.42
    return material


def finish_mesh(name, parent, position, material):
    part = bpy.context.object
    part.name = name
    part.data.name = name
    part.parent = parent
    part.location = position
    part.data.materials.append(material)
    return part


def make_box(name, parent, position, size, material, bevel_width):
    bpy.ops.mesh.primitive_cube_add(size=1.0)
    part = finish_mesh(name, parent, position, material)
    part.data.transform(Matrix.Diagonal(Vector((*size, 1.0))))
    bevel = part.modifiers.new("Chanfro", "BEVEL")
    bevel.width = bevel_width
    bevel.segments = 1
    return part


def make_cylinder(name, parent, position, radius, depth, material):
    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=radius, depth=depth)
    part = finish_mesh(name, parent, position, material)
    part.data.transform(Matrix.Rotation(math.pi / 2, 4, "Y"))
    return part


def build_model():
    scene = bpy.context.scene
    scene.name = "Prova Blender Unity"
    scene.unit_settings.system = "METRIC"
    scene.unit_settings.scale_length = 1.0
    scene.render.fps = 24
    scene.frame_start = 1
    scene.frame_end = 25

    graphite = make_material("Prova_Grafite", (0.075, 0.095, 0.105), 0.2)
    brass = make_material("Prova_Latao", (0.54, 0.31, 0.1), 0.7)
    ivory = make_material("Prova_Marfim", (0.9, 0.73, 0.49), 0.0)

    root = bpy.data.objects.new("AlavancaDeProva", None)
    scene.collection.objects.link(root)
    root.empty_display_type = "PLAIN_AXES"
    root.empty_display_size = 0.04
    make_box("Base", root, (0, 0, 0.015), (0.26, 0.18, 0.03), graphite, 0.005)
    make_box("Suporte", root, (0, 0, 0.047), (0.088, 0.065, 0.044), graphite, 0.005)
    make_cylinder("Articulacao", root, (0, 0, 0.065), 0.026, 0.103, brass)

    for name, x, y in (
        ("Parafuso_1", -0.104, -0.063),
        ("Parafuso_2", -0.104, 0.063),
        ("Parafuso_3", 0.104, -0.063),
        ("Parafuso_4", 0.104, 0.063),
    ):
        bpy.ops.mesh.primitive_cylinder_add(vertices=6, radius=0.009, depth=0.005)
        finish_mesh(name, root, (x, y, 0.0325), brass)

    pivot = bpy.data.objects.new("Eixo", None)
    scene.collection.objects.link(pivot)
    pivot.parent = root
    pivot.location.z = 0.065
    pivot.empty_display_type = "PLAIN_AXES"
    pivot.empty_display_size = 0.027
    pivot.rotation_mode = "XYZ"
    make_box("Haste", pivot, (0, 0, 0.069), (0.023, 0.022, 0.108), brass, 0.003)
    make_box("Pegador", pivot, (0, 0, 0.126), (0.068, 0.038, 0.036), ivory, 0.006)

    for frame, angle in ((1, -35.0), (13, 35.0), (25, -35.0)):
        pivot.rotation_euler.x = math.radians(angle)
        if not pivot.keyframe_insert(data_path="rotation_euler", index=0, frame=frame, group="Eixo"):
            raise RuntimeError(f"Falha ao gravar o keyframe {frame}.")
    pivot.animation_data.action.name = "AcionarAlavanca"

    for frame, angle in ((1, -35.0), (13, 35.0), (25, -35.0)):
        scene.frame_set(frame)
        if not math.isclose(math.degrees(pivot.rotation_euler.x), angle, abs_tol=0.1):
            raise RuntimeError(f"Rotação inesperada no frame {frame}.")

    scene.frame_set(1)
    bpy.ops.object.select_all(action="DESELECT")
    pivot.select_set(True)
    bpy.context.view_layer.objects.active = pivot


def main():
    if not bpy.app.background or bpy.data.filepath:
        raise RuntimeError("Abra uma sessao nova do Blender em segundo plano para gerar a prova.")

    source_dir = Path(__file__).resolve().parent
    project_dir = source_dir.parents[1]
    if not (project_dir / "ProjectSettings" / "ProjectVersion.txt").is_file():
        raise RuntimeError("O script precisa estar em Arte/BlenderUnity no projeto Unity.")

    import_dir = project_dir / "Assets" / "TheLastSection" / "Provas" / "BlenderUnity"
    blend_file = source_dir / "AlavancaDeProva.blend"
    fbx_file = import_dir / "AlavancaDeProva.fbx"
    if blend_file.exists() or fbx_file.exists():
        raise FileExistsError("A prova ja existe. Preserve os arquivos anteriores antes de repetir a geracao.")

    bpy.ops.wm.read_factory_settings(use_empty=True)
    build_model()

    with TemporaryDirectory(prefix="exportacao-", dir=source_dir) as workspace:
        temporary_blend = Path(workspace) / blend_file.name
        temporary_fbx = Path(workspace) / fbx_file.name
        if bpy.ops.wm.save_as_mainfile(filepath=str(temporary_blend)) != {"FINISHED"}:
            raise RuntimeError("O Blender nao salvou o .blend.")
        result = bpy.ops.export_scene.fbx(
            filepath=str(temporary_fbx),
            object_types={"EMPTY", "MESH"},
            use_mesh_modifiers=True,
            global_scale=1.0,
            apply_unit_scale=True,
            apply_scale_options="FBX_SCALE_UNITS",
            axis_forward="-Z",
            axis_up="Y",
            bake_space_transform=False,
            bake_anim=True,
            bake_anim_use_all_bones=False,
            bake_anim_use_nla_strips=False,
            bake_anim_use_all_actions=False,
            bake_anim_force_startend_keying=True,
            bake_anim_step=1.0,
            bake_anim_simplify_factor=0.0,
        )
        if result != {"FINISHED"} or not temporary_fbx.is_file():
            raise RuntimeError("O Blender nao exportou o FBX.")
        import_dir.mkdir(parents=True, exist_ok=True)
        temporary_blend.rename(blend_file)
        temporary_fbx.rename(fbx_file)

    print(f"BLEND_OK {blend_file}")
    print(f"FBX_OK {fbx_file}")


if __name__ == "__main__":
    main()
