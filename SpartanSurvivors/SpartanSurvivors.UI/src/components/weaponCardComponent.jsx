import styles from './weaponCardComponent.module.css';
import Button from './base/button';

export default ({ img, title, desc, onClick, focusKey = null }) => {
    return (
        <Button className={styles.weaponCard} onClick={onClick} focusKey={focusKey}>
            <img alt={ title } src={img} className={styles.weaponCardImg} />
            <div></div>
            <div>
                <h3 className={`text-primary mb`}>{ title }</h3>
                <p className={`sub-content text-color-primary`}>{ desc }</p>
            </div>
        </Button>
    );
};