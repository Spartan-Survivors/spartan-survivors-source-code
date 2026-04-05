import { cloneElement } from "preact";
import { useEffect, useState } from "preact/hooks";
import { useFocusable, FocusContext, setFocus } from '@noriginmedia/norigin-spatial-navigation';
import styles from './modalComponent.module.css';
import globalStore from "../globalStore";

const Modal = ({ id = '', handleClose = () => {}, zIndex = 5, fullscreen = false, setFocusKey = null, show, width = 0, children }) => {
  const { ref, focusKey, focusSelf } = useFocusable({
    isFocusBoundary: true,
    preferredChildFocusKey: setFocusKey,
  });
  const [navigationEnabled, setNavigationEnabled] = useState(
    globalStore.controlsType.value >= 1
  );

  const isInputActive = () => {
    const active = document.activeElement;
    return active && (active.tagName === 'INPUT' || active.tagName === 'TEXTAREA');
  };

  const updateFocus = () => {
    const isKeyboardOrGamepad = globalStore.controlsType.value >= 1;
    setNavigationEnabled(isKeyboardOrGamepad);

    if (show && isKeyboardOrGamepad) {
      if (isInputActive()) return; // Ne pas refocus si un input/textarea est actif
      if (setFocusKey != null) {
        setFocus(setFocusKey);
      } else {
        focusSelf();
      }
    } else if (show) {
      setFocus('__NO_FOCUS__'); // Clear library focus
      if (document.activeElement) {
        document.activeElement.blur(); // Clear DOM focus
      }
    }
  };

  useEffect(() => {
    updateFocus();
  }, [show, globalStore.controlsType.value, focusSelf]);

  return (
    <div id={id} className={show ? `${styles.modal} display-block` : `${styles.modal} display-none`} style={{ zIndex }}>
      {show && (
        <FocusContext.Provider value={focusKey}>
          <section ref={ref} className={`${styles.modalMain} ${fullscreen ? styles.modalMainFullscreen : ''}`} style={{ width: width > 0 ? `${width}px` : '' }}>
            {cloneElement(children, { handleClose, focusable: navigationEnabled, triggerFocusUpdate: updateFocus })}
          </section>
        </FocusContext.Provider>
      )}
    </div>
  );
};

export default Modal;