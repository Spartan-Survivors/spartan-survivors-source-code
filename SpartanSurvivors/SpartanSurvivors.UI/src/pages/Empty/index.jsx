import { useEffect } from 'preact/hooks';
import { setCursorVisibilityAction } from '../../helpers/api.js';

function Empty() {
    useEffect(() => {
        setCursorVisibilityAction(false);
    }, []);
    
    return (<></>);
};

export default Empty;