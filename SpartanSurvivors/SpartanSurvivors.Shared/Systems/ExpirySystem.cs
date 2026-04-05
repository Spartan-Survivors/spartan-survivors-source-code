using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Systems
{
    public class ExpirySystem : EntityProcessingSystem
    {
        private ComponentMapper<Expiry> _expiryMapper;

        public ExpirySystem()
            : base(Aspect.All(typeof(Expiry)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _expiryMapper = mapperService.GetMapper<Expiry>();
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var expiry = _expiryMapper.Get(entityId);

            expiry.TimeRemaining -= gameTime.ElapsedGameTime.TotalMilliseconds;

            if (expiry.TimeRemaining <= 0)
            {
                if (expiry.OnExpiry != null)
                    expiry.OnExpiry();

                if (expiry.AutoDestroy)
                    DestroyEntity(entityId);
            }
        }
    }
}
