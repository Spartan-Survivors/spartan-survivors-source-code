import globalStore from "../globalStore";
import { setCursorVisibilityAction } from "./api.js";

let lastMousePosition = { x: window.innerWidth / 2, y: window.innerHeight / 2 };

// Listen globally for mouse movement to update lastMousePosition
window.addEventListener("mousemove", (e) => {
    lastMousePosition.x = e.clientX;
    lastMousePosition.y = e.clientY;
});

export function applyGlobalCursor(cursorUrl, offsetX = 0, offsetY = 0, width = 16, height = 28) {
    if (globalStore.isCustomCursorEnabled.value === false && width !== 16 && height !== 28) {
        // If custom cursor is disabled or no URL provided, remove any existing cursor
        let cursorEl = document.getElementById("custom-cursor-img");
        if (cursorEl) {
            if (cursorEl._mousemoveListener) {
                window.removeEventListener("mousemove", cursorEl._mousemoveListener);
            }
            cursorEl.remove();
        }
        setCursorVisibilityAction(true);
        return;
    }

    setCursorVisibilityAction(false);

    // Remove previous cursor element and its listener if any
    let cursorEl = document.getElementById("custom-cursor-img");

    // Calculate last known cursor position using previous offsets
    let lastPosition = { x: lastMousePosition.x, y: lastMousePosition.y };
    if (cursorEl) {
        const prevOffsetX = cursorEl._offsetX ?? 0;
        const prevOffsetY = cursorEl._offsetY ?? 0;
        const left = parseInt(cursorEl.style.left, 10) || 0;
        const top = parseInt(cursorEl.style.top, 10) || 0;
        lastPosition.x = left + prevOffsetX;
        lastPosition.y = top + prevOffsetY;

        if (cursorEl._mousemoveListener) {
            window.removeEventListener("mousemove", cursorEl._mousemoveListener);
        }
        cursorEl.remove();
    }

    // If no cursorUrl, do nothing
    if (!cursorUrl) return;

    // Create new cursor element
    cursorEl = document.createElement("img");
    cursorEl.id = "custom-cursor-img";
    cursorEl.src = cursorUrl;
    cursorEl.style.position = "fixed";
    cursorEl.style.width = `${width}px`;
    cursorEl.style.height = `${height}px`;
    cursorEl.style.pointerEvents = "none";
    cursorEl.style.zIndex = "9999";
    cursorEl.style.userSelect = "none";
    cursorEl._offsetX = offsetX;
    cursorEl._offsetY = offsetY;

    // Use last mouse position for initial placement
    cursorEl.style.left = `${lastPosition.x - offsetX}px`;
    cursorEl.style.top = `${lastPosition.y - offsetY}px`;

    // Standard mousemove event listener to update position using hotspot offset
    const mousemoveListener = (e) => {
        cursorEl.style.left = `${e.clientX - offsetX}px`;
        cursorEl.style.top = `${e.clientY - offsetY}px`;
    };
    cursorEl._mousemoveListener = mousemoveListener;
    window.addEventListener("mousemove", mousemoveListener);

    document.body.appendChild(cursorEl);
}