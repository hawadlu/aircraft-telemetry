import {Group, Stack} from "@mantine/core";
import {Camera} from "./Camera/Camera.tsx";
import {Panel} from "./Panel/Panel.tsx";
import {Map} from "./Map/Map.tsx";
import type {AircraftPosition, Telemetry} from "./shared/types.ts";

type LayoutProps = {
	position: AircraftPosition | null;
}

export const Layout = ({ position }: LayoutProps) => {
	console.log(position?.heading)
	return (
		<Stack>
			<Group
				w="100%"
				justify="space-between"
				align="stretch"
				wrap="nowrap"
				style={{ flexDirection: "row" }}>
				<Map position={position} />
				<Camera />
			</Group>
			<Panel telemetry={{lat: position?.lng, lng: position?.lng, heading: position?.heading}} />
		</Stack>
	)
}
