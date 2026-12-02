"""Modelos originais do acervo e renderizações para a coleção do Cine Aurora."""
import math
import sys
from pathlib import Path
import bpy
from mathutils import Vector

destination = Path(sys.argv[sys.argv.index("--") + 1])
destination.mkdir(parents=True, exist_ok=True)


def material(name, rgb, metal=0):
    value = bpy.data.materials.new(name)
    value.diffuse_color = (*rgb, 1)
    value.use_nodes = True
    shader = value.node_tree.nodes.get("Principled BSDF")
    shader.inputs["Base Color"].default_value = (*rgb, 1)
    shader.inputs["Metallic"].default_value = metal
    shader.inputs["Roughness"].default_value = .44
    return value


def piece(name, kind, at, dims, mat, turn=(0,0,0), bevel=.002):
    if kind == "box":
        bpy.ops.mesh.primitive_cube_add(size=1, location=at)
    elif kind == "ring":
        bpy.ops.mesh.primitive_torus_add(major_segments=40, minor_segments=10, major_radius=1, minor_radius=.14, location=at)
    else:
        bpy.ops.mesh.primitive_cylinder_add(vertices=40, radius=1, depth=1, location=at)
    obj = bpy.context.object
    obj.name = name
    obj.dimensions = dims
    bpy.ops.object.transform_apply(location=False,rotation=False,scale=True)
    obj.rotation_euler = turn
    obj.data.materials.append(mat)
    if bevel > 0:
        modifier=obj.modifiers.new("Chanfro das arestas","BEVEL")
        modifier.width=bevel
        modifier.segments=2
        obj.modifiers.new("Normais ponderadas","WEIGHTED_NORMAL")
    return obj


def setup():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.preferences.filepaths.save_version=0
    return {
        "latão": material("Latão",(.69,.39,.12),.50),
        "níquel": material("Níquel",(.62,.66,.65),.67),
        "ferro": material("Ferro",(.085,.11,.14),.17),
        "madeira": material("Madeira",(.41,.19,.11),0),
        "papel": material("Etiqueta",(.83,.75,.56),0),
        "esmalte": material("Esmalte",(.12,.24,.27),.18),
    }


def mount(name, mats):
    gold=mats["latão"]
    iron=mats["ferro"]
    nickel=mats["níquel"]
    paper=mats["papel"]
    if name == "Carimbo":
        piece("Base de borracha","box",(0,0,.010),(.128,.082,.020),iron)
        piece("Chapa de madeira","box",(0,0,.035),(.123,.079,.030),mats["madeira"])
        piece("Anel de união","disk",(0,0,.054),(.052,.052,.013),gold)
        piece("Cabo arredondado","disk",(0,0,.091),(.055,.050,.066),mats["madeira"])
        for x in (-.039,.039):
            piece("Friso","box",(x,-.033,.050),(.024,.005,.006),gold)
    elif name == "Agulha":
        piece("Estojo aberto","box",(0,0,.014),(.175,.072,.024),mats["esmalte"])
        piece("Forro","box",(0,0,.028),(.151,.055,.009),iron)
        piece("Corpo da agulha","disk",(.013,.006,.045),(.025,.025,.147),nickel,(0,math.pi/2,0))
        piece("Colar de ajuste","disk",(-.040,.006,.047),(.044,.044,.030),gold,(0,math.pi/2,0))
        piece("Trava","box",(-.068,.006,.050),(.018,.035,.022),nickel)
    elif name == "Placa":
        piece("Chapa de inventário","box",(0,0,.012),(.166,.097,.020),gold)
        piece("Esmalte rebaixado","box",(0,0,.023),(.141,.073,.005),mats["esmalte"])
        for x in (-.064,.064):
            piece("Rebite","disk",(x,-.031,.029),(.018,.018,.010),nickel)
        for x,h in ((-.039,.038),(-.013,.027),(.013,.040),(.039,.024)):
            piece("Coluna de numeração","box",(x,.002,.028),(.010,h,.007),paper,bevel=.0007)
    elif name == "Anel":
        piece("Rosca metálica","ring",(0,0,.034),(.143,.143,.051),nickel,bevel=0)
        piece("Aro graduado","ring",(0,0,.062),(.138,.138,.028),gold,bevel=0)
        for angle in range(8):
            a=angle*math.tau/8
            piece("Marca de graduação","box",(.060*math.cos(a),.060*math.sin(a),.071),(.016,.005,.003),iron,(0,0,a),.0005)
    else:
        piece("Corpo da lata","disk",(0,0,.022),(.210,.210,.042),mats["esmalte"])
        piece("Borda da tampa","disk",(0,0,.047),(.218,.218,.019),nickel)
        piece("Rebaixo circular","disk",(0,0,.058),(.179,.179,.005),mats["esmalte"])
        piece("Etiqueta da projeção","box",(0,.018,.064),(.112,.063,.006),paper,(0,0,-.15),.0008)
        for i,w in enumerate((.071,.081,.050)):
            piece("Linha manuscrita","box",(-.005,.006+i*.013,.069),(w,.003,.002),iron,(0,0,-.15),0)


def author(name):
    palette=setup()
    mount(name,palette)
    meshes=list(bpy.context.scene.objects)
    bpy.ops.object.select_all(action="DESELECT")
    for obj in meshes:
        obj.select_set(True)
    bpy.context.view_layer.objects.active=meshes[0]
    bpy.ops.export_scene.fbx(filepath=str(destination / (name+".fbx")), use_selection=True,
                            object_types={"MESH"}, axis_forward="-Z", axis_up="Y",
                            mesh_smooth_type="FACE", bake_anim=False, add_leaf_bones=False)
    scene=bpy.context.scene
    scene.name=name+" · Coleção do Cine Aurora"
    world=bpy.data.worlds.new("Estúdio da coleção")
    world.color=(.26,.26,.26)
    scene.world=world
    scene.render.engine="BLENDER_EEVEE"
    scene.render.resolution_x=256
    scene.render.resolution_y=256
    scene.render.resolution_percentage=100
    scene.render.film_transparent=True
    scene.render.image_settings.color_mode="RGBA"
    scene.render.filepath=str(destination / (name + ".png"))
    bpy.ops.object.camera_add(location=(.26,-.29,.24))
    camera=bpy.context.object
    camera.rotation_euler=(Vector((0,0,.040))-camera.location).to_track_quat("-Z","Y").to_euler()
    camera.data.type="ORTHO"
    camera.data.ortho_scale=.30
    scene.camera=camera
    for pos,power,size in [((.07,-.13,.24),11,.18),((-.1,.13,.20),7,.23)]:
        bpy.ops.object.light_add(type="AREA",location=pos)
        light=bpy.context.object
        light.data.energy=power
        light.data.shape="DISK"
        light.data.size=size
        light.rotation_euler=(-light.location).to_track_quat("-Z","Y").to_euler()
    bpy.ops.wm.save_as_mainfile(filepath=str(destination / (name+".blend")), compress=True)
    bpy.ops.render.render(write_still=True)
    print("SEGREDOS141_ARTE_OK", name, len(meshes))


for item in ("Carimbo","Agulha","Placa","Anel","Lata"):
    author(item)