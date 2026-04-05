using BathrobeCore;
using BathrobeCore.Audio;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Input;
using BathrobeCore.Sprites;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using nkast.Aether.Physics2D.Dynamics;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Components.PlayerData;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Screens;
using SpartanSurvivors.Shared.Structs;
using System;
using System.Linq;

namespace SpartanSurvivors.Shared.Systems
{
    public class PlayerSystem : EntityProcessingSystem
    {
        private static readonly Random RNG = new Random();

        private struct VirtualJoystick
        {
            public Vector2 dir = Vector2.Zero;
            public float speed = 0.0f;

            public VirtualJoystick()
            {
            }
        }

        private ComponentMapper<PlayerComponent> _playerMapper;
        private ComponentMapper<AnimatedSprite> _spriteMapper;
        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<Body> _bodyMapper;
        private ComponentMapper<ShieldComponent> _shieldComponentMapper;
        private ComponentMapper<OpaqueEffectComponent> _opaqueEffectMapper;
        private ComponentMapper<AudioSourceEffectComponentManager> _audioSourceEffectMapper;
        private ComponentMapper<PerkComponentManager> _perkComponentManagerMapper;

        private EntityFactory _entityFactory;
        private VirtualJoystick _virtualJoystick = new VirtualJoystick();

        private Player _playerData;
        private string _lastGlobalStatisticsBonusId;
        private bool _firstRun = true;
        private OrthographicCamera _camera;

        private InGameScreen _inGameScreen;
        private SoundLimiter _soundLimiter;

        private Weapon? _meleeWeapon;

        public PlayerSystem(Player playerData, InGameScreen game)
            : base(Aspect.All(typeof(Body), typeof(PlayerComponent), typeof(Transform2),
                typeof(AnimatedSprite), typeof(LevelComponent), typeof(ShieldComponent), typeof(AudioSourceEffectComponentManager)))
        {
            _playerData = playerData;
            _inGameScreen = game;

            _meleeWeapon = _inGameScreen.GetGame().GetGameData().Weapons.Find(x => x.StringId == _inGameScreen.GetGameData().Garbage.MeleeWeapon);
        }

        public void SetVirtualJoystick(float dirX, float dirY, float speed)
        {
            _virtualJoystick.dir = Vector2.Normalize(new Vector2(dirX, dirY));
            _virtualJoystick.speed = speed;
        }

