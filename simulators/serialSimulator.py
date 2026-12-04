"""Replay NDJSON through a virtual serial port using only the standard library."""

import argparse
import json
import os
from pathlib import Path
import signal
import sys
import time


def interval_ms(value):
    try:
        interval = int(value)
    except ValueError:
        raise argparse.ArgumentTypeError("interval must be a positive integer in milliseconds")
    if not 1 <= interval <= 2147483647:
        raise argparse.ArgumentTypeError("interval must be between 1 and 2147483647 ms")
    return interval


def load_records(file):
    records = []
    with file.open(encoding="utf-8") as source:
        for number, line in enumerate(source, 1):
            line = line.rstrip("\r\n")
            if not line.strip():
                continue
            try:
                record = json.loads(line)
            except ValueError as error:
                raise ValueError(f"{file}:{number}: {error}") from error
            if not isinstance(record, dict):
                raise ValueError(f"{file}:{number}: expected a JSON object")
            records.append((line + "\n").encode("utf-8"))
    if not records:
        raise ValueError(f"No telemetry records in {file}")
    return records


def stop(signum, frame):
    raise KeyboardInterrupt


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--file", type=Path,
                        default=Path(__file__).resolve().parent / "testData" / "telemetry.ndjson",
                        help="NDJSON source (default: testData/telemetry.ndjson beside this script)")
    parser.add_argument("--interval", type=interval_ms, default=1000,
                        help="milliseconds between records (default: 1000)")
    parser.add_argument("--once", action="store_true", help="stop after one pass instead of looping")
    args = parser.parse_args()
    if os.name != "posix":
        parser.error("Virtual serial ports require macOS or Linux; Windows is not supported.")

    import pty
    import tty

    records = load_records(args.file)
    interval = args.interval / 1000
    signal.signal(signal.SIGTERM, stop)
    master, slave = pty.openpty()
    try:
        tty.setraw(slave)
        print(f"Receiver port: {os.ttyname(slave)}", flush=True)
        mode = "once" if args.once else "looping"
        print(f"Replaying {len(records)} records every {args.interval} ms ({mode}).", flush=True)
        print("Connect your C# reader to this port. Press Ctrl+C to stop.", flush=True)
        while True:
            for record in records:
                time.sleep(interval)
                data = record
                while data:
                    written = os.write(master, data)
                    data = data[written:]
            if args.once:
                # Allow the reader to consume the final record before closing.
                time.sleep(interval)
                break
    finally:
        os.close(slave)
        os.close(master)


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        pass
    except (OSError, ValueError) as error:
        print(f"Error: {error}", file=sys.stderr)
        sys.exit(1)
