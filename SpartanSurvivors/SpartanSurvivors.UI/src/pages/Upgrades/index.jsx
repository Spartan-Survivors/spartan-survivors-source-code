import { useEffect, useRef, useState } from 'preact/hooks';
import { useFocusable, FocusContext, setFocus, getCurrentFocusKey } from '@noriginmedia/norigin-spatial-navigation';
import styles from "./index.module.css";

import UpgradeCardComponent from '../../components/upgradeCardComponent';
import Button from '../../components/base/button';

import { 
    loadSceneAction,
    getUpgradesAction,
    resetUpgradesAction,
    unlockUpgradeAction,
} from "../../helpers/api.js";

import globalStore from "../../globalStore";

function Upgrades() {
    const { ref, focusKey, focusSelf } = useFocusable({
        isFocusBoundary: true,
        preferredChildFocusKey: 'BUTTON_FIRST'
    });

    const [upgrades, setUpgrades] = useState({ SP: 0, Upgrades: [] });
    const [navigationEnabled, setNavigationEnabled] = useState(
        globalStore.controlsType.value >= 1
    );

    const manualFocusUpdate = useRef(false); // flag to prevent auto focus reset

    useEffect(() => {
        const loadUpgrades = async () => {
            const data = await getUpgradesAction();
            if (data)
                setUpgrades(JSON.parse(data));
        };
        loadUpgrades();
    }, []);

    const reset = async () => {
        await resetUpgradesAction();
        const data = await getUpgradesAction();
        if (data)
            setUpgrades(JSON.parse(data));
    };

    const unlockAnUpgrade = async (id) => {
        const currentFocusKey = getCurrentFocusKey();

        await unlockUpgradeAction(id);

        const data = await getUpgradesAction();
        if (data) {
            const newUpgrades = JSON.parse(data);
            setUpgrades(newUpgrades);

            const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;
            if (isKeyboardOrGamepad && !manualFocusUpdate.current) {
                setTimeout(() => {
                    const upgradeStillExists = newUpgrades.Upgrades.some((item, index) => {
                        return `BUTTON_${index}` === currentFocusKey && item.Level < item.MaxLevel;
                    });

                    if (!upgradeStillExists) {
                        const nextUpgradableIndex = newUpgrades.Upgrades.findIndex(
                            (item) => item.Level < item.MaxLevel
                        );

                        if (nextUpgradableIndex >= 0) {
                            setFocus(`BUTTON_${nextUpgradableIndex}`);
                        } else {
                            setFocus('RESET_BUTTON');
                        }
                    } else {
                        setFocus(currentFocusKey); // Retain current focus if still upgradeable
                    }

                    manualFocusUpdate.current = true; // Flag that we handled focus manually
                }, 0);
            }
        }
    };

    const firstUpgradableIndex = upgrades.Upgrades.findIndex(
        (item) => item.Level < item.MaxLevel
    );

    useEffect(() => {
        const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;
        setNavigationEnabled(isKeyboardOrGamepad);

        if (!manualFocusUpdate.current) {
            if (isKeyboardOrGamepad) {
                if (firstUpgradableIndex >= 0) {
                    setFocus(`BUTTON_${firstUpgradableIndex}`);
                } else {
                    setFocus('RESET_BUTTON');
                }
            } else {
                setFocus('__NO_FOCUS__'); // Clear library focus
                if (document.activeElement) {
                    document.activeElement.blur(); // Clear DOM focus
                }
            }
        }

        manualFocusUpdate.current = false; // Reset flag after render
    }, [focusSelf, globalStore.controlsType.value, upgrades]);

    return (
        <div className={styles.upgradesMenu}>
            <FocusContext.Provider value={focusKey}>
                <div className={`slide-in-top-bar ${styles.topBar}`}>
                    <div className={styles.topBarLeft}>
                        <span className="text-primary sub-content b-800 mr">{upgrades.SP}</span>
                        <img alt="Upgrade Points" src="./img/SP.svg" />
                    </div>
                    <div>
                        <Button className="small" onClick={reset} focusKey="RESET_BUTTON">
                            Reset upgrades
                        </Button>
                    </div>
                </div>

                <div ref={ref} className={`fade-in-top ${styles.page}`}>
                    <h1 className="text-center text-primary mt-xxxl">UPGRADES</h1>
                    <div className={styles.pageList}>
                        {upgrades.Upgrades.map((item, index) => (
                            <UpgradeCardComponent
                                key={item.StringID}
                                title={item.Title}
                                sprite={item.Sprite}
                                desc={item.Description}
                                level={item.Level}
                                maxLevel={item.MaxLevel}
                                SP={item.SP}
                                onClick={() => unlockAnUpgrade(item.StringID)}
                                focusKey={`BUTTON_${index}`}
                                focusable={navigationEnabled}
                            />
                        ))}
                    </div>
                </div>
            </FocusContext.Provider>

            <div className={`slide-in-bottom-bar ${styles.bottomBar}`}>
                <Button className={`rounded secondary ${styles.backBtn}`} onClick={() => loadSceneAction('MainMenu')}>
                    <img alt="Back" src="./icons/chevron-left.svg" />
                </Button>
            </div>
        </div>
    );
}

export default Upgrades;