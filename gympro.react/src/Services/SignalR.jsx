import * as signalR from "@microsoft/signalr";
import {  getToken } from "./GymProService.jsx";
import { API_BASE_URL } from "./config.js";

export function createHubConnection() {
    return new signalR.HubConnectionBuilder()
        .withUrl(`${API_BASE_URL}/hubs/gym`, {
            accessTokenFactory: () => getToken(),
        })
        .withAutomaticReconnect()
        .build();
}