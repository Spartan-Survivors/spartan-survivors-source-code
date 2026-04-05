import { useEffect, useState, useRef } from 'preact/hooks';
import styles from './joystickComponent.module.css';
import { movePlayer } from '../helpers/api';

function Joystick() {
    const canvasRef = useRef(null);
    const [visibilityContent, setVisibilityContent] = useState('none');
    const [leftContent, setLeftContent] = useState('50%');
    const [topContent, setTopContent] = useState('initial');
    const [bottomContent, setBottomContent] = useState(0);
    const [transformContent, setTransformContent] = useState('translateX(-50%)');

    useEffect(() => {
        const canvas = canvasRef.current;
        const ctx = canvas.getContext('2d');

        let coord = { x: 0, y: 0 };
        let paint = false;
        var width, height, radius, x_orig, y_orig;
        var x_relative, y_relative, speed;

        function resize() {
            width = 200;
            radius = 20;
            height = 200;
            ctx.canvas.width = width;
            ctx.canvas.height = height;
            background();
            joystick(width / 2, height / 2);
        }
        
        function background() {
            x_orig = width / 2;
            y_orig = height / 2;
        
            ctx.beginPath();
            ctx.arc(x_orig, y_orig, radius + 15, 0, Math.PI * 2, true);
            ctx.fillStyle = 'transparent';
            ctx.fill();
            ctx.strokeStyle = '#2695FEB2';
            ctx.lineWidth = 4;
            ctx.stroke();
        }
        
        function joystick(width, height) {
            ctx.beginPath();
            ctx.arc(width, height, radius, 0, Math.PI * 2, true);
            ctx.fillStyle = '#2695FEB2';
            ctx.fill();
            ctx.strokeStyle = 'transparent';
            ctx.lineWidth = 8;
            ctx.stroke();
        }
        
        function getPosition(event) {
            var mouse_x = event.touches[0].clientX;
            var mouse_y = event.touches[0].clientY;
            coord.x = mouse_x - canvas.offsetLeft;
            coord.y = mouse_y - canvas.offsetTop;
        }
        
        function is_it_in_the_circle() {
            var current_radius = Math.sqrt(Math.pow(coord.x - x_orig, 2) + Math.pow(coord.y - y_orig, 2));
            if (radius >= current_radius) return true
            else return false
        }
        
        function startDrawing(event) {
            const mouse_x = event.touches[0].clientX;
            const mouse_y = event.touches[0].clientY;
        
            const x_target = window.innerWidth - 100; // Adjust as needed
            const y_target = window.innerHeight - 150;

            if ((mouse_x >= x_target && mouse_x <= x_target + 150 &&
                mouse_y >= y_target && mouse_y <= y_target + 100)
                || !document.getElementById('pause-modal').classList.contains('display-none')
                || !document.getElementById('level-up-modal').classList.contains('display-none')
                || !document.getElementById('game-over-modal').classList.contains('display-none')
                || !document.getElementById('victory-modal').classList.contains('display-none'))
                return;
        
            setVisibilityContent('initial');
            paint = true;
            getPosition(event);
        
            // Move canvas at first touch position
            setLeftContent((event.touches[0].clientX) - (width / 2) + 'px');
            setTopContent((event.touches[0].clientY) - (height / 2) + 'px');
            setTransformContent('none');
        
            if (is_it_in_the_circle()) {
                ctx.clearRect(0, 0, canvas.width, canvas.height);
                background();
                joystick(coord.x, coord.y);
                Draw();
            }
        }
        
        function stopDrawing() {
            // Reset canvas position
            setVisibilityContent('none');
            setLeftContent('50%');
            setTopContent('initial');
            setBottomContent(0);
            setTransformContent('translateX(-50%)');
        
            paint = false;
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            background();
            joystick(width / 2, height / 2);
        
            x_relative = 0;
            y_relative = 0;
            speed = 0;
            movePlayer(0, 0, 0);
        }
        
        function Draw(event) {
        
            if (paint) {
                ctx.clearRect(0, 0, canvas.width, canvas.height);
                background();
        
                var x, y;
                var angle = Math.atan2((coord.y - y_orig), (coord.x - x_orig));
        
                if (is_it_in_the_circle()) {
                    joystick(coord.x, coord.y);
                    x = coord.x;
                    y = coord.y;
                }
                else {
                    x = radius * Math.cos(angle) + x_orig;
                    y = radius * Math.sin(angle) + y_orig;
                    joystick(x, y);
                }
            
                getPosition(event);
        
                speed =  Math.round(100 * Math.sqrt(Math.pow(x - x_orig, 2) + Math.pow(y - y_orig, 2)) / radius);
        
                x_relative = Math.round(x - x_orig);
                y_relative = Math.round(y - y_orig);
        
                movePlayer(x_relative, y_relative, speed);
            }
        }

        resize(); 

        document.addEventListener('touchstart', startDrawing);
        document.addEventListener('touchend', stopDrawing);
        document.addEventListener('touchcancel', stopDrawing);
        document.addEventListener('touchmove', Draw);
        window.addEventListener('resize', resize);
        
        return () => {
            // Clean up the event listener when the component is unmounted
            document.removeEventListener('touchstart', startDrawing);
            document.removeEventListener('touchend', stopDrawing);
            document.removeEventListener('touchcancel', stopDrawing);
            document.removeEventListener('touchmove', Draw);
            window.removeEventListener('resize', resize);
        };
      }, [])

    return <canvas ref={canvasRef} className={styles.joystick} style={{
        left: leftContent,
        top: topContent,
        bottom: bottomContent,
        transform: transformContent,
        display: visibilityContent,
    }} />
}


export default Joystick;