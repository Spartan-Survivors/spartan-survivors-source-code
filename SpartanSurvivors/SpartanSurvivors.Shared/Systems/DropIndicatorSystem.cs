using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Screens;
using System;

namespace SpartanSurvivors.Shared.Systems
{
    public class DropIndicatorSystem : EntityProcessingSystem
    {
        private InGameScreen _inGameScreen;

        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<DropComponent> _dropMapper;

        private int _playerEntityId = -1;
        private OrthographicCamera _camera;

        public DropIndicatorSystem(InGameScreen game)
            : base(Aspect.All(typeof(DropComponent), typeof(Transform2)))
        {
            _inGameScreen = game;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<Transform2>();
            _dropMapper = mapperService.GetMapper<DropComponent>();
        }

        public void SetCamera(OrthographicCamera camera)
        {
            _camera = camera;
        }

        public void SetEntityToFollow(int entityId)
        {
            _playerEntityId = entityId;
        }

        public override void Begin(GameTime gameTime)
        {
            if (_playerEntityId == -1)
                return;
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            if (_playerEntityId == -1)
                return;

            var transform = _transformMapper.Get(entityId);
            var drop = _dropMapper.Get(entityId);

            if (!EntityFactory.EntityIsVisible(transform.Position, _camera.RealCenter, 0, -140))
            {
                var dirVector = transform.Position - _camera.RealCenter;
                var angle = (float)Math.Atan2(dirVector.Y, dirVector.X);

                _inGameScreen.GetGame().GetWebView().SendDropAngle(drop.Id, angle);
                drop.IsIndicatorVisible = true;
            }
            else
            {
                if (drop.IsIndicatorVisible)
                {
                    _inGameScreen.GetGame().GetWebView().SendDropDelete(drop.Id);
                    drop.IsIndicatorVisible = false;
                }
            }
        }

    }
}
