using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared.Helpers;
using System;
using System.Security.Cryptography;

#if TOOLKIT || RELEASE && !(ANDROID || IOS)
using System.Windows.Forms;
#endif

namespace SpartanSurvivors.Shared
{
    public abstract class GameBase : Game
    {
        protected RenderTarget2D _renderTarget;

        protected GraphicsDeviceManager GraphicsDeviceManager { get; private set; }

        protected SSWebView _webView = null;

        public int Width { get; private set; }
        public int Height { get; private set; }
        private Rectangle _postDrawDestination;

        protected GameBase()
        {
#if RELEASE
            (System.Windows.Forms.Form.FromHandle(Window.Handle) as System.Windows.Forms.Form).Controls.Add(
            new System.Windows.Forms.Panel
            {
                Name = "PurpleBlocker",
                BackColor = System.Drawing.Color.Black,
                Dock = System.Windows.Forms.DockStyle.Fill
            });
#endif
        }

        public void GameBaseInit()
        {
            Width = Config.VIRTUAL_WIDTH;
            Height = Config.VIRTUAL_HEIGHT;

#if ANDROID || IOS
            GraphicsDeviceManager = new GraphicsDeviceManager(this)
            {
                PreferredBackBufferWidth = Width,
                PreferredBackBufferHeight = Height,
                SupportedOrientations = DisplayOrientation.Portrait,
            };
            Window.ClientSizeChanged += Window_ClientSizeChanged;
            GraphicsDeviceManager.IsFullScreen = true;
#else
#if TOOLKIT
            GraphicsDeviceManager = new GraphicsDeviceManager(this)
            {
                GraphicsProfile = GraphicsProfile.HiDef,
                HardwareModeSwitch = false,
                PreferredBackBufferWidth = 1280,
                PreferredBackBufferHeight = 720,
            };
#else

#if WINDOWS_UAP
            if (Global.IsXbox)
                GraphicsDeviceManager = new GraphicsDeviceManager(this)
                {
                    PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width,
                    PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height,
                };
            else
                GraphicsDeviceManager = new GraphicsDeviceManager(this)
                {
                    PreferredBackBufferWidth = 1080,
                    PreferredBackBufferHeight = 720,
                };

            GraphicsDeviceManager.IsFullScreen = true;
#else
            GraphicsDeviceManager = new GraphicsDeviceManager(this)
            {
                GraphicsProfile = GraphicsProfile.HiDef,
                HardwareModeSwitch = false,
                PreferredBackBufferWidth = 1080,
                PreferredBackBufferHeight = 720,
            };
#endif
#endif
#endif
            Window.Title = "Spartan Survivors";
            Content.RootDirectory = "Content";

            Window.AllowUserResizing = true;
            Window.ClientSizeChanged += Window_ClientSizeChanged;
        }

        public void GenerateRenderTarget()
        {
            if (GraphicsDevice == null)
                return;

#if TOOLKIT_GAME
            if (Global.RenderInMobile)
            {
                var virtualWidth = Config.REAL_VIRTUAL_WIDTH;
                var virtualHeight = Config.REAL_VIRTUAL_HEIGHT;

                _renderTarget = new RenderTarget2D(GraphicsDevice, virtualWidth, virtualHeight, false,
                    SurfaceFormat.Color, DepthFormat.Depth24Stencil8, GraphicsDevice.PresentationParameters.MultiSampleCount, RenderTargetUsage.DiscardContents);
            }
            else
            {
#endif

            var virtualWidth = Config.VIRTUAL_WIDTH;
            var virtualHeight = Config.VIRTUAL_HEIGHT;

            float outputAspect = Window.ClientBounds.Width / (float)Window.ClientBounds.Height;
            float preferredAspect = virtualWidth / (float)virtualHeight;

            int newWidth, newHeight;

            if (outputAspect <= preferredAspect)
            {
                // output is taller than it is wider
                newWidth = (int)((float)Window.ClientBounds.Width * ((float)virtualHeight / (float)Window.ClientBounds.Height));
                newHeight = virtualHeight;
            }
            else
            {
                // output is wider than it is tall
                newWidth = virtualWidth;
                newHeight = (int)(Window.ClientBounds.Height * ((float)virtualWidth / (float)Window.ClientBounds.Width));
            }

            Config.MOUSE_SCALING_X = newWidth / (float)Window.ClientBounds.Width;
            Config.MOUSE_SCALING_Y = newHeight / (float)Window.ClientBounds.Height;

            // Dispose the old render target
            if (_renderTarget != null)
            {
                _renderTarget.Dispose();
                _renderTarget = null;
            }

            Config.REAL_VIRTUAL_WIDTH = newWidth;
            Config.REAL_VIRTUAL_HEIGHT = newHeight;

            _renderTarget = new RenderTarget2D(GraphicsDevice, Config.REAL_VIRTUAL_WIDTH, Config.REAL_VIRTUAL_HEIGHT, false,
                SurfaceFormat.Color, DepthFormat.Depth24Stencil8, GraphicsDevice.PresentationParameters.MultiSampleCount, RenderTargetUsage.DiscardContents);

#if TOOLKIT_GAME
            }
#endif
            Global.ScreenSize = new Vector2(Window.ClientBounds.Width, Window.ClientBounds.Height);
            _webView?.Resize((uint)Window.ClientBounds.Width, (uint)Window.ClientBounds.Height);

#if WINDOWS_UAP
            if (Global.IsXbox)
                _postDrawDestination = new Rectangle(0, 0, GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width, GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height);
            else
                _postDrawDestination = new Rectangle(0, 0, Window.ClientBounds.Width, Window.ClientBounds.Height);
#else
            _postDrawDestination = new Rectangle(0, 0, Window.ClientBounds.Width, Window.ClientBounds.Height);
#endif
        }

