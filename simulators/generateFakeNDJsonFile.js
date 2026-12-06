// AI Generated simulator for generating a fake NDJSON file of telemetry data.


const { createWriteStream } = require('node:fs');
const { mkdir } = require('node:fs/promises');
const path = require('node:path');
const { Readable } = require('node:stream');
const { pipeline } = require('node:stream/promises');

function* generateLines(count) {
  const start = Math.floor(Date.now() / 1000) * 1000;
  const centreLat = -40.957876;
  const centreLon = 174.973096;
  const earthRadius = 6378137;
  const radius = 250;

  // telemetryDataPoint doesn't actually send the speed, but keep it here so that a fake path can be accurately drawn.
  const speedKmh = 45;
  const angularStep = speedKmh / 3.6 / radius;
  const degrees = radians => radians * 180 / Math.PI;
  const round = (value, places) => Number(value.toFixed(places));

  for (let i = 0; i < count; i++) {
    // A clockwise 250 m orbit, sampled once per second.
    const angle = i * angularStep;
    const north = radius * Math.cos(angle);
    const east = radius * Math.sin(angle);
    const point = {
      type: 'telemetry',
      version: 1,
      seq: i + 1,
      timestampUtc: new Date(start + i * 1000).toISOString(),
      lat: round(centreLat + degrees(north / earthRadius), 7),
      lon: round(centreLon + degrees(
        east / (earthRadius * Math.cos(centreLat * Math.PI / 180))
      ), 7),
      altitudeMetres: round(120 + 5 * Math.sin(angle / 2), 2),
      headingDegrees: round((degrees(angle) + 90) % 360, 2) || 360,
      batteryVolts: round(12.6 - 1.8 * (1 - Math.exp(-i / 3600)), 3),
    };
    yield JSON.stringify(point) + '\n';
  }
}

async function main() {
  const args = process.argv.slice(2);
  if (args.length === 1 && ['--help', '-h'].includes(args[0])) {
    console.log('Usage: node generateFakeNDJsonFile.js [lines=100] [directory-or-file=.]');
    console.log('Relative output paths are resolved from your current working directory.');
    console.log('A path ending in .ndjson specifies a filename; otherwise it is a directory containing testData.ndjson.');
    console.log('Example: node simulators/generateFakeNDJsonFile.js 50 ./testData');
    return;
  }

  const rawCount = args[0] ?? '100';
  const count = Number(rawCount);
  if (args.length > 2 || !/^[0-9]+$/.test(rawCount)
      || !Number.isSafeInteger(count) || count < 1 || count > 2147483647) {
    throw new Error('Usage: node generateFakeNDJsonFile.js [lines=100] [directory-or-file=.]\n'
      + 'Line count must be an integer from 1 to 2147483647 (the telemetry seq limit).');
  }
  const target = args[1] ?? '.';
  const output = path.resolve(target.toLowerCase().endsWith('.ndjson')
    ? target
    : path.join(target, 'testData.ndjson'));

  await mkdir(path.dirname(output), { recursive: true });
  await pipeline(
    Readable.from(generateLines(count)),
    createWriteStream(output, { encoding: 'utf8' })
  );
  console.log(`Wrote ${count} telemetry records to ${path.resolve(output)}`);
}

main().catch(error => {
  console.error(`Error: ${error.message}`);
  process.exitCode = 1;
});
