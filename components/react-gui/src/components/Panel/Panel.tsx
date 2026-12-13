import {Group, Stack} from "@mantine/core";
import type {Telemetry} from "../shared/types.ts";

export function Panel({ telemetry }: { telemetry: Telemetry }) {
	return (
		<Group>
			<Stack>
				<Group>
					<p>Lat: {telemetry.lat}</p>
					<p>Lon: {telemetry.lng}</p>
					<p>Altitude Metres: {telemetry.altitudeMetres}</p>
				</Group>
				<Group>
					<p>Heading: {telemetry.heading}</p>
					<p>Battery volts: {telemetry.batteryVolts}</p>
					<p>Ground Speed: {telemetry.groundSpeedKmh}</p>
				</Group>
			</Stack>

			{/* todo figure out how I will pass logs*/}
			<p>Logs</p>
		</Group>
	)
}
