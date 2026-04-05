import styles from './settingsPartial.module.css';

import SettingsFormComponent from '../../settingsFormComponent';
import Button from '../../base/button.jsx';

function SettingsPartial({ handleClose = null, triggerFocusUpdate = null }) {
    const onClose = () => {
        if (handleClose)
            handleClose();
    }

    return (
        <div>
            <div className="fade-in-top">
                <h1 className="text-center text-primary mb-l">SETTINGS</h1>
                <div className={styles.settingsPartial}>
                    <SettingsFormComponent triggerFocusUpdate={triggerFocusUpdate} />
                    <div className="space-xxl"></div>

                    <Button type="button" onClick={onClose} className="block" focusKey={'BUTTON_CLOSE'}>
                        Close
                    </Button>
                </div>
            </div>
        </div>
    );
}
  
export default SettingsPartial;