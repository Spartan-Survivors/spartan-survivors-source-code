import { useState, useEffect, useRef } from "preact/hooks";
import { useFocusable, FocusContext, setFocus } from '@noriginmedia/norigin-spatial-navigation';
import styles from "./index.module.css"

import Button from "../../components/base/button.jsx";
import Modal from "../../components/modalComponent.jsx";
import SettingsPartial from "../../components/partials/Settings/settingsPartial.jsx";
import { loadSceneAction, closeGameAction } from "../../helpers/api.js";
import globalStore from "../../globalStore";

function MainMenu() {
    const { ref, focusKey, focusSelf } = useFocusable({
        isFocusBoundary: true,
    });
    const [showSettings, setShowSettings] = useState(false);
    const [navigationEnabled, setNavigationEnabled] = useState(globalStore.controlsType.value >= 1);
    
    const hasInitializedFocus = useRef(false);

    const updateFocus = (force = false) => {
        if (showSettings && !force) return;

        const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;
        setNavigationEnabled(isKeyboardOrGamepad);

        if (isKeyboardOrGamepad) {
            if (force || !hasInitializedFocus.current) {
                setFocus('BUTTON_PLAY');
                hasInitializedFocus.current = true;
            }
        } else {
            setFocus('__NO_FOCUS__'); // Clear library focus
            hasInitializedFocus.current = false;
            if (document.activeElement) {
                document.activeElement.blur(); // Clear DOM focus
            }
        }
    };

    useEffect(() => {
        updateFocus();
    }, [focusSelf, globalStore.controlsType.value]);

    const showSettingsModal = () => {
        setShowSettings(true);
    };
    
    const hideSettingsModal = () => {
        setShowSettings(false);
        updateFocus(true);
    };

    return (
        <div className={styles.mainMenu}>
            <div className={`slide-in-top ${styles.topBar}`}></div>
                
            <div className={styles.page}>
                <FocusContext.Provider value={focusKey}>
                    <Button className={`rounded secondary fade-in-right ${styles.settingsBtn}`} focusable={navigationEnabled} blur={true} onClick={showSettingsModal}>
                        <img alt="Settings" src="./icons/cog.svg" />
                    </Button>

                    <div ref={ref} className={`fade-in-top ${styles.menu}`}>
                        <img alt="Spartan Survivors" src="./img/logo.svg" draggable={false} className={`slide-in-bck-center ${styles.logo}`} />

                        <Button className="block mx-auto mb-xl" onClick={() => loadSceneAction('Levels')} focusable={navigationEnabled} focusKey={'BUTTON_PLAY'}>Play</Button>
                        <Button className="block mx-auto mb-xl" onClick={() => loadSceneAction('Upgrades')} focusable={navigationEnabled}>Upgrades</Button>
                        <Button className="block mx-auto mb-xl" onClick={() => loadSceneAction('Career')} focusable={navigationEnabled}>Career</Button>

                        <div class={`mx-auto ${styles.bottomButtons}`}>
                            <Button className={`secondary small block mx-auto ${styles.transparentBtn}`} onClick={() => loadSceneAction('Credits')} focusable={navigationEnabled}>Credits</Button>
                            <Button className={`secondary small block mx-auto ${styles.transparentBtn}`} onClick={closeGameAction} focusable={navigationEnabled}>Quit</Button>
                        </div>
                    </div>
                </FocusContext.Provider>
            </div>

 
            <Modal show={showSettings} handleClose={hideSettingsModal} setFocusKey="BUTTON_CLOSE">
                <SettingsPartial />
            </Modal>
            <div className={`slide-in-bottom ${styles.bottomBar}`}></div>
        </div>
    );
}
  
export default MainMenu;