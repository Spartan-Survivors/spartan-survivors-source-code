import styles from "./index.module.css"

function Loading() {
    return (
        <div className={styles.loading}>
            <div className={styles.content}>
                <div className={styles.loader}></div>
                <h2>LOADING...</h2>
            </div>
        </div>
    );
}
  
export default Loading;