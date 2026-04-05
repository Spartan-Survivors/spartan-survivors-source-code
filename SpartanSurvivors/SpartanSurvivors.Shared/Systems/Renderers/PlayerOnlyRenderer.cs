using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Sprites;
using BathrobeCore.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared.Components;
using System;

namespace SpartanSurvivors.Shared.Systems.Renderers
{
    public class PlayerOnlyRenderer : EntityDrawSystem
    {
        private readonly SpriteBatch _spriteBatch;
        private readonly OrthographicCamera _camera;
        private readonly RefBool _isPaused;
        private readonly BlendState _noColorBlendState;
        private readonly DepthStencilState _stencilWriteState;
        private readonly DepthStencilState _stencilReadState;
        private readonly DepthStencilState _stencilClearState;
        private readonly AlphaTestEffect _alphaTestEffect;

        private int _playerEntityId = -1;

        // Component Mappers
        private ComponentMapper<PlayerComponent> _playerMapper;
        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<AnimatedSprite> _animatedSpriteMapper;

        public PlayerOnlyRenderer(SpriteBatch spriteBatch, RefBool isPaused, OrthographicCamera camera)
            : base(Aspect.All(typeof(Transform2), typeof(PlayerComponent), typeof(AnimatedSprite)))
        {
            _spriteBatch = spriteBatch ?? throw new ArgumentNullException(nameof(spriteBatch));
            _camera = camera ?? throw new ArgumentNullException(nameof(camera));
            _isPaused = isPaused ?? throw new ArgumentNullException(nameof(isPaused));

            // Initialize reusable states
            _noColorBlendState = new BlendState { ColorWriteChannels = ColorWriteChannels.None };
            _stencilWriteState = new DepthStencilState
            {
                StencilEnable = true,
                StencilFunction = CompareFunction.Always,
                StencilPass = StencilOperation.Replace,
                ReferenceStencil = 1,
                DepthBufferEnable = false
            };
            _stencilReadState = new DepthStencilState
            {
                StencilEnable = true,
                StencilFunction = CompareFunction.NotEqual,
                StencilPass = StencilOperation.Keep,
                ReferenceStencil = 1,
                DepthBufferEnable = false
            };
            _stencilClearState = new DepthStencilState
            {
                StencilEnable = true,
                StencilFunction = CompareFunction.Always,
                StencilPass = StencilOperation.Zero,
                DepthBufferEnable = false
            };

            // Initialize AlphaTestEffect
            _alphaTestEffect = new AlphaTestEffect(_spriteBatch.GraphicsDevice)
            {
                Projection = _camera.GetProjectionMatrix(),
                ReferenceAlpha = 51 // 20% of 255 ≈ 51
            };
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _playerMapper = mapperService.GetMapper<PlayerComponent>();
            _transformMapper = mapperService.GetMapper<Transform2>();
            _animatedSpriteMapper = mapperService.GetMapper<AnimatedSprite>();
        }

        public void SetPlayer(int entityId)
        {
            _playerEntityId = entityId;
        }

        public override void Draw(GameTime gameTime)
        {
            if (_playerEntityId == -1 || !_animatedSpriteMapper.TryGet(_playerEntityId, out var animatedSprite) ||
                !_transformMapper.TryGet(_playerEntityId, out var transform) ||
                !_playerMapper.TryGet(_playerEntityId, out var playerComponent))
            {
                return;
            }

            RenderPlayerAndWeapon(animatedSprite, transform, playerComponent);
        }

        private void RenderPlayerAndWeapon(AnimatedSprite animatedSprite, Transform2 transform, PlayerComponent playerComponent)
        {
            _spriteBatch.GraphicsDevice.Clear(ClearOptions.Stencil, Color.Transparent, 0, 0);

            // Step 1: Write weapon silhouette to stencil buffer
            _alphaTestEffect.Projection = _camera.GetProjectionMatrix();
            Begin(_noColorBlendState, _stencilWriteState, _alphaTestEffect);

            if (playerComponent.WeaponSpriteTexture2D != null)
            {
                DrawWeapon(playerComponent, Color.White); // Color ignored due to noColorBlendState
            }
            _spriteBatch.End();

            // Step 2: Draw player at 30% opacity, excluding weapon area
            Begin(BlendState.NonPremultiplied, _stencilReadState);
            var originalColor = animatedSprite.Color;
            animatedSprite.Color = new Color(originalColor, 0.3f);
            _spriteBatch.Draw(animatedSprite, transform);
            animatedSprite.Color = originalColor;
            _spriteBatch.End();

            // Step 3: Clear stencil buffer
            Begin(BlendState.Opaque, _stencilClearState);
            _spriteBatch.DrawRectangle(new Rectangle(0, 0, 1, 1), Color.Transparent);
            _spriteBatch.End();

            // Step 4: Draw weapon at 30% opacity
            if (playerComponent.WeaponSpriteTexture2D != null)
            {
                Begin(BlendState.NonPremultiplied);
                DrawWeapon(playerComponent, new Color(1f, 1f, 1f, 0.3f));
                _spriteBatch.End();
            }
        }

        private void Begin(BlendState blendState, DepthStencilState depthStencilState = null, AlphaTestEffect alphaTestEffect = null)
        {
            _spriteBatch.Begin(
                SpriteSortMode.Immediate,
                blendState,
                SamplerState.PointClamp,
                depthStencilState,
                null,
                alphaTestEffect,
                _camera.GetViewMatrix());
        }

        private void DrawWeapon(PlayerComponent playerComponent, Color color)
        {
            _spriteBatch.Draw(
                playerComponent.WeaponSpriteTexture2D,
                playerComponent.WeaponSpriteRectangle,
                null,
                color,
                playerComponent.WeaponRotation,
                playerComponent.GetWeaponOrigin(),
                playerComponent.WeaponSpriteEffects,
                0f);
        }
    }
}