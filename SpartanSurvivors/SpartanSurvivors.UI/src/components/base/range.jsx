import { useFocusable } from '@noriginmedia/norigin-spatial-navigation';

const Range = ({ onChange, focusKey = null, ...rest }) => {
    const { ref } = useFocusable({
        focusKey: focusKey,
        onArrowPress: (direction) => {
            switch (direction)
            {
                case 'left':
                    ref.current.stepDown();
                    onChange(ref.current.value);
                    return false;
                case 'right':
                    ref.current.stepUp();
                    onChange(ref.current.value);
                    return false;
                default:
                    return true;
            }
        }
    });

    return (
        <input type="range" onChange={(e) => onChange(e.target.value)}  ref={ref} {...rest} />
    );
};

export default Range;
