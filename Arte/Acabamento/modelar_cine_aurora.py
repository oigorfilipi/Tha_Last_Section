"""Modelos editáveis do equipamento e mobiliário do Cine Aurora."""
from math import cos, pi, sin
from pathlib import Path
import sys

import bpy
from mathutils import Vector

source = Path(sys.argv[sys.argv.index("--") + 1])
exports = Path(sys.argv[sys.argv.index("--") + 2])
source.parent.mkdir(parents=True, exist_ok=True)
exports.mkdir(parents=True, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.scene.unit_settings.system = "METRIC"

PALETTE = {
    "Azul petróleo": (0.095, 0.185, 0.23),
    "Ferro grafite": (0.095, 0.115, 0.13),
    "Aço pintado": (0.275, 0.34, 0.37),
    "Latão de ferragens": (0.59, 0.365, 0.16),
    "Vidro óptico": (0.17, 0.40, 0.42),
    "Marfim de oficina": (0.63, 0.55, 0.36),
    "Carvalho escuro": (0.245, 0.16, 0.107),
    "Carvalho de transporte": (0.43, 0.29, 0.174),
    "Borracha": (0.073, 0.087, 0.092),
    "Vermelho queimado": (0.33, 0.145, 0.092),
}
materials = {}
for name, color in PALETTE.items():
    material = bpy.data.materials.new(name)
    material.diffuse_color = (*color, 1)
    material.use_nodes = True
    surface = material.node_tree.nodes.get("Principled BSDF")
    surface.inputs["Base Color"].default_value = (*color, 1)
    surface.inputs["Roughness"].default_value = .36 if name == "Vidro óptico" else .64
    surface.inputs["Metallic"].default_value = .53 if name in ("Latão de ferragens", "Aço pintado") else .04
    materials[name] = material

blue, dark, steel, brass, glass, paper, darkwood, wood, rubber, red = PALETTE
models = {}
active = None

def vector(point):
    """Coordinates are given as x, height and depth in the game."""
    x, y, z = point
    return Vector((x, -z, y))

def group(name):
    global active
    active = bpy.data.collections.new(name)
    bpy.context.scene.collection.children.link(active)
    models[name] = active

def finish(obj, name, material):
    obj.name = name
    obj.data.name = name
    for collection in list(obj.users_collection):
        collection.objects.unlink(obj)
    active.objects.link(obj)
    obj.data.materials.append(materials[material])
    return obj

def box(name, pos, dims, material, chamfer=.008, tilt=0):
    bpy.ops.mesh.primitive_cube_add(size=1, location=vector(pos))
    obj = bpy.context.object
    obj.dimensions = (dims[0], dims[2], dims[1])
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.rotation_euler.x = tilt
    if chamfer:
        bevel = obj.modifiers.new("Arestas chanfradas", "BEVEL")
        bevel.width = chamfer
        bevel.segments = 1
        bevel.limit_method = "ANGLE"
    return finish(obj, name, material)

def segment(name, a, b, radius, material, sides=12, radius_end=None):
    start, end = vector(a), vector(b)
    delta = end - start
    if radius_end is None:
        bpy.ops.mesh.primitive_cylinder_add(vertices=sides, radius=radius,
            depth=delta.length, location=(start+end)/2)
    else:
        bpy.ops.mesh.primitive_cone_add(vertices=sides, radius1=radius,
            radius2=radius_end, depth=delta.length, location=(start+end)/2)
    obj = bpy.context.object
    obj.rotation_euler = delta.to_track_quat("Z","Y").to_euler()
    return finish(obj, name, material)

def ring(name, center, outer, inner, height, material, sides=20):
    vertices = []
    for y, radius in [(-height/2,outer),(height/2,outer),(-height/2,inner),(height/2,inner)]:
        vertices.extend(vector((center[0]+radius*cos(i*2*pi/sides),center[1]+y,
            center[2]+radius*sin(i*2*pi/sides))) for i in range(sides))
    quads = []
    for side in range(sides):
        after = (side+1) % sides
        quads.extend([(side,after,after+sides,side+sides),
            (side+2*sides,side+3*sides,after+3*sides,after+2*sides),
            (side+sides,after+sides,after+3*sides,side+3*sides),
            (side,side+2*sides,after+2*sides,after)])
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], quads)
    mesh.update()
    obj = bpy.data.objects.new(name,mesh)
    active.objects.link(obj)
    obj.data.materials.append(materials[material])
    return obj

