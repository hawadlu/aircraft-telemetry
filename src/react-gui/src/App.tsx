import './App.css'
import { Layout } from "./Components";
import { MantineProvider } from "@mantine/core";

function App() {
  return (
      <MantineProvider>
        <Layout />
      </MantineProvider>
  )
}

export default App
