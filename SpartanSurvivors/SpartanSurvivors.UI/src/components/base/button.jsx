import { useEffect } from "preact/hooks";
import { useFocusable } from '@noriginmedia/norigin-spatial-navigation';
import { playSoundAction } from "../../helpers/api.js";

const Button = ({ type = 'button', onClick, blur = false, children, focusKey = null, focusable = true, onFocusChange = null, ...rest }) => {
    const { ref, focused } = useFocusable({
        focusKey: focusKey,
        focusable: focusable,
        onEnterPress: () => onClickDefault(),
    });

    const onClickDefault = () => {
        if (blur) {
            ref.current.blur();
        }
        playSoundAction('Click');
        onClick();
    };

    useEffect(() => {
        if (onFocusChange) {
            onFocusChange(focused);
        }
    }, [focused]);

    return (
        <button type={type} onClick={onClickDefault} ref={ref} {...rest}>
            {children}
        </button>
    );
};

export default Button;
