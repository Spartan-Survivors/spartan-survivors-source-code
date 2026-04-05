// General
export const loadSceneAction = (name) => {
    try {
        if (typeof Game !== "undefined") {
            Game.loadScene(name);
        } else if (window.CefSharp && window.game) {
            window.game.loadScene(name);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.loadScene(name);
        } else {
            window.webkit.messageHandlers.loadScene.postMessage({ name });
        }
    } catch(e) { console.error(e); }
};

export const loadSceneWithParamAction = (name, param) => {
    try {
        if (typeof Game !== "undefined") {
            Game.loadScene(name, param);
        } else if (window.CefSharp && window.game) {
            window.game.loadSceneWithParam(name, param);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.loadSceneWithParam(name, param);
        } else {
            window.webkit.messageHandlers.loadSceneWithParam.postMessage({ name, param });
        }
    } catch(e) { console.error(e); }
};

export const closeGameAction = () => {
    try {
        if (typeof Game !== "undefined") {
            Game.closeGame();
        } else if (window.CefSharp && window.game) {
            window.game.closeGame();
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.closeGame();
        } else {
            window.webkit.messageHandlers.closeGame.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const playSoundAction = (name) => {
    try {
        if (typeof Game !== "undefined") {
            Game.playSound(name);
        } else if (window.CefSharp && window.game) {
            window.game.playSound(name);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.playSound(name);
        } else {
            window.webkit.messageHandlers.playSound.postMessage({ name });
        }
    } catch(e) { console.error(e); }
};

export const resetSaveAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.resetSave();
        } else if (window.CefSharp && window.game) {
            return await window.game.resetSave();
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.resetSave();
        } else {
            window.webkit.messageHandlers.resetSave.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

// Levels
export const getLevelsAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getLevels();
        } else if (window.CefSharp && window.game) {
            return await window.game.getLevels();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getLevels();
        } else {
            return await window.webkit.messageHandlers.getLevels.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const getDifficultiesAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getDifficulties();
        } else if (window.CefSharp && window.game) {
            return await window.game.getDifficulties();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getDifficulties();
        } else {
            return await window.webkit.messageHandlers.getDifficulties.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const setDifficultyAction = (id) => {
    try {
        if (typeof Game !== "undefined") {
            Game.setDifficulty(id);
        } else if (window.CefSharp && window.game) {
            window.game.setDifficulty(id);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.setDifficulty(id);
        } else {
            window.webkit.messageHandlers.setDifficulty.postMessage({ id });
        }
    } catch(e) { console.error(e); }
};

export const getPlayersAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getPlayers();
        } else if (window.CefSharp && window.game) {
            return await window.game.getPlayers();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getPlayers();
        } else {
            return await window.webkit.messageHandlers.getPlayers.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const setPlayerAction = (id) => {
    try {
        if (typeof Game !== "undefined") {
            Game.setPlayer(id);
        } else if (window.CefSharp && window.game) {
            window.game.setPlayer(id);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.setPlayer(id);
        } else {
            window.webkit.messageHandlers.setPlayer.postMessage({ id });
        }
    } catch(e) { console.error(e); }
};

export const getPlayerDataAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getPlayerData();
        } else if (window.CefSharp && window.game) {
            return await window.game.getPlayerData();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getPlayerData();
        } else {
            return await window.webkit.messageHandlers.getPlayerData.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

// Ranks
export const getRanksAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getRanks();
        } else if (window.CefSharp && window.game) {
            return await window.game.getRanks();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getRanks();
        } else {
            return await window.webkit.messageHandlers.getRanks.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

// Upgrades
export const getUpgradesAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getUpgrades();
        } else if (window.CefSharp && window.game) {
            return await window.game.getUpgrades();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getUpgrades();
        } else {
            return await window.webkit.messageHandlers.getUpgrades.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const resetUpgradesAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.resetUpgrades();
        } else if (window.CefSharp && window.game) {
            return await window.game.resetUpgrades();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.resetUpgrades();
        } else {
            return await window.webkit.messageHandlers.resetUpgrades.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const unlockUpgradeAction = async (id) => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.unlockUpgrade(id);
        } else if (window.CefSharp && window.game) {
            return await window.game.unlockUpgrade(id);
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.unlockUpgrade(id);
        } else {
            return await window.webkit.messageHandlers.unlockUpgrade.postMessage({ id });
        }
    } catch(e) { console.error(e); }
};

