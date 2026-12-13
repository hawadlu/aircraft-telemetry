import {useEffect, useReducer} from "react";
import * as signalR from '@microsoft/signalr';
import {HubConnection} from "@microsoft/signalr";
import {Action, Status} from "../shared/types.ts";
import {initialState, stateReducer} from "./reducer.ts";

export function useSignalR() {
    // todo pass state back to the GUI so that it can display api -> frontend connection status
    const [state, dispatch] = useReducer(stateReducer, initialState);

    useEffect(() => {

        // Configure connection
        const connection = new signalR.HubConnectionBuilder()
            .withUrl('http://localhost:5002/events') // Your Hub URL
            .withAutomaticReconnect()
            .build();

        async function startSignalR(retryCount = 0): Promise<HubConnection | undefined> {
            const maxRetries = 5;
            // Calculate exponential delay (2s, 4s, 8s, 16s...) up to a max of 30 seconds
            const delay = 5000;
            console.log("Connected failed. Retrying")

            try {
                console.log("Entry try block")
                await connection.start()
                dispatch({type: Action.SET_STATUS, status: Status.CONNECTED})
                return connection;
            } catch (err) {
                console.log(err)
                if (retryCount < maxRetries) {
                    dispatch({type: Action.SET_STATUS, status: Status.RETRY})
                    console.log(`🔄 Retrying initial connection in ${delay / 1000}s...`);
                    await new Promise(resolve => setTimeout(resolve, delay))
                    return startSignalR(retryCount + 1)
                }

                dispatch({type: Action.SET_STATUS, status: Status.MAX_CONNECTIONS})
                return undefined;
            }
        }

        connection.on('MessagePublished', (data) => {
            const formattedJson = typeof data === 'object'
                ? JSON.stringify(data, null, 2)
                : data;

            dispatch({type: Action.ADD_MESSAGE, message: formattedJson})
        });

        // Reconnect behaviour
        connection.onreconnecting(() => dispatch({type: Action.SET_STATUS, status: Status.RECONNECTING}))
        connection.onreconnected(() => dispatch({type: Action.SET_STATUS, status: Status.CONNECTED}))
        connection.onclose(() => dispatch({type: Action.SET_STATUS, status: Status.CONNECTION_CLOSED}))

        // Start connection
        startSignalR(0).then(() => {
            console.log("Connection started")
        })

        return () => {
            connection.stop().then(() => dispatch({type: Action.SET_STATUS, status: Status.CONNECTION_CLOSED}));
        };
    }, []);

    return state;
}