import { createPortal } from 'preact/compat';
import styles from './pausePartial.module.css';

import SettingsFormComponent from '../../settingsFormComponent';
import Button from '../../base/button.jsx';

import { 
    loadSceneAction,
    resumeAction,
    exitAction,
} from "../../../helpers/api";

function PausePartial({ isVisible = false, handleClose = null, triggerFocusUpdate = null }) {
    const onClose = () => {
        if (handleClose)
            handleClose();
        resumeAction();
    }

    const onExit = () => {
        exitAction();
        loadSceneAction('Levels');
    }

    return (
        <div>
            {isVisible && createPortal(
                <>
                    <div className={`slide-in-top ${styles.topBar}`}></div>
                    <div className={`slide-in-bottom ${styles.bottomBar}`}></div>
                </>, document.body
            )}
            
            <div className="fade-in-top">
                <h1 className="text-center text-primary mb-l">PAUSE</h1>
                <div className={styles.pausePartial}>
                    <SettingsFormComponent triggerFocusUpdate={triggerFocusUpdate} />
                    <div className="space-xxl"></div>

                    <Button onClick={onClose} className="block mx-auto mb-m" focusKey={'BUTTON_FIRST'}>Continue</Button>
                    <Button onClick={onExit} className="block secondary mx-auto">Quit</Button>
                </div>
            </div>
        </div>
    );
}
  
export default PausePartial;