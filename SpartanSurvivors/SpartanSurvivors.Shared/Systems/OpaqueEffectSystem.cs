using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Sprites;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Systems
{
    public class OpaqueEffectSystem : EntityProcessingSystem
    {
        private ComponentMapper<OpaqueEffectComponent> _opaqueEffectMapper;
        private ComponentMapper<HealthComponent> _healthMapper;
        private ComponentMapper<ShieldComponent> _shieldMapper;
        private ComponentMapper<AnimatedSprite> _spriteMapper;

        public OpaqueEffectSystem()
            : base(Aspect.All(typeof(OpaqueEffectComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _opaqueEffectMapper = mapperService.GetMapper<OpaqueEffectComponent>();
            _healthMapper = mapperService.GetMapper<HealthComponent>();
            _shieldMapper = mapperService.GetMapper<ShieldComponent>();
            _spriteMapper = mapperService.GetMapper<AnimatedSprite>();
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var opaque = _opaqueEffectMapper.Get(entityId);

            var health = _healthMapper.Get(entityId);
            var shield = _shieldMapper.Get(entityId);

            bool isAlive = health?.IsAlive ?? (shield?.IsAlive ?? true);

            opaque.StateTransitionDelay += gameTime.ElapsedGameTime.TotalMilliseconds;
            if (opaque.StateTransitionDelay > (isAlive ? opaque.TakeDamageDuration : opaque.TakeDamageDeathDuration))
            {
                var sprite = _spriteMapper.Get(entityId);

                if (health != null)
                    health.TakeDamage = false;

                if (shield != null)
                    shield.TakeDamage = false;

                opaque.StateTransitionDelay = 0.0f;

                sprite.Color = Color.White;
                _opaqueEffectMapper.Delete(entityId);
            }
        }
    }
}
