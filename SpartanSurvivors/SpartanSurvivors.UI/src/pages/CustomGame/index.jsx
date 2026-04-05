import { useState, useEffect } from 'preact/hooks';
import { useFocusable, FocusContext, setFocus  } from '@noriginmedia/norigin-spatial-navigation';
import styles from "./index.module.css";

import Button from '../../components/base/button';
import Select from '../../components/base/select.jsx';
import { 
    loadSceneAction,
    getGetCustomGameAction,
    saveCustomGameAction,
} from "../../helpers/api.js";
import globalStore from "../../globalStore";

function CustomGame() {
    const { focusKey, focusSelf } = useFocusable({
        isFocusBoundary: true,
        preferredChildFocusKey: 'BUTTON_FIRST'
    });
    const [navigationEnabled, setNavigationEnabled] = useState(
        globalStore.controlsType.value >= 1
    );

    const [focusedField, setFocusedField] = useState(null);

    const [customEnabled, setCustomEnabled] = useState(null); // Bool
    const [weaponNumber, setWeaponNumber] = useState(null);
    const [perkNumber, setPerkNumber] = useState(null);
    const [shieldCapacity, setShieldCapacity] = useState(null);
    const [playerSpeed, setPlayerSpeed] = useState(null);
    const [levelUpAuto, setLevelUpAuto] = useState(null); // Bool
    const [endlessMode, setEndlessMode] = useState(null); // Bool
    const [powerCycle, setPowerCycle] = useState(null);

    const updateFocus = () => {
        const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;
        setNavigationEnabled(isKeyboardOrGamepad);

        if (isKeyboardOrGamepad) {
            setFocus('BUTTON_FIRST');
        } else {
            setFocusedField(null);
            setFocus('__NO_FOCUS__'); // Clear library focus
            if (document.activeElement) {
                document.activeElement.blur(); // Clear DOM focus
            }
        }
    };

    useEffect(() => {
        const loadCustomGame = async () => {
            const data = await getGetCustomGameAction();
            if (data) {
                const json = JSON.parse(data); 

                globalStore.customGame.value = json.CustomGameEnabled;
                setCustomEnabled(json.CustomGameEnabled);

                setWeaponNumber(json.CustomGameWeapon);
                setPerkNumber(json.CustomGamePerk);
                setShieldCapacity(json.CustomGameShield);
                setPlayerSpeed(json.CustomGameSpeed);
                setLevelUpAuto(json.CustomGameLevelUpAuto);
                setEndlessMode(json.CustomGameEndless);
                setPowerCycle(json.CustomGameEndlessPowerCycle);
            }
        }
        loadCustomGame();
    }, []);

    useEffect(() => {
        updateFocus();
    }, [focusSelf, globalStore.controlsType.value]);

    const setOnFocusChange = (key, isFocused) => {
        if (isFocused)
            setFocusedField(key)
    };

    const countOptions = [
        { name: '0', value: 0 },
        { name: '1', value: 1 },
        { name: '2', value: 2 },
        { name: '3', value: 3 },
        { name: '4', value: 4 },
        { name: '5', value: 5 },
        { name: '6', value: 6 },
        { name: '7', value: 7 },
    ];

    const percentageOptions = [
        { name: '50%', value: 50 },
        { name: '75%', value: 75 },
        { name: '100%', value: 100 },
        { name: '125%', value: 125 },
        { name: '150%', value: 150 },
        { name: '200%', value: 200 },
    ];

    const booleanOptions = [
        { name: 'ON', value: true },
        { name: 'OFF', value: false },
    ];

    const powerCycleOptions = [
        { name: '+30%', value: 30 },
        { name: '+45%', value: 45 },
        { name: '+60%', value: 60 },
    ];

    const saveCustomGame = () => {
        globalStore.customGame.value = customEnabled;
        saveCustomGameAction(
            customEnabled,
            weaponNumber,
            perkNumber,
            shieldCapacity,
            playerSpeed,
            levelUpAuto,
            endlessMode,
            powerCycle,
        );
        loadSceneAction('Levels');
    };

    return (
        <div className={`${styles.customGameMenu}`}>
            <div className={`slide-in-top ${styles.topBar}`}></div>

            <FocusContext.Provider value={focusKey}>
                <h1 className="text-center text-primary mt-xxxl">CUSTOM GAME</h1>
                <div className="separator mt-l"></div>

                <div className={styles.customGameListWrapper}>
                    {customEnabled !== null && 
                        <div className={`${styles.group} ${focusedField === 'customEnabled' ? styles.groupIsFocus : ''} mt-xl`}>
                            <div>
                                <h3 className="text-primary">Custom Game Mode</h3>
                                <h6 className="text-color-secondary">Use your own game rules and settings</h6>
                            </div>
                            <Select options={booleanOptions} customClass={styles.groupSelect}
                                defaultValue={customEnabled} valueBased={true}
                                onChange={(e) => setCustomEnabled(e)}
                                focusKey={'BUTTON_FIRST'}
                                onFocusChange={(isFocused) => setOnFocusChange('customEnabled', isFocused)} />
                        </div>
                    }

                    <div className={`${!customEnabled ? styles.isDisabled : ''}`}>
                        {weaponNumber !== null && 
                            <div className={`${styles.group} ${focusedField === 'weapon' ? styles.groupIsFocus : ''}`}>
                                <div>
                                    <h3 className="text-primary">Number of weapon</h3>
                                    <h6 className="text-color-secondary">How many weapons can be acquired</h6>
                                </div>
                                <Select options={countOptions} customClass={styles.groupSelect}
                                    defaultValue={weaponNumber} valueBased={true}
                                    onChange={(e) => setWeaponNumber(e)}
                                    focusable={customEnabled}
                                    onFocusChange={(isFocused) => setOnFocusChange('weapon', isFocused)} />
                            </div>
                        }

                        {perkNumber !== null && 
                            <div className={`${styles.group} ${focusedField === 'perk' ? styles.groupIsFocus : ''}`}>
                                <div>
                                    <h3 className="text-primary">Number of perk</h3>
                                    <h6 className="text-color-secondary">How many perks can be acquired</h6>
                                </div>
                                <Select options={countOptions} customClass={styles.groupSelect}
                                    defaultValue={perkNumber} valueBased={true}
                                    onChange={(e) => setPerkNumber(e)}
                                    focusable={customEnabled}
                                    onFocusChange={(isFocused) => setOnFocusChange('perk', isFocused)} />
                            </div>
                        }

                        {shieldCapacity !== null && 
                            <div className={`${styles.group} ${focusedField === 'shield' ? styles.groupIsFocus : ''}`}>
                                <div>
                                    <h3 className="text-primary">Shield capacity</h3>
                                    <h6 className="text-color-secondary">Percentage of total shield capacity</h6>
                                </div>
                                <Select options={percentageOptions} customClass={styles.groupSelect}
                                    defaultValue={shieldCapacity} valueBased={true}
                                    onChange={(e) => setShieldCapacity(e)}
                                    focusable={customEnabled}
                                    onFocusChange={(isFocused) => setOnFocusChange('shield', isFocused)} />
                            </div>
                        }

                        {playerSpeed !== null &&
                            <div className={`${styles.group} ${focusedField === 'speed' ? styles.groupIsFocus : ''}`}>
                                <div>
                                    <h3 className="text-primary">Player speed</h3>
                                    <h6 className="text-color-secondary">Percentage of base player speed</h6>
                                </div>
                                <Select options={percentageOptions} customClass={styles.groupSelect}
                                    defaultValue={playerSpeed} valueBased={true}
                                    onChange={(e) => setPlayerSpeed(e)}
                                    focusable={customEnabled}
                                    onFocusChange={(isFocused) => setOnFocusChange('speed', isFocused)} />
                            </div>
                        }

                        {levelUpAuto !== null && 
                            <div className={`${styles.group} ${focusedField === 'levelup' ? styles.groupIsFocus : ''}`}>
                                <div>
                                    <h3 className="text-primary">Level up auto-select</h3>
                                    <h6 className="text-color-secondary">Automatically select at level up</h6>
                                </div>
                                <Select options={booleanOptions} customClass={styles.groupSelect}
                                    defaultValue={levelUpAuto} valueBased={true}
                                    onChange={(e) => setLevelUpAuto(e)} 
                                    focusable={customEnabled}
                                    onFocusChange={(isFocused) => setOnFocusChange('levelup', isFocused)} />
                            </div>
                        }

                        {endlessMode !== null &&
                            <div className={`${styles.group} ${focusedField === 'endlessmode' ? styles.groupIsFocus : ''}`}>
                                <div>
                                    <h3 className="text-primary">Endless mode</h3>
                                    <h6 className="text-color-secondary">Repeat waves endlessly</h6>
                                </div>
                                <Select options={booleanOptions} customClass={styles.groupSelect}
                                    defaultValue={endlessMode} valueBased={true}
                                    onChange={(e) => setEndlessMode(e)}
                                    focusable={customEnabled}
                                    onFocusChange={(isFocused) => setOnFocusChange('endlessmode', isFocused)} />
                            </div>
                        }

                        {powerCycle !== null &&
                            <div className={`${styles.group} ${focusedField === 'endlesspower' ? styles.groupIsFocus : ''}`}>
                                <div>
                                    <h3 className="text-primary">Endless power cycle</h3>
                                    <h6 className="text-color-secondary">Stat growth per cycle in endless mode</h6>
                                </div>
                                <Select options={powerCycleOptions} customClass={styles.groupSelect} 
                                    defaultValue={powerCycle} valueBased={true}
                                    onChange={(e) => setPowerCycle(e)} 
                                    focusable={customEnabled}
                                    onFocusChange={(isFocused) => setOnFocusChange('endlesspower', isFocused)} />
                            </div>
                        }
                    </div>

                    <Button
                        onClick={() => saveCustomGame()}
                        className={`${styles.validateButton} secondary`}
                        focusKey="BUTTON_CLOSE"
                        focusable={navigationEnabled}
                        onFocusChange={(isFocused) => isFocused && setFocusedField(null)}
                    >
                        Validate
                    </Button>
                </div>
            </FocusContext.Provider>

            <div className={`slide-in-bottom-bar ${styles.bottomBar}`}>
                <Button className={`rounded secondary ${styles.backBtn}`} onClick={() => loadSceneAction('Levels')}>
                    <img alt="Back" src="./icons/chevron-left.svg" />
                </Button>
            </div>
        </div>
    );
}

export default CustomGame;