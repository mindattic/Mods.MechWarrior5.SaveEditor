import { useEffect, useLayoutEffect, useRef, type RefObject } from "react";

/**
 * For a modal that may open over another, such as a question over the Mech Lab: those below are inert while it is open.
 * Otherwise the focus traps of both would pull the focus back from each other. Give the ref to the Modal.
 */
export function useTopModal(): RefObject<HTMLDivElement | null> {
  const modal = useRef<HTMLDivElement>(null);
  const cameFrom = useRef<HTMLElement>(undefined);

  // A layout effect: the kit's trap takes the focus in the effect after it.
  useLayoutEffect(() => {
    const open = [...document.querySelectorAll<HTMLElement>('[aria-modal="true"]')];
    const below = open.filter((other) => other !== modal.current && !other.inert);
    const focused = document.activeElement;
    // A question that takes another's place finds the focus nowhere: then it goes back to the modal itself.
    cameFrom.current = below.find((other) => other.contains(focused)) ? (focused as HTMLElement) : below.at(-1);
    for (const other of below) other.inert = true;
    return () => {
      for (const other of below) other.inert = false;
    };
  }, []);

  // The trap's own way back fails when the browser has already taken the focus off what became inert.
  useEffect(
    () => () => {
      if (document.activeElement === document.body) cameFrom.current?.focus();
    },
    [],
  );
  return modal;
}
