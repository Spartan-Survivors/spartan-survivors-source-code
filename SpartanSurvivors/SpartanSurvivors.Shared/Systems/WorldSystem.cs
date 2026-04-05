using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using PhysicsWorld = nkast.Aether.Physics2D.Dynamics;

namespace SpartanSurvivors.Shared.Systems
{
    public class WorldSystem : EntityProcessingSystem
    {
        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<Body> _bodyMapper;

        private PhysicsWorld.World _physicsWorld;

        public WorldSystem(PhysicsWorld.World physicsWorld)
            : base(Aspect.All(typeof(Body), typeof(Transform2)))
        {
            _physicsWorld = physicsWorld;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<Transform2>();
            _bodyMapper = mapperService.GetMapper<Body>();
        }

        protected override void OnEntityRemoved(int entityId)
        {
            // Body
            var body = _bodyMapper.Get(entityId);
            if (body != null)
                _physicsWorld.Remove(body);

            base.OnEntityRemoved(entityId);
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var transform = _transformMapper.Get(entityId);
            var body = _bodyMapper.Get(entityId);
            transform.Position = body.Position * Config.PHYSICS_ENGINE_SCALE;
        }
    }
}
