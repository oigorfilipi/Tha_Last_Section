"""Sintetiza o ruído de movimento e o contato dos mecanismos da Bomboniere."""

import argparse
import math
import random
import struct
import sys
import wave
from pathlib import Path


RATE = 24000
SETTINGS = {
    "Vitrine_Abrir": (.60, 1340, 380, .19, .45),
    "Vitrine_Fechar": (.60, 1030, 285, .16, .65),
    "Caixa_Abrir": (.54, 680, 212, .34, .74),
    "Caixa_Fechar": (.54, 540, 166, .28, .84),
    "Pipoqueira_Abrir": (.66, 1560, 489, .31, .55),
    "Pipoqueira_Fechar": (.66, 1180, 358, .26, .68),
    "Refrigerador_Abrir": (.81, 390, 126, .16, .48),
    "Refrigerador_Fechar": (.81, 281, 91, .14, .78),
    "Dispensador_Acionar": (.72, 920, 187, .23, .60),
}


def render(name, spec, index, folder):
    length, rail_hz, strike_hz, friction, strength = spec
    rng = random.Random(13700 + index)
    window = [0.0, 0.0]
    signal = bytearray()
    strikes = [(0.012, .30), (length - .09, strength)]
    if name.startswith("Dispensador"):
        strikes.insert(1, (.25, .55))
    count = int(length * RATE)
    for sample in range(count):
        t = sample / RATE
        noise = rng.uniform(-1, 1)
        window[0] += .095 * (noise - window[0])
        window[1] += .31 * (noise - window[1])
        motion = math.sin(math.pi * t / length) ** 2
        tone = math.sin(2 * math.pi * (rail_hz * t + 90 * t * t))
        value = friction * motion * (window[1] - window[0] + .17 * tone)
        for at, gain in strikes:
            age = t - at
            if age >= 0:
                impact = (.54 * math.sin(2 * math.pi * strike_hz * age)
                          + .22 * math.sin(2 * math.pi * rail_hz * age)
                          + .24 * noise)
                value += gain * impact * math.exp(-age * 72) * min(age * 1800, 1)
        fade = min(t * 250, (length - t) * 140, 1)
        signal.extend(struct.pack("<h", round(19200 * value * fade)))
    with wave.open(str(folder / (name + ".wav")), "wb") as output:
        output.setparams((1, 2, RATE, 0, "NONE", "not compressed"))
        output.writeframes(signal)


if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("destino", type=Path)
    args = parser.parse_args(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else None)
    args.destino.mkdir(parents=True, exist_ok=True)
    for number, (name, settings) in enumerate(SETTINGS.items()):
        render(name, settings, number, args.destino)
