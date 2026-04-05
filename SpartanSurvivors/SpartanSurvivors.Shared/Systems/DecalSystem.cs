using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Sprites;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Systems
{
    public class DecalSystem : EntityProcessingSystem
    {
        private ComponentMapper<DecalComponent> _decalMapper;
        private ComponentMapper<Sprite> _spriteMapper;

        public DecalSystem()
            : base(Aspect.All(typeof(DecalComponent), typeof(Sprite)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _decalMapper = mapperService.GetMapper<DecalComponent>();
            _spriteMapper = mapperService.GetMapper<Sprite>();
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var lifespan = _decalMapper.Get(entityId);
            lifespan.Cooldown += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            if (!lifespan.IsAlive())
            {
                DestroyEntity(entityId);
                return;
            }

            var sprite = _spriteMapper.Get(entityId);
            sprite.Alpha = 1 - lifespan.Ratio;
        }
    }
}
