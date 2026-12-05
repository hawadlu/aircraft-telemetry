# Telemetry schema

The API receives `TelemetryDataPoint` and adds `ReceivedTimeUtc` before sending
`SystemTelemetryDataPoint` to the UI. On the wire, both payloads are flat JSON objects
with camelCase field names. `SystemTelemetryDataPoint` contains the source fields below
plus the system fields in the second table.

## `TelemetryDataPoint`

| C# property | JSON field | Type | Meaning / validation |
|---|---|---|---|
| `Type` | `type` | `string` | Required; producers use `"telemetry"`. |
| `Version` | `version` | `int` | Required; positive integer. This schema describes v1 (`1`). |
| `Seq` | `seq` | `int` | Required; positive source sequence number. |
| `TimestampUtc` | `timestampUtc` | `DateTimeOffset` | Required; source sample time in UTC. |
| `Lat` | `lat` | `double` | Required; latitude in degrees, `-90` to `90`. |
| `Lon` | `lon` | `double` | Required; longitude in degrees, `-180` to `180`. |
| `AltitudeMetres` | `altitudeMetres` | `double` | Required; altitude in metres, `0` to `2147483647`. |
| `HeadingDegrees` | `headingDegrees` | `double` | Required; heading in degrees, `0.01` to `360`. |
| `BatteryVolts` | `batteryVolts` | `double` | Required; battery voltage in volts, `0` to `100`. |

## `SystemTelemetryDataPoint` additions

| C# property | JSON field | Type | Meaning / validation |
|---|---|---|---|
| `GroundSpeedKmh` | `groundSpeedKmh` | `double` | Required; ground speed in km/h, `-10` to `2147483647`. |
| `ReceivedTimeUtc` | `receivedTimeUtc` | `DateTimeOffset` | Required; set by the API when it receives the source payload. |

`SystemTelemetryDataPoint` includes all `TelemetryDataPoint` fields plus these additions.
The API assigns `receivedTimeUtc`; clients must not supply or override it.
