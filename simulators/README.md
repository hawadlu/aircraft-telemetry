# Simulator tooling

This directory currently contains a Node.js utility for generating sample telemetry as NDJSON, a checked-in sample file, and generic learning references. It does not currently contain a serial telemetry source or monitor, Pico firmware, or sensor simulators.

This tooling is separate from the .NET simulator project described in the learning labs: the Node.js utility writes a file and does not send telemetry to the API or a serial port.

## Files

| Path | Purpose |
|---|---|
| [`generateFakeNDJsonFile.js`](generateFakeNDJsonFile.js) | Generate telemetry records and write them to an NDJSON file. Uses only Node.js built-in modules. |
| [`testData/telemetry.ndjson`](testData/telemetry.ndjson) | Checked-in sample containing 100 telemetry records. |
| [`examples/`](examples/) | Generic serial and MicroPython I/O learning notes; these are snippets, not runnable telemetry simulators. |
| [`requirements.txt`](requirements.txt) | Lists `pyserial` for host serial tools, but no such tools currently exist in this directory; it is not needed by the Node.js generator. |

## Generate a telemetry file

From the repository root:

```bash
node simulators/generateFakeNDJsonFile.js
```

Or, from this directory:

```bash
node generateFakeNDJsonFile.js
```

By default, this writes 100 records to `./testData.ndjson`, relative to the current working directory. To choose the record count and output location:

```bash
node simulators/generateFakeNDJsonFile.js 50 ./testData
node simulators/generateFakeNDJsonFile.js 50 ./testData/flight.ndjson
```

If the output path ends in `.ndjson`, it is treated as the filename. Otherwise, the generator creates the directory if needed and writes `testData.ndjson` inside it. The count must be an integer from 1 to 2,147,483,647.

The generator emits one JSON object per line with `type`, `version`, `seq`, `timestampUtc`, `lat`, `lon`, `altitudeMetres`, `groundSpeedKmh`, `headingDegrees`, and `batteryVolts`. It models a clockwise orbit around a fixed point at 45 km/h, samples once per second, and gives the output a start timestamp based on the current time. The checked-in sample is a snapshot; run the generator to create a fresh one.

See all options and examples with:

```bash
node simulators/generateFakeNDJsonFile.js --help
```

## Learning references

[`examples/README.md`](examples/README.md) describes the two reference notes:

- [`serial_python_cheatsheet.md`](examples/serial_python_cheatsheet.md) — generic serial I/O examples.
- [`micropython_io_cheatsheet.md`](examples/micropython_io_cheatsheet.md) — generic MicroPython GPIO and bus examples.

These are learning materials only; they do not implement a serial bridge, telemetry stream, or real sensor drivers.
