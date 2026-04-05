import { useEffect, useRef, useState } from 'preact/hooks';
import { useFocusable } from '@noriginmedia/norigin-spatial-navigation';
import styles from './levels.module.css';
import KeyListener from '../../helpers/KeyListener.jsx';
import LevelCard from '../../components/levelCardComponent.jsx';

import Flicking from "@egjs/preact-flicking";
import { Perspective } from "@egjs/flicking-plugins";
import "@egjs/preact-flicking/dist/flicking.css";

import {
    loadSceneWithParamAction,
} from "../../helpers/api";

import globalStore from "../../globalStore";

export default ({ levels, difficulties, focusKey = null }) => {
    const { ref, focused } = useFocusable({
        focusKey: focusKey,
        trackChildren: false
    });

    const [isKeyEventsEnabled, setIsKeyEventsEnabled] = useState(false);
    const [levelSelected, setLevelSelected] = useState(true);
    const [levelIndexSelected, setLevelIndexSelected] = useState(null);
    const isInitialMoveDone = useRef(false);

    const FlickingRef = useRef();
    const flickingPlugins = [
        new Perspective({ scale: 0.08, rotate: 0 })
    ];

    // Enable key events shortly after mount to avoid triggering on previous key press
    useEffect(() => {
        setTimeout(() => setIsKeyEventsEnabled(true), 400);
    }, []);

    // Move carousel to last selected level or latest unlocked
    useEffect(() => {
        if (levels.Levels.length <= 0) {
            return;
        }

        const restoreIndex = globalStore.lastLevelIndex.value ?? levels.LatestUnlockedLevel;
        const tryMoveTo = () => {
            const flicking = FlickingRef.current;
            if (!flicking) return;
            
            flicking.moveTo(restoreIndex > levels.Levels.length - 1 ? 0 : restoreIndex, 0).then(() => {
                isInitialMoveDone.current = true; // Mark initial move as done
            });
        };

         // Wait for Flicking to be fully initialized
         const flicking = FlickingRef.current;
         if (flicking && flicking.element) {
             tryMoveTo();
         } else {
             // Poll until Flicking is ready
             const interval = setInterval(() => {
                 if (FlickingRef.current && FlickingRef.current.element) {
                     clearInterval(interval);
                     tryMoveTo();
                 }
             }, 50);
             return () => clearInterval(interval); // Cleanup
         }
    }, [levels]);

    const handleWillChange = (e) => {
        setLevelIndexSelected(e.index);
        if (isInitialMoveDone.current) {
            globalStore.lastLevelIndex.value = e.index;
        }
    }

    const onKeyDown = (keyEvent) => {
        if (!isKeyEventsEnabled || !focused || keyEvent.repeat) return;

        switch (keyEvent.keyCode) {
            case 37: // Left
                FlickingRef.current.prev();
                break;
            case 39: // Right
                FlickingRef.current.next();
                break;
            case 13: // Enter
            case 32: // Space
                if (levelIndexSelected <= levels.LatestUnlockedLevel) {
                    const selectedLevel = levels.Levels[levelIndexSelected];
                    loadSceneWithParamAction('InGame', selectedLevel.StringId);
                }
                break;
            default:
                break;
        }
    };

    return (
        <div className={styles.menuWrapper}>
            <div className={`${styles.menu}`}>
                <div className={styles.menuFrame}>
                    <div className={`${styles.menuFrameTopLeft} ${levelSelected ? styles.menuFrameTopLeftActive : ''}`}></div>
                    <div className={`${styles.menuFrameTopRight} ${levelSelected ? styles.menuFrameTopRightActive : ''}`}></div>
                    <div className={`${styles.menuFrameBottomLeft} ${levelSelected ? styles.menuFrameBottomLeftActive : ''}`}></div>
                    <div className={`${styles.menuFrameBottomRight} ${levelSelected ? styles.menuFrameBottomRightActive : ''}`}></div>
                </div>

                <div id="levels" ref={ref} className={styles.menuContent}>
                    <KeyListener onKeyDown={onKeyDown}>
                        <Flicking
                            ref={FlickingRef}
                            onMoveStart={() => setLevelSelected(false)}
                            onMoveEnd={() => setLevelSelected(true)}
                            onWillChange={handleWillChange}
                            plugins={flickingPlugins}
                        >
                            {levels && levels.Levels.map((level, index) => (
                                <LevelCard
                                    key={level.StringId}
                                    index={index}
                                    latestUnlockedLevel={levels.LatestUnlockedLevel}
                                    image={level.Image}
                                    title={level.Name}
                                    desc={level.Description}
                                    StringId={level.StringId}
                                    unlockedDifficulties={level.Difficulties}
                                    difficulties={difficulties}
                                />
                            ))}
                        </Flicking>
                    </KeyListener>
                </div>
            </div>
        </div>
    );
};
