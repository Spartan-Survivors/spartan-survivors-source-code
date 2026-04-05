using BathrobeCore;
using BathrobeCore.Graphics;
using BathrobeCore.Sprites;
using Catel.Collections;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpartanSurvivors.Tool.Controls.MonoGameControls;
using SpartanSurvivors.Tool.Utilities;
using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;

namespace SpartanSurvivors.Tool.Controls
{
    /// <summary>
    /// Interaction logic for SpriteViewerMono.xaml
    /// </summary>
    public partial class SpriteViewerMono : UserControl, IMonoGameViewModel
    {
        [DllImport("User32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        public SpriteViewerMono()
        {
            InitializeComponent();
            MonoGameViewport.DataContext = this;
        }

        public static DependencyProperty SpriteProperty = DependencyProperty.Register("Sprite", typeof(string), typeof(SpriteViewerMono), new FrameworkPropertyMetadata
        {
            BindsTwoWayByDefault = true,
            DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });

        public static DependencyProperty AnimProperty = DependencyProperty.Register("Anim", typeof(string), typeof(SpriteViewerMono), new FrameworkPropertyMetadata
        {
            BindsTwoWayByDefault = true,
            DefaultUpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
        });

        public static DependencyProperty HitBoxesProperty = DependencyProperty.Register("HitBoxes", typeof(HitBox[]), typeof(SpriteViewerMono), new PropertyMetadata(null));

        private bool ShowHitbox = true;

        public string Sprite
        {
            get => (string)GetValue(SpriteProperty);
            set => SetValue(SpriteProperty, value);
        }

        public string Anim
        {
            get => (string)GetValue(AnimProperty);
            set => SetValue(AnimProperty, value);
        }

        public HitBox[] HitBoxes
        {
            get => (HitBox[])GetValue(HitBoxesProperty);
            set => SetValue(HitBoxesProperty, value);
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == SpriteProperty || e.Property == AnimProperty)
            {
                LoadAnimatedSprite(Sprite);
            }
        }

        // IMonoGameViewModel
        public IGraphicsDeviceService GraphicsDeviceService { get; set; }
        protected GraphicsDevice GraphicsDevice => GraphicsDeviceService?.GraphicsDevice;
        protected MonoGameServiceProvider Services { get; private set; }

        private SpriteBatch _spriteBatch;
        private IResourceManager _resourceManager;

        private PrimitiveBatch _primitiveBatch;
        private AnimatedSprite _animatedSprite;
        private Vector2 _position;

        private OrthographicCamera _camera;
        private Vector2 _cameraPosition;

        private void LoadAnimatedSprite(string filePath)
        {
            if (_resourceManager != null)
            {
                var fullPath = Path.GetFullPath(@"..\..\Assets\Content\" + filePath);
                _animatedSprite = _resourceManager.LoadAnimatedSprite(null, GraphicsDevice, fullPath, Anim, false);
                _animatedSprite.Play(Anim).IsLooping = true;
            }
        }

        public void Initialize()
        {
            Services = new MonoGameServiceProvider();
            Services.AddService(GraphicsDeviceService);
        }

        public void LoadContent()
        {
            _resourceManager = new IResourceManager();
            _resourceManager.Initialize(GraphicsDevice);

            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Init camera
            _camera = new OrthographicCamera(GraphicsDevice);
            _cameraPosition = GraphicsDevice.Viewport.Bounds.Center.ToVector2();

            // For hitbox
            _primitiveBatch = new PrimitiveBatch(GraphicsDevice);

            // Load the sprite
            LoadAnimatedSprite(Sprite);
            _position = GraphicsDevice.Viewport.Bounds.Center.ToVector2();
        }

        public void UnloadContent()
        {
            _animatedSprite = null;
            _resourceManager = null;
        }

        public void Update(GameTime gameTime)
        {
            _animatedSprite?.Update(gameTime.GetElapsedSeconds());
        }

        public void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _camera.LookAt(_cameraPosition);

            _spriteBatch.Begin(SpriteSortMode.Immediate, BlendState.NonPremultiplied, samplerState: SamplerState.PointClamp, transformMatrix: _camera.GetViewMatrix());

            // Render sprite
            _animatedSprite?.Draw(_spriteBatch, _position, 0, Vector2.One);

            // Render hitbox
            if (ShowHitbox)
            {
                var proj = _camera.GetProjectionMatrix();
                var view = _camera.GetViewMatrix();
                var world = _camera.GetInverseViewMatrix();
                _primitiveBatch.Begin(ref proj, ref view, ref world, null, null, null, null, 1.0f);

                HitBoxes.ForEach(hitbox =>
                {
                    var aabb = HitBox.ConvertRectangleToAABB(_position, hitbox.Width, hitbox.Height);
                    HitBox.DrawAABB(_primitiveBatch, ref aabb, hitbox.Color);
                });

                _primitiveBatch.End();
            }

            _spriteBatch.End();
        }

        private void CenterCursor()
        {
            var viewportCenter = GraphicsDevice.Viewport.Bounds.Center.ToVector2();

            // Reset cursor position
            System.Windows.Point screenPosition = MonoGameViewport.PointToScreen(new System.Windows.Point(0, 0));
            var dpi = System.Windows.Media.VisualTreeHelper.GetDpi(this);

            screenPosition.X += (viewportCenter.X * dpi.DpiScaleX);
            screenPosition.Y += (viewportCenter.Y * dpi.DpiScaleX);

            SetCursorPos((int)screenPosition.X, (int)screenPosition.Y);
        }

        public void OnActivated(object sender, EventArgs args) { }
        public void OnDeactivated(object sender, EventArgs args) { }
        public void OnExiting(object sender, EventArgs args) { }
        void IMonoGameViewModel.SizeChanged(object sender, SizeChangedEventArgs args) { }
        public void OnSizeChanged(int width, int height) { }
        public void OnMouseDown(MouseStateArgs mouseState) { }
        public void OnMouseMove(MouseStateArgs mouseState)
        {
            if (mouseState.LeftButton == ButtonState.Pressed)
            {
                // If Arrow, it is the first time the left button is pressed
                if (Cursor == Cursors.Arrow)
                    CenterCursor();

                Cursor = Cursors.None;
                var viewportCenter = GraphicsDevice.Viewport.Bounds.Center.ToVector2();

                // Get the screen dimensions
                var screenWidth = GraphicsDevice.Viewport.Width;
                var screenHeight = GraphicsDevice.Viewport.Height;

                // Normalize the mouse position
                var normalizedMousePosition = new Vector2(
                    (float)mouseState.Position.X / screenWidth,
                    (float)mouseState.Position.Y / screenHeight
                );

                // Normalize the viewport center
                var normalizedViewportCenter = new Vector2(
                    (float)viewportCenter.X / screenWidth,
                    (float)viewportCenter.Y / screenHeight
                );

                // Calculate the movement based on normalized positions
                _cameraPosition += (normalizedMousePosition - normalizedViewportCenter) * 100.0f;

                CenterCursor();
            }
            else if (Cursor != Cursors.Arrow)
                Cursor = Cursors.Arrow;

        }

        public void OnMouseUp(MouseStateArgs mouseState) { }
        public void OnDrop(DragStateArgs dragState) { }

        public void OnMouseWheel(MouseStateArgs args, int delta)
        {
            if (delta > 0)
                _camera.ZoomIn(0.1f);
            else if (delta < 0 && _camera.Zoom >= 0.1f)
                _camera.ZoomOut(0.1f);
        }

        public void Dispose() { }

        private void OnCenterCamera_Button_Click(object sender, RoutedEventArgs e)
        {
            _cameraPosition = GraphicsDevice.Viewport.Bounds.Center.ToVector2();
        }

        private void OnResetZoom_Button_Click(object sender, RoutedEventArgs e)
        {
            _camera.Zoom = 1;
        }

        private void OnToggleHitbox_Button_Click(object sender, RoutedEventArgs e)
        {
            ShowHitbox = !ShowHitbox;
        }
    }
}
