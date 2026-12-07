# Temporary architecture and code-layout advice

> AI-generated design guidance, not an implementation specification or production code.
> Delete this document when it has served its purpose, or move the decisions you keep into
> the component READMEs and architecture document.

## 1. The main recommendation

Keep the existing component boundaries. Within each component, separate **decisions**
from **communication with the outside world**.

```text
Simulator ----HTTP----> API ----REST / SignalR----> React GUI
                        ^
                        |
Receiver -----HTTP------+
   ^
   |
USB / radio hardware (later)
```

Decisions include validation, sequence handling, history ordering, and coordinate mapping.
Outside-world communication includes HTTP, serial ports, files, clocks, and map rendering.
Decision-making code should be callable in a test without starting the rest of the system.

You do not need microservices beyond the processes already planned, a message broker, a
generic repository framework, or a full Clean Architecture project hierarchy. Start with
folders inside one production project per .NET executable and one test project beside it.
Split assemblies later only when a real dependency or reuse problem justifies it.

The folder trees below are suggested destinations, not scaffolding to create in advance.
Add a folder when its first meaningful responsibility appears.

## 2. Ground the design in the repository

- `../src/api` and `../src/receiver` currently contain guides and TDD plans, not production .NET projects.
- `../src/react-gui` is a React + TypeScript + Vite starter. Mantine, MapLibre, SignalR, and the
  proposed frontend test tooling are not installed there yet.
- `simulators/` contains existing Node/Python bench tools. Keep these separate from the
  planned .NET application in a future `simulator/` folder.
- The roadmap describes completed lab capabilities; do not assume those capabilities
  already exist in the production component folders.
- [`telemetry-schema.md`](telemetry-schema.md) defines the source `TelemetryDataPoint`
  and API-enriched `SystemTelemetryDataPoint`. Use its field names and bounds when
  building producers and consumers; settle its listed open decisions as needed.

Use the existing architecture and component TDD plans as starting material, not unquestioned
specifications: some details are proposals or unresolved choices.

## 3. Contracts: the most valuable thing to settle early

Document a small v1 contract with one valid example and a few invalid examples. Define:

| Concern | What needs to be explicit |
|---|---|
| Fields | Required versus optional, units, numeric ranges, nullability |
| JSON | Exact names/casing, supported versions, treatment of unknown fields |
| Framing | Serial/replay uses one JSON object per line; HTTP POST carries one object |
| Time | Source `timestampUtc` versus API-assigned `receivedTimeUtc` |
| Read APIs | Empty-state responses, history order and limit, error response shape |
| Live updates | Event name and payload; how REST snapshots and live events fit together |
| Ordering | Meaning of "latest", duplicate/out-of-order handling, sequence reset |
| Failures | What acceptance guarantees about state, raw logging, and publication |

Keep a received/source message distinct from an accepted API record: the latter carries
server metadata. Do not let a sender supply authoritative server receipt time.

The API owns authoritative validation. The receiver can reject malformed/schema-shaped
junk, but must not develop a competing set of business rules. The GUI may defensively
check an API response's shape so it can show an error; it does not revalidate the aircraft's
telemetry or parse serial NDJSON.

Initially, matching DTOs in a few components plus shared JSON examples are manageable.
If C# DTO duplication starts causing drift, extract a small `Telemetry.Contracts` library:
wire types and serialization conventions only, with no hosting, persistence, or UI
dependencies. TypeScript still needs a compatible representation; a C# library alone does
not synchronize the browser contract. Consider generation only when manual drift becomes
a demonstrated problem.

## 4. API: one clear ingestion path

