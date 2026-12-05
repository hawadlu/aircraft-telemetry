# Telemetry schema

The telemetry contract has two related payloads:

- **`TelemetryDataPoint`** is the source record. Sensors/transmitter produce it, the ground
  station receives it, and the serial bridge forwards it to the API without enrichment.
  The software simulator produces the same payload.
- **`SystemTelemetryDataPoint`** is the API-enriched record. It contains every
  `TelemetryDataPoint` field, unchanged, plus system-owned metadata. The API sends this
  payload to the UI through REST and SignalR.

```text
Sensors / transmitter -> ground station -> serial bridge
       TelemetryDataPoint throughout              |
                                                  | TelemetryDataPoint
                                                  v
Software simulator -- TelemetryDataPoint -------> API
                                                  |
                                                  | SystemTelemetryDataPoint
                                                  v
                                                  UI
```

This document is based on the lab records
[`TelemetryDataPoint.cs`](../learningLabs/05-SignalR/api/SignalR%20Simulator/SignalR%20Simulator/TelemetryDataPoint.cs)
and
[`SystemDataTelemetryPoint.cs`](../learningLabs/05-SignalR/api/SignalR%20Simulator/SignalR%20Simulator/SystemDataTelemetryPoint.cs).
The latter filename differs from its declared class name: **`SystemTelemetryDataPoint`**
is the type name used here.

This defines the target implementation contract, not a claim that the lab transports
already implement it. In particular, the API owns enrichment even though the lab's
constructor comment mentions the ground receiver.

## JSON naming and transport

C# property names use PascalCase; JSON property names use **camelCase** consistently
across serial, files, HTTP, and SignalR.

The supplied records have no explicit JSON-name attributes. Standalone
`JsonSerializer.Serialize` does not automatically use the ASP.NET Core web naming
convention, so each transport must be configured consistently. Do not rely on
case-insensitive deserialization to make mismatched producers compatible.

| Boundary | Payload | Framing |
|---|---|---|
| Transmitter -> ground station -> serial bridge | `TelemetryDataPoint` | One UTF-8 JSON object per line (NDJSON) on the serial boundary |
| Simulator or bridge -> `POST /api/telemetry` | `TelemetryDataPoint` | One JSON object as the HTTP body, `Content-Type: application/json` |
| API -> latest/history REST responses | `SystemTelemetryDataPoint` | JSON object for a populated latest response; array for history |
| API -> UI live updates | `SystemTelemetryDataPoint` | Structured SignalR event argument, not a JSON string inside a `text` field |

NDJSON records end in LF (`\n`); readers should tolerate CRLF (`\r\n`) and ignore blank
lines. A record must not contain literal unescaped newlines. Serial reads can split one
record across chunks or contain several records at once; a read is not a message boundary.
Radio packet encoding/fragmentation is outside this document; the decoded source record
must preserve this contract.

The exact SignalR event name and the empty-latest HTTP response remain endpoint-level
decisions; neither changes the two payload shapes.

## TelemetryDataPoint

All ten properties are required and non-null. JSON numbers must be numbers, not quoted
strings. All `double` values must be finite: NaN and infinity are not valid JSON numbers.
Bounds below are **inclusive** and match the supplied C# annotations.

| C# property | JSON field | C# type | Meaning / validation |
|---|---|---|---|
| `Type` | `type` | `string` | Required non-empty, non-whitespace string. Telemetry producers use `"telemetry"`. The supplied `[Required]` attribute does not itself enforce that literal. |
| `Version` | `version` | `int` | Schema version, integer from `1` to `2147483647`. This document describes v1 (`1`). |
| `Seq` | `seq` | `int` | Source sequence number, integer from `1` to `2147483647`; `0` is invalid. |
| `TimestampUtc` | `timestampUtc` | `DateTimeOffset` | UTC time the source sample was recorded, as an ISO 8601 timestamp. |
| `Lat` | `lat` | `double` | Latitude in decimal degrees, `-90` to `90`. |
| `Lon` | `lon` | `double` | Longitude in decimal degrees, `-180` to `180`. |
| `AltitudeMetres` | `altitudeMetres` | `double` | Altitude in metres, `0` to `2147483647`. The altitude reference is not specified by the class; see open decisions below. |
| `GroundSpeedKmh` | `groundSpeedKmh` | `double` | Ground speed in kilometres per hour, `-10` to `2147483647`. |
| `HeadingDegrees` | `headingDegrees` | `double` | Heading in degrees, `0.01` to `360`. |
| `BatteryVolts` | `batteryVolts` | `double` | Battery voltage in volts, `0` to `100`. |

### Source example

Formatted here for readability; serial/replay transport uses the same object on one line.

```json
{
  "type": "telemetry",
  "version": 1,
  "seq": 42,
  "timestampUtc": "2026-12-05T02:00:00Z",
  "lat": -40.957876,
  "lon": 174.973096,
  "altitudeMetres": 120.5,
  "groundSpeedKmh": 45.0,
  "headingDegrees": 180.0,
  "batteryVolts": 16.4
}
```

The serial bridge forwards this source record, not a `SystemTelemetryDataPoint`. It must
not replace the source timestamp, renumber samples, convert units, or add receipt metadata.

## SystemTelemetryDataPoint

The C# record inherits from `TelemetryDataPoint`. On the wire this is a **flat JSON object**:
all ten source fields plus the following required field, not a nested `telemetry` object.

