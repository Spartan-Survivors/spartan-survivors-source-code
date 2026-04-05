import styles from './characterCardComponent.module.css';
import Button from './base/button';

export default ({ img, title, desc, onClick, focusKey = null, isActive = false, focusable = true, unlockedDifficulties = [] }) => {
    return (
        <Button className={`${styles.characterCard} ${isActive ? styles.isActive : ''}`} onClick={onClick} focusable={focusable} focusKey={focusKey}>
            {unlockedDifficulties && unlockedDifficulties.length > 0 && (
                <div className={styles.difficultyTracker}>
                    {unlockedDifficulties.map((diffIcon, index) => (
                        <img 
                            key={`diff-${index}`} 
                            src={diffIcon} 
                            alt="Completed Difficulty" 
                            className={styles.difficultyIcon} 
                        />
                    ))}
                </div>
            )}
            
            <img alt={ title } src={img} className={styles.characterCardImg} />
            <div></div>
            <div>
                <h3 className={`text-primary mb`}>{ title }</h3>
                <p className={`sub-content text-color-primary`}>{ desc }</p>
            </div>
        </Button>
    );
};