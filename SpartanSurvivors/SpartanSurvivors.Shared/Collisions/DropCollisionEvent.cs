using BathrobeCore;
using BathrobeCore.Helpers;
using Microsoft.Xna.Framework;
using nkast.Aether.Physics2D.Dynamics;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Screens;
using SpartanSurvivors.Shared.Structs;
using System;
using System.Linq;

namespace SpartanSurvivors.Shared.Collisions
{
    public class DropCollisionEvent : CollisionEvent
    {
        private static readonly Random RNG = new Random();
        private InGameScreen _inGameScreen;
        private Dispatcher _dispatcher;

        public DropCollisionEvent(BathrobeCore.ECS.World world, InGameScreen inGameScreen, int playerId, Dispatcher dispatcher)
            : base(world, playerId)
        {
            _inGameScreen = inGameScreen;
            _dispatcher = dispatcher;
        }

        protected override bool InternalEvent(CollisionEventData entityA, CollisionEventData entityB, Vector2 point)
        {
            if (entityA.Id == _playerId && !entityA.Fixture.IsSensor && entityB.Entity.Has<DropComponent>())
            {
                var drop = entityB.Entity.Get<DropComponent>();
                var playerEntity = _world.GetEntity(_playerId);

                switch (drop.DropType)
                {
                    case DropType.HEALTH:
                        {
                            var shieldComponent = playerEntity.Get<ShieldComponent>();
                            shieldComponent.AddHealth(shieldComponent.MaximumPoints);
                            shieldComponent.AddShield(shieldComponent.MaximumShieldPoints);
                            break;
                        }
                    case DropType.LEVEL_UP:
                        {
                            var levelComponent = playerEntity.Get<LevelComponent>();
                            var points = levelComponent.Points;
                            levelComponent.AddXP(levelComponent.MaximumPoints - levelComponent.Points);
                            levelComponent.AddXP(points);
                            break;
                        }
                    case DropType.FALLOUT:
                        {
                            _dispatcher.Invoke(() =>
                            {
                                _inGameScreen.GetEnemySystem().KillAll();
                            });
                            break;
                        }
                    case DropType.TELEPORT:
                        {
                            var level = _inGameScreen.GetLevel();
                            var map = level?.GetMap();
                            var dataLayer = map?.GetDataObjectLayer();

                            // Get all spawn areas
                            var spawnAreas = dataLayer?.Objects.Where(x => x.Type == "SpawnArea").ToList();

                            // Randomly select one of the spawn areas
                            var randomSpawnArea = spawnAreas[RNG.Next(spawnAreas.Count)];

                            var spawnAreaObjectSize = new RectangleF(randomSpawnArea.Position.X, randomSpawnArea.Position.Y, randomSpawnArea.Size.Width, randomSpawnArea.Size.Height);
                            var position = MathExtended.GetRandomPositionInRectangle(spawnAreaObjectSize);


                            _dispatcher.Invoke(() =>
                            {
                                var bodyComponent = playerEntity.Get<Body>();
                                bodyComponent.Position = position / Config.PHYSICS_ENGINE_SCALE;
                            });
                            break;
                        }
                    case DropType.MAGNET:
                        {
                            _dispatcher.Invoke(() =>
                            {
                                var perkComponent = playerEntity.Get<PerkComponentManager>();
                                perkComponent.AdditionalMagnetism = 9999;
                                perkComponent.CalculateBonuses();
                            });
                            break;
                        }
                    case DropType.DAMAGE_BOOST:
                        {
                            _dispatcher.Invoke(() =>
                            {
                                var perkManager = playerEntity.Get<PerkComponentManager>();
                                perkManager.Remove("DropDamageBoost"); // If already exist, delete it

                                var newPerkData = new Perk
                                {
                                    WeaponDamagePercentage = ResourceManager.DROP_DAMAGE_BOOST_VALUE,
                                    Duration = ResourceManager.DROP_DAMAGE_BOOST_DURATION,
                                    StringId = "DropDamageBoost",
                                    Global = true
                                };
                                perkManager.Attach(new PerkComponent { Data = newPerkData });

                                // Overlay
                                _inGameScreen.GetGame().GetWebView().SendOverlayEffect(
                                    "DropDamageBoost",
                                    ResourceManager.DROP_DAMAGE_BOOST_R,
                                    ResourceManager.DROP_DAMAGE_BOOST_G,
                                    ResourceManager.DROP_DAMAGE_BOOST_B,
                                    ResourceManager.DROP_DAMAGE_BOOST_A / 255,
                                    ResourceManager.DROP_DAMAGE_BOOST_DURATION
                                );
                            });
                            break;
                        }
                    case DropType.SPEED_BOOST:
                        {
                            _dispatcher.Invoke(() =>
                            {
                                var perkManager = playerEntity.Get<PerkComponentManager>();
                                perkManager.Remove("DropSpeedBoost"); // If already exist, delete it

                                var newPerkData = new Perk
                                {
                                    PlayerSpeedPercentage = ResourceManager.DROP_SPEED_BOOST_VALUE,
                                    Duration = ResourceManager.DROP_SPEED_BOOST_DURATION,
                                    StringId = "DropSpeedBoost",
                                    Global = true
                                };
                                perkManager.Attach(new PerkComponent { Data = newPerkData });

                                // Overlay
                                _inGameScreen.GetGame().GetWebView().SendOverlayEffect(
                                    "DropSpeedBoost",
                                    ResourceManager.DROP_SPEED_BOOST_R,
                                    ResourceManager.DROP_SPEED_BOOST_G,
                                    ResourceManager.DROP_SPEED_BOOST_B,
                                    ResourceManager.DROP_SPEED_BOOST_A / 255,
                                    ResourceManager.DROP_SPEED_BOOST_DURATION
                                );
                            });
                            break;
                        }
                    case DropType.OVERSHIELD:
                        {
                            _dispatcher.Invoke(() =>
                            {
                                var shield = playerEntity.Get<ShieldComponent>();
                                shield.AddOvershield(ResourceManager.DROP_OVERSHIELD_VALUE, ResourceManager.DROP_OVERSHIELD_VALUE, ResourceManager.DROP_OVERSHIELD_DECAY, ResourceManager.DROP_OVERSHIELD_TIMER);
                            });
                            break;
                        }
                    default:
                        break;
                }

                _inGameScreen.GetGame().GetWebView().SendDropDelete(drop.Id);
                entityB.Entity.Get<AudioSourceEffectComponent>()?.Play(ResourceManager.MIXER[(int)Mixer.UI]);
                _dispatcher.Invoke(() => _world.DestroyEntity(entityB.Id));
                return true;
            }

            return false;
        }
    }
}
