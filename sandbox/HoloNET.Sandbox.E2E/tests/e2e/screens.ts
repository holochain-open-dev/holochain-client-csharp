import type { ModeId } from './support';
import inventory from './screens.json';

// The inventory of every screen and state of the sandbox page (stage 2 of the UI test standard), in screens.json so the gallery builder reads the same list.
// A screen counts as done only when it works, passes every layout and accessibility check, matches its approved baseline and is in the gallery.
export type ScreenDef = { id: string; title: string; how: string; modes: ModeId[] };
export const SCREENS = inventory as ScreenDef[];

export const screenKey = (mode: ModeId, id: string) => `${mode}--${id}`;
export const expectedKeys = () => SCREENS.flatMap(s => s.modes.map(m => screenKey(m, s.id)));
