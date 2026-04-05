import styles from './upgradeCardComponent.module.css';

import Button from './base/button';

export default ({ title, sprite, desc, level, maxLevel, SP, onClick, focusKey = null, focusable = true }) => {
    const isMax = level == maxLevel;

    return (
        <div className={styles.upgradeCard}>
            <div className={styles.upgradeCardContent}>
                <img className={styles.upgradeCardContentImg} alt={ title } src={sprite} />
                <div></div>
                <div>
                    <h3 className={`text-primary mb ${styles.upgradeCardTitle}`}>{ title }</h3>
                    <p className={`sub-content text-color-primary mb`}>{ desc }</p>
                </div>
                <div></div>
                <div className={styles.upgradeCardAdd}>
                    {!isMax && <Button className={'rounded small'} onClick={onClick} focusKey={focusKey} focusable={focusable}>
                        <img alt="Upgrade" src="./icons/add.svg" />
                    </Button>}
                </div>
            </div>
            <div className={`mb-xl ${styles.upgradeCardFooter}`}>
                <div className={styles.upgradeCardFooterDiv}>
                    <h4 className="text-primary">LEVEL</h4>
                    {[...Array(maxLevel).keys()].map(key => <div className={`ml ${styles.levelIndicator} ${key < level && `${styles.levelIndicatorActive} halo`}`}></div>)}
                </div>
                <div className={styles.upgradeCardFooterDiv}>
                    {isMax ? 
                      <span className={`sub-content b-800 ${styles.upgradeCardFooterMax}`}>MAX</span>
                    : <>
                        <span className="sub-content text-primary b-800 mr">{SP}</span>
                        <img alt="Upgrade Points" src="./img/SP.svg" />    
                    </>
                    }
                </div>
            </div>
        </div>
    );
};