import { useState, useEffect } from 'preact/hooks';

import Range from './base/range.jsx';
import Select from './base/select.jsx';
import Modal from './modalComponent.jsx';
import Button from './base/button.jsx';

import globalStore from '../globalStore.js';
import { 
    getSettingsAction,
    saveVolumeAction,
    saveSoundVolumeAction,
    saveMusicVolumeAction,
    saveTimeScaleAction,
    saveKeyboardLayoutAction,
    saveFullscreenAction,
    saveCustomCursorAction,
} from "../helpers/api";

import styles from './settingsFormComponent.module.css';

function SettingsFormComponent({ triggerFocusUpdate }) {
    const timeScaleOptions = [
        { name: '100%', value: 1.2 },
        { name: '150%', value: 1.5 },
        { name: '200%', value: 2 },
        { name: '300%', value: 3 },
    ];

    const keyboardOptions = [
        { name: 'QWERTY', value: 0 },
        { name: 'AZERTY', value: 1 },
    ];

    const fullscreenOptions = [
        { name: 'Windowed', value: false },
        { name: 'Borderless', value: true },
    ];

    const onOffOptions = [
        { name: 'On', value: true },
        { name: 'Off', value: false },
    ];

    const [state, setState] = useState({
        loaded: false,
        volume: -1,
        soundVolume: -1,
        musicVolume: -1,
        timeScale: 1,
        keyboardLayout: 0,
        fullscreen: false,
        customCursor: false,
        showMoreSettings: false,
    });

    useEffect(() => {
        const loadSettings = async () => {
            const data = await getSettingsAction();
            if (data) {
                const parsedJSON = JSON.parse(data);
                setState(prev => ({
                    ...prev,
                    volume: parsedJSON.Volume,
                    soundVolume: parsedJSON.SoundVolume,
                    musicVolume: parsedJSON.MusicVolume,
                    timeScale: parsedJSON.TimeScale,
                    keyboardLayout: parsedJSON.KeyboardLayout,
                    fullscreen: parsedJSON.Fullscreen,
                    customCursor: parsedJSON.IsCustomCursorEnabled,
                    loaded: true,
                }));
            }
        };
        loadSettings();
    }, []); // Empty dependency array to run once on mount

    const onVolumeChange = (e) => {
        setState(prev => ({ ...prev, volume: e }));
        saveVolumeAction(parseInt(e, 10));
    };

    const onSoundVolumeChange = (e) => {
        setState(prev => ({ ...prev, soundVolume: e }));
        saveSoundVolumeAction(parseInt(e, 10));
    };

    const onMusicVolumeChange = (e) => {
        setState(prev => ({ ...prev, musicVolume: e }));
        saveMusicVolumeAction(parseInt(e, 10));
    };

    const onTimeScaleChange = (e) => {
        setState(prev => ({ ...prev, timeScale: e }));
        saveTimeScaleAction(parseFloat(e));
    };

    const onKeyboardChange = (e) => {
        setState(prev => ({ ...prev, keyboardLayout: e }));
        saveKeyboardLayoutAction(parseInt(e, 10));
    };

    const onFullscreenChange = (e) => {
        setState(prev => ({ ...prev, fullscreen: e }));
        saveFullscreenAction(e);
    };

    const onCustomCursorChange = (e) => {
        setState(prev => ({ ...prev, customCursor: e }));
        saveCustomCursorAction(e);
        globalStore.isCustomCursorEnabled.value = e; // Update global store
    };

    const openMoreSettings = () => {
        setState(prev => ({ ...prev, showMoreSettings: true }));
    };

    const closeMoreSettings = () => {
        setState(prev => ({ ...prev, showMoreSettings: false }));
        triggerFocusUpdate();
    };

    return state.loaded ? (
        <>
            <div>
                <label htmlFor="timescale" className="sub-content text-color-primary display-block mb-l b-800">Game Speed</label>
                <Select options={timeScaleOptions} valueBased={true}
                    defaultValue={state.timeScale}
                    onChange={onTimeScaleChange} />
            </div>
            {globalStore.isDesktop.value && (
                <>
                    <div className="space-xxl"></div>
                    <div>
                        <label htmlFor="volume" className="sub-content text-color-primary display-block mb-l b-800">Volume</label>
                        {state.volume > -1 && (
                            <Range id="volume" name="volume"
                                defaultValue={state.volume}
                                onChange={onVolumeChange}
                                min="0" max="100" step="1" />
                        )}
                    </div>
                </>
            )}
            <div className="space-xxl"></div>
            <div>
                <Button className="block secondary mx-auto" onClick={openMoreSettings}>
                    More settings...
                </Button>
            </div>

            <Modal show={state.showMoreSettings} handleClose={closeMoreSettings} setFocusKey="BUTTON_CLOSE_MORE_SETTINGS">
                <div className="fade-in-top">
                    <div className={styles.modalDesign}>
                        <div>
                            <label htmlFor="sound_volume" className="sub-content text-color-primary display-block mb-l b-800">Sound Volume</label>
                            {state.soundVolume > -1 && (
                                <Range id="sound_volume" name="sound_volume" 
                                    defaultValue={state.soundVolume}
                                    onChange={onSoundVolumeChange}
                                    min="0" max="100" step="1" />
                            )}
                        </div>
                        <div className="space-xxl"></div>
                        <div>
                            <label htmlFor="music_volume" className="sub-content text-color-primary display-block mb-l b-800">Music Volume</label>
                            {state.musicVolume > -1 && (
                                <Range id="music_volume" name="music_volume" 
                                    defaultValue={state.musicVolume}
                                    onChange={onMusicVolumeChange}
                                    min="0" max="100" step="1" />
                            )}
                        </div>
                        <div className="space-xxl"></div>
                        <div>
                            <label htmlFor="CustomCursor" className="sub-content text-color-primary display-block mb-l b-800">Custom crosshair</label>
                            <Select options={onOffOptions} valueBased={true}
                                defaultValue={state.customCursor}
                                onChange={onCustomCursorChange} />
                        </div>
                        <div className="space-xxl"></div>
                        <div>
                            <label htmlFor="keyboardLayout" className="sub-content text-color-primary display-block mb-l b-800">Keyboard Layout</label>
                            <Select options={keyboardOptions} valueBased={true}
                                defaultValue={state.keyboardLayout}
                                onChange={onKeyboardChange} />
                        </div>
                        <div className="space-xxl"></div>
                        <div>
                            <label htmlFor="Fullscreen" className="sub-content text-color-primary display-block mb-l b-800">Fullscreen</label>
                            <Select options={fullscreenOptions} valueBased={true}
                                defaultValue={state.fullscreen}
                                onChange={onFullscreenChange} />
                        </div>
                        <div className="space-xxl"></div>
                        <Button onClick={closeMoreSettings} focusKey="BUTTON_CLOSE_MORE_SETTINGS" className="block">
                            Close
                        </Button>
                    </div>
                </div>
            </Modal>
        </>
    ) : null;
}

export default SettingsFormComponent;