```text
api/
  Telemetry.Api/
    Program.cs
    Telemetry/
      TelemetryEndpoints.cs
      IngestTelemetry.cs
      TelemetryValidator.cs
      TelemetryMessage.cs
      AcceptedTelemetry.cs
      TelemetryStore.cs
      SequenceTracker.cs
      TelemetryStatus.cs
    Realtime/
      TelemetryHub.cs
      SignalRTelemetryPublisher.cs
    Logging/
      IRawTelemetrySink.cs
      FileRawTelemetrySink.cs
    Configuration/
      TelemetryOptions.cs
    appsettings.json
  Telemetry.Api.Tests/
    Telemetry/
    Integration/
    Logging/
```

**Keep `Program.cs` as the wiring point.** It registers dependencies, validates
configuration, and maps routes. It should not contain history-buffer management, sequence
calculations, or a long ingest handler.

**Keep endpoints thin.** They translate HTTP input and results. A single ingestion
operation coordinates validation, receipt time, state updates, logging, and live
publication. Do not separately implement that pipeline in a POST handler and a hub.
The hub is for live delivery, not a second owner of state.

**Keep rules small and explicit.** Validation can be a plain class/function with no I/O.
Status calculation takes a timestamp and "now"; sequence tracking takes the previous state
and incoming sequence. These do not need an interface merely to be unit-tested.

**Own latest and history together.** A single store can update both under one concurrency
policy and return snapshots rather than exposing a mutable collection. ASP.NET requests
can overlap even with one aircraft. Sequence tracking must follow the same accepted order
as state updates; unrelated locks around individual fields do not guarantee that.
Do not hold a state lock while awaiting disk or network I/O.

**Make side-effect failures deliberate.** A state update, file append, and SignalR send
are not one atomic transaction. Before implementing ingestion, decide what happens if
logging fails or publication fails after state changes. Avoid returning an ambiguous
failure that invites blind retries without accounting for duplicate ingestion. In-memory
acceptance is not durable storage; promise only what you actually implement.

**Separate two kinds of logs.** An accepted-record NDJSON log is not the same as diagnostic
capture of rejected input. Malformed input cannot safely be appended verbatim as if it were
a valid NDJSON record. If capturing it, use a separate bounded diagnostic sink or an escaped
structured envelope, and document exactly what `/raw` returns.

Use injected `TimeProvider` for time-dependent behaviour. Start with the existing TDD plan's
MSTest conventions and `WebApplicationFactory` for HTTP integration.

**First tests:** valid/invalid input, missing required values not silently becoming zero,
empty state, bounded history, exact stale thresholds, concurrent acceptance consistency,
and logging/publication failure behaviour.

## 5. Simulator: separate what to send from how to send it

```text
simulator/                         # future .NET app, not simulators/ bench tooling
  Telemetry.Simulator/
    Program.cs
    SimulationRunner.cs
    Sources/
      StaticTelemetrySource.cs
      OrbitTelemetrySource.cs
      NdjsonReplaySource.cs
    Transport/
      TelemetryApiClient.cs
    Configuration/
      SimulatorOptions.cs
  Telemetry.Simulator.Tests/
    Sources/
    Transport/
```

The runner coordinates **get next record -> wait for the intended interval -> send**.
The source determines values; the HTTP client knows URLs, serialization, and response
handling. An orbit calculation should be testable without an HTTP server or real delays.

Start with a static source. Introduce a source interface when adding a second source,
not an elaborate plugin system before the first record works.

Make replay reproducible: define whether it preserves original timestamps and sequence
numbers or rebases them. Label any deliberate corruption/failure mode rather than mixing
it into normal generation. A seeded random source helps reproduce generated failures.
Looping an old file is not automatically a valid monotonic live stream.

Check HTTP responses, apply timeouts, support cancellation, and report failed sends.
Do not retry every failure identically: invalid input is different from an unavailable
API, and a timeout does not prove that the API failed to accept a record.

**First tests:** deterministic generated values, replay order and EOF behaviour,
serialization matching the contract, failed HTTP responses, and cancellation.
Test the HTTP adapter using a fake `HttpMessageHandler`, not a live API.

## 6. Receiver: a transport pipeline, not another backend

