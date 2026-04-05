import { useEffect, useState } from 'preact/hooks';
import { useFocusable } from '@noriginmedia/norigin-spatial-navigation';
import styles from './rankCardComponent.module.css';

export default ({ rank, focusKey = null, focusable = true }) => {
    const { ref, focused } = useFocusable({
        focusKey: focusKey,
        focusable: focusable,
    });
    const [progressValue, setProgressValue] = useState(0);

    const isActive = rank.Active;
    const isUnlocked = rank.Progression == 100;
    const emptyRewards = rank.Rewards.length == 0;

    function delay(milliseconds) {
        return new Promise(resolve => {
            setTimeout(resolve, milliseconds);
        });
    }

    useEffect(() => {
        const animation = async () => {
            delay(100);
            setProgressValue(rank.Progression);
        };
        if (isUnlocked)
            setProgressValue(rank.Progression);
        else
            animation();
    }, []);

    return (
        <div className={`mb-xl ${styles.rankCard} ${focused && styles.rankCardFocused}`} ref={ref} tabIndex={0}>
            <div className={`${styles.rankCardProgression} ${isActive && styles.rankCardProgressionActive}`} style={{ height: progressValue + '%' }}></div>

            <div className={`${styles.rankCardContent} ${isActive && styles.rankCardContentActive} ${emptyRewards && styles.noRewards}`}>
                <div class={styles.rankCardLeft}>
                    <img alt={rank.Title} src={rank.Sprite} />
                    { isActive 
                        ? <h4 className="text-primary">{rank.Title} :: {rank.XP}/{rank.TotalXP} XP</h4>
                        : <h5 className="text-primary">{rank.Title}</h5> }
                </div>
                <div></div>
                <div className={styles.rankCardUnlock}>
                    <div className={`tiny-content text-primary-70 b-800 mb-m ${isActive && 'text-center mb-xl'}`}>{isUnlocked ? 'UNLOCKED' : 'UNLOCKING'}</div>
                    <div className={`sub-content text-color-primary ${isActive && (rank.Rewards.length > 1 ? styles.unlockGrid : styles.unlockGridSingle)}`}>
                        {rank.Rewards.map((reward) => (
                            <div className={`mb ${styles.rankReward}`}>
                                {reward.Sprite && <img alt={reward.Name} src={reward.Sprite} />}
                                <div>{reward.Name}</div>
                            </div>
                        ))}
                    </div>
                </div>
            </div>
        </div>
    );
};