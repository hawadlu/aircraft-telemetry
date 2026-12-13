import './App.css'
import { Layout } from "./components";
import { MantineProvider } from "@mantine/core";
import {useSignalR} from "./components/hooks/useSignalR.ts";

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
