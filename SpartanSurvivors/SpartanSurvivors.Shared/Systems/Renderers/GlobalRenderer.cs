using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Sprites;
using BathrobeCore.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared.Components;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SpartanSurvivors.Shared.Systems.Renderers
{
    public class GlobalRenderer : EntityDrawSystem
    {
        private readonly SpriteBatch _spriteBatch;
        private OrthographicCamera _camera;
        private Effect _opaqueEffect;
        private RefBool _isPaused;

        private readonly List<int> _orderedList = new();
        private List<int> _sortedForRender = new();
        private Task<List<int>> _orderTask;

        private int _playerEntityId = -1;

        // ComponentMapper
        private ComponentMapper<PlayerComponent> _playerMapper;
        private ComponentMapper<EnemyComponent> _enemyMapper;
        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<AnimatedSprite> _animatedSpriteMapper;
        private ComponentMapper<Sprite> _spriteMapper;
        private ComponentMapper<OpaqueEffectComponent> _opaqueEffectMapper;

        public GlobalRenderer(SpriteBatch spriteBatch, RefBool isPaused, OrthographicCamera camera, ContentManager manager, GraphicsDevice GraphicsDevice, bool loadShader = false)
         : base(Aspect.All(typeof(Transform2))
               .One(typeof(PlayerComponent), typeof(EnemyComponent), typeof(EffectComponent),
                    typeof(WeaponAreaComponent), typeof(WeaponProjectileComponent),
                    typeof(DropComponent)))
        {
            _spriteBatch = spriteBatch;
            _camera = camera;
            _isPaused = isPaused;

            if (loadShader)
                _opaqueEffect = manager.Load<Effect>("FX/Shaders/OpaqueEffect");
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _playerMapper = mapperService.GetMapper<PlayerComponent>();
            _enemyMapper = mapperService.GetMapper<EnemyComponent>();
            _transformMapper = mapperService.GetMapper<Transform2>();
            _animatedSpriteMapper = mapperService.GetMapper<AnimatedSprite>();
            _spriteMapper = mapperService.GetMapper<Sprite>();
            _opaqueEffectMapper = mapperService.GetMapper<OpaqueEffectComponent>();
        }

        protected override void OnEntityAdded(int entityId)
        {
            lock (_orderedList)
            {
                _orderedList.Add(entityId);
            }
        }

        protected override void OnEntityRemoved(int entityId)
        {
            lock (_orderedList)
            {
                _orderedList.Remove(entityId);
            }
        }

        public void SetPlayer(int entityId)
        {
            _playerEntityId = entityId;
        }

        private void Begin(Effect effect = null)
        {
#if TOOLKIT
            _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, samplerState: SamplerState.PointClamp,
                transformMatrix: _camera.GetViewMatrix(), effect: effect);
#else
            if (effect != null)
                _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.NonPremultiplied, samplerState: SamplerState.PointClamp,
                    transformMatrix: _camera.GetViewMatrix(), effect: effect);
            else
                _spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, samplerState: SamplerState.PointClamp,
                    transformMatrix: _camera.GetViewMatrix(), effect: effect);
#endif
        }

        private static float CalculateZIndex(float depth, float y)
        {
            float offset = 0;
            if (depth < 0.0f)
                return (depth * 1000) - y;
            if (depth >= 0.3f)
                offset = 200000;
            else if (depth == 0.2f)
                offset = 100000;
            return y + offset;
        }

        private float OrderCalculation(int x)
        {
            if (_animatedSpriteMapper.TryGet(x, out var animatedSprite))
            {
                var transform = _transformMapper.Get(x);
                return CalculateZIndex(animatedSprite.Depth, transform.Position.Y);
            }
            else if (_spriteMapper.TryGet(x, out var sprite))
            {
                var transform = _transformMapper.Get(x);
                return CalculateZIndex(sprite.Depth, transform.Position.Y);
            }
            else
                return 200000.0f;
        }

        public void UpdateOrder()
        {
            if (_orderTask != null)
                return;

            // Step 1: Snapshot entity IDs and their Z-index while on the main thread
            List<(int entityId, float zIndex)> snapshot;
            lock (_orderedList)
            {
                snapshot = new List<(int, float)>(_orderedList.Count);
                foreach (var e in _orderedList)
                {
                    float z;
                    try
                    {
                        z = OrderCalculation(e); // safe on main thread
                    }
                    catch
                    {
                        z = float.MaxValue; // if something vanished mid-read
                    }
                    snapshot.Add((e, z));
                }
            }

            // Step 2: Sort in background without touching ECS
            _orderTask = Task.Run(() =>
            {
                snapshot.Sort((a, b) => a.zIndex.CompareTo(b.zIndex));

                // Step 3: Return only entity IDs in sorted order
                return snapshot.Select(pair => pair.entityId).ToList();
            });
        }


        public override void Draw(GameTime gameTime)
        {
            if (_orderTask != null && _orderTask.IsCompleted)
            {
                _sortedForRender = _orderTask.Result;
                _orderTask = null; // Ready for next update
            }

            Begin();

            foreach (var entity in _sortedForRender)
            {
                bool haveOpaqueEffect = _opaqueEffectMapper.Has(entity);
                if (haveOpaqueEffect)
                {
                    _spriteBatch.End();
                    Begin(_opaqueEffect);
                }

                var transform = _transformMapper.Get(entity);
                if (transform == null)
                    continue;

                if (_animatedSpriteMapper.TryGet(entity, out var animatedSprite))
                {
                    if (!_isPaused.Value)
                        animatedSprite.Update(gameTime.GetElapsedSeconds());

                    _spriteBatch.Draw(animatedSprite, transform, true);

                    if (entity == _playerEntityId && _playerMapper.TryGet(entity, out var playerComponent))
                    {
                        if (playerComponent != null && playerComponent.WeaponSpriteTexture2D != null)
                        {
                            playerComponent.UpdateWeapon(gameTime, transform.Position, _isPaused.Value);
                            _spriteBatch.Draw(playerComponent.WeaponSpriteTexture2D, playerComponent.WeaponSpriteRectangle,
                                null, animatedSprite.Color, playerComponent.WeaponRotation, playerComponent.GetWeaponOrigin(),
                                playerComponent.WeaponSpriteEffects,
                                0f);
                        }
                    }
                }
                else if (_spriteMapper.TryGet(entity, out var sprite))
                    _spriteBatch.Draw(sprite, transform, true);

                if (haveOpaqueEffect)
                {
                    _spriteBatch.End();
                    Begin();
                }
            }

            _spriteBatch.End();
        }
    }
}
