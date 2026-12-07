import machine
import time
import json

# List of fake telemetry
fakeData = [{"type":"telemetry","version":1,"seq":1,"timestampUtc":"2026-12-06T02:12:02.000Z","lat":-40.9556302,"lon":174.973096,"altitudeMetres":120,"headingDegrees":90,"batteryVolts":12.6},
{"type":"telemetry","version":1,"seq":2,"timestampUtc":"2026-12-06T02:12:03.000Z","lat":-40.955633,"lon":174.9732446,"altitudeMetres":120.12,"headingDegrees":92.86,"batteryVolts":12.6},
{"type":"telemetry","version":1,"seq":3,"timestampUtc":"2026-12-06T02:12:04.000Z","lat":-40.9556414,"lon":174.9733929,"altitudeMetres":120.25,"headingDegrees":95.73,"batteryVolts":12.599},
{"type":"telemetry","version":1,"seq":4,"timestampUtc":"2026-12-06T02:12:05.000Z","lat":-40.9556554,"lon":174.9735404,"altitudeMetres":120.37,"headingDegrees":98.59,"batteryVolts":12.599},
{"type":"telemetry","version":1,"seq":5,"timestampUtc":"2026-12-06T02:12:06.000Z","lat":-40.955675,"lon":174.9736868,"altitudeMetres":120.5,"headingDegrees":101.46,"batteryVolts":12.598},
{"type":"telemetry","version":1,"seq":6,"timestampUtc":"2026-12-06T02:12:07.000Z","lat":-40.9557,"lon":174.9738317,"altitudeMetres":120.62,"headingDegrees":104.32,"batteryVolts":12.598},
{"type":"telemetry","version":1,"seq":7,"timestampUtc":"2026-12-06T02:12:08.000Z","lat":-40.9557305,"lon":174.9739748,"altitudeMetres":120.75,"headingDegrees":107.19,"batteryVolts":12.597},
{"type":"telemetry","version":1,"seq":8,"timestampUtc":"2026-12-06T02:12:09.000Z","lat":-40.9557664,"lon":174.9741157,"altitudeMetres":120.87,"headingDegrees":110.05,"batteryVolts":12.597},
{"type":"telemetry","version":1,"seq":9,"timestampUtc":"2026-12-06T02:12:10.000Z","lat":-40.9558075,"lon":174.9742541,"altitudeMetres":120.99,"headingDegrees":112.92,"batteryVolts":12.596},
{"type":"telemetry","version":1,"seq":10,"timestampUtc":"2026-12-06T02:12:11.000Z","lat":-40.9558538,"lon":174.9743895,"altitudeMetres":121.12,"headingDegrees":115.78,"batteryVolts":12.596}]

led = machine.Pin('LED', machine.Pin.OUT) #configure LED Pin as an output pin and create and led object for Pin class

while True:
    for item in fakeData:
        led.Value(True)
        print(json.dumps(item))
        time.sleep(0.1)
        led.Value(False)
        time.sleep(0.1)