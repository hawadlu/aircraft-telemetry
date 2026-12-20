export type Telemetry = {
    type: string;
    version: number;
    seq: number;
    timeStampUtc: number;
    lat: number;
    lng: number;
    altitudeMetres: number;
    heading: number;
    batteryVolts: number;
    receivedTimeUtc: number;
    groundSpeedKmh: number;
}

export type AircraftPosition = {
    lat: number;
    lng: number;
    heading: number;
};

// SignalR connection variables
export const Action = {
    ADD_MESSAGE: "ADD_MESSAGE",
    SET_STATUS: "SET_STATUS",
    SET_POSITION: "SET_POSITION",
    CLEAR_FEED: "CLEAR_FEED"
} as const;

export const Status = {
    CONNECTED: "Connected",
    CONNECTION_CLOSED: "Connection closed",
    CONNECTION_FAILED: "Connection failed",
    RECONNECTING: "Reconnecting",
    RETRY: "Reconnecting",
    MAX_CONNECTIONS: "Reached max connection attempts",
} as const;
export type StatusType = typeof Status[keyof typeof Status];