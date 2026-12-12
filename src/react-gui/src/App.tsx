import './App.css'
import { Layout } from "./Components";
import { MantineProvider } from "@mantine/core";
import {useSignalR} from "./Components/hooks/useSignalR.ts";

function App() {
    // Connect to the api
    const state = useSignalR();
  return (
      <MantineProvider>
          <p>{JSON.stringify(state)}</p>
        <Layout />
      </MantineProvider>
  )
}

export default App
