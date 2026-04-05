import { forwardRef } from 'preact/compat';
import styles from './levelCardComponent.module.css';

import Button from './base/button.jsx';
import { 
    loadSceneWithParamAction,
} from "../helpers/api";

export default forwardRef(({ index, latestUnlockedLevel, image, title, desc, StringId, unlockedDifficulties = null, difficulties = null }, ref) => {
    const unlocked = index <= latestUnlockedLevel;

    return (
        <div className={`swing-in-top-fwd ${styles.levelCardWrapper}`} ref={ref}>
            <div className={styles.levelCard}>
                <div>
                    <img alt={title} src={image} className={`border mb-xl ${!unlocked && styles.levelCardLockedImg}`} draggable={false} />
                    {unlockedDifficulties.length > 0 && (<div className={styles.difficulties}>
                        {difficulties.Difficulties && difficulties.Difficulties.map(difficulty => unlockedDifficulties && unlockedDifficulties.includes(difficulty.StringId) && (
                            <img alt={difficulty.Name} src={difficulty.Sprite} draggable={false} />
                        ))}
                    </div>)}

                    <h3 className={`text-center text-primary mb-l`}>{ title }</h3>
                    <p className={`sub-content text-center ${styles.levelCardDesc}`}>{ desc }</p>
                </div>

                <Button className={`${styles.levelCardBtn} block`} focusable={false} onClick={() => loadSceneWithParamAction('InGame', StringId)} disabled={!unlocked}>
                    {unlocked ? 'Play' : 'Locked'}
                </Button>
            </div>
        </div>
    );
});
