'use client'
import {createContext, ReactNode, useContext, useEffect, useRef, useState} from "react";
import {HubConnection, HubConnectionBuilder} from "@microsoft/signalr";

const SignalrContext = createContext<HubConnection | null>(null);


export default function SignalRProvider({children}: { children: ReactNode }) {
    const [connection] = useState<HubConnection | null>(() => {
        if (typeof window === 'undefined') return null;

        return new HubConnectionBuilder()
            .withUrl(`${process.env.NEXT_PUBLIC_BASE_API}/notifications`)
            .withAutomaticReconnect()
            .build()
    });

    const startedRef = useRef(false);

    useEffect(() => {
        if (!connection || startedRef.current) return;
        startedRef.current = true;
        connection.start().catch(error => console.error(error));
    }, [connection]);

    return (
        <SignalrContext.Provider value={connection}>
            {children}
        </SignalrContext.Provider>
    );
}

export function useSignalR() {
    return useContext(SignalrContext);
}