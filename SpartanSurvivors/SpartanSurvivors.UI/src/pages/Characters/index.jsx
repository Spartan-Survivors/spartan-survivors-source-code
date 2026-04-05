import { useEffect, useState } from 'preact/hooks';
import { useFocusable, FocusContext, setFocus } from '@noriginmedia/norigin-spatial-navigation';
import styles from './index.module.css';

import CharacterCardComponent from '../../components/characterCardComponent';
import Button from '../../components/base/button';
import {
    loadSceneAction,
    setPlayerAction,
    getPlayersAction,
} from "../../helpers/api";
import globalStore from "../../globalStore";

function Characters() {
    const { ref, focusKey, focusSelf } = useFocusable({
        isFocusBoundary: true, // Allow focus to escape
    });
    const [players, setPlayers] = useState({
        CurrentPlayer: '',
        Players: []
    });
    const [navigationEnabled, setNavigationEnabled] = useState(
        globalStore.controlsType.value >= 1
    );

    useEffect(() => {
        const loadPlayers = async () => {
            const data = await getPlayersAction();
            if (data) {
                setPlayers(JSON.parse(data));
            }
        };
        loadPlayers();
    }, []);

    const updateFocus = () => {
        const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;
        setNavigationEnabled(isKeyboardOrGamepad);

        if (isKeyboardOrGamepad) {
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

    const onSetPlayer = (id) => {
        setPlayerAction(id);
        setPlayers(prevState => ({
            ...prevState,
            CurrentPlayer: id
        }));
        loadSceneAction('Levels');
    };

    return (
        <div className={styles.characters}>
            <div className={`slide-in-top ${styles.topBar}`}></div>

            <FocusContext.Provider value={focusKey}>
                <div ref={ref} className={`fade-in-top ${styles.charactersPartial}`}>
                    <div className={styles.listHeader}>
                        <h1 className="text-center text-primary mb-xl">CHARACTER</h1>
                        <h2 className="text-center text-secondary mb-xl">Each one comes with their own weapon & stats</h2>
                    </div>
                    <div className={styles.list}>
                        {players && players.Players.map((item) => (
                            <CharacterCardComponent
                                key={item.StringId}
                                title={item.Name}
                                desc={item.Description}
                                img={item.Icon}
                                unlockedDifficulties={item.CompletedDifficulties}
                                onClick={() => onSetPlayer(item.StringId)}
                                focusable={navigationEnabled} // Disable focus for non-gamepad
                                isActive={item.StringId === players.CurrentPlayer}
                                focusKey={item.StringId === players.CurrentPlayer ? 'DEFAULT_FOCUS' : ''} 
                            />
                        ))}
                    </div>
                    <div>
                        <div className="space-xxl"></div>
                        <Button
                            onClick={() => loadSceneAction('Levels')}
                            className={`${styles.closeBtn} secondary mx-auto`}
                            focusKey="BUTTON_CLOSE"
                            focusable={navigationEnabled}
                        >
                            Close
                        </Button>
                        <div className="space-xxl"></div>
                    </div>
                </div>
            </FocusContext.Provider>

            <div className={`slide-in-bottom ${styles.bottomBar}`}></div>
        </div>
    );
}

export default Characters;