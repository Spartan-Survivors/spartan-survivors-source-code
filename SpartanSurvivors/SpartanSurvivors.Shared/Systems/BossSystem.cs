using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.ViewportAdapters;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Screens;

namespace SpartanSurvivors.Shared.Systems
{
    public class BossSystem : EntityProcessingSystem
    {
        private InGameScreen _inGameScreen;
        private int _virtualWidth, _virtualHeight;

        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<BossComponent> _bossMapper;
        private ComponentMapper<HealthComponent> _healthMapper;

        public BossSystem(InGameScreen game)
            : base(Aspect.All(typeof(BossComponent), typeof(Transform2), typeof(HealthComponent)))
        {
            _inGameScreen = game;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<Transform2>();
            _bossMapper = mapperService.GetMapper<BossComponent>();
            _healthMapper = mapperService.GetMapper<HealthComponent>();
        }

        public void SetViewSize(int w, int h)
        {
            _virtualWidth = w;
            _virtualHeight = h;
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var transform = _transformMapper.Get(entityId);
            var boss = _bossMapper.Get(entityId);
            var health = _healthMapper.Get(entityId);

            // Convert world to screen
            var screenPixelPos = InGameScreen.WorldToScreen(transform.Position, _inGameScreen.GetCamera());

            // Send to webview
            _inGameScreen.GetGame().GetWebView().SendBossHealth(boss.Id, screenPixelPos.X, screenPixelPos.Y, _virtualWidth, _virtualHeight, boss.Offset, health.Ratio);
        }
    }
}
