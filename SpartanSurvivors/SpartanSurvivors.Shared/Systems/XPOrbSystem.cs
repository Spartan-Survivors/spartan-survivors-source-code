using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Helpers;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Structs;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SpartanSurvivors.Shared.Systems
{
    public struct XPMergeResult
    {
        public bool Valid = false;
        public float Value { get; set; }
        public Vector2 Position { get; set; }

        public XPMergeResult(bool valid, float value, Vector2 position) { Valid = valid; Value = value; Position = position; }
    }

    public class XPOrbSystem : EntityProcessingSystem
    {
        private readonly float SPEED = 0.05f;
        private int _count = 0;

        private EntityFactory _entityFactory;

        private ComponentMapper<XPOrbComponent> _XPOrbMapper;
        private ComponentMapper<Body> _bodyMapper;
        private ComponentMapper<Transform2> _transformMapper;

        private int _playerEntityId = -1;
        private Vector2 _playerPosition = Vector2.Zero;
        private OrthographicCamera _camera;
        private LevelComponent _playerLevel;

        private object _xpMergeLock = new object();
        private float _xpToMerge = 0;
        private float _xpMergeTimerMilliseconds = 0;
        private Vector2 _xpLastPosOutsideScreen = Vector2.Zero;

        bool _mergeStarted = false;
        List<Task> _mergeXPTask = new List<Task>();
        private Task _mergeOperation = null;

        private Dispatcher _mainThreadDispatcher;

        public XPOrbSystem()
            : base(Aspect.All(typeof(XPOrbComponent), typeof(Body)))
        {
            _mainThreadDispatcher = new Dispatcher();
        }

        public void SetEntityFactory(EntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public void SetCamera(OrthographicCamera camera)
        {
            _camera = camera;
        }

        public void SetEntityToFollow(int entityId)
        {
            _playerEntityId = entityId;
        }

        protected override void OnEntityAdded(int entityId)
        {
            if (_XPOrbMapper.Has(entityId))
                _count++;
        }

        protected override void OnEntityRemoved(int entityId)
        {
            if (_XPOrbMapper.Has(entityId))
                _count--;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _XPOrbMapper = mapperService.GetMapper<XPOrbComponent>();
            _bodyMapper = mapperService.GetMapper<Body>();
            _transformMapper = mapperService.GetMapper<Transform2>();
        }

        public override void Begin(GameTime gameTime)
        {
            if (_playerEntityId == -1)
                return;

            var playerEntity = GetEntity(_playerEntityId);
            if (playerEntity.Has<Transform2>())
            {
                _playerLevel = playerEntity.Get<LevelComponent>();
                _playerPosition = playerEntity.Get<Transform2>().Position;
            }

            _xpMergeTimerMilliseconds += (float)gameTime.ElapsedGameTime.TotalMilliseconds;

            if (!_mergeStarted && _mergeXPTask.Count == 0
                && (ActiveEntities.Count >= ResourceManager.XP_MAXIMUM_ORB ||
                    (ResourceManager.FORCE_XP_MERGE != 0 && _count > ResourceManager.FORCE_XP_MERGE))
                && _xpMergeTimerMilliseconds > ResourceManager.XP_TIMER_ORB)
            {
                _mergeStarted = true;
            }
        }

        public override void End()
        {
            _mergeStarted = false;

            if (_mergeXPTask.Count > 0 && _mergeXPTask.Last().IsCompleted && _mergeOperation == null)
            {
                _mergeOperation = new Task(() =>
                {
                    lock (_xpMergeLock)
                    {
                        if (_xpLastPosOutsideScreen != Vector2.Zero && _xpToMerge > 0)
                        {
                            // Swap XP
                            if (_xpToMerge == 1)
                                _mainThreadDispatcher.Invoke(() => _entityFactory.CreateXPOrb(_xpLastPosOutsideScreen, (int)_xpToMerge, false)); // Just recreate the one destroyed before
                            else
                                _mainThreadDispatcher.Invoke(() => _entityFactory.CreateXPOrb(_xpLastPosOutsideScreen, (int)_xpToMerge, true));
                        }
                    }

                    _mainThreadDispatcher.Invoke(() =>
                    {
                        _xpLastPosOutsideScreen = Vector2.Zero;
                        _xpToMerge = 0;

                        _xpMergeTimerMilliseconds = 0.0f;
                        _mergeXPTask.Clear();
                        _mergeOperation = null;
                    });
                });
                _mergeOperation.Start();
            }

            // Dispatch
            if (_mainThreadDispatcher.Count > 3)
            {
                _mainThreadDispatcher.WorkOnce();
                _mainThreadDispatcher.WorkOnce();
                _mainThreadDispatcher.WorkOnce();
            }
            else
                _mainThreadDispatcher.WorkLoop();
        }

        public void AbsorbXP(int entityId, XPOrbComponent xpOrb)
        {
            _playerLevel.AddXP((int)xpOrb.XP);

            var entity = GetEntity(entityId);
            entity.Get<AudioSourceEffectComponent>()?.Play(ResourceManager.MIXER[(int)Mixer.UI]);
            DestroyEntity(entityId);
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            if (_playerEntityId == -1)
                return;

            var XPOrb = _XPOrbMapper.Get(entityId);
            if (XPOrb.State != Components.XPOrbData.State.Default)
            {
                var body = _bodyMapper.Get(entityId);

                var dir = (_playerPosition / Config.PHYSICS_ENGINE_SCALE) - body.Position;
                if (dir.LengthSquared() > 2.0f)
                {
                    dir.Normalize();
                    body.Position += dir * (SPEED * (float)gameTime.ElapsedGameTime.TotalMilliseconds);
                }
                else
                    XPOrb.State = Components.XPOrbData.State.Dead;

                if (XPOrb.State == Components.XPOrbData.State.Dead)
                    AbsorbXP(entityId, XPOrb);
            }
            else
            {
                if (_mergeStarted && !XPOrb.IsBig)
                {
                    var e = new Task(() =>
                    {
                        var entityPos = _transformMapper.Get(entityId).Position;
                        if (!EntityFactory.EntityIsVisible(entityPos, _camera.RealCenter, 20) ||
                            (ResourceManager.FORCE_XP_MERGE != 0 && _count > ResourceManager.FORCE_XP_MERGE))
                        {
                            lock (_xpMergeLock)
                            {
                                _xpLastPosOutsideScreen = entityPos;
                                _xpToMerge += XPOrb.XP;
                            }

                            _mainThreadDispatcher.Invoke(() => DestroyEntity(entityId));
                        }
                    });
                    e.Start();
                    _mergeXPTask.Add(e);
                }
            }
        }

        public int GetCount()
        {
            return _count;
        }
    }
}