def fastener(name, x, y, z, material=brass):
    segment(name,(x,y,z+.006),(x,y,z-.006),.011,material,sides=6)

group("Projetor temporal 16 mm")
for x in (-.34,.34):
    for z in (-.28,.28):
        segment("Sapata de borracha", (x,0,z),(x,.035,z),.075,rubber,sides=12)
        segment("Perna inclinada", (x,.033,z),(x*.58,1.04,z*.67),.034,dark,sides=6,radius_end=.024)
    box("Travamento inferior", (x,.20,0),(.056,.052,.61),steel)
for z in (-.21,.21):
    box("Travamento transversal", (0,.20,z),(.68,.035,.069),dark)
box("Prateleira do conjunto", (0,1.063,0),(.86,.10,.71),darkwood,.020)
box("Carcaça fundida", (0,1.372,.043),(.76,.55,.62),blue,.061)
box("Chassi inferior", (0,1.135,0),(.81,.097,.70),dark,.028)
box("Face de manutenção", (0,1.414,-.270),(.672,.379,.078),steel,.038)
box("Subchassi dos carretéis", (0,1.645,-.045),(.679,.071,.467),dark,.019)
for x in (-.27,.27):
    segment("Mancal do carretel",(x,1.65,-.061),(x,1.706,-.061),.068,brass)
segment("Corneta da objetiva",(-.133,1.427,-.291),(-.133,1.427,-.478),.108,dark,16,.081)
segment("Aro de foco",(-.133,1.427,-.454),(-.133,1.427,-.487),.086,brass,20)
segment("Vidro da objetiva",(-.133,1.427,-.485),(-.133,1.427,-.496),.064,glass,16)
for index in range(8):
    a = 2*pi*index/8
    x, y = -.133+cos(a)*.086,1.427+sin(a)*.086
    segment("Estria do foco",(x,y,-.435),(x,y,-.466),.008,steel,6)
for y in (1.51,1.44,1.37,1.30):
    box("Ventilação da caixa",(.244,y,-.312),(.143,.023,.016),dark,.004)
segment("Comando de avanço",(.077,1.3,-.31),(.077,1.3,-.358),.041,rubber,12)
segment("Parafuso da tampa",(.077,1.3,-.357),(.077,1.3,-.365),.014,brass,6)
box("Abertura do contador",(.102,1.50,-.317),(.11,.050,.014),dark)
box("Janela do contador",(.102,1.50,-.326),(.073,.029,.014),paper,.004)
for x in (-.298,.305):
    for y in (1.268,1.554):
        fastener("Parafuso frontal",x,y,-.317)

group("Carretel com três raios")
ring("Flange superior", (0,.018,0),.17,.123,.015,steel)
ring("Flange inferior", (0,-.021,0),.17,.124,.014,dark)
segment("Núcleo de filme",(0,-.021,0),(0,.014,0),.049,dark,14)
segment("Núcleo de encaixe",(0,-.022,0),(0,.031,0),.035,brass,12)
for index in range(3):
    theta = 2*pi*index/3
    for y in (-.014,.015):
        segment("Raio do carretel",(0,y,0),(.147*cos(theta),y,.147*sin(theta)),.024,steel,6,.011)
    segment("Guia da bobina",(.151*cos(theta),-.023,.151*sin(theta)),
            (.151*cos(theta),.024,.151*sin(theta)),.013,dark,6)

group("Caixa de transporte")
box("Estrado prensado",(0,.088,0),(1,.10,.966),darkwood,.021)
for x in (-.355,.355):
    box("Sapata do estrado",(x,.027,0),(.13,.054,.956),darkwood,.013)
