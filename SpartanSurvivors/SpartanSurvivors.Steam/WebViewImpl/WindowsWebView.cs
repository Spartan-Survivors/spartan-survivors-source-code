using BathrobeCore.Helpers;
using CefSharp;
using CefSharp.OffScreen;
using CefSharp.SchemeHandler;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpartanSurvivors.Shared;
using SpartanSurvivors.Windows.WebViewImpl;
using System;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace SpartanSurvivors.Windows.WebViewImpl
{
    public class WindowsWebView : SSWebView
    {
        private GameWindow _window;
        private ChromiumWebBrowser _browser;
        private Dispatcher _mainThreadDispatcher;

        public Texture2D WebViewTexture { get; private set; }
        private byte[] _pixelBuffer;
        private bool _needsTextureUpdate = false;
        private readonly object _bufferLock = new object();

        private int _renderWidth;
        private int _renderHeight;

        private MouseState _lastMouseState;
        private KeyboardState _lastKeyboardState;
        private GamePadState _lastGamePadState;

        private bool? _isGamepadActive = null;

        private const int BaseWidth = 1050;
        private const int BaseHeight = 608;

        public WindowsWebView()
        {
            _mainThreadDispatcher = new Dispatcher();
        }

        public void Initialize(GameWindow window, string contentPath = "Content")
        {
            _window = window;
            contentPath = System.IO.Path.Combine(contentPath, "UI");

            if (Cef.IsInitialized != true)
            {
                var settings = new CefSettings();
                settings.RegisterScheme(new CefCustomScheme
                {
                    SchemeName = "https",
                    DomainName = "windows.assets",
                    SchemeHandlerFactory = new FolderSchemeHandlerFactory(
                        rootFolder: contentPath,
                        hostName: "windows.assets",
                        defaultPage: "index.html"
                    )
                });
                Cef.Initialize(settings);
            }

            var browserSettings = new BrowserSettings
            {
                WindowlessFrameRate = 60,
                BackgroundColor = Cef.ColorSetARGB(0, 0, 0, 0)
            };

            _browser = new ChromiumWebBrowser("https://windows.assets/index.html", browserSettings);

            var webViewInterface = new WindowsWebViewInterface(this);
            _browser.JavascriptObjectRepository.Register("game", webViewInterface, options: BindingOptions.DefaultBinder);

            _browser.LoadingStateChanged += (s, e) => { if (!e.IsLoading) _isLoaded = true; };
            _browser.Paint += OnBrowserNewPaint;

            _browser.BrowserInitialized += (sender, e) =>
            {
                UpdateWebViewSize();
            };

            UpdateWebViewSize();
        }

        public override void Resize(uint width, uint height)
        {
            UpdateWebViewSize();
        }

        private void UpdateWebViewSize()
        {
            if (_window == null || _browser == null) return;

            var clientBounds = _window.ClientBounds;
            if (clientBounds.Width <= 0 || clientBounds.Height <= 0) return;

            _browser.Size = new System.Drawing.Size(clientBounds.Width, clientBounds.Height);

            if (_browser.IsBrowserInitialized)
            {
                double scaleX = (double)clientBounds.Width / BaseWidth;
                double scaleY = (double)clientBounds.Height / BaseHeight;
                double zoomFactor = Math.Min(scaleX, scaleY);

                double zoomLevel = Math.Log(zoomFactor, 1.2);
                _browser.SetZoomLevel(zoomLevel);
            }
        }

        private void OnBrowserNewPaint(object sender, OnPaintEventArgs e)
        {
            lock (_bufferLock)
            {
                _renderWidth = e.Width;
                _renderHeight = e.Height;

                int bufferSize = e.Width * e.Height * 4;
                if (_pixelBuffer == null || _pixelBuffer.Length != bufferSize)
                {
                    _pixelBuffer = new byte[bufferSize];
                }

                Marshal.Copy(e.BufferHandle, _pixelBuffer, 0, bufferSize);

                for (int i = 0; i < _pixelBuffer.Length; i += 4)
                {
                    byte b = _pixelBuffer[i];
                    _pixelBuffer[i] = _pixelBuffer[i + 2];
                    _pixelBuffer[i + 2] = b;
                }

                _needsTextureUpdate = true;
            }
        }

        public override void Update(Game game)
        {
            if (!_isLoaded || _browser == null) return;

            lock (_bufferLock)
            {
                if (_needsTextureUpdate && _pixelBuffer != null)
                {
                    if (WebViewTexture == null || WebViewTexture.Width != _renderWidth || WebViewTexture.Height != _renderHeight)
                    {
                        WebViewTexture?.Dispose();
                        WebViewTexture = new Texture2D(game.GraphicsDevice, _renderWidth, _renderHeight, false, SurfaceFormat.Color);
                    }

                    WebViewTexture.SetData(_pixelBuffer);
                    _needsTextureUpdate = false;
                }
            }

            HandleMouseInput();
            HandleKeyboardInput();
            HandleGamePadInput();

            _mainThreadDispatcher.WorkLoop();
        }

        private void UpdateInputMode(bool isGamepad)
        {
            if (_isGamepadActive != isGamepad)
            {
                _isGamepadActive = isGamepad;
                CustomEvent("isGamepad", isGamepad);
            }
        }

        private void HandleMouseInput()
        {
            var mouseState = Mouse.GetState();
            var host = _browser.GetBrowserHost();
            if (host == null) return;

            int x = mouseState.X;
            int y = mouseState.Y;

            CefEventFlags modifiers = GetKeyboardModifiers(Keyboard.GetState());
            if (mouseState.LeftButton == ButtonState.Pressed) modifiers |= CefEventFlags.LeftMouseButton;
            if (mouseState.RightButton == ButtonState.Pressed) modifiers |= CefEventFlags.RightMouseButton;
            if (mouseState.MiddleButton == ButtonState.Pressed) modifiers |= CefEventFlags.MiddleMouseButton;

            if (mouseState.X != _lastMouseState.X || mouseState.Y != _lastMouseState.Y)
            {
                host.SendMouseMoveEvent(x, y, false, modifiers);
            }

            if (mouseState.LeftButton == ButtonState.Pressed && _lastMouseState.LeftButton == ButtonState.Released)
            {
                host.SendMouseClickEvent(x, y, MouseButtonType.Left, false, 1, modifiers);
            }
            else if (mouseState.LeftButton == ButtonState.Released && _lastMouseState.LeftButton == ButtonState.Pressed)
            {
                host.SendMouseClickEvent(x, y, MouseButtonType.Left, true, 1, modifiers);
            }

            if (mouseState.RightButton == ButtonState.Pressed && _lastMouseState.RightButton == ButtonState.Released)
            {
                host.SendMouseClickEvent(x, y, MouseButtonType.Right, false, 1, modifiers);
            }
            else if (mouseState.RightButton == ButtonState.Released && _lastMouseState.RightButton == ButtonState.Pressed)
            {
                host.SendMouseClickEvent(x, y, MouseButtonType.Right, true, 1, modifiers);
            }

            if (mouseState.ScrollWheelValue != _lastMouseState.ScrollWheelValue)
            {
                int delta = mouseState.ScrollWheelValue - _lastMouseState.ScrollWheelValue;
                host.SendMouseWheelEvent(x, y, 0, delta, modifiers);
            }

            if (mouseState.X != _lastMouseState.X || mouseState.Y != _lastMouseState.Y ||
                mouseState.LeftButton != _lastMouseState.LeftButton ||
                mouseState.RightButton != _lastMouseState.RightButton ||
                mouseState.ScrollWheelValue != _lastMouseState.ScrollWheelValue)
            {
                UpdateInputMode(false);
            }

            _lastMouseState = mouseState;
        }

        private void HandleKeyboardInput()
        {
            var keyboardState = Keyboard.GetState();

            if (keyboardState.GetPressedKeys().Length > 0)
                UpdateInputMode(false);

            var host = _browser.GetBrowserHost();
            if (host == null) return;

            var modifiers = GetKeyboardModifiers(keyboardState);

            foreach (var key in keyboardState.GetPressedKeys())
            {
                if (!_lastKeyboardState.IsKeyDown(key))
                {
                    host.SendKeyEvent(new KeyEvent
                    {
                        Type = KeyEventType.KeyDown,
                        WindowsKeyCode = (int)key,
                        NativeKeyCode = (int)key,
                        Modifiers = modifiers
                    });

                    host.SendKeyEvent(new KeyEvent
                    {
                        Type = KeyEventType.Char,
                        WindowsKeyCode = (int)key,
                        NativeKeyCode = (int)key,
                        Modifiers = modifiers
                    });
                }
            }

            foreach (var key in _lastKeyboardState.GetPressedKeys())
            {
                if (!keyboardState.IsKeyDown(key))
                {
                    host.SendKeyEvent(new KeyEvent
                    {
                        Type = KeyEventType.KeyUp,
                        WindowsKeyCode = (int)key,
                        NativeKeyCode = (int)key,
                        Modifiers = modifiers
                    });
                }
            }

            _lastKeyboardState = keyboardState;
        }

        private void HandleGamePadInput()
        {
            var gamePadState = GamePad.GetState(PlayerIndex.One);
            var host = _browser.GetBrowserHost();
            if (host == null) return;

            Action<ButtonState, ButtonState, Keys> checkAndSend = (current, previous, key) =>
            {
                // Button was just pressed
                if (current == ButtonState.Pressed && previous == ButtonState.Released)
                {
                    SendKeyEvent(host, key, KeyEventType.KeyDown, CefEventFlags.None);
                    SendKeyEvent(host, key, KeyEventType.Char, CefEventFlags.None);
                }
                // Button was just released
                else if (current == ButtonState.Released && previous == ButtonState.Pressed)
                {
                    SendKeyEvent(host, key, KeyEventType.KeyUp, CefEventFlags.None);
                }
            };

            checkAndSend(gamePadState.DPad.Up, _lastGamePadState.DPad.Up, Keys.Up);
            checkAndSend(gamePadState.DPad.Down, _lastGamePadState.DPad.Down, Keys.Down);
            checkAndSend(gamePadState.DPad.Left, _lastGamePadState.DPad.Left, Keys.Left);
            checkAndSend(gamePadState.DPad.Right, _lastGamePadState.DPad.Right, Keys.Right);
            checkAndSend(gamePadState.Buttons.LeftShoulder, _lastGamePadState.Buttons.LeftShoulder, Keys.Left);
            checkAndSend(gamePadState.Buttons.RightShoulder, _lastGamePadState.Buttons.RightShoulder, Keys.Right);

            ButtonState currentThumbUp = gamePadState.ThumbSticks.Left.Y > 0.5f ? ButtonState.Pressed : ButtonState.Released;
            ButtonState lastThumbUp = _lastGamePadState.ThumbSticks.Left.Y > 0.5f ? ButtonState.Pressed : ButtonState.Released;
            checkAndSend(currentThumbUp, lastThumbUp, Keys.Up);

            ButtonState currentThumbDown = gamePadState.ThumbSticks.Left.Y < -0.5f ? ButtonState.Pressed : ButtonState.Released;
            ButtonState lastThumbDown = _lastGamePadState.ThumbSticks.Left.Y < -0.5f ? ButtonState.Pressed : ButtonState.Released;
            checkAndSend(currentThumbDown, lastThumbDown, Keys.Down);

            ButtonState currentThumbLeft = gamePadState.ThumbSticks.Left.X < -0.5f ? ButtonState.Pressed : ButtonState.Released;
            ButtonState lastThumbLeft = _lastGamePadState.ThumbSticks.Left.X < -0.5f ? ButtonState.Pressed : ButtonState.Released;
            checkAndSend(currentThumbLeft, lastThumbLeft, Keys.Left);

            ButtonState currentThumbRight = gamePadState.ThumbSticks.Left.X > 0.5f ? ButtonState.Pressed : ButtonState.Released;
            ButtonState lastThumbRight = _lastGamePadState.ThumbSticks.Left.X > 0.5f ? ButtonState.Pressed : ButtonState.Released;
            checkAndSend(currentThumbRight, lastThumbRight, Keys.Right);

            checkAndSend(gamePadState.Buttons.A, _lastGamePadState.Buttons.A, Keys.Enter);
            checkAndSend(gamePadState.Buttons.B, _lastGamePadState.Buttons.B, Keys.Escape);

            if (gamePadState.Buttons != _lastGamePadState.Buttons ||
                gamePadState.DPad != _lastGamePadState.DPad ||
                gamePadState.ThumbSticks.Left != _lastGamePadState.ThumbSticks.Left ||
                gamePadState.ThumbSticks.Right != _lastGamePadState.ThumbSticks.Right)
            {
                UpdateInputMode(true);
            }

            _lastGamePadState = gamePadState;
        }

        private void SendKeyEvent(IBrowserHost host, Keys key, KeyEventType type, CefEventFlags modifiers)
        {
            host.SendKeyEvent(new KeyEvent
            {
                Type = type,
                WindowsKeyCode = (int)key,
                NativeKeyCode = (int)key,
                Modifiers = modifiers
            });
        }

        private CefEventFlags GetKeyboardModifiers(KeyboardState state)
        {
            CefEventFlags modifiers = CefEventFlags.None;
            if (state.IsKeyDown(Keys.LeftShift) || state.IsKeyDown(Keys.RightShift)) modifiers |= CefEventFlags.ShiftDown;
            if (state.IsKeyDown(Keys.LeftControl) || state.IsKeyDown(Keys.RightControl)) modifiers |= CefEventFlags.ControlDown;
            if (state.IsKeyDown(Keys.LeftAlt) || state.IsKeyDown(Keys.RightAlt)) modifiers |= CefEventFlags.AltDown;
            return modifiers;
        }

        public override void Focus()
        {
            _mainThreadDispatcher.Invoke(() => _browser.GetBrowserHost()?.SendFocusEvent(true));
        }

        public override void CustomEvent(string name)
        {
            string jsCode = $"(function() {{ window.dispatchEvent(new CustomEvent('{name}')); }})();";
            _mainThreadDispatcher.Invoke(() => _browser.ExecuteScriptAsync(jsCode));
        }

        public override void CustomEvent(string name, object detail)
        {
            string jsCode = $"(function() {{ window.dispatchEvent(new CustomEvent('{name}', {{ detail: {JsonSerializer.Serialize(detail)} }})); }})();";
            _mainThreadDispatcher.Invoke(() => _browser.ExecuteScriptAsync(jsCode));
        }
    }
}