// Custom Game
export const getGetCustomGameAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getCustomGame();
        } else if (window.CefSharp && window.game) {
            return await window.game.getCustomGame();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getCustomGame();
        } else {
            return await window.webkit.messageHandlers.getCustomGame.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const saveCustomGameAction = (customGameEnabled, customGameWeapon, customGamePerk, customGameShield, customGameSpeed, customGameLevelUpAuto, customGameEndless, customGameEndlessPowerSycle) => {
    try {
        if (typeof Game !== "undefined") {
            Game.saveCustomGame(customGameEnabled, customGameWeapon, customGamePerk, customGameShield, customGameSpeed, customGameLevelUpAuto, customGameEndless, customGameEndlessPowerSycle);
        } else if (window.CefSharp && window.game) {
            window.game.saveCustomGame(customGameEnabled, customGameWeapon, customGamePerk, customGameShield, customGameSpeed, customGameLevelUpAuto, customGameEndless, customGameEndlessPowerSycle);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.saveCustomGame(customGameEnabled, customGameWeapon, customGamePerk, customGameShield, customGameSpeed, customGameLevelUpAuto, customGameEndless, customGameEndlessPowerSycle);
        } else {
            window.webkit.messageHandlers.saveCustomGame.postMessage({ customGameEnabled, customGameWeapon, customGamePerk, customGameShield, customGameSpeed, customGameLevelUpAuto, customGameEndless, customGameEndlessPowerSycle });
        }
    } catch(e) { console.error(e); }
};

// Settings
export const getSettingsAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getSettings();
        } else if (window.CefSharp && window.game) {
            return await window.game.getSettings();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getSettings();
        } else {
            return await window.webkit.messageHandlers.getSettings.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const saveVolumeAction = (volume) => {
    try {
        if (typeof Game !== "undefined") {
            Game.saveVolumeSettings(volume);
        } else if (window.CefSharp && window.game) {
            window.game.saveVolumeSettings(volume);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.saveVolumeSettings(volume);
        } else {
            window.webkit.messageHandlers.saveVolumeSettings.postMessage({ volume });
        }
    } catch(e) { console.error(e); }
};

export const saveSoundVolumeAction = (volume) => {
    try {
        if (typeof Game !== "undefined") {
            Game.saveSoundVolumeSettings(volume);
        } else if (window.CefSharp && window.game) {
            window.game.saveSoundVolumeSettings(volume);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.saveSoundVolumeSettings(volume);
        } else {
            window.webkit.messageHandlers.saveSoundVolumeSettings.postMessage({ volume });
        }
    } catch(e) { console.error(e); }
};

export const saveMusicVolumeAction = (volume) => {
    try {
        if (typeof Game !== "undefined") {
            Game.saveMusicVolumeSettings(volume);
        } else if (window.CefSharp && window.game) {
            window.game.saveMusicVolumeSettings(volume);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.saveMusicVolumeSettings(volume);
        } else {
            window.webkit.messageHandlers.saveMusicVolumeSettings.postMessage({ volume });
        }
    } catch(e) { console.error(e); }
};

export const saveTimeScaleAction = (timeScale) => {
    try {
        if (typeof Game !== "undefined") {
            Game.saveTimeScaleSettings(timeScale);
        } else if (window.CefSharp && window.game) {
            window.game.saveTimeScaleSettings(timeScale);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.saveTimeScaleSettings(timeScale);
        } else {
            window.webkit.messageHandlers.saveTimeScaleSettings.postMessage({ timeScale });
        }
    } catch(e) { console.error(e); }
};

export const saveKeyboardLayoutAction = (keyboardLayout) => {
    try {
        if (typeof Game !== "undefined") {
            Game.saveKeyboardLayoutSettings(keyboardLayout);
        } else if (window.CefSharp && window.game) {
            window.game.saveKeyboardLayoutSettings(keyboardLayout);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.saveKeyboardLayoutSettings(keyboardLayout);
        } else {
            window.webkit.messageHandlers.saveKeyboardLayoutSettings.postMessage({ keyboardLayout });
        }
    } catch(e) { console.error(e); }
};

export const saveFullscreenAction = (fullscreen) => {
    try {
        if (typeof Game !== "undefined") {
            Game.saveFullscreenSettings(fullscreen);
        } else if (window.CefSharp && window.game) {
            window.game.saveFullscreenSettings(fullscreen);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.saveFullscreenSettings(fullscreen);
        } else {
            window.webkit.messageHandlers.saveFullscreenSettings.postMessage({ fullscreen });
        }
    } catch(e) { console.error(e); }
};

export const saveCustomCursorAction = (value) => {
    try {
        if (typeof Game !== "undefined") {
            Game.saveCustomCursorSettings(value);
        } else if (window.CefSharp && window.game) {
            window.game.saveCustomCursorSettings(value);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.saveCustomCursorSettings(value);
        } else {
            window.webkit.messageHandlers.saveCustomCursorSettings.postMessage({ value });
        }
    } catch(e) { console.error(e); }
};

// HUD
export const pauseAction = () => {
    try {
        if (typeof Game !== "undefined") {
            Game.pause();
        } else if (window.CefSharp && window.game) {
            window.game.pause();
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.pause();
        } else {
            window.webkit.messageHandlers.pause.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const resumeAction = () => {
    try {
        if (typeof Game !== "undefined") {
            Game.resume();
        } else if (window.CefSharp && window.game) {
            window.game.resume();
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.resume();
        } else {
            window.webkit.messageHandlers.resume.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const exitAction = () => {
    try {
        if (typeof Game !== "undefined") {
            Game.exit();
        } else if (window.CefSharp && window.game) {
            window.game.exit();
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.exit();
        } else {
            window.webkit.messageHandlers.exit.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const forceUpdateHUDAction = () => {
    try {
        if (typeof Game !== "undefined") {
            Game.forceUpdateHUD();
        } else if (window.CefSharp && window.game) {
            window.game.forceUpdateHUD();
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.forceUpdateHUD();
        } else {
            window.webkit.messageHandlers.forceUpdateHUD.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const skipLevelUpAction = () => {
    try {
        if (typeof Game !== "undefined") {
            Game.skipLevelUp();
        } else if (window.CefSharp && window.game) {
            window.game.skipLevelUp();
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.skipLevelUp();
        } else {
            window.webkit.messageHandlers.skipLevelUp.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const getRewardLevelUpAction = (index) => {
    try {
        if (typeof Game !== "undefined") {
            Game.getRewardLevelUp(index);
        } else if (window.CefSharp && window.game) {
            window.game.getRewardLevelUp(index);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.getRewardLevelUp(index);
        } else {
            window.webkit.messageHandlers.getRewardLevelUp.postMessage({ index });
        }
    } catch(e) { console.error(e); }
};

export const movePlayer = (x, y, speed) => {
    try {
        if (typeof Game !== "undefined") {
            Game.movePlayer(x, y, speed);
        } else if (window.CefSharp && window.game) {
            window.game.movePlayer(x, y, speed);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.movePlayer(x, y, speed);
        } else {
            window.webkit.messageHandlers.movePlayer.postMessage({ x, y, speed });
        }
    } catch(e) { console.error(e); }
};

export const generateStatisticsCardAction = (username) => {
    try {
        if (typeof Game !== "undefined") {
            Game.generateStatisticsCard(username);
        } else if (window.CefSharp && window.game) {
            window.game.generateStatisticsCard(username);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.generateStatisticsCard(username);
        } else {
            window.webkit.messageHandlers.generateStatisticsCard.postMessage({ username });
        }
    } catch(e) { console.error(e); }
};

export const getUsernameAction = async () => {
    try {
        if (typeof Game !== "undefined") {
            return await Game.getUsername();
        } else if (window.CefSharp && window.game) {
            return await window.game.getUsername();
        } else if  (window.chrome) {
            return window.chrome.webview.hostObjects.sync.game.getUsername();
        } else {
            return await window.webkit.messageHandlers.getUsername.postMessage({"status":"ok"});
        }
    } catch(e) { console.error(e); }
};

export const setCursorVisibilityAction = (isVisible) => {
    try {
        if (typeof Game !== "undefined") {
            Game.setCursorVisibility(isVisible);
        } else if (window.CefSharp && window.game) {
            window.game.setCursorVisibility(isVisible);
        } else if  (window.chrome) {
            window.chrome.webview.hostObjects.game.setCursorVisibility(isVisible);
        } else {
            window.webkit.messageHandlers.setCursorVisibility.postMessage({ isVisible });
        }
    } catch(e) { console.error(e); }
};