box("Painéis de madeira", (0,.509,0),(.921,.79,.910),wood,.028)
for x in (-.476,.476):
    for z in (-.477,.477):
        box("Cantoneira metálica", (x,.514,z),(.074,.842,.074),steel,.012)
for y in (.166,.832):
    for x in (-.466,.466):
        box("Travessa lateral", (x,y,0),(.067,.091,.928),darkwood,.011)
    for z in (-.466,.466):
        box("Travessa frontal", (0,y,z),(.928,.091,.067),darkwood,.011)
box("Tampa de transporte",(0,.944,0),(.985,.112,.962),darkwood,.019)
for z in (-.282,0,.282):
    box("Ripa da tampa", (0,.985,z),(.925,.030,.225),wood,.008)
for z in (-.466,.466):
    for x in (-.30,.30):
        box("Articulação da alça",(x,.613,z*1.015),(.112,.114,.035),dark,.01)
    direction=1 if z>0 else -1
    points=[(-.30,.605,z),(-.29,.507,z+.022*direction),(-.202,.467,z+.031*direction),
            (.202,.467,z+.031*direction),(.29,.507,z+.022*direction),(.30,.605,z)]
    for a,b in zip(points,points[1:]):
        segment("Alça de transporte",a,b,.024,brass,8)
for z in (-.497,.497):
    box("Borda reforçada",(0,.302,z),(.851,.019,.009),darkwood,.003)

group("Base de fichário")
box("Estrutura recuada",(0,.52,.054),(.952,.81,.80),darkwood,.022)
box("Tampo de expediente",(0,.963,0),(1,.075,1),darkwood,.016)
box("Rodapé recuado",(0,.081,.061),(.953,.162,.795),dark,.012)
for x in (-.327,0,.327):
    box("Porta inferior do fichário",(x,.551,-.396),(.311,.677,.116),wood,.020)
    box("Painel recuado",(x,.54,-.463),(.241,.484,.025),darkwood,.010)
    box("Suporte para etiqueta",(x,.783,-.462),(.12,.073,.033),steel,.007)
    box("Etiqueta vazia",(x,.782,-.484),(.085,.043,.009),paper,.002)
    box("Puxador da porta",(x,.669,-.489),(.106,.026,.031),brass,.008)

group("Luminária de bancada")
for x in (-.145,.145):
    box("Peso do pé",(x,.051,0),(.125,.102,.335),dark,.023)
box("Tampa do contrapeso",(0,.124,.010),(.37,.093,.299),blue,.038)
segment("Coluna de inspeção",(-.072,.172,0),(-.072,1.387,0),.031,steel,10)
for y in (.24,.98,1.372):
    segment("Abraçadeira regulável",(-.072,y-.035,0),(-.072,y+.035,0),.045,dark,12)
segment("Alavanca do suporte",(-.072,1.36,0),(-.072,1.525,.15),.025,steel,10)
segment("Segmento do braço",(-.072,1.52,.15),(.012,1.58,.215),.024,brass,10)
segment("Capa esmaltada",(.012,1.645,.228),(.012,1.495,.268),.056,blue,16,.147)
segment("Aro do refletor",(.012,1.498,.267),(.012,1.478,.270),.148,steel,16)
segment("Difusor",(.012,1.478,.270),(.012,1.472,.271),.125,paper,16)
box("Carcaça do seletor",(.02,1.185,.025),(.129,.202,.124),blue,.019)
box("Placa do seletor",(.02,1.18,.093),(.102,.152,.024),dark,.012)

group("Calha de cabos")
box("Calha de chapa dobrada",(0,0,0),(.152,.12,2.40),blue,.021)
for z in (-1.13,-.70,.70,1.13):
    box("Anel de união",(0,0,z),(.172,.146,.041),steel,.011)
for z in (-.98,.98):
    box("Travessa de fixação",(0,.09,z),(.239,.041,.065),dark,.008)
    box("Pendente da travessa",(0,.143,z),(.041,.113,.051),steel,.005)
    for x in (-.083,.083):
        segment("Chumbador",(x,.106,z),(x,.126,z),.015,brass,6)
