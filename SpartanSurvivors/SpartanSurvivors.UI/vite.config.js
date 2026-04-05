import { defineConfig } from 'vite';
import legacy from '@vitejs/plugin-legacy';
import preact from '@preact/preset-vite';

// https://vitejs.dev/config/
export default defineConfig({
	plugins: [
		preact(),
		legacy({
			targets: [
				'>0.2%',
				'not dead',
				'Android > 9',
				'iOS >= 13.2',
				'not op_mini all',
				'not firefox esr'
			],
		}),
	],
	build: {
		rollupOptions: {
		  	output: {
				entryFileNames: `assets/[name].js`,
				chunkFileNames: `assets/[name].js`,
				assetFileNames: `assets/[name].[ext]`
		  	}
		}
	},
	base: './',
});
