import { useFocusable } from '@noriginmedia/norigin-spatial-navigation';
import { playSoundAction } from "../../helpers/api.js";

const Radio = ({ onClick, children, focusKey = null, ...rest }) => {
    const { ref } = useFocusable({
        focusKey: focusKey,
        onEnterPress: () => {
            ref.current.click();
            playSoundAction('Click');
        },
    });

    return (
        <input type="radio" ref={ref} {...rest} />
    );
};

export default Radio;
