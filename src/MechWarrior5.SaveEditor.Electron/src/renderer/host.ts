import { createHostHooks, toast } from "@mindattic/electron-react";
import { useEffect } from "react";
import contract from "../../contract";

/** The contract's typed hooks: host.useHostState, host.useHostCall, host.useHostEvent. */
export const host = createHostHooks(contract);

type HostMethodName = Parameters<typeof host.useHostCall>[0];

/** A host method for a button: call it and forget it. What it did arrives as slices; a refusal shows as a toast. */
export function useHostCommand<M extends HostMethodName>(method: M) {
  const { call, error } = host.useHostCall(method);
  useEffect(() => {
    if (error) toast({ id: method, kind: "error", message: error.message });
  }, [error, method]);
  return call;
}
