import { useEffect, useState } from 'preact/hooks';
import { useFocusable, FocusContext, setFocus } from '@noriginmedia/norigin-spatial-navigation';
import styles from './index.module.css';

import Button from '../../components/base/button';
import DifficultyCardComponent from '../../components/difficultyCardComponent';
import {
    loadSceneAction,
    getDifficultiesAction,
    setDifficultyAction,
} from "../../helpers/api";
import globalStore from "../../globalStore";

function Difficulties() {
    const { focusKey, focusSelf } = useFocusable({
        isFocusBoundary: true, // Allow focus to escape
    });
    const [difficulties, setDifficulties] = useState({
        CurrentDifficulty: '',
        Difficulties: []
    });
    const [navigationEnabled, setNavigationEnabled] = useState(
        globalStore.controlsType.value >= 1
    );

    useEffect(() => {
        const loadDifficulties = async () => {
            const data = await getDifficultiesAction();
            if (data) {
                setDifficulties(JSON.parse(data));
            }
        };
        loadDifficulties();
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

    const onSetDifficulty = (id) => {
        setDifficultyAction(id);
        setDifficulties(prevState => ({
            ...prevState,
            CurrentDifficulty: id
        }));
        loadSceneAction('Levels');
    };

    return (
        <div className={styles.difficulties}>
            <div className={`slide-in-top ${styles.topBar}`}></div>

            <FocusContext.Provider value={focusKey}>
                <div className={`fade-in-top ${styles.difficultyPartial}`}>
                    <div className={styles.listHeader}>
                        <h1 className="text-center text-primary mb-xl">DIFFICULTY</h1>
                        <h2 className="text-center text-secondary mb-xl">Choose wisely</h2>
                    </div>
                    <div className={styles.list}>
                        {difficulties && difficulties.Difficulties.map((item) => (
                            <DifficultyCardComponent
                                key={item.StringId}
                                title={item.Name}
                                desc={item.Description}
                                img={item.Sprite}
                                onClick={() => onSetDifficulty(item.StringId)}
                                isActive={item.StringId === difficulties.CurrentDifficulty}
                                focusable={navigationEnabled} // Disable focus for non-gamepad
                                focusKey={item.StringId === difficulties.CurrentDifficulty ? 'DEFAULT_FOCUS' : ''} // Set DEFAULT_FOCUS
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
                    </div>
                </div>
            </FocusContext.Provider>

            <div className={`slide-in-bottom ${styles.bottomBar}`}></div>
        </div>
    );
}

export default Difficulties;