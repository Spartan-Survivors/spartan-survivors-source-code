using BathrobeCore;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using BathrobeCore.Helpers;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Collision;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SpartanSurvivors.Shared.Systems
{
    public struct SpawnTaskResult
    {
        public Enemy Enemy { get; set; }
        public Vector2 Position { get; set; }
    }

    public class SpawnSystem : UpdateSystem
    {
        private static readonly Random RNG = new Random();

        double _waveTimer = 0;
        double _spawnTimer = 0;
        private string[] _enemyStringIdsThisWave;
        private int _lastSpawnSector = -1;
        private int _numberOfEnemiesLastWave = 0;

        private EntityFactory _entityFactory;
        private EnemySystem _enemySystem;

        private OrthographicCamera _camera;

        private GameData _gameData;
        private Level _currentLevel;

        private List<Task<SpawnTaskResult?>> _preSpawnEnemies = new List<Task<SpawnTaskResult?>>();
        private Task _spawnOperation = null;
        private Dispatcher _mainThreadDispatcher = new Dispatcher();

        private bool IsSceneEnding = false;
        public Action OnSceneEnding = null;

        private List<AABB> _spawnAreas = new List<AABB>();
        private readonly object _preSpawnLock = new object();

        // Endless
        private bool _isEndlessMode = false;
        private int _endlessPowerCycleValue = 0;

        public void SetEntityFactory(EntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public void SetEnemySystem(EnemySystem enemySystem)
        {
            _enemySystem = enemySystem;
        }

        public void SetCamera(OrthographicCamera camera)
        {
            _camera = camera;
        }

        public void SetGameData(GameData gameData)
        {
            _gameData = gameData;
        }

        public void SetGameSave(Helpers.SaveData.Data save)
        {
            _isEndlessMode = save.CustomGameEnabled && save.CustomGameEndless;
            _endlessPowerCycleValue = save.CustomGameEndlessPowerCycle;
        }

        public void SetCurrentLevel(Level level)
        {
            _currentLevel = level;
            _spawnTimer = 0;
            _spawnAreas.Clear(); // Clear old areas

            var dataArea = _currentLevel.GetMap().GetDataObjectLayer();
            for (var x = 0; x < dataArea.Objects.Length; x++)
            {
                if (dataArea.Objects[x].Type == "SpawnArea")
                {
                    var spawnAreaObject = dataArea.Objects[x];
                    var spawnAreaObjectSize = new Vector2(spawnAreaObject.Size.Width, spawnAreaObject.Size.Height);

                    _spawnAreas.Add(new AABB(spawnAreaObject.Position, spawnAreaObject.Position + spawnAreaObjectSize));
                }
            }
        }

        public bool ValidSpawnPosition(Vector2 position)
        {
            return _spawnAreas.Any(area => area.Contains(ref position));
        }

        public Vector2? RandomPosition(Vector2 center, float angle)
        {
            int w = Config.REAL_VIRTUAL_WIDTH + RNG.Next(60, 360); // Width of the rectangle
            int h = Config.REAL_VIRTUAL_HEIGHT + RNG.Next(60, 360); // Height of the rectangle
            int p = 2 * (w + h); // Perimeter of the rectangle divided into 6 sectors

            int sector = 5;
            if (angle > 0 && angle < 0.785398f) // 0 - 45
                sector = 2;
            else if (angle > 0 && angle < 2.35619f) // 45 - 135
                sector = 3;
            else if (angle > 0 && angle < Math.PI) // 135 - 180
                sector = 4;
            else if (angle < 0 && angle > -0.785398f) // 0 - (-45)
                sector = 1;
            else if (angle > -2.35619f && angle < -0.785398f) // (-45) - (-135)
                sector = 0;

            int r = RNG.Next(p / 6) + sector * (p / 6); // Random number in selected sector
            int x, y;

            if (r < w)
            {
                x = r;
                y = 0;
            }
            else if (r < w + h)
            {
                x = w;
                y = r - w;
            }
            else if (r < 2 * w + h)
            {
                x = w - (r - w - h);
                y = h;
            }
            else
            {
                x = 0;
                y = h - (r - 2 * w - h);
            }

            // Adjust for center
            x += (int)center.X - w / 2;
            y += (int)center.Y - h / 2;

            var position = new Vector2(x, y);

            // Check if outside the map
            if (!ValidSpawnPosition(position))
                return null;

            return position;
        }

        private Vector2? RandomPosition(Vector2 center)
        {
            int w = Config.REAL_VIRTUAL_WIDTH + RNG.Next(60, 360); // Width of the rectangle
            int h = Config.REAL_VIRTUAL_HEIGHT + RNG.Next(60, 360); // Height of the rectangle
            int p = 2 * (w + h); // Perimeter of the rectangle
            int r = RNG.Next(p); // Random number between 0 and p

            int x, y;

            if (r < w)
            {
                x = r;
                y = 0;
            }
            else if (r < w + h)
            {
                x = w;
                y = r - w;
            }
            else if (r < 2 * w + h)
            {
                x = w - (r - w - h);
                y = h;
            }
            else
            {
                x = 0;
                y = h - (r - 2 * w - h);
            }

            x += (int)center.X - w / 2;
            y += (int)center.Y - h / 2;

            var position = new Vector2(x, y);

            // Check if outside the map
            if (!ValidSpawnPosition(position))
                return null;

            return position;
        }

        private Vector2? RandomPositionBySector(Vector2 center)
        {
            int w = Config.REAL_VIRTUAL_WIDTH + 60; // Width of the rectangle
            int h = Config.REAL_VIRTUAL_HEIGHT + 60; // Height of the rectangle
            int p = 2 * (w + h); // Perimeter of the rectangle divided into 6 sectors

            int sector;
            do
            {
                sector = RNG.Next(6); // Random sector between 0 and 7
            }
            while (sector == _lastSpawnSector);

            int r = RNG.Next(p / 6) + sector * (p / 6); // Random number in selected sector
            int x, y;

            if (r < w)
            {
                x = r;
                y = 0;
            }
            else if (r < w + h)
            {
                x = w;
                y = r - w;
            }
            else if (r < 2 * w + h)
            {
                x = w - (r - w - h);
                y = h;
            }
            else
            {
                x = 0;
                y = h - (r - 2 * w - h);
            }

            // Adjust for center
            x += (int)center.X - w / 2;
            y += (int)center.Y - h / 2;

            var position = new Vector2(x, y);

            // Check if outside the map
            if (!ValidSpawnPosition(position))
                return null;

            return position;
        }

        private SpawnTaskResult? RandomEnemy()
        {
            if (_enemyStringIdsThisWave.Length == 0)
                return null; // Abort spawn if no enemies

            string randomEnemyStringId = _enemyStringIdsThisWave[RNG.Next(_enemyStringIdsThisWave.Length)];
            Enemy enemy = _gameData.EnemiesDictionary[randomEnemyStringId];

            Vector2? position;
            switch ((WaveZone)_currentLevel.GetCurrentWave().Zone)
            {
                case WaveZone.Rotative:
                    position = RandomPositionBySector(_camera.RealCenter);
                    break;
                default: // Full
                    position = RandomPosition(_camera.RealCenter);
                    break;
            }

            if (!position.HasValue)
                return null; // Abort spawn if position is invalid

            return new SpawnTaskResult
            {
                Enemy = enemy,
                Position = position.Value
            };
        }

        private void PrepareSpawn()
        {
            // Enemy type
            var task = Task.Run(() => RandomEnemy());
            lock (_preSpawnLock)
            {
                _preSpawnEnemies.Add(task);
            }
        }

        private void Spawn()
        {
            Task<SpawnTaskResult?>[] snapshot;

            lock (_preSpawnLock)
            {
                if (_spawnOperation != null || _preSpawnEnemies.Count == 0 || !_preSpawnEnemies.Last().IsCompleted)
                    return;

                snapshot = _preSpawnEnemies.ToArray();
                _spawnOperation = Task.CompletedTask;
            }

            _spawnOperation = Task.Run(async () =>
            {
                try
                {
                    await Task.WhenAll(snapshot).ConfigureAwait(false);

                    foreach (var t in snapshot)
                    {
                        if (t.Result.HasValue)
                        {
                            var res = t.Result.Value;
                            _mainThreadDispatcher.Invoke(() =>
                            {
                                _entityFactory.CreateEnemy(res.Position, res.Enemy);
                            });
                        }
                    }
                }
                finally
                {
                    _mainThreadDispatcher.Invoke(() =>
                    {
                        lock (_preSpawnLock)
                        {
                            foreach (var s in snapshot)
                                _preSpawnEnemies.Remove(s);

                            _spawnOperation = null;
                        }
                    });
                }
            });
        }

        public override void Update(GameTime gameTime)
        {
            if (_camera == null || IsSceneEnding == true)
                return;

            // Start of a wave, spawn the minimum directly at once
            if (_waveTimer == 0.0)
            {
                var wave = _currentLevel.GetCurrentWave();

                var min = wave.MinimumEntities + (wave.MinMaxNotAffectedModificator ? 0 : Global.GlobalStatisticsBonus.WaveAmountAverageAndMax);
                if (_isEndlessMode && !wave.MinMaxNotAffectedModificator)
                    min = (int)(min + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, min));

                _numberOfEnemiesLastWave = _enemySystem.GetNumberOfEnemies();
                _enemyStringIdsThisWave = wave.Enemies
                    .SelectMany(waveEnemy => Enumerable.Repeat(waveEnemy.EnemyStringId, waveEnemy.Weight))
                    .ToArray();
                _lastSpawnSector = RNG.Next(8);

                // Spawn drops
                if (wave.EnableDrop && RNG.Next(100) < wave.DropSpawnPercentage)
                    _entityFactory.CreateDrop((DropType)wave.DropIds[RNG.Next(wave.DropIds.Count)], _camera.RealCenter, _currentLevel.GetMap());

                // Spawn entities
                for (var i = 0; i < min; i++)
                    PrepareSpawn();
                _spawnTimer = 0;
            }

            // Manage the wave duration
            _waveTimer += gameTime.ElapsedGameTime.TotalMilliseconds;
            if (_waveTimer >= _currentLevel.GetCurrentWave().Duration)
            {
                if (_currentLevel.NextWave())
                {
                    _waveTimer = 0;
                    _spawnTimer = 0;
                }
                else if (_isEndlessMode)
                {
                    // Reset to first wave and apply power cycle scaling
                    _currentLevel.ResetWaves();
                    _waveTimer = 0;
                    _spawnTimer = 0;
                    Global.GlobalEndlessPowerCyclePercentage += _endlessPowerCycleValue;
                }
                else
                {
                    if (_enemySystem.GetNumberOfEnemies() <= 0 && OnSceneEnding != null)
                        SceneEnding();
                    return;
                }
            }

            _spawnTimer += gameTime.ElapsedGameTime.TotalMilliseconds;
            if (_spawnTimer >= _currentLevel.GetCurrentWave().Frequency
                + MathExtended.Percentage(Global.GlobalStatisticsBonus.WaveFrequencySpawnPercentage, _currentLevel.GetCurrentWave().Frequency))
            {
                float t = (float)_waveTimer / _currentLevel.GetCurrentWave().Duration;

                switch ((WaveCurve)_currentLevel.GetCurrentWave().Curve)
                {
                    case WaveCurve.EaseIn:
                        t = MathExtended.EaseIn(t);
                        break;
                    case WaveCurve.EaseOut:
                        t = MathExtended.EaseOut(t);
                        break;
                    case WaveCurve.EaseInOut:
                        t = MathExtended.EaseInOut(t);
                        break;
                    default:
                        break;
                }

                var currentWave = _currentLevel.GetCurrentWave();
                var min = currentWave.MinimumEntities + (currentWave.MinMaxNotAffectedModificator ? 0 : Global.GlobalStatisticsBonus.WaveAmountAverageAndMax);
                var max = currentWave.MaximumEntities + (currentWave.MinMaxNotAffectedModificator ? 0 : Global.GlobalStatisticsBonus.WaveAmountAverageAndMax);
                if (_isEndlessMode && !currentWave.MinMaxNotAffectedModificator)
                {
                    min = (int)(min + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, min));
                    max = (int)(max + MathExtended.Percentage(Global.GlobalEndlessPowerCyclePercentage, max));
                }

                var moreEntities = (int)Math.Round(MathExtended.Lerp(0, max - min, t));

                // Calculate number to spawn
                var entitiesToSpawn = (min + moreEntities) - (GetNumberOfEnemiesThisWave() + _preSpawnEnemies.Count);
                if (entitiesToSpawn < 0)
                    entitiesToSpawn = 0;

                for (var i = 0; i < entitiesToSpawn; i++)
                    PrepareSpawn();
                _spawnTimer = 0;
            }

            Spawn();
            if (_mainThreadDispatcher.Count > 3)
            {
                _mainThreadDispatcher.WorkOnce();
                _mainThreadDispatcher.WorkOnce();
                _mainThreadDispatcher.WorkOnce();
            }
            else
                _mainThreadDispatcher.WorkLoop();
        }

        public int GetNumberOfEnemiesThisWave()
        {
            int enemies = _enemySystem.GetNumberOfEnemies() - _numberOfEnemiesLastWave;
            if (enemies < 0)
            {
                enemies = 0;
                _numberOfEnemiesLastWave = 0;
            }

            return enemies;
        }

        public void SceneEnding()
        {
            IsSceneEnding = true;
            OnSceneEnding();
        }
    }
}
