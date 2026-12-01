const fs = require('node:fs');
const path = require('node:path');

const sampleRate = 24000;
const seconds = 12;
const sampleCount = sampleRate * seconds;
const tau = 2 * Math.PI;

const areas = [
  // The entries describe the two eras as airflow, mechanism and room resonance.
  { name: 'Bilheteria', present: [170, 390, 71, .23, 180, 5], past: [240, 680, 58, .33, 310, 15] },
  { name: 'Manutencao', present: [100, 330, 48, .42, 162, 7], past: [165, 480, 59, .57, 244, 25] },
  { name: 'Deposito', present: [90, 280, 41, .26, 133, 3], past: [140, 440, 67, .35, 200, 11] },
  { name: 'CorredorServico', present: [110, 540, 47, .36, 212, 4], past: [210, 760, 55, .47, 286, 17] },
  { name: 'Sala2', present: [130, 350, 62, .21, 141, 6], past: [245, 820, 74, .40, 321, 24] },
  { name: 'Saguao', present: [255, 690, 81, .15, 283, 7], past: [330, 1050, 89, .26, 451, 13] },
  { name: 'Administracao', present: [180, 420, 55, .18, 233, 9], past: [260, 660, 61, .32, 350, 12] },
  { name: 'ArquivoFechado', present: [75, 245, 39, .16, 112, 2], past: [120, 390, 44, .36, 179, 8] },
  { name: 'UltimaSessao', present: [160, 470, 64, .18, 192, 5], past: [220, 950, 72, .45, 360, 24] },
];

function seededRandom(seed) {
  return () => {
    seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0;
    return seed / 4294967296;
  };
}

function render(parameters, seed, rmsTarget) {
  const [low, high, motorHz, motorMix, resonanceHz, pulseCount] = parameters;
  const random = seededRandom(seed);
  const partials = Array.from({ length: 28 }, (_, index) => {
    const bandPosition = (index + random()) / 28;
    const cycles = Math.round(seconds * (low + (high - low) * bandPosition));
    return { cycles, phase: random() * tau, gain: (1 - .63 * bandPosition) * (.5 + random() * .5) };
  });

  const samples = new Float64Array(sampleCount);
  let sum = 0;
  for (let index = 0; index < sampleCount; index++) {
    const angle = tau * index / sampleCount;
    let air = 0;
    for (const partial of partials)
      air += Math.sin(partial.cycles * angle + partial.phase) * partial.gain;
    air *= .15;

    const drift = .76 + .15 * Math.sin(angle * 2 + seed) + .09 * Math.sin(angle * 5);
    const pulse = .72 + .28 * Math.sin(angle * pulseCount + seed);
    const motor = .62 * Math.sin(angle * motorHz * seconds) + .18 * Math.sin(angle * motorHz * seconds * 2 + .4);
    const resonance = .26 * Math.sin(angle * resonanceHz * seconds + .7) * pulse * pulse;
    samples[index] = air * drift * (1 - motorMix) + motor * pulse * motorMix + resonance * motorMix;
    sum += samples[index];
  }

  const mean = sum / sampleCount;
  let peak = 0;
  let squares = 0;
  for (let index = 0; index < sampleCount; index++) {
    samples[index] -= mean;
    peak = Math.max(peak, Math.abs(samples[index]));
    squares += samples[index] * samples[index];
  }
  const gain = Math.min(rmsTarget / Math.sqrt(squares / sampleCount), .38 / peak);
  return samples.map(sample => sample * gain);
}

function writeWave(filename, samples) {
  const seam = (samples[0] + samples.at(-1)) / 2;
  const startCorrection = seam - samples[0];
  const endCorrection = seam - samples.at(-1);
  const taperLength = sampleRate * .005;
  for (let index = 0; index < taperLength; index++) {
    const blend = .5 * (1 + Math.cos(Math.PI * index / taperLength));
    samples[index] += startCorrection * blend;
    samples[sampleCount - 1 - index] += endCorrection * blend;
  }

  const wave = Buffer.alloc(44 + samples.length * 2);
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
  wave.writeUInt32LE(samples.length * 2, 40);
  let peak = 0;
  let energy = 0;
  for (let index = 0; index < samples.length; index++) {
    const value = Math.round(samples[index] * 32767);
    wave.writeInt16LE(value, 44 + index * 2);
    peak = Math.max(peak, Math.abs(value));
    energy += value * value;
  }
  if (wave.readInt16LE(44) !== wave.readInt16LE(wave.length - 2))
    throw new Error('Emenda PCM divergente em ' + filename);
  fs.writeFileSync(filename, wave);
  console.log(path.basename(filename), 'pico', (peak / 32768).toFixed(3),
    'RMS', (Math.sqrt(energy / samples.length) / 32768).toFixed(3));
}

const destination = path.resolve(__dirname, '../../Assets/TheLastSection/Audio/Ambiencias');
fs.mkdirSync(destination, { recursive: true });
for (const [index, area] of areas.entries()) {
  writeWave(path.join(destination, area.name + ' - Presente.wav'), render(area.present, 1289 + index * 37, .075));
  writeWave(path.join(destination, area.name + ' - Passado.wav'), render(area.past, 2401 + index * 53, .085));
}
