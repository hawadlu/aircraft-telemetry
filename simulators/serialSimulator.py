"""Replay NDJSON through a socat virtual serial port."""

import argparse
import json
import os
from pathlib import Path
import shutil
import subprocess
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


def confirm_personal_laptop():
    while True:
        try:
            answer = input("Are you on a work laptop? [y/n]: ").strip().lower()
        except EOFError:
            print("\nStopping.")
            return False
        if answer in ("y", "yes"):
            print("Stopping because this is a work laptop.")
            return False
        if answer in ("n", "no"):
            return True
        print("Please answer y or n.")


def start_socat(alias, socat):
    command = [
        "sudo",
        socat,
        "-u",
        "-",
        f"PTY,raw,echo=0,link={alias}",
    ]
    process = subprocess.Popen(command, stdin=subprocess.PIPE)
    deadline = time.monotonic() + 10
    while time.monotonic() < deadline:
        if alias.exists():
            return process
        if process.poll() is not None:
            raise RuntimeError(f"socat exited with status {process.returncode}")
        time.sleep(0.1)
    process.terminate()
    process.wait()
    raise RuntimeError(f"Timed out waiting for socat to create {alias}")


def stop_socat(process):
    if process.stdin:
        try:
            process.stdin.close()
        except BrokenPipeError:
            pass
    try:
        process.wait(timeout=5)
    except subprocess.TimeoutExpired:
        process.terminate()
        try:
            process.wait(timeout=5)
        except subprocess.TimeoutExpired:
            process.kill()
            process.wait()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--file", type=Path,
                        default=Path(__file__).resolve().parent / "testData" / "testData.ndjson",
                        help="NDJSON source (default: testData/testData.ndjson beside this script)")
    parser.add_argument("--interval", type=interval_ms, default=1000,
                        help="milliseconds between records (default: 1000)")
    parser.add_argument("--once", action="store_true", help="stop after one pass instead of looping")
    args = parser.parse_args()

    if not confirm_personal_laptop():
        return
    if sys.platform != "darwin":
        parser.error("This serial-port simulator requires macOS.")
    socat = shutil.which("socat")
    if not socat:
        parser.error("socat not found; install it with: brew install socat")

    records = load_records(args.file)
    alias = Path(f"/dev/tty.aircraft-telemetry-{os.getpid()}")
    process = None
    try:
        process = start_socat(alias, socat)
        print(f"Receiver port: {alias}", flush=True)
        print(f"Replaying {len(records)} records every {args.interval} ms "
              f"({'once' if args.once else 'looping'}).", flush=True)
        print("Press Ctrl+C to stop.", flush=True)
        while True:
            for record in records:
                time.sleep(args.interval / 1000)
                process.stdin.write(record)
                process.stdin.flush()
            if args.once:
                time.sleep(args.interval / 1000)
                break
    finally:
        if process is not None:
            stop_socat(process)


if __name__ == "__main__":
    try:
        main()
    except KeyboardInterrupt:
        pass
    except (OSError, ValueError, RuntimeError) as error:
        print(f"Error: {error}", file=sys.stderr)
        sys.exit(1)