| C# property | JSON field | C# type | Meaning / ownership |
|---|---|---|---|
| `ReceivedTimeUtc` | `receivedTimeUtc` | `DateTimeOffset` | UTC time the API received the source record for ingestion. Assigned by the API using its own clock, then retained with the accepted record. |

The API constructs the enriched record after validation succeeds, preserving all source
field values. Capture receipt time at ingestion, not later when a GET request or live
broadcast serializes the record.

`receivedTimeUtc` is **not** a sensor value, ground-station timestamp, or bridge timestamp.
It is not the previously suggested `receivedAtUtc` field: the canonical name follows the
supplied record, `ReceivedTimeUtc` / `receivedTimeUtc`.

### API-to-UI example

```json
{
  "type": "telemetry",
  "version": 1,
  "seq": 42,
  "timestampUtc": "2026-12-05T02:00:00Z",
  "lat": -40.957876,
  "lon": 174.973096,
  "altitudeMetres": 120.5,
  "groundSpeedKmh": 45.0,
  "headingDegrees": 180.0,
  "batteryVolts": 16.4,
  "receivedTimeUtc": "2026-12-05T02:00:00.150Z"
}
```

The UI consumes this enriched shape for current values, history, and live updates.
Raw source capture, if exposed separately, remains source data and does not acquire
`receivedTimeUtc` merely because the API stores it.

Additional system fields can be introduced later with an explicit contract update;
`ReceivedTimeUtc` is the only additional field in the supplied class.

## Timestamps and freshness

- Write timestamps in UTC, preferably with `Z`; an explicit zero offset (`+00:00`) also
  represents UTC. Preserve fractional seconds when present.
- `timestampUtc` answers **when the source recorded the sample**.
- `receivedTimeUtc` answers **when the API received it**.
- Determine time since last API receipt using `receivedTimeUtc`, not a sender-controlled
  timestamp. This measures ingestion freshness, not necessarily freshness of the original
  measurement: replay can deliver old samples now.
- Source/API clock differences mean subtracting these timestamps is not a reliable network
  latency measurement without clock synchronization. Do not reject a record solely because
  the source timestamp is later than API receipt time.
- Browser/API connectivity is separate from telemetry freshness. A connected SignalR client
  does not prove that new samples are reaching the API.

The `DateTimeOffset` type can represent nonzero offsets; UTC-only enforcement is an
application validation rule, not something the property type or `[Required]` guarantees.

## Validation rules

The API is the authoritative validator. Serial framing and basic parse/shape checks in the
bridge do not replace API validation.

1. Reject malformed JSON, non-object payloads, missing/null required fields, wrong JSON
   types, invalid timestamps, and out-of-range values.
2. Validate the numeric bounds in the table without silently clamping, wrapping, or
   replacing invalid input.
3. Keep v1's allowed numeric version range distinct from supported schema versions.
   An implementation supporting only v1 must explicitly reject unsupported versions rather
   than assuming every positive version has the same shape.
4. Ignore unknown fields for forward compatibility, but never trust a submitted
   `receivedTimeUtc`: the API assigns its own authoritative value.
5. Invalid input must not replace latest state, enter accepted history, or produce an
   accepted-telemetry live event. Return an explicit validation error; diagnostics may
   separately capture the rejected input.

C# `required` members and Data Annotations express intent but do not by themselves guarantee
validation on every transport. JSON deserialization and the actual endpoint validation
path must both be exercised. In particular, test omitted numeric properties separately
from explicitly supplied zero.

## Sequence gaps

`seq` belongs to the source and passes through the system unchanged. Within an established,
in-order source run, receiving `100`, `101`, `105` indicates missing sequence numbers
`102` through `104`. The API owns gap tracking; the bridge does not fill gaps or renumber.

The supplied classes contain no aircraft, source, session, or boot identifier. Sequence
numbers alone therefore cannot distinguish retransmission, out-of-order arrival, and a
source restart. Do not claim globally unique IDs or exactly-once delivery from `seq`.
Restart/reset and duplicate handling must be decided before relying on gap counts across
runs. Integer overflow/wrap behaviour is also not defined by the classes.

## Decisions to settle before the relevant implementation

These are not reasons to silently change the supplied model:

| Topic | Current model / question |
|---|---|
| North heading | The annotations allow `360` but reject `0`, including `0.009`. Confirm whether to retain this convention or deliberately move to a zero-based heading range. |
| Negative speed | Values down to `-10 km/h` are permitted. Confirm the intended meaning/tolerance. |
| Altitude reference | Negative altitude is rejected; establish whether altitude means above sea level, takeoff location, or another datum. |
| Missing sensor data | Every sensor field is required and non-null. Decide how no GPS fix or an unavailable sensor is represented; do not invent valid-looking zeros. |
| Type discriminator | Producers use `"telemetry"`; decide whether the API must enforce exactly that literal beyond `[Required]`. |
| Stream identity | Define restart, duplicate, ordering, and retry policy; introduce source/session identity only with an explicit contract change if needed. |
| Resource limits | Choose maximum serial-line/body size and bounded capture/history limits. These are not defined by the records. |

Earlier TDD-plan examples may use `receivedAtUtc`, sequence zero, or a heading range of
`0..359`. Those do not match these supplied records. Use the field names and bounds in
this document when writing production implementation and its tests; update the older
plans as those tests are implemented.


<i>This document was edit by API based on already defined schemas.</i>