import { render } from 'preact';
import { effect } from "@preact/signals";
import Router, { route } from 'preact-router';
import { createHashHistory } from 'history';
import { useEffect, useRef } from 'preact/hooks';
import { init } from '@noriginmedia/norigin-spatial-navigation';

import Empty from './pages/Empty/index.jsx';
import MainMenu from './pages/MainMenu/index.jsx';
import Credits from './pages/Credits/index.jsx';
import CustomGame from './pages/CustomGame/index.jsx';
import Levels from './pages/Levels/index.jsx';
import Characters from './pages/Characters/index.jsx';
import Difficulties from './pages/Difficulties/index.jsx';
import Career from './pages/Career/index.jsx';
import Upgrades from './pages/Upgrades/index.jsx';
import Loading from './pages/Loading/index.jsx';
import HUD from './pages/HUD/index.jsx';

import './style.css';
import globalStore from './globalStore.js';
import { applyGlobalCursor } from './helpers/utils.js';

if (window.CefSharp) {
    (async () => {
        try {
            await window.CefSharp.BindObjectAsync("game");
            console.log("CefSharp Game object bound successfully!");
        } catch (e) {
            console.error("Failed to bind CefSharp object", e);
        }
    })();
}

init({
	debug: false,
	visualDebug: false,
	shouldFocusDOMNode: true,
});

document.addEventListener('mousedown', function(event) {
	globalStore.controlsType.value = 0;
});
document.addEventListener('keydown', function(event) {
	if (globalStore.internalType.value == 0 || globalStore.internalType.value == 2)
		globalStore.controlsType.value = 2;
	else if (globalStore.internalType.value == 1)
		globalStore.controlsType.value = 1;
});
document.addEventListener('mousemove', function(event) {
	globalStore.controlsType.value = 0;
});

export function App() {
	const currentRoute = useRef('/');

	useEffect(() => {
		const updateCursor = () => {
			if (globalStore.controlsType.value === 1 && currentRoute.current === '/hud') { 
				document.body.classList.add('hide-cursor');
			} else if (globalStore.controlsType.value > 0 && currentRoute.current !== '/hud') {
				document.body.classList.add('hide-cursor');
			} else {
				document.body.classList.remove('hide-cursor');
			}
		};

		// Initial update
		updateCursor();

		// Subscribe to controlsType changes
		globalStore.controlsType.subscribe(updateCursor)

		// Listen for gamepad connection and disconnection events
		const handleIsGamepad = (e) => {
            if (e.detail) {
                globalStore.controlsType.value = 1; 
				globalStore.internalType.value = 1;
            } else if (globalStore.controlsType.value === 1) {
                globalStore.controlsType.value = 2;
				globalStore.internalType.value = 2;
            }
            
            updateCursor();
        };
        window.addEventListener('isGamepad', handleIsGamepad, false);

		// Handle MonoGame events
		const handleInit = (e) => {
			globalStore.customCursor.value = e.detail.customCursor ?? '';
			globalStore.isCustomCursorEnabled.value = e.detail.isCustomCursorEnabled ?? true;
			globalStore.customGame.value = e.detail.customGame ?? false;
			globalStore.currentLevel.value = e.detail.currentLevel ?? 0;
			globalStore.levelCount.value = e.detail.levelCount ?? 1;
			globalStore.isDesktop.value = e.detail.isDesktop ?? false;

			const inputVal = e.detail.inputType;
			if (inputVal === 2)
				globalStore.controlsType.value = 0;
			else
				globalStore.controlsType.value = 1;
		};

		const handleGoTo = (e) => {
			const targetRoute = e.detail.targetRoute;
			route(targetRoute);
		};

		window.addEventListener('init', handleInit);
		window.addEventListener('goTo', handleGoTo);

		return () => {
			// Clean up the event listener when the component is unmounted
			window.removeEventListener('isGamepad', handleIsGamepad);
			window.removeEventListener('init', handleGoTo);
			window.removeEventListener('goTo', handleGoTo);
		};
	}, []);

	effect(() => {
		const cursor = globalStore.customCursor.value;
		applyGlobalCursor(cursor);
	});

	return (
		<Router history={createHashHistory()} onChange={e => currentRoute.current = e.url}>
			<Empty path="/" />
			<MainMenu path="/menu" />
			<Credits path="/credits" />
			<CustomGame path="/customGame" />
			<Levels path="/levels" />
			<Characters path="/characters" />
			<Difficulties path="/difficulties" />
			<Career path="/career" />
			<Upgrades path="/upgrades" />
			<Loading path="/loading" />
			<HUD path="/hud" />
			<Empty default />
		</Router>
	);
}

// <UI path="/ui" />
render(<App />, document.getElementById('app'));
