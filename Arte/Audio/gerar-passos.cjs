const fs = require('node:fs');
const path = require('node:path');

const sampleRate = 32000;
const surfaces = [
  { name: 'Madeira', seed: 8941, peak: .51, landingPeak: .61, decay: .029, noise: .34, lowPass: .18, resonances: [117, 214, 383], ring: .027 },
  { name: 'Passadeira', seed: 2703, peak: .36, landingPeak: .48, decay: .018, noise: .56, lowPass: .07, resonances: [69, 112, 167], ring: .018 },
  { name: 'Metal', seed: 5201, peak: .55, landingPeak: .64, decay: .025, noise: .43, lowPass: .35, resonances: [184, 462, 723], ring: .042 },
];

function synthesize(surface, variant, landing) {
  const duration = landing ? .28 : .167 + variant * .009;
  const count = Math.round(sampleRate * duration);
  const samples = new Float64Array(count);
  const tau = 2 * Math.PI;
  const secondContact = landing ? .031 : .049 + variant * .004;
  const tuning = 1 + (variant - 1.5) * .028;
  let seed = surface.seed + 101 * variant + (landing ? 277 : 0);
  let noise = 0;
  let slow = 0;
  let peak = 0;

  for (let index = 0; index < count; index++) {
    const time = index / sampleRate;
    seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0;
    const random = 2 * seed / 4294967296 - 1;
    noise += surface.lowPass * (random - noise);
    slow += .023 * (noise - slow);

    const heel = (1 - Math.exp(-time / .0022)) * Math.exp(-time / (surface.decay * (landing ? 1.33 : 1)));
    const delayed = Math.max(0, time - secondContact);
    const toe = (1 - Math.exp(-delayed / .0035)) * Math.exp(-delayed / .026) * (landing ? .48 : .39);
    const modes = surface.resonances.reduce((sum, frequency, index) =>
      sum + Math.sin(tau * time * frequency * tuning) * (.45 / (index + 1)), 0);
    const ring = modes * (1 - Math.exp(-time / .004)) * Math.exp(-time / surface.ring);
    const taper = Math.min(1, Math.max(0, (duration - time) / .016));
    const impact = Math.sin(tau * (landing ? 64 : 87) * time) * (1 - Math.exp(-time / .003)) * Math.exp(-time / .014);
    const sample = (surface.noise * (noise - .35 * slow) * (heel + toe) + ring * (1 - surface.noise) + .21 * impact) * taper;
    samples[index] = sample;
    peak = Math.max(peak, Math.abs(sample));
  }

  const wave = Buffer.alloc(44 + count * 2);
  wave.write('RIFF', 0);
  wave.writeUInt32LE(wave.length - 8, 4);
  wave.write('WAVEfmt ', 8);
  wave.writeUInt32LE(16, 16);
  wave.writeUInt16LE(1, 20);
  wave.writeUInt16LE(1, 22);
  wave.writeUInt32LE(sampleRate, 24);
  wave.writeUInt32LE(sampleRate * 2, 28);
  wave.writeUInt16LE(2, 32);
  wave.writeUInt16LE(16, 34);
  wave.write('data', 36);
  wave.writeUInt32LE(count * 2, 40);
  const gain = (landing ? surface.landingPeak : surface.peak) / peak;
  for (let index = 0; index < count; index++)
    wave.writeInt16LE(Math.round(samples[index] * 32767 * gain), 44 + index * 2);
  return wave;
}

const destination = path.resolve(__dirname, '../../Assets/TheLastSection/Audio/Passos');
fs.mkdirSync(destination, { recursive: true });
for (const surface of surfaces) {
  for (let variant = 0; variant < 4; variant++) {
    const name = surface.name + ' - Passo ' + String(variant + 1).padStart(2, '0') + '.wav';
    fs.writeFileSync(path.join(destination, name), synthesize(surface, variant, false));
  }
  fs.writeFileSync(path.join(destination, surface.name + ' - Aterrissagem.wav'), synthesize(surface, 0, true));
}
