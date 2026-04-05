import { useEffect, useState, useReducer, useRef } from 'preact/hooks';
import styles from './levelUpProgress.module.css';

import ProgressComponent from './progressComponent';

export default ({ ranks, beforeProgress, afterProgress }) => {
    const rewardsContainerRef = useRef(null);

    const [currentRankImg, setCurrentRankImg] = useState('');
    const [nextRankImg, setNextRankImg] = useState('');
    const [rankImgOut, setRankImgOut] = useState(false);

    const [progressValue, setProgressValue] = useState(0);
    const [transition, setTransition] = useState(true);

    function delay(milliseconds) {
        return new Promise(resolve => {
            setTimeout(resolve, milliseconds);
        });
    }

    const rewardsReducer = (state, action) => {
        if (action.type === 'updateRewards') {
            return [...state, action.reward];
        }
        throw new Error(`Unhandled action type: ${action.type}`);
    }
    const [rewards, dispatch] = useReducer(rewardsReducer, []);

    useEffect(() => {
        const animation = async () => {
            let i = 0;
            for (const element of ranks) {
                // Reset
                setTransition(false);
                setProgressValue(0);
                setRankImgOut(true);
                await delay(700);

                // Show progression
                setTransition(true);
                setProgressValue(element.Progression);
                setCurrentRankImg(element.Sprite);
                setNextRankImg(element.NextSprite);
                setRankImgOut(false);
                await delay(60);

                // Show rewards
                if (element.Progression == 100)
                {
                    for (const x of element.Rewards)
                    {
                        dispatch({ type: 'updateRewards', reward: x });
                        await delay(525);
                    }
                }
                await delay(2200);
                i++;
            }
        };
        animation();
    }, []);

    useEffect(() => {
        // Scroll to the bottom every time rewards change
        if (rewardsContainerRef.current) {
            rewardsContainerRef.current.scrollTop = rewardsContainerRef.current.scrollHeight;
        }
    }, [rewards]);

    return (
        <div className={styles.levelUpProgress}>
            <div>
                {beforeProgress}

                {/* Progress */}
                <div className={`fadeInRankProgression mt-xxl ${styles.rankProgression}`}>
                    <img alt="Rank" src={currentRankImg} className={`mr-m ${styles.rankProgressionImg} ${rankImgOut && styles.rankProgressionImgOut}`} />
                    <ProgressComponent value={progressValue} transition={transition} />
                    <img alt="Rank" src={nextRankImg} className={`ml-m ${styles.rankProgressionImg} ${styles.rankProgressionImgDelay} ${rankImgOut && styles.rankProgressionImgOut}`} />
                </div>
            </div>
            {afterProgress}

            {/* Rewards */}
            <div className={`mx-auto ${styles.rewardsContainer} ${rewards.length >= 2 ? styles.rewardsContainerSize2 : ''}`}>
                {rewards.length > 0 && (
                <>
                    <div className="space-xxl"></div>
                    <div className="sub-content b-800 text-color-primary mb-m">Rewards</div>
                    <div className={`${styles.rewardsContainerContent}`} ref={rewardsContainerRef}>
                        {rewards.map((reward) => (
                            <div className={`sub-content text-color-primary fade-in-right ${styles.rewardBox}`}>
                                {reward.Sprite && <img className={styles.rewardBoxImg} alt={reward.Name} src={reward.Sprite} />}
                                {reward.Name}
                            </div>
                        ))}
                    </div>
                </>
                )}
            </div>
        </div>
    );
};