for x in (-.035,.035):
    box("Vincos da chapa",(x,-.059,0),(.016,.012,2.35),dark,.003)

group("Caixilho de consulta")
box("Chapa traseira",(0,.5,.014),(.97,.99,.046),blue,.022)
for x in (-.45,.45):
    box("Perfil lateral",(x,.50,-.026),(.083,.996,.099),steel,.012)
for y in (.043,.959):
    box("Perfil horizontal",(0,y,-.026),(.965,.086,.099),steel,.012)
for x in (-.439,.439):
    for y in (.056,.943):
        fastener("Fixador embutido",x,y,-.080)
box("Trava inferior",(0,.051,-.087),(.197,.069,.033),dark,.008)
for x in (-.31,.31):
    box("Presilha do papel",(x,.872,-.067),(.08,.128,.066),brass,.009)

group("Estojo de rolo de 35 mm")
segment("Lata estampada",(0,.007,0),(0,.072,0),.206,steel,24)
ring("Junta prensada",(0,.014,0),.211,.195,.02,dark,24)
ring("Aro da tampa",(0,.068,0),.211,.193,.021,brass,24)
segment("Face superior",(0,.0625,0),(0,.080,0),.185,blue,24)
box("Papel da ficha",(0,.081,-.061),(.172,.003,.083),paper,.009)
for x in (-.113,0,.113):
    box("Fecho de pressão",(x,.053,-.178),(.030,.028,.031),dark,.006)

group("Poltrona de espera do Aurora")
for x in (-.27,.27):
    for z in (-.235,.225):
        segment("Pé dianteiro" if z<0 else "Pé posterior",(x,0,z),(x*.87,.45,z*.82),.029,dark,8)
    segment("Trilho do assento",(x,.34,-.22),(x,.34,.24),.029,steel,8)
    box("Revestimento do braço",(x,.61,-.016),(.101,.071,.523),darkwood,.024)
    segment("Apoio do braço",(x,.37,.104),(x,.61,.138),.026,steel,8)
box("Assento estofado",(0,.444,-.033),(.471,.145,.481),blue,.059,.06)
box("Estrutura do encosto",(0,.746,.211),(.475,.636,.11),dark,.044,.14)
box("Encosto estofado",(0,.766,.165),(.43,.535,.164),blue,.054,.14)
box("Filete do encosto",(0,.881,.084),(.356,.012,.017),brass,.004,.14)
box("Placa de assento",(0,1.003,.284),(.075,.038,.012),steel,.006,.14)

for name, collection in models.items():
    bpy.ops.object.select_all(action="DESELECT")
    for item in collection.objects:
        item.select_set(True)
    bpy.context.view_layer.objects.active = collection.objects[0]
    bpy.ops.export_scene.fbx(filepath=str(exports/(name+".fbx")), use_selection=True,
        object_types={"MESH"}, use_mesh_modifiers=True, axis_forward="-Z", axis_up="Y",
        add_leaf_bones=False, bake_anim=False, apply_unit_scale=True, embed_textures=False)
    triangles = 0
    depsgraph = bpy.context.evaluated_depsgraph_get()
    for item in collection.objects:
        evaluated = item.evaluated_get(depsgraph)
        shape = evaluated.to_mesh()
        shape.calc_loop_triangles()
        triangles += len(shape.loop_triangles)
        evaluated.to_mesh_clear()
    print("BLENDER146_MODELO", name, len(collection.objects), triangles)
    collection.hide_viewport = True

# Deixe o conjunto de projeção aberto ao carregar a fonte. As coleções podem
# ser ligadas individualmente para inspecionar cada modelo na origem.
models["Projetor temporal 16 mm"].hide_viewport = False
bpy.context.scene.name = "Oficina de acabamento do Cine Aurora"
bpy.ops.wm.save_as_mainfile(filepath=str(source), compress=True)
