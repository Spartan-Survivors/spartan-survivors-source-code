import styles from './difficultyCardComponent.module.css';
import Button from './base/button';

export default ({ img, title, desc, onClick, focusKey = null, isActive = false, focusable = true }) => {
    return (
        <Button className={`${styles.difficultyCard} ${isActive ? styles.isActive : ''}`} focusable={focusable} onClick={onClick} focusKey={focusKey}>
            <img alt={ title } src={img} className={styles.difficultyCardImg} />
            <h3 className={`text-primary mt-xl mb-xl`}>{ title }</h3>
            <p className={`sub-content text-color-primary text-center`}>{ desc }</p>
        </Button>
    );
};