        private void Window_ClientSizeChanged(object sender, EventArgs e)
        {
            if (Window.ClientBounds.Width > 0 && Window.ClientBounds.Height > 0)
            {
                GenerateRenderTarget();
            }
        }

        protected override void Initialize()
        {
#if ANDROID || IOS
            // Remove TSA (TitleSafeArea) for Android
            GraphicsDeviceManager.PreferredBackBufferWidth = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width;
            GraphicsDeviceManager.PreferredBackBufferHeight = GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height;

            GraphicsDeviceManager.ApplyChanges();
#endif

#if TOOLKIT || RELEASE && !(ANDROID || IOS)
            Form winForm = Control.FromHandle(Window.Handle) as Form;
            if (!SettingsManager.GetInstance().GetSettings().Fullscreen)
                winForm.WindowState = FormWindowState.Maximized;
            winForm.BackColor = System.Drawing.Color.Black;
#endif

            base.Initialize();

            // Do it after the base.Initialize, we need the correct ClientBounds
            GenerateRenderTarget();
        }

        public void PreDraw()
        {
            GraphicsDevice.SetRenderTarget(_renderTarget);
            GraphicsDevice.Clear(Color.Black);

            GraphicsDevice.BlendState = BlendState.AlphaBlend;
            GraphicsDevice.SamplerStates[0] = SamplerState.PointClamp;
            GraphicsDevice.RasterizerState = RasterizerState.CullCounterClockwise;
        }

        public void PostDraw(SpriteBatch spriteBatch)
        {
#if TOOLKIT_GAME
            if (Global.RenderInMobile)
            {
                var virtualWidth = Config.VIRTUAL_WIDTH;
                var virtualHeight = Config.VIRTUAL_HEIGHT;

                // Draw render target
                float outputAspect = Window.ClientBounds.Width / (float)Window.ClientBounds.Height;
                float preferredAspect = virtualWidth / (float)virtualHeight;

                if (outputAspect <= preferredAspect)
                {
                    // Output is taller than it is wider, bars on top/bottom
                    int presentHeight = (int)((Window.ClientBounds.Width / preferredAspect) + 0.5f);
                    int barHeight = (Window.ClientBounds.Height - presentHeight) / 2;

                    _postDrawDestination = new Rectangle(0, barHeight, Window.ClientBounds.Width, presentHeight);
                }
                else
                {
                    // Output is wider than it is tall, bars left/right
                    int presentWidth = (int)((Window.ClientBounds.Height * preferredAspect) + 0.5f);
                    int barWidth = (Window.ClientBounds.Width - presentWidth) / 2;

                    _postDrawDestination = new Rectangle(barWidth, 0, presentWidth, Window.ClientBounds.Height);
                }

                // Mouse scaling
                Config.MOUSE_DISTANCE_X = _postDrawDestination.X;
                Config.MOUSE_DISTANCE_Y = _postDrawDestination.Y;

                Config.MOUSE_SCALING_X = (float)448 / _postDrawDestination.Width;
                Config.MOUSE_SCALING_Y = (float)795 / _postDrawDestination.Height;
            }
            else
            {
#if WINDOWS_UAP
            if (Global.IsXbox)
                _postDrawDestination = new Rectangle(0, 0, GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Width, GraphicsAdapter.DefaultAdapter.CurrentDisplayMode.Height);
            else
                _postDrawDestination = new Rectangle(0, 0, Window.ClientBounds.Width, Window.ClientBounds.Height);
#else
                _postDrawDestination = new Rectangle(0, 0, Window.ClientBounds.Width, Window.ClientBounds.Height);
#endif

            }
#else
            _postDrawDestination = new Rectangle(0, 0, Window.ClientBounds.Width, Window.ClientBounds.Height);
#endif

            // Graphics
            GraphicsDevice.SetRenderTarget(null);

            // Clear to get black bars
            GraphicsDevice.Clear(ClearOptions.Target, Color.Black, 1.0f, 0);

            // Draw a quad to get the draw buffer to the back buffer
            spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.Opaque, samplerState: SamplerState.PointClamp);
            spriteBatch.Draw(_renderTarget, _postDrawDestination, Color.White);
            spriteBatch.End();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _renderTarget != null)
            {
                _renderTarget.Dispose();
                _renderTarget = null;
            }
            base.Dispose(disposing);
        }

        public GraphicsDeviceManager GetGraphicsDeviceManager()
        {
            return GraphicsDeviceManager;
        }

        public SSWebView GetWebView()
        {
            return _webView;
        }
    }
}
