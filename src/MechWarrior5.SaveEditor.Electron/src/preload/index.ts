import "@mindattic/electron-bridge/preload";
import { contextBridge, ipcRenderer } from "electron";
import { CLOSE_ASK, CLOSE_REPORT, type CloseApi } from "./closeApi";

const closeApi: CloseApi = {
  report: (report) => {
    ipcRenderer.send(CLOSE_REPORT, report);
  },
  onAsk: (listener) => {
    const onAsk = () => {
      listener();
    };
    ipcRenderer.on(CLOSE_ASK, onAsk);
    return () => {
      ipcRenderer.off(CLOSE_ASK, onAsk);
    };
  },
};

contextBridge.exposeInMainWorld("editorClose", closeApi);
