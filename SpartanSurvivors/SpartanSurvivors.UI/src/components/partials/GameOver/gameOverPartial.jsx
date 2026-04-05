import { createPortal } from 'preact/compat';
import { useState, useEffect } from 'preact/hooks';
import styles from './gameOverPartial.module.css';

import LevelUpProgress from '../../levelUpProgress';
import Button from '../../base/button.jsx';

import { 
    loadSceneAction,
    loadSceneWithParamAction,
    generateStatisticsCardAction,
    getUsernameAction
} from "../../../helpers/api";
import StatsCard from "../../statsCard.jsx";

function GameOverPartial({ isVisible = false, data }) {
    const [username, setUsername] = useState('');

    useEffect(() => {
        const fetchUsername = async () => {
            try {
                const name = await getUsernameAction();
                if (name) setUsername(name);
            } catch (err) {
                console.error("Failed to load username:", err);
            }
        };

        fetchUsername();
    }, []);

    return (
        <div>
            {isVisible && createPortal(
                <>
                    <div className={`slide-in-top ${styles.topBar}`}></div>
                    <div className={`slide-in-bottom ${styles.bottomBar}`}></div>
                </>, document.body
            )}
            
            <div className="fade-in-top">
                <h1 className="text-center text-primary mb-l">GAME OVER</h1>
                <div className={styles.gameOverPartial}>
                    {data && data.Ranks && <LevelUpProgress 
                        ranks={data.Ranks} 
                        beforeProgress={
                            <div>
                                <div className="mb-xl sub-content b-800 text-color-primary text-center">Summary</div>
                                <div className={`mb-xl ${styles.flexBetween}`}>
                                    <span className="sub-content b-800 text-color-primary">Duration</span>
                                    <span className="sub-content text-color-secondary">{data.Duration}</span>
                                </div>

                                <div className={`mb-xl ${styles.flexBetween}`}>
                                    <span className="sub-content b-800 text-color-primary">Elimination</span>
                                    <span className="sub-content text-color-secondary">{data.Elimination}</span>
                                </div>

                                <div className={`mb-xl ${styles.flexBetween}`}>
                                    <span className="sub-content b-800 text-color-primary">Progression</span>
                                    <span className="sub-content text-color-secondary">{data.XP} XP</span>
                                </div>
                            </div>
                        }
                        afterProgress={
                            <div>
                                <div className={styles.cardWrapper}>
                                    <StatsCard
                                        title={data?.LevelName || 'Victory'}
                                        difficulty={data?.Difficulty || 'Normal'}
                                        difficultyIcon={data?.DifficultyIcon}
                                        rankIcon={data?.RankIcon}
                                        gamertag={username}
                                        rank={data?.Rank || ''}
                                        score={data?.Score || 0}
                                        elimination={data?.Elimination || 0}
                                        duration={data?.Duration || ''}
                                        level={data?.Level || 0}
                                        weapons={data?.Weapons || []}
                                        perks={data?.Perks || []}
                                    />
                                </div>
                                <div className={`${styles.cardButtons} mt-l`}>
                                    <input
                                        id="username"
                                        type="text"
                                        value={username}
                                        onInput={e => setUsername(e.target.value)}
                                        className="block"
                                        placeholder="Username"
                                        maxLength={18}
                                    />
                                    <Button onClick={() => generateStatisticsCardAction(username)} style={{fontSize: '.75rem'}} className={`secondary ${styles.cardDownload}`}>
                                        <img alt="download" src="./icons/download.svg" className="inline icon-1 mr-m" />
                                        Download
                                    </Button>
                                </div>
                            </div>
                        }
                    />}
                    
                    <div className="space-xxl"></div>
                    <Button onClick={() => loadSceneWithParamAction('InGame', data.LevelID)} focusKey={'BUTTON_FIRST'} style={{maxWidth: 280}} className="block mx-auto mb-m">Retry</Button>
                    <Button onClick={() => loadSceneAction('Levels')} style={{maxWidth: 280}} className="block secondary mx-auto">Quit</Button>
                </div>
            </div>
        </div>
    );
}
  
export default GameOverPartial;