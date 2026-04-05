using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;

namespace SpartanSurvivors.Shared.Systems
{
    public class RainfallSystem : EntityUpdateSystem
    {
        private readonly FastRandom _random = new FastRandom();
        private ComponentMapper<Transform2> _transformMapper;
        private ComponentMapper<Raindrop> _raindropMapper;
        private ComponentMapper<Expiry> _expiryMapper;

        // Weather settings (defaults, overridden by Scene)
        private float _minSpawnDelay = 0.2f;
        private float _maxSpawnDelay = 0.4f;
        private int _spawnCount = 100;
        private float _fallVelocity = 500f;
        private Vector2 _dropSize = new Vector2(2, 10);
        private Color _dropColor = Color.White;
        private Vector2 _wind = Vector2.Zero;

        private float _spawnDelay;
        private Level _currentLevel;

        public RainfallSystem()
            : base(Aspect.All(typeof(Transform2), typeof(Raindrop)))
        {
            _spawnDelay = _maxSpawnDelay;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _transformMapper = mapperService.GetMapper<Transform2>();
            _raindropMapper = mapperService.GetMapper<Raindrop>();
            _expiryMapper = mapperService.GetMapper<Expiry>();
        }

        public override void Update(GameTime gameTime)
        {
            var elapsedSeconds = gameTime.GetElapsedSeconds();

            // Update active particles
            foreach (var entityId in ActiveEntities)
            {
                if (_transformMapper.TryGet(entityId, out var transform)
                    && _raindropMapper.TryGet(entityId, out var raindrop))
                {
                    // Apply fall velocity
                    raindrop.Velocity += new Vector2(0, _fallVelocity) * elapsedSeconds;

                    // Apply wind
                    raindrop.Velocity += _wind * elapsedSeconds;

                    // Update position
                    transform.Position += raindrop.Velocity * elapsedSeconds;

                    // Destroy if below screen
                    if (transform.Position.Y >= Config.REAL_VIRTUAL_HEIGHT && !_expiryMapper.Has(entityId))
                    {
                        DestroyEntity(entityId);
                    }
                }
            }

            // Spawn new particles if weather is enabled
            _spawnDelay -= elapsedSeconds;

            var scene = _currentLevel?.GetScene();
            if (scene?.Weather == true && _spawnDelay <= 0)
            {
                for (var q = 0; q < _spawnCount; q++)
                {
                    var position = new Vector2(
                        _random.NextSingle(-200, Config.REAL_VIRTUAL_WIDTH + 200),
                        _random.NextSingle(-240, -480));

                    CreateWeatherDrop(position);
                }

                _spawnDelay = _random.NextSingle(_minSpawnDelay, _maxSpawnDelay);
            }
        }

        private int CreateWeatherDrop(Vector2 position, Vector2 velocity = default(Vector2))
        {
            var entity = CreateEntity();
            entity.Attach(new Transform2(position));
            entity.Attach(new Raindrop
            {
                Velocity = velocity,
                Size = _dropSize,
                Color = _dropColor,
                Type = 0 // can keep as placeholder if Raindrop requires it
            });
            return entity.Id;
        }

        public void SetCurrentLevel(Level level)
        {
            _currentLevel = level;

            var scene = level.GetScene();
            if (scene == null) return;

            _minSpawnDelay = scene.WeatherMinSpawnDelay ?? 0.2f;
            _maxSpawnDelay = scene.WeatherMaxSpawnDelay ?? 0.4f;
            _spawnCount = scene.WeatherSpawnCount ?? 100;
            _fallVelocity = scene.WeatherFallVelocity ?? 500f;

            _dropSize = new Vector2(
                scene.WeatherSizeX ?? 2f,
                scene.WeatherSizeY ?? 10f);

            _wind = new Vector2(
                scene.WeatherWindX ?? 0f,
                scene.WeatherWindY ?? 0f);

            _dropColor = new Color(
                scene.WeatherColorR ?? 255,
                scene.WeatherColorG ?? 255,
                scene.WeatherColorB ?? 255,
                scene.WeatherColorA ?? 255);
        }
    }
}
