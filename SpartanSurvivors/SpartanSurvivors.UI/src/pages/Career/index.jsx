import { useState, useEffect } from "preact/hooks";
import { useFocusable, FocusContext, setFocus } from '@noriginmedia/norigin-spatial-navigation';
import styles from "./index.module.css"

import Modal from "../../components/modalComponent.jsx";
import RankCardComponent from '../../components/rankCardComponent';

import Button from '../../components/base/button';
import { 
    loadSceneAction,
    getRanksAction,
    resetSaveAction,
} from "../../helpers/api";
import globalStore from "../../globalStore";

function Career() {
    const { ref, focusKey, focusSelf } = useFocusable({
        isFocusBoundary: true,
    });
    const [ranks, setRanks] = useState([]);
    const [showResetSaveModal, setShowResetSaveModal] = useState(false);
    const [navigationEnabled, setNavigationEnabled] = useState(
        globalStore.controlsType.value >= 1
    );

    useEffect(() => {
        const loadRanks = async () => {
            const data = await getRanksAction();
            if (data)
                setRanks(JSON.parse(data));
        }
        loadRanks();
    }, []);

    const updateFocus = () => {
        const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;
        setNavigationEnabled(isKeyboardOrGamepad);

        if (isKeyboardOrGamepad) {
            const activeRank = ranks.find(r => r.Active);
            const fallbackRank = ranks[0];

            const targetKey = activeRank ? `rank-${activeRank.StringID}` : `rank-${fallbackRank.StringID}`;
            setFocus(targetKey);
        } else {
            setFocus('__NO_FOCUS__'); // Clear library focus
            if (document.activeElement) {
                document.activeElement.blur(); // Clear DOM focus
            }
        }
    }

    useEffect(() => {
        updateFocus();
    }, [focusSelf, globalStore.controlsType.value, ranks]);

    // Move scroll to active rank
    const updateScroll = () => {
        const activeRankPos = ranks.findIndex(x => x.Active);
        
        if (activeRankPos !== -1 && ref.current && ref.current.children[activeRankPos]) {
            const targetElement = ref.current.children[activeRankPos];
            
            // This perfectly calculates the exact position and smoothly animates to it
            targetElement.scrollIntoView({
                behavior: "smooth",
                block: "start" // Use "center" if you want the card in the middle of the screen!
            });
        }
    }

    useEffect(() => {
        const timeoutId = setTimeout(() => {
            updateScroll();
        }, 150);

        return () => clearTimeout(timeoutId);
    }, [ranks]);

    const resetCloseAction = () => {
        setShowResetSaveModal(false);
        updateFocus();
    };
    
    const resetSave = () => {
        setShowResetSaveModal(false);
        resetSaveAction();
    };

    return (
        <div className={styles.careerMenu}>
            <FocusContext.Provider value={focusKey}>
                <div className={`slide-in-top-bar ${styles.topBar}`}>
                    <div></div>
                    <div>
                        <Button className="small" onClick={() => setShowResetSaveModal(true)} focusable={navigationEnabled}>Reset progression</Button>
                    </div>
                </div>

                <div className={`fade-in-top ${styles.page}`}>
                    <h1 className="text-center text-primary mt-xxxl">CAREER</h1>
                    <div ref={ref} className={styles.pageList}>
                        {ranks.length > 0 && ranks.map(rank => (
                            <RankCardComponent 
                                key={rank.StringID} 
                                rank={rank} 
                                focusKey={`rank-${rank.StringID}`}
                                focusable={navigationEnabled}
                            />
                        ))}
                    </div>
                </div>
            </FocusContext.Provider>

            
            <Modal show={showResetSaveModal} handleClose={() => setShowResetSaveModal(false)}>
                <div>
                    <div className="fade-in-top">
                        <h1 className="text-center text-primary mb-l">CONFIRMATION</h1>
                        <div className={styles.modal}>
                            <p className="mb-xl">Reseting your career means losing all your progression, including all content unlocked and restarting from scratch.</p>
                            <p className="mb-xxl">Do you wish to validate this action?</p>
                            <div>
                                <Button type="button" className="block mx-auto mb-m" onClick={resetSave}>Validate</Button>
                                <Button type="button" className="block secondary" onClick={resetCloseAction}>Cancel</Button>
                            </div>
                        </div>
                    </div>
                </div>
            </Modal>

            <div className={`slide-in-bottom-bar ${styles.bottomBar}`}>
                <Button className={`rounded secondary ${styles.backBtn}`} onClick={() => loadSceneAction('MainMenu')}>
                    <img alt="Back" src="./icons/chevron-left.svg" />
                </Button>
            </div>
        </div>
    );
}

export default Career;