# Simulator tooling

This directory contains a Node.js utility for generating sample telemetry as NDJSON and a standalone Python simulator for replaying it through a virtual serial port for bench testing without a Pico.

This tooling is separate from the .NET simulator project described in the learning labs. The serial simulator sends data to a local virtual serial port, not directly to the API.

## Files

| Path | Purpose |
|---|---|
| [`generateFakeNDJsonFile.js`](generateFakeNDJsonFile.js) | Generate telemetry records and write them to an NDJSON file. Uses only Node.js built-in modules. (AI generated simulator application)|
| [`serialSimulator.py`](serialSimulator.py) | Replay NDJSON at regular intervals through a virtual serial port on macOS/Linux. Uses only the Python 3 standard library. (AI generated simulator application)|
| [`testData/telemetry.ndjson`](testData/telemetry.ndjson) | Checked-in sample containing 100 telemetry records. |
| [`requirements.txt`](requirements.txt) | Lists `pyserial`; it is not needed by the virtual serial simulator or Node.js generator. |

## Virtual serial bench testing

No Homebrew, npm or pip installs are required. Only an existing `python3`
installation is needed for serial replay. Check with:

```bash
python3 --version
```

From the repository root:

```bash
python3 simulators/serialSimulator.py
```

This creates a raw PTY and prints its path, such as `Receiver port: /dev/ttys012`
on macOS or `/dev/pts/3` on Linux.
Leave the simulator running and open that exact path in your C# reader. For example,
in a console project referencing the `System.IO.Ports` NuGet package:

```csharp
using System.IO.Ports;

using var port = new SerialPort(args[0], 115200) { NewLine = "\n" };
port.Open();
while (true)
    Console.WriteLine(port.ReadLine());
```

Pass the printed receiver path as the first argument to your C# application. PTYs
may not appear in `SerialPort.GetPortNames()` or a USB-device picker; configure the
path explicitly. These are local byte streams, not emulated USB devices, so baud
rate does not control replay speed, and USB identity/control-line behaviour is not
simulated. Windows requires a virtual COM-port driver and is not supported by this tool.

By default, one original JSON line plus LF is sent every 1000 ms, looping back to
the beginning at EOF. Timestamps and sequence numbers are **not rewritten**:
they repeat on each pass and timestamps may be old. Generate a fresh file if your
receiver checks freshness; looping is unsuitable for strict monotonic-sequence tests.
There is no reader handshake: connect promptly; queued data may arrive in a burst,
and an absent/slow reader eventually applies backpressure.

```bash
# Faster replay, or a single pass through a different capture
python3 simulators/serialSimulator.py --interval 100
python3 simulators/serialSimulator.py --file ./capture.ndjson --interval 500 --once
```

The default input is resolved relative to the script, so it also works from another
working directory. Explicit `--file` paths are relative to your working directory.
Blank lines are skipped; empty files and malformed/non-object JSON fail before
creating ports. Ctrl+C stops replay and closes the PTY, releasing
the virtual port. Each run may use a different receiver path. `--once` waits one extra interval
after the last record for delivery, then closes the ports; use looping for readers
you intend to connect later.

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
