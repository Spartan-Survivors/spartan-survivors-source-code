using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;

namespace SpartanSurvivors.Shared.Systems
{
    public class ScoreSystem : EntityProcessingSystem
    {
        private ComponentMapper<ScoreComponent> _scoreMapper;

        public ScoreSystem()
            : base(Aspect.All(typeof(ScoreComponent)))
        {
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _scoreMapper = mapperService.GetMapper<ScoreComponent>();
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var score = _scoreMapper.Get(entityId);

            score.Cooldown += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            score.YOffsetCooldown += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
            score.Alpha = 1 - score.Ratio;
            score.YOffset = ResourceManager.SCORE_YOFFSET * score.YOffsetRatio;
            if (!score.IsAlive())
            {
                DestroyEntity(entityId);
            }
        }
    }
}
