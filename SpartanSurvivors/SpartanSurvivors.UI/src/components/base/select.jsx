import { useRef, useEffect } from "preact/hooks";
import { useFocusable } from '@noriginmedia/norigin-spatial-navigation';
import Button from "./button";

const Select = ({ onFocusChange = null, defaultValue = null, options, customClass = null, loop = true, focusKey = null, focusable = true, onChange, valueBased = false, ...rest }) => {
    const { ref, focused } = useFocusable({
        focusKey: focusKey,
        focusable: focusable,
        onArrowPress: (direction) => {
            switch (direction)
            {
                case 'left':
                    actionDown();
                    return false;
                case 'right':
                    actionUp();
                    return false;
                default:
                    return true;
            }
        }
    });

    const getInitialIndex = () => {
        if (valueBased) {
            const idx = options.findIndex(opt => opt.value === defaultValue);
            return idx >= 0 ? idx : 0;
        }
        return defaultValue;
    };

    const selectedIndex = useRef(getInitialIndex());

    const actionDown = () => {
        let newIndex = selectedIndex.current - 1;
        if (loop) {
            newIndex = (newIndex + options.length) % options.length;
        } else if (newIndex < 0) {
            newIndex = 0;
        }

        selectedIndex.current = newIndex;
        if (onChange) {
            const selected = options[newIndex];
            onChange(valueBased ? selected.value : newIndex);
        }
    };

    const actionUp = () => {
        let newIndex = selectedIndex.current + 1;
        if (loop) {
            newIndex = newIndex % options.length;
        } else if (newIndex >= options.length) {
            newIndex = options.length - 1;
        }

        selectedIndex.current = newIndex;
        if (onChange) {
            const selected = options[newIndex];
            onChange(valueBased ? selected.value : newIndex);
        }
    };

    useEffect(() => {
        if (onFocusChange) {
            onFocusChange(focused);
        }
    }, [focused]);

    return (
        <div className={`select ${focused && 'focused'} ${customClass}`} tabindex={1} ref={ref}>
            <Button className={`rounded secondary`} focusable={false} tabindex={-1} onClick={actionDown}>
                <img alt="Previous" src="./icons/chevron-left.svg" />
            </Button>
            <div className="select-content">
                <div className="select-content-text">{ options[selectedIndex.current].name }</div>
                <div className="select-content-indicators">
                    {options.map((x, index) => <div className={`select-content-indicator ${index === selectedIndex.current && 'active'}`}></div>)}
                </div>
            </div>
            <Button className={`rounded secondary`} focusable={false} onClick={actionUp}>
                <img alt="Next" src="./icons/chevron-right.svg" />
            </Button>
        </div>
    );
};

export default Select;