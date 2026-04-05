using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.Sprites;
using BathrobeCore.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpartanSurvivors.Shared;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Components.WeaponData;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;
using SpartanSurvivors.Shared.Systems;
using SpartanSurvivors.Shared.Systems.Renderers;
using SpartanSurvivors.Tool.Controls.MonoGameControls;
using SpartanSurvivors.Tool.Models;
using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SpartanSurvivors.Tool.Views.Weapons
{
    /// <summary>
    /// Interaction logic for WeaponSimulationMono.xaml
    /// </summary>
    public partial class WeaponSimulationMono : UserControl, IMonoGameViewModel
    {
        [DllImport("User32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        public WeaponSimulationMono()
        {
            InitializeComponent();
            MonoGameViewport.DataContext = this;
        }

        public static DependencyProperty WeaponProperty = DependencyProperty.Register("Weapon", typeof(Models.Weapon), typeof(WeaponSimulationMono), new PropertyMetadata(null));

        public Models.Weapon Weapon
        {
            get => (Models.Weapon)GetValue(WeaponProperty);
            set => SetValue(WeaponProperty, value);
        }

        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == WeaponProperty)
            {
                UpdateWeapon();
            }
        }

        public void UpdateWeapon()
        {
            if (_player != null)
            {
                Weapon.UpdateData();
                var weaponManager = _player.Get<WeaponComponentManager>();
                weaponManager.Clear();

                Shared.Structs.Weapon weapon = new Shared.Structs.Weapon();
                weapon.Type = Weapon.Type;
                weapon.Damage = Weapon.Damage;
                weapon.DamageOnCollision = Weapon.DamageOnCollision;
                weapon.IndependentSpriteLifespan = Weapon.IndependentSpriteLifespan;
                weapon.DelayBetweenBurst = Weapon.DelayBetweenBurst;
                weapon.DelayBetweenProjectiles = Weapon.DelayBetweenProjectiles;
                weapon.Description = Weapon.Description;
                weapon.EffectSprite = Weapon.EffectSprite;
                weapon.ExplosionSprite = Weapon.ExplosionSprite;
                weapon.Explosion = Weapon.Explosion;
                weapon.ExplosionSound = Weapon.ExplosionSound;
                weapon.ExplosionHitboxX = Weapon.ExplosionHitboxX;
                weapon.ExplosionHitboxY = Weapon.ExplosionHitboxY;
                weapon.ExplosionSound = Weapon.ExplosionSound;
                weapon.ExplosionSprite = Weapon.ExplosionSprite;
                weapon.HitboxX = Weapon.HitboxX;
                weapon.HitboxY = Weapon.HitboxY;
                weapon.IsHitSpriteDisable = Weapon.IsHitSpriteDisable;
                weapon.IsOnTopOfEverything = Weapon.IsOnTopOfEverything;
                weapon.Knockback = Weapon.Knockback;
                weapon.Lifespan = Weapon.Lifespan;
                weapon.Name = Weapon.Name;
                weapon.NumberOfBurst = Weapon.NumberOfBurst;
                weapon.NumberOfProjectile = Weapon.NumberOfProjectile;
                weapon.OffsetX = Weapon.OffsetX;
                weapon.OffsetY = Weapon.OffsetY;
                weapon.OrientedFromEntityDirection = Weapon.OrientedFromEntityDirection;
                weapon.Pierce = Weapon.Pierce;
                weapon.AreaFollowEntityPosition = Weapon.AreaFollowEntityPosition;
                weapon.HideExplosionCrater = Weapon.HideExplosionCrater;

                if (Weapon.ProjectileBehaviorType == (int)WeaponProjectileBehavior.RandomOpponent || Weapon.ProjectileBehaviorType == (int)WeaponProjectileBehavior.Closest)
                    weapon.ProjectileBehaviorType = (int)WeaponProjectileBehavior.StraightLine;
                else
                    weapon.ProjectileBehaviorType = Weapon.ProjectileBehaviorType;

                weapon.ProjectileCurveAngleX = Weapon.ProjectileCurveAngleX;
                weapon.ProjectileCurveAngleY = Weapon.ProjectileCurveAngleY;
                weapon.ProjectileTrajectoryType = Weapon.ProjectileTrajectoryType;
                weapon.ProjectileType = Weapon.ProjectileType;
                weapon.ReloadDelay = Weapon.ReloadDelay;
                weapon.SoundOncePerBurst = Weapon.SoundOncePerBurst;
                weapon.Speed = Weapon.Speed;
                weapon.Spread = Weapon.Spread;
                weapon.SpreadBehavior2 = Weapon.SpreadBehavior2;
                weapon.SpreadDistribution = Weapon.SpreadDistribution;
                weapon.SpreadDistributionPosition = Weapon.SpreadDistributionPosition;
                weapon.SpreadRad = Weapon.SpreadRad;
                weapon.Sprite = Weapon.Sprite;
                weapon.StringId = Weapon.StringId;
                weapon.Sounds = new System.Collections.Generic.List<string>();

                weaponManager.Attach(new WeaponComponent { Data = weapon, ReloadDelayTimer = float.MaxValue });
            }
        }

        // IMonoGameViewModel
        public IGraphicsDeviceService GraphicsDeviceService { get; set; }
        protected GraphicsDevice GraphicsDevice => GraphicsDeviceService?.GraphicsDevice;
        protected MonoGameServiceProvider Services { get; private set; }

        private SpriteBatch _spriteBatch;
        private ContentManager _contentManager;
        private EntityFactory _entityFactory;
        private World _world;
        private PhysicsSimulation _physicsSimulation;
        private GlobalRenderer _globalRenderer;

        private Entity _player;

        private Texture2D _whitePixelTexture;
        private Vector2 _position;

        private OrthographicCamera _camera;
        private Vector2 _cameraPosition;

        private RefBool _isPaused = new RefBool(false);
        private RefBool _showHitbox = new RefBool(true);

        public void Initialize()
        {
            Services = new MonoGameServiceProvider();
            Services.AddService(GraphicsDeviceService);

            SetHitboxVisibility(Properties.Settings.Default.WeaponSimulationShowHitbox);
        }

        private void CreateWorld()
        {
            // Setup the world
            _physicsSimulation = new PhysicsSimulation();

            var weaponSystem = new WeaponSystem(null);
            var weaponAreaProjectileSystem = new WeaponAreaProjectileSystem();
            _globalRenderer = new GlobalRenderer(_spriteBatch, _isPaused, _camera, _contentManager, GraphicsDevice);

            _world = new WorldBuilder()
                .AddSystem(weaponSystem)
                .AddSystem(weaponAreaProjectileSystem)
                .AddSystem(new ExpirySystem())
                .AddSystem(new TriggerAtTargetPositionYSystem())
                .AddSystem(new OpaqueEffectSystem())
                .AddSystem(_globalRenderer)
                .AddSystem(new WorldSystem(_physicsSimulation.GetWorld()))
                .AddSystem(new HitboxRenderSystem(_spriteBatch, GraphicsDevice, _showHitbox, _camera))
                .Build();

            _player = _world.CreateEntity();
            _player.Attach(new Transform2(0.0f, 0.0f));
            _player.Attach(new DropComponent());
            _player.Attach(new WeaponComponentManager());

            if (Properties.Settings.Default.WeaponSimulationShowEntityIcon)
                _player.Attach(new Sprite(ResourceManager.GetInstance().LoadTexture2D(_contentManager, GraphicsDevice, "./Content/EntityIcon.png", false)));

            // Initialize Entity Factory
            _entityFactory = new EntityFactory(_world, null, null,
                    _physicsSimulation, _contentManager,
                    GraphicsDevice, null);

            weaponAreaProjectileSystem.SetEntityFactory(_entityFactory);
            _physicsSimulation.SetEntityFactory(_entityFactory);
            weaponSystem.SetEntityFactory(_entityFactory);
        }

        public void LoadContent()
        {
            ResourceManager.CacheEnabled = false;
            ResourceManager.GetInstance().Initialize(GraphicsDevice);
            ResourceManager.GetInstance().ContentRoot = "../../Assets/Content/";

            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // Camera
            _camera = new OrthographicCamera(GraphicsDevice);
            _cameraPosition = GraphicsDevice.Viewport.Bounds.Center.ToVector2();

            // For hitbox
            _whitePixelTexture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
            _whitePixelTexture.SetData([Color.White]);

            CreateWorld();
            UpdateWeapon();
        }

        public void UnloadContent()
        {

        }

        public void Update(GameTime gameTime)
        {
            _position = GraphicsDevice.Viewport.Bounds.Center.ToVector2();
            _player.Get<Transform2>().Position = _position;

            if (!_isPaused.Value)
            {
                _physicsSimulation.Update(gameTime);
                _world.Update(gameTime);
                _entityFactory.Update();
                _globalRenderer.UpdateOrder();
            }
        }

        public void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _camera.LookAt(_cameraPosition);

            _world.Draw(gameTime);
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

        private void SetHitboxVisibility(bool visibility)
        {
            _showHitbox.Value = visibility;
            ShowHitboxCheckbox.IsChecked = visibility;
            Properties.Settings.Default.WeaponSimulationShowHitbox = visibility;
        }

        private void OnToggleHitbox_Button_Click(object sender, RoutedEventArgs e)
        {
            SetHitboxVisibility(!_showHitbox.Value);
        }

        private void OnToggleEntityIcon_Button_Click(object sender, RoutedEventArgs e)
        {
            var newBool = !Properties.Settings.Default.WeaponSimulationShowEntityIcon;
            Properties.Settings.Default.WeaponSimulationShowEntityIcon = newBool;

            if (newBool)
                _player.Attach(new Sprite(ResourceManager.GetInstance().LoadTexture2D(_contentManager, GraphicsDevice, "./Content/EntityIcon.png", false)));
            else
                _player.Detach<Sprite>();
        }

        private void ZoomIn_Button_Click(object sender, RoutedEventArgs e)
        {
            _camera.ZoomIn(0.1f);
        }

        private void ZoomOut_Button_Click(object sender, RoutedEventArgs e)
        {
            _camera.ZoomOut(0.1f);
        }

        private void Reload_Button_Click(object sender, RoutedEventArgs e)
        {
            CreateWorld(); // Reset
            UpdateWeapon();
        }

        private void ShowHitboxCheckbox_Checked(object sender, RoutedEventArgs e)
        {
            SetHitboxVisibility(true);
        }

        private void ShowHitboxCheckbox_Unchecked(object sender, RoutedEventArgs e)
        {
            SetHitboxVisibility(false);
        }

        public void PauseResumeAction()
        {
            _isPaused.Value = !_isPaused.Value;
            if (_isPaused.Value)
                PauseResumeButton.Content = "Resume";
            else
                PauseResumeButton.Content = "Pause";
        }

        private void PauseResume_Button_Click(object sender, RoutedEventArgs e)
        {
            PauseResumeAction();
        }
    }
}