        public void SetEntityFactory(EntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public void SetCamera(OrthographicCamera camera)
        {
            _camera = camera;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _playerMapper = mapperService.GetMapper<PlayerComponent>();
            _spriteMapper = mapperService.GetMapper<AnimatedSprite>();
            _transformMapper = mapperService.GetMapper<Transform2>();
            _bodyMapper = mapperService.GetMapper<Body>();
            _shieldComponentMapper = mapperService.GetMapper<ShieldComponent>();
            _opaqueEffectMapper = mapperService.GetMapper<OpaqueEffectComponent>();
            _audioSourceEffectMapper = mapperService.GetMapper<AudioSourceEffectComponentManager>();
            _perkComponentManagerMapper = mapperService.GetMapper<PerkComponentManager>();
        }

        private bool UpdateBonuses()
        {
            return _lastGlobalStatisticsBonusId != Global.GlobalStatisticsBonus.StringId;
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var player = _playerMapper.Get(entityId);

            if (player == null || player.IsDying)
                return;

            var sprite = _spriteMapper.Get(entityId);
            var transform = _transformMapper.Get(entityId);
            var body = _bodyMapper.Get(entityId);
            var shield = _shieldComponentMapper.Get(entityId);
            var audioManager = _audioSourceEffectMapper.Get(entityId);
            var perkManager = _perkComponentManagerMapper.Get(entityId);

            if (sprite == null || transform == null || body == null || shield == null || audioManager == null || perkManager == null)
                return;

            // Update for perks who expire
            perkManager.Update(gameTime, _inGameScreen.GetGame());

            // Some bonus
            if (UpdateBonuses() || perkManager.BonusesDirt)
            {
                perkManager.BonusesDirt = false;

                // Speed
                player.Speed = player.DefaultSpeed
                    + MathExtended.Percentage(Global.GlobalStatisticsBonus.PlayerSpeedPercentage, player.Speed)
                    + MathExtended.Percentage(perkManager.Bonuses.PlayerSpeedPercentage, player.Speed);

                // Shield / Health
                var oldMaxHealth = shield.MaximumPoints; // Save old maximum
                var oldMaxShield = shield.MaximumShieldPoints;

                shield.MaximumPointsBonus = (int)MathExtended.Percentage(Global.GlobalStatisticsBonus.PlayerHealthAmountPercentage, shield.DefaultMaximumPoints)
                    + (int)MathExtended.Percentage(perkManager.Bonuses.PlayerHealthAmountPercentage, shield.DefaultMaximumPoints);
                shield.MaximumShieldPointsBonus = (int)MathExtended.Percentage(Global.GlobalStatisticsBonus.PlayerShieldAmountPercentage, shield.DefaultMaximumShieldPoints)
                    + (int)MathExtended.Percentage(perkManager.Bonuses.PlayerShieldAmountPercentage, shield.DefaultMaximumShieldPoints);

                // Adjust current health to maintain the health percentage
                if (oldMaxHealth > 0)
                    shield.Points = (int)(shield.Points * ((float)shield.MaximumPoints / oldMaxHealth));
                if (oldMaxShield > 0)
                    shield.ShieldPoints = (int)(shield.ShieldPoints * ((float)shield.MaximumShieldPoints / oldMaxShield));

                if (_firstRun)
                {
                    // Maximize Health & Shield of the player, in case a global perks update this data
                    shield.AddShield(100000);
                    shield.AddHealth(100000);

                    // Sound limiter
                    if ((SoundLimiterTypes)_inGameScreen.GetGame().GetGameData().Garbage.PlayerSoundLimiterType == SoundLimiterTypes.ByTimer)
                    {
                        var soundLimiterInit = new SoundLimiterByTimerInit();
                        soundLimiterInit.SoundEffect = audioManager.Get("hurt")?.GetSoundEffect();
                        soundLimiterInit.TimeBetweenInstance = _inGameScreen.GetGame().GetGameData().Garbage.PlayerSoundLimiterValue;
                        _soundLimiter = new SoundLimiter(soundLimiterInit);
                    }
                    else // ByNumber
                    {
                        var soundLimiterInit = new SoundLimiterByNumberInit();
                        soundLimiterInit.SoundEffect = audioManager.Get("hurt")?.GetSoundEffect();
                        soundLimiterInit.MaxInstance = (int)_inGameScreen.GetGame().GetGameData().Garbage.PlayerSoundLimiterValue;
                        _soundLimiter = new SoundLimiter(soundLimiterInit);
                    }
                }
                else
                {
                    // Trigger an update
                    shield.AddShield(0);
                    shield.AddHealth(0);

                    _soundLimiter.Update(gameTime);
                }

                player.ShieldRecuperationSpeed = player.DefaultShieldRecuperationSpeed
                    + (int)MathExtended.Percentage(Global.GlobalStatisticsBonus.PlayerShieldRecuperationSpeedPercentage, player.ShieldRecuperationSpeed)
                    + (int)MathExtended.Percentage(perkManager.Bonuses.PlayerShieldRecuperationSpeedPercentage, player.ShieldRecuperationSpeed);
                player.ShieldRecuperation = player.DefaultShieldRecuperation
                    + (int)MathExtended.Percentage(Global.GlobalStatisticsBonus.PlayerShieldRecuperationPercentage, player.ShieldRecuperation)
                    + (int)MathExtended.Percentage(perkManager.Bonuses.PlayerShieldRecuperationPercentage, player.ShieldRecuperation);

                // Body magnetism
                var oldSensorFixture = body.FixtureList.FirstOrDefault(x => x.IsSensor);
                if (oldSensorFixture != null)
                {
                    var oldTag = oldSensorFixture.Tag;
                    body.Remove(oldSensorFixture);

                    var add = 1 + Global.GlobalStatisticsBonus.PlayerMagnetism + perkManager.Bonuses.PlayerMagnetism;
                    var sensorFixture = body.CreateRectangle(_playerData.HitboxSensorX * add, _playerData.HitboxSensorY * add, 0.0f, Vector2.Zero);
                    sensorFixture.Tag = oldTag;
                    sensorFixture.IsSensor = true;

                    // Needed to apply on the new sensor
                    body.IgnoreGravity = true;
                    body.Mass = _playerData.Mass;
                    body.LinearDamping = 15.0f;
                }
            }
            else if (perkManager.AdditionalMagnetism > 0)
            {
                perkManager.AdditionalMagnetism = 0;
                perkManager.CalculateBonuses();
            }

            // Check if player is dead?
            if (!shield.IsAlive && shield.OnDeath != null)
            {
                shield.OnDeath();
            }

            if (!player.CanMove)
                return;

            var keyboardState = KeyboardExtended.GetState();
            var gamepadState = GamePadExtended.GetState();

            var dir = Vector2.Zero;

            // Keyboard
            if (keyboardState.IsKeyDown(Keys.Right) || keyboardState.IsKeyDown(ResourceManager.RIGHT_KEY) || GamePadExtended.GetState().DPad().Right == ButtonState.Pressed)
            {
                player.Facing = Facing.Right;
                dir.X += 1;
            }
            else if (keyboardState.IsKeyDown(Keys.Left) || keyboardState.IsKeyDown(ResourceManager.LEFT_KEY) || GamePadExtended.GetState().DPad().Left == ButtonState.Pressed)
            {
                player.Facing = Facing.Left;
                dir.X -= 1;
            }

            if (keyboardState.IsKeyDown(Keys.Up) || keyboardState.IsKeyDown(ResourceManager.UP_KEY) || GamePadExtended.GetState().DPad().Up == ButtonState.Pressed)
            {
                dir.Y -= 1;
            }
            else if (keyboardState.IsKeyDown(Keys.Down) || keyboardState.IsKeyDown(ResourceManager.DOWN_KEY) || GamePadExtended.GetState().DPad().Down == ButtonState.Pressed)
            {
                dir.Y += 1;
            }

            // Gamepad
            if (dir == Vector2.Zero)
            {
                if (gamepadState.ThumbSticks().Left.X > 0.0f + ResourceManager.GAMEPAD_DEAD_ZONE)
                {
                    player.Facing = Facing.Right;
                    dir.X = gamepadState.ThumbSticks().Left.X;
                }
                else if (gamepadState.ThumbSticks().Left.X < 0.0f - ResourceManager.GAMEPAD_DEAD_ZONE)
                {
                    player.Facing = Facing.Left;
                    dir.X = gamepadState.ThumbSticks().Left.X;
                }

                if (gamepadState.ThumbSticks().Left.Y > 0.0f + ResourceManager.GAMEPAD_DEAD_ZONE || gamepadState.ThumbSticks().Left.Y < 0.0f - ResourceManager.GAMEPAD_DEAD_ZONE)
                {
                    dir.Y = gamepadState.ThumbSticks().Left.Y * -1;
                }
            }

            // Virtual Joystick
            if (_virtualJoystick.speed > 0)
            {
                if (_virtualJoystick.dir.X > 0.0f)
                {
                    player.Facing = Facing.Right;
                    dir.X = _virtualJoystick.dir.X;
                }
                else if (_virtualJoystick.dir.X < 0.0f)
                {
                    player.Facing = Facing.Left;
                    dir.X = _virtualJoystick.dir.X;
                }

                if (_virtualJoystick.dir.Y != 0.0f)
                    dir.Y = _virtualJoystick.dir.Y;
            }

            // Move the player
            if (dir == Vector2.Zero || dir.IsNaN())
                player.State = State.Idle;
            else
            {
                player.Orientation = dir;
                dir.Normalize();

                var force = dir * player.Speed;
                body.ApplyForce(force);

                player.State = State.Walking;
            }

            // Aiming
            if (Global.InputType == InputType.Gamepad || Global.InputType == InputType.Touch)
            {
                Vector2 tempOrientation = Vector2.Zero;
                if (gamepadState.ThumbSticks().Right.X > 0.0f + ResourceManager.GAMEPAD_AIMING_DEAD_ZONE)
                    tempOrientation.X = gamepadState.ThumbSticks().Right.X;
                else if (gamepadState.ThumbSticks().Right.X < 0.0f - ResourceManager.GAMEPAD_AIMING_DEAD_ZONE)
                    tempOrientation.X = gamepadState.ThumbSticks().Right.X;

                if (gamepadState.ThumbSticks().Right.Y > 0.0f + ResourceManager.GAMEPAD_AIMING_DEAD_ZONE || gamepadState.ThumbSticks().Right.Y < 0.0f - ResourceManager.GAMEPAD_AIMING_DEAD_ZONE)
                    tempOrientation.Y = gamepadState.ThumbSticks().Right.Y * -1;

                if (tempOrientation != Vector2.Zero)
                    player.Orientation = tempOrientation;
            }
            else
            {
                var mouseState = MouseExtended.GetState();
                var viewportAdapter = _camera.GetViewportAdapter();
                var playerScreenPos = InGameScreen.WorldToScreen(transform.Position, _camera);
                playerScreenPos.X = playerScreenPos.X * (viewportAdapter.VirtualWidth / (float)Config.REAL_VIRTUAL_WIDTH);
                playerScreenPos.Y = playerScreenPos.Y * (viewportAdapter.VirtualHeight / (float)Config.REAL_VIRTUAL_HEIGHT);
                player.Orientation = mouseState.Position.ToVector2() - playerScreenPos;
            }

            switch (player.State)
            {
                case State.Walking:
                    sprite.Play("walk");
                    break;
                case State.Idle:
                    sprite.Play("idle");
                    break;
                default:
                    break;
            }
            sprite.Effect = player.Facing == Facing.Right ? SpriteEffects.None : SpriteEffects.FlipHorizontally;

            // Damage opaque effect
            if (shield.TakeDamage && !_opaqueEffectMapper.Has(entityId))
            {
                // Add opaque Effect
                if (shield.HaveShield)
                    sprite.Color = new Color(PlayerComponent.TakeDamageColorShieldR, PlayerComponent.TakeDamageColorShieldG, PlayerComponent.TakeDamageColorShieldB);
                else
                    sprite.Color = new Color(PlayerComponent.TakeDamageColorR, PlayerComponent.TakeDamageColorG, PlayerComponent.TakeDamageColorB);

                _opaqueEffectMapper.Put(entityId, new OpaqueEffectComponent(PlayerComponent.TakeDamageDuration, PlayerComponent.TakeDamageDuration));

                // Hurt effect
                if (shield.IsAlive)
                {
                    if (shield.HaveShield)
                        audioManager.Get("shield")?.Play(ResourceManager.MIXER[(int)Mixer.UI]);
                    else
                    {
                        _soundLimiter.PlaySound(ResourceManager.MIXER[(int)Mixer.UI]);

                        if (player.HurtBloodSprite != null)
                        {
                            _entityFactory.CreateEffect(player.HurtBloodSprite, transform.Position, sprite.Color, player.Facing);

                            // Blood decal
                            _entityFactory.CreateDecal(ResourceManager.BLOOD_DECAL,
                                new Vector2(transform.Position.X, transform.Position.Y + sprite.TextureRegion.Height / 2 - 10.0f),
                                sprite.Color,
                                (float)(Math.PI * 2 * RNG.NextDouble()));
                        }
                    }
                }
            }

            // Shield decay update
            shield.Update(gameTime);

            // Shield
            if (shield.TakeDamage)
            {
                // Reset shield recharge delay
                player.ShieldRechargeDelayTimer = _playerData.ShieldChargeDelay;
                shield.TakeDamage = false; // Clear damage flag after processing
            }
            else if (player.ShieldRechargeDelayTimer > 0)
            {
                player.ShieldRechargeDelayTimer -= gameTime.ElapsedGameTime.TotalMilliseconds;
            }
            else
            {
                // Only recharge when delay has passed
                player.ShieldRecuperationTimer += gameTime.ElapsedGameTime.TotalMilliseconds;
                if (player.ShieldRecuperationTimer >= player.ShieldRecuperationSpeed)
                {
                    player.ShieldRecuperationTimer = 0;
                    shield.AddShield(player.ShieldRecuperation);
                }
            }

            // Melee update
            if (keyboardState.WasKeyPressed(Keys.E)
                || keyboardState.WasKeyPressed(Keys.F)
                || keyboardState.WasKeyPressed(Keys.Space)
                || gamepadState.WasKeyPressed(Buttons.LeftShoulder)
                || gamepadState.WasKeyPressed(Buttons.RightShoulder)
                || gamepadState.WasKeyPressed(Buttons.RightTrigger)
                || gamepadState.WasKeyPressed(Buttons.LeftTrigger))
            {
                if (player.meleeTimer >= player.meleeDuration)
                {
                    player.meleeTimer = 0;

                    if (_meleeWeapon != null)
                    {
                        _entityFactory.CreateWeaponArea(
                            transform.Position,
                            player.Facing,
                            _meleeWeapon,
                            _entityFactory.GetWorld().GetEntity(entityId), // emitter
                            false, // firedByEnemy
                            player.WeaponRotation // use player's weapon rotation
                        );
                    }

                    player.IsMeleeSwinging = true;
                    player.MeleeSwingTimer = 0f;
                    player.MeleeSwingIsLeft = player.Orientation.X < 0;
                    player.MeleeSwingSpriteEffects = player.MeleeSwingIsLeft ? SpriteEffects.FlipVertically : SpriteEffects.None;
                    player.MeleeSwingBaseRotation = player.WeaponRotation;
                }
            }
            else
            {
                player.meleeTimer += gameTime.ElapsedGameTime.TotalMilliseconds;
                if (player.meleeTimer >= player.meleeDuration)
                    player.meleeTimer = player.meleeDuration;
            }

            // Update Bonus
            if (_lastGlobalStatisticsBonusId != Global.GlobalStatisticsBonus.StringId)
            {
                _lastGlobalStatisticsBonusId = Global.GlobalStatisticsBonus.StringId;
                _firstRun = false;
            }
        }
    }
}