```text
receiver/
  Telemetry.Receiver/
    Program.cs
    ReceiverWorker.cs
    Input/
      SerialTelemetrySource.cs
      FileTelemetrySource.cs
    Framing/
      NdjsonLineFramer.cs
    Parsing/
      TelemetryLineParser.cs
    Forwarding/
      TelemetryApiForwarder.cs
    Configuration/
      ReceiverOptions.cs
  Telemetry.Receiver.Tests/
    Framing/
    Parsing/
    Forwarding/
    Integration/
```

Keep the flow visible: **read chunks -> frame lines -> parse/check shape -> forward**.
The worker coordinates lifecycle and cancellation. The serial adapter alone owns opening,
closing, and reconnecting the port. The forwarder alone owns HTTP.

A line framer is a small stateful object: it retains an incomplete line between chunks.
It can still be deterministic and tested entirely in memory. Test split lines, several
lines in one chunk, CRLF, and blank lines.

Bound the unfinished-line buffer. Define how an overlong line is reported and discarded
until the next delimiter, and clear partial framing state when changing/reconnecting a
source so unrelated transmissions cannot be joined.

Start with sequential processing unless measurements show it cannot keep up. If adding a
queue later, make it bounded and explicitly choose backpressure versus dropping, with
observable drop counts. An unavailable API must not cause unbounded RAM growth.
Serial reconnection and HTTP retry are separate concerns with separate status reporting.

Forward the original payload without rewriting source timestamps or units, including
unknown fields if the contract permits them. Parsing into a reduced DTO and reserializing
can accidentally remove those fields. Preserve raw input when required.

**First tests:** arbitrary chunk boundaries, malformed/oversized input, reconnect buffer
reset, HTTP failure followed by recovery, and unchanged forwarded payloads.
A recorded forwarder call proves one attempt in that test, not exactly-once delivery
across a real network.

## 7. React GUI: feature folders and one owner for live data

```text
react-gui/src/
  app/
    App.tsx
  features/
    telemetry/
      TelemetryDashboard.tsx
      TelemetryCards.tsx
      TelemetryLog.tsx
      ConnectionBadge.tsx
      useTelemetry.ts
      telemetryApi.ts
      telemetryConnection.ts
      telemetryState.ts
      telemetryTypes.ts
      TelemetryCards.test.tsx
      telemetryState.test.ts
    map/
      TelemetryMap.tsx
      MapErrorBoundary.tsx
      telemetryToMarker.ts
      telemetryToMarker.test.ts
  shared/
    config.ts
  main.tsx
```

Keep related behaviour together rather than scattering each feature across enormous global
`components/`, `hooks/`, `services/`, and `utils/` folders. Only move something to `shared/`
after it has a genuinely shared use.

**One dashboard-level owner subscribes to telemetry.** Cards, log, and map receive props.
If each widget creates its own `useTelemetry` subscription, you can get duplicate requests,
duplicate SignalR connections, and inconsistent snapshots. Ordinary React state is enough
initially; add context or another state tool only when sharing becomes awkward.

Keep fetch and SignalR details outside visual components. A hook coordinates lifecycle;
a reducer/plain state function can handle snapshots and incoming updates. Clean up
subscriptions, timers, and map resources on unmount, including React development
StrictMode's setup/cleanup cycle.

Plan initial loading and reconnect resynchronization explicitly. A REST request and a live
event can race: a late snapshot must not overwrite newer live state. Choose a documented
ordering/deduplication policy rather than assuming sequence numbers never reset.

Distinguish **browser-to-API connection** from **freshness of aircraft telemetry**.
A connected hub with an old reading is not live aircraft telemetry. Keep authoritative
freshness rules in the API; if the GUI derives an age-based display, use documented server
timestamps/thresholds and account for clock differences rather than silently inventing
another business rule. The display must also age when no new events arrive.

