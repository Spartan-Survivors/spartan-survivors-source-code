using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Systems
{
    public class TriggerAtTargetPositionYSystem : EntityProcessingSystem
    {
        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<TriggerAtTargetPositionYComponent> _targetMapper;

        public TriggerAtTargetPositionYSystem()
            : base(Aspect.All(typeof(TriggerAtTargetPositionYComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<Transform2>();
            _targetMapper = mapperService.GetMapper<TriggerAtTargetPositionYComponent>();
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var target = _targetMapper.Get(entityId);
            var transform = _transformMapper.Get(entityId);

            if (transform.Position.Y >= target.TargetPosition
                && target.Called == false
                && target.OnTargetPosition != null)
            {
                target.Called = true;
                target.OnTargetPosition();
            }
        }
    }
}
