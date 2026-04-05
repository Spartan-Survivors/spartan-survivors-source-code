import { useEffect, useRef, useState } from 'preact/hooks';
import { useFocusable, FocusContext, setFocus } from '@noriginmedia/norigin-spatial-navigation';
import styles from './index.module.css';

import LevelsComponent from './levels';
import Button from '../../components/base/button.jsx';
import Modal from '../../components/modalComponent';

import { 
    loadSceneAction,
    getLevelsAction,
    getDifficultiesAction,
    getPlayersAction,
} from "../../helpers/api";
import globalStore from "../../globalStore";

function Levels() {
    const { ref, focusKey, focusSelf } = useFocusable({
        isFocusBoundary: true, // Allow focus to escape
    });
    const [levels, setLevels] = useState({
        LatestUnlockedLevel: 0,
        CongratulationsModal: false,
        Levels: []
    });
    const [difficulties, setDifficulties] = useState({
        CurrentDifficulty: '',
        Difficulties: []
    });
    const [players, setPlayers] = useState({
        CurrentPlayer: '',
        Players: []
    });
    const [showCongratulationsModal, setShowCongratulationsModal] = useState(false);
    const [navigationEnabled, setNavigationEnabled] = useState(
        globalStore.controlsType.value >= 1
    );

    useEffect(() => {
        const loadLevels = async () => {
            const data = await getLevelsAction();
            if (data) {
                const json = JSON.parse(data);
                setLevels(json);
                
                globalStore.currentLevel.value = json.LatestUnlockedLevel;
                globalStore.levelCount.value = json.Levels.length;

                if (json.CongratulationsModal === true)
                    openCongratulationModal();
            }
        };
        const loadDifficulties = async () => {
            const data = await getDifficultiesAction();
            if (data) {
                setDifficulties(JSON.parse(data));
            }
        };
        const loadPlayers = async () => {
            const data = await getPlayersAction();
            if (data) {
                setPlayers(JSON.parse(data));
            }
        };
        loadLevels();
        loadDifficulties();
        loadPlayers();
    }, []);

    const updateFocus = (focusCongratulations = false) => {
        const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;
        setNavigationEnabled(isKeyboardOrGamepad);

        if (isKeyboardOrGamepad) {
            if (focusCongratulations)
                setFocus('BUTTON_CONGRATULATIONS');
            else
                setFocus('DEFAULT_FOCUS');
        } else {
            setFocus('__NO_FOCUS__'); // Clear library focus
            if (document.activeElement) {
                document.activeElement.blur(); // Clear DOM focus
            }
        }
    };

    useEffect(() => {
        updateFocus();
    }, [focusSelf, globalStore.controlsType.value]);

    const currentCharacter = () => {
        const currentCharacter = players?.Players.find(
            (item) => item.StringId === players.CurrentPlayer
        );
        return (
            <>
                <img alt="Characters" draggable={false} src={currentCharacter?.SmallIcon} height={24} />
                <span>{currentCharacter?.Name}</span>
            </>
        );
    };

    const currentDifficulty = () => {
        const currentDifficulty = difficulties?.Difficulties.find(
            (item) => item.StringId === difficulties.CurrentDifficulty
        );
        return (
            <>
                <img alt="Difficulties" draggable={false} src={currentDifficulty?.Sprite} height={24} />
                <span>{currentDifficulty?.Name}</span>
            </>
        );
    };

    const openCongratulationModal = () => {
        setShowCongratulationsModal(true);
        updateFocus(true);
    };

    return (
        <div className={styles.levels}>
            <div className={`slide-in-top ${styles.topBar}`}></div>

            <FocusContext.Provider value={focusKey}>
                <div ref={ref} className={`fade-in-top ${styles.page}`}>
                    <h1 className="text-center text-primary mt-xxxl mb">LEVELS</h1>
                    {globalStore.customGame.value && 
                        <div className={styles.customGameAlert}>
                            <strong>Custom Game</strong> is enabled. You won't earn rank XP or unlock difficulty badges on levels.
                        </div>
                    }

                    <LevelsComponent
                        levels={levels}
                        difficulties={difficulties}
                        focusKey={'DEFAULT_FOCUS'}
                    />

                    <div className={`slide-in-bottom ${styles.subActions}`}>
                        {players?.Players.length > 0 && players.CurrentPlayer && difficulties?.Difficulties.length > 0 && difficulties.CurrentDifficulty && (<>
                            <Button
                                className={`slide-in-bottom small ${styles.subActionBtn}`}
                                onClick={() => loadSceneAction('Characters')}
                                focusable={navigationEnabled}
                                focusKey="BUTTON_CHARACTERS"
                            >
                                {currentCharacter()}
                            </Button>
                        
                            <Button
                                className={`slide-in-bottom small ${styles.subActionBtn}`}
                                onClick={() => loadSceneAction('Difficulties')}
                                focusable={navigationEnabled}
                                focusKey="BUTTON_DIFFICULTIES"
                            >
                                {currentDifficulty()}
                            </Button>
                       
                            {globalStore.currentLevel.value >= globalStore.levelCount.value && 
                                <Button 
                                    className={`slide-in-bottom small ${styles.subActionBtn}`} 
                                    onClick={() => loadSceneAction('CustomGame')} 
                                    focusable={navigationEnabled}>
                                    <img alt="Difficulties" draggable={false} src="./icons/custom.svg" height={24} />
                                    Custom Game
                                </Button>
                            }
                        </>)}
                    </div>
                </div>
            </FocusContext.Provider>

            <Modal show={showCongratulationsModal} handleClose={() => setShowCongratulationsModal(false)}>
                <div>
                    <div className="fade-in-top">
                        <h1 className="text-center text-primary mb-l">CONGRATULATIONS</h1>
                        <div className={styles.modal}>
                            <p className="mb-xl">You've finished the game and unlocked custom game! You're now able to create your own settings and have fun for hundreds of hours.</p>
                            <div>
                                <Button type="button" className="block mx-auto mb-m" focusKey="BUTTON_CONGRATULATIONS" onClick={() => setShowCongratulationsModal(false)}>Continue</Button>
                            </div>
                        </div>
                    </div>
                </div>
            </Modal>

            <div className={`slide-in-bottom-bar ${styles.bottomBar}`}>
                <Button
                    className={`rounded secondary ${styles.backBtn}`}
                    focusable={false}
                    onClick={() => loadSceneAction('MainMenu')}
                >
                    <img alt="Back" src="./icons/chevron-left.svg" />
                </Button>
            </div>
        </div>
    );
}

export default Levels;