Keep MapLibre lifecycle code within the map feature. Test the pure `[longitude, latitude]`
mapping separately. Isolate map initialization/render failures with a local fallback;
handle asynchronous map load/error events explicitly because React error boundaries do
not catch every asynchronous error. Text telemetry should remain usable.

Bound displayed log/trail data. Distinguish no data, loading, request failure, stale data,
and unavailable map. Do not substitute zero coordinates or zero altitude for missing data.

**First tests:** cards from props, empty/error states, bounded log, coordinate ordering,
snapshot/live races, subscription cleanup, reconnect, and map failure isolation.
Use Vitest/Testing Library for logic/components, a fake live transport for event lifecycle,
and MSW for REST. Keep a small real-browser check for actual MapLibre/SignalR integration;
mocked components cannot prove those libraries are wired correctly.

## 8. Firmware later: isolate hardware drivers

For both future transmitter and ground-receiver firmware, separate:

```text
main / startup -> application loop -> message encoding
                           |
                           +-> sensor / radio / USB drivers
```

Keep sensor reads separate from conversion into telemetry units. Keep message encoding
independent of sensor hardware so known input can produce a known output in a host-side
test where practical. Centralize pin assignments and device configuration.

The ground receiver should relay/frame data, not acquire API responsibilities. Do not mix
debug prints with telemetry on a machine-readable serial channel; use a separate channel
or an explicitly framed diagnostic protocol. Handle missing sensors as explicit states,
not plausible-looking fabricated readings.

Only design these modules when the hardware stage begins. Keep the payload passive;
this architecture is not a flight-control or safety system.

## 9. Habits that make troubleshooting much easier

1. **Use interfaces at meaningful seams.** Serial input, raw storage, and event publishing
   are useful candidates. A tiny formatter or validator rarely needs an interface.
   Prefer existing seams such as `TimeProvider` and `HttpMessageHandler` where they fit.
2. **Make configuration explicit.** API URL, serial path/baud, replay interval, history
   capacity, log path, and stale thresholds belong in typed configuration, validated at
   startup. Inject configuration; do not read environment variables throughout the code.
3. **Log transitions and outcomes.** Include component, operation, sequence, and reason.
   Distinguish received, rejected, accepted, forwarded, and published. Sequence alone is
   not a globally unique correlation ID; scope it to a run/source when available.
4. **Do not swallow exceptions.** Catch expected I/O failures where recovery is possible,
   report them, and preserve useful context. Treat cancellation as shutdown, not a fault.
   Unexpected failures should remain visible rather than look like successful processing.
5. **Keep tests independent.** Fresh stores per test, temporary files for disk tests,
   fake clocks for time rules, controlled HTTP responses, no arbitrary sleeps.
   Real hardware/network checks are useful separately, not prerequisites for every unit test.
6. **Keep a small end-to-end fixture.** A short known flight should travel through the
   real API into the browser. Add failure cases after the happy path. This catches boundary
   mismatches that isolated mocks cannot.
7. **Document a component's operating instructions.** Each README should explain start
   commands, configuration, test commands, expected input/output, and common failures.
   Record important policy decisions near the relevant contract, not only in this draft.

## 10. A manageable starting sequence

Start with the contract example and a single vertical slice: one static simulator record,
one API ingestion path, and one GUI card. Add a test at the boundary as each piece appears.
Use folders to reveal responsibilities, not to predict every future feature.

Then grow history and diagnostics, live updates and recovery, map display, and replay/failure
scenarios following your roadmap. Add the receiver once the software pipeline is dependable.

Before calling a slice finished, check:

- Can I test its rules without hardware, a browser, or a running server?
- Can I identify which component rejected or lost a particular record?
- Are empty, failure, stale, and retry outcomes explicit?
- Are buffers bounded and resources cleaned up?
- Does the component README explain how to run and troubleshoot the new behaviour?

The goal is not the most impressive folder tree. It is being able to change one thing,
run a small relevant test, and understand why the system behaved as it did.
