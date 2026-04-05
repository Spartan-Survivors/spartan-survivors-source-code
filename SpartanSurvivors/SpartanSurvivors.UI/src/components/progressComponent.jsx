import styles from './progressComponent.module.css';

export default ({ value, transition = true }) => {
    return (
        <div className={styles.progressComponent}>
            <div className={`${styles.progressComponentBar} ${transition ? styles.enableTransition : ''}`} style={{width: `${value}%`}}></div>
        </div>
    );
};