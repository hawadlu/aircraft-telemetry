import {Group, Stack} from "@mantine/core";
import {Camera} from "./Camera/Camera.tsx";
import {Panel} from "./Panel/Panel.tsx";
import {Map} from "./Map/Map.tsx";

export const Layout = () => {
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
			<Panel />
		</Stack>
	)
}
