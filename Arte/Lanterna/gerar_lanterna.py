"""Cria a fonte Blender e exporta as cinco peças da lanterna para a Unity."""

import argparse
import math
import sys
from pathlib import Path

import bpy
import bmesh


def radial(name, rings, color):
    sides = 16
    vertices = [
        (radius * math.cos(2 * math.pi * segment / sides), -axis,
         radius * math.sin(2 * math.pi * segment / sides))
        for axis, radius in rings for segment in range(sides)
    ]
    faces = [tuple(reversed(range(sides)))]
    for ring in range(len(rings) - 1):
        for segment in range(sides):
            first = ring * sides + segment
            following = ring * sides + (segment + 1) % sides
            faces.append((first, following, following + sides, first + sides))
    faces.append(tuple(range(len(vertices) - sides, len(vertices))))
    mesh = bpy.data.meshes.new(name)
    mesh.from_pydata(vertices, [], faces)
    data = bmesh.new()
    data.from_mesh(mesh)
    bmesh.ops.recalc_face_normals(data, faces=list(data.faces))
    data.to_mesh(mesh)
    data.free()
    mesh.update()
    part = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(part)
    finish(part, color)
    return part


def finish(part, color):
    material = bpy.data.materials.new(part.name)
    material.diffuse_color = color
    part.data.materials.append(material)


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument("fonte", type=Path)
    parser.add_argument("exportacao", type=Path)
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:])
    bpy.ops.wm.read_factory_settings(use_empty=True)

    graphite = (.075, .085, .095, 1)
    rubber = (.035, .045, .048, 1)
    alloy = (.14, .205, .22, 1)
    amber = (.49, .19, .085, 1)
    glass = (.68, .82, .84, 1)
    body = radial("Corpo", [(-.5, .40), (-.43, .49), (-.20, .49),
                           (.30, .38), (.48, .45), (.5, .43)], graphite)
    grip_rings = [(-.5, .41)]
    for index in range(6):
        z = -.46 + index * .165
        grip_rings.extend([(z, .45), (z + .04, .50), (z + .09, .50), (z + .12, .44)])
    grip_rings.append((.50, .41))
    grip = radial("Empunhadura", grip_rings, rubber)
    rim = radial("Aro", [(-.5, .37), (-.27, .43), (.03, .49), (.33, .5),
                         (.50, .44), (.42, .36), (.20, .35)], alloy)
    glass_part = radial("Lente", [(-.5, .46), (-.30, .49), (.32, .48), (.5, .40)], glass)
    bpy.ops.mesh.primitive_cube_add(size=1)
    switch = bpy.context.object
    switch.name = "Interruptor"
    switch.data.name = switch.name
    bevel = switch.modifiers.new("Bordas do interruptor", "BEVEL")
    bevel.width = .19
    bevel.segments = 2
    finish(switch, amber)

    parts = (
        (body, (0, .031, 0), (.116, .25, .116)),
        (grip, (0, .109, 0), (.133, .103, .134)),
        (rim, (0, -.105, 0), (.176, .086, .165)),
        (glass_part, (0, -.151, 0), (.132, .016, .125)),
        (switch, (0, .015, .066), (.044, .068, .025)),
    )
    for part, center, scale in parts:
        part.location = center
        part.scale = scale
    args.fonte.parent.mkdir(parents=True, exist_ok=True)
    args.exportacao.parent.mkdir(parents=True, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=str(args.fonte.resolve()), compress=True)

    # Exporta as malhas centradas. Os encaixes da Unity já guardam posição e escala.
    for part, _, _ in parts:
        part.location = (0, 0, 0)
        part.scale = (1, 1, 1)
    bpy.ops.export_scene.fbx(filepath=str(args.exportacao.resolve()), object_types={"MESH"},
                             apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS",
                             axis_forward="-Z", axis_up="Y", bake_anim=False)
    print("LANTERNA_BLENDER_OK", len(parts), args.exportacao)


if __name__ == "__main__":
    main()
