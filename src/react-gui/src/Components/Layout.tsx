import {Group, Stack} from "@mantine/core";
import {Camera} from "./Camera/Camera.tsx";
import {Panel} from "./Panel/Panel.tsx";
import {Map} from "./Map/Map.tsx";
import type {Telemetry} from "./shared/types.ts";

// Eventually Layout will receive a telemetry object and distribute it accordingly
export const Layout = () => {
	const tsetTelemetryObject: Telemetry = {
		altitudeMetres: 1,
		batteryVolts: 2,
		groundSpeedKmh: 3,
		heading: 4,
		lat: 5,
		lng: 6,
		receivedTimeUtc: 7,
		seq: 8,
		timeStampUtc: 9,
		type: "telemetry",
		version: 1
	}

	return (
		<Stack>
			<Group
				w="100%"
				justify="space-between"
				align="stretch"
				wrap="nowrap"
				style={{ flexDirection: "row" }}>
				<Map position={null} />
				<Camera />
			</Group>
			<Panel telemetry={tsetTelemetryObject} />
		</Stack>
	)
}
