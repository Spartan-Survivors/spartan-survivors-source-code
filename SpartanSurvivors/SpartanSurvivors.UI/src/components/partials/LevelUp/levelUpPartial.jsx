import styles from './levelUpPartial.module.css';

import WeaponCardComponent from '../../weaponCardComponent.jsx';
import Button from '../../base/button.jsx';

import { 
    getRewardLevelUpAction,
    skipLevelUpAction,
} from "../../../helpers/api";

function LevelUpPartial({ levelUpRewards, handleClose = null }) {
    const getRewardLevelUp = (index) => {
        getRewardLevelUpAction(index);
        if (handleClose)
            handleClose();
    }

    const skipReward = () => {
        skipLevelUpAction();
        if (handleClose)
            handleClose();
    }

    return (
        <div>
            <div className="fade-in-top">
                <h1 className="text-center text-primary mb-l">LEVEL UP</h1>
                <div>
                    {levelUpRewards.map((reward, index) => (
                        <>
                            <WeaponCardComponent key={reward.Id} img={reward.Img} title={reward.Name} desc={reward.Description}
                                focusKey={index === 0 ? 'BUTTON_FIRST' : `BUTTON_${index}`} onClick={() => getRewardLevelUp(index)} />
                            {levelUpRewards.length - 1 == index ? <></> : <div className="space-xl"></div>}
                        </>
                    ))}
                    <div class="space-xl"></div>
                    <Button onClick={skipReward} className={`${styles.skipBtn} block secondary mx-auto`} focusKey={'BUTTON_SKIP'}>Skip</Button>
                </div>
            </div>
        </div>
    );
}
  
export default LevelUpPartial;