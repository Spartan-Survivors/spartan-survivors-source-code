import { deepSignal } from "@deepsignal/preact";

const globalStore = deepSignal({
    /* 
    - 0 is mouse / touch
    - 1 is gamepad
    - 2 is keyboard
    */
    controlsType: 0,
    internalType: 0, // 1 is none, 1 is gamepad, 2 is keyboard
    isDesktop: false,

    customCursor: '',
    isCustomCursorEnabled: true,

    lastLevelIndex: null,
    customGame: false,
    currentLevel: 0, 
    levelCount: 1 // temporary +1 than currentLevel, waiting data
});

export default globalStore;