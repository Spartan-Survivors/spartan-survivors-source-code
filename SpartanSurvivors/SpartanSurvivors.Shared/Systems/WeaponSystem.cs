using BathrobeCore;
using BathrobeCore.Audio;
using BathrobeCore.ECS;
using BathrobeCore.ECS.Systems;
using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Components.WeaponData;
using SpartanSurvivors.Shared.Helpers;
using SpartanSurvivors.Shared.Structs;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace SpartanSurvivors.Shared.Systems
{
    public class WeaponSystem : EntityProcessingSystem
    {
        private static readonly Random RNG = new Random();
        private ComponentMapper<WeaponComponentManager> _weaponMapper;
        private ComponentMapper<PerkComponentManager> _perkComponentManagerMapper;

        private EntityFactory _entityFactory;
        private GameData _gameData;

        public WeaponSystem(GameData gameData)
            : base(Aspect.All(typeof(WeaponComponentManager)))
        {
            _gameData = gameData;
        }

        public void SetEntityFactory(EntityFactory entityFactory)
        {
            _entityFactory = entityFactory;
        }

        public override void Initialize(IComponentMapperService mapperService)
        {
            _weaponMapper = mapperService.GetMapper<WeaponComponentManager>();
            _perkComponentManagerMapper = mapperService.GetMapper<PerkComponentManager>();
        }

        private void Active(WeaponComponent weapon, Structs.Perk perkBonus)
        {
            // Can fire? Check the delay
            if (weapon.InAction == false
                && weapon.ReloadDelayTimer
                    >= weapon.Data.ReloadDelay
                        + MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponCooldownPercentage, weapon.Data.ReloadDelay)
                        + MathExtended.Percentage(perkBonus.WeaponCooldownPercentage, weapon.Data.ReloadDelay))
            {
                weapon.InAction = true;

                if (weapon.Data.IsAudioOncePerActivation == true && weapon.Data.Sounds.Count > 0 && _gameData != null)
                {
                    var soundEffect = ResourceManager.GetInstance().LoadSoundEffect(_entityFactory.GetContentManager(), weapon.Data.Sounds[RNG.Next(weapon.Data.Sounds.Count)]);
                    AudioMixer.GetInstance().Play(soundEffect, weapon.IsPrimary ? ResourceManager.MIXER[(int)Mixer.WeaponMain] : ResourceManager.MIXER[(int)Mixer.WeaponAdditional]);
                }
            }
        }

        private void Reset(WeaponComponent weapon, Structs.Perk perkBonus)
        {
            if (weapon.Data.Type == (int)WeaponType.Area && weapon.InAction)
            {
                weapon.InAction = false;
                weapon.ReloadDelayTimer = 0;
            }
            else if (weapon.ProjectileCount >= weapon.Data.NumberOfProjectile
                        + (weapon.Data.ProjectileType == (int)WeaponProjectionType.Burst ? Global.GlobalStatisticsBonus.WeaponNumberOfProjectilePerBurst + perkBonus.WeaponNumberOfProjectilePerBurst
                                                                                         : Global.GlobalStatisticsBonus.WeaponNumberOfProjectile + perkBonus.WeaponNumberOfProjectile))
            {
                weapon.ProjectileCount = 0;
                weapon.ProjectileDelayTimer = 0;

                if (weapon.Data.ProjectileType == (int)WeaponProjectionType.Burst)
                {
                    weapon.BurstCount++;
                    weapon.BurstDelayTimer = 0;
                    weapon.BurstProjectileDirection = Vector2.Zero;
                    if (weapon.BurstCount >= weapon.Data.NumberOfBurst
                        + (weapon.Data.ProjectileType == (int)WeaponProjectionType.Burst ? Global.GlobalStatisticsBonus.WeaponNumberOfBurst + perkBonus.WeaponNumberOfBurst : 0))
                    {
                        weapon.BurstCount = 0;
                        weapon.BurstDelayTimer = 0;

                        weapon.InAction = false;
                        weapon.ReloadDelayTimer = 0;
                    }
                }
                else
                {
                    weapon.InAction = false;
                    weapon.ReloadDelayTimer = 0;
                }
            }
        }

        public override void Process(GameTime gameTime, int entityId)
        {
            var entity = GetEntity(entityId);
            var weaponManager = _weaponMapper.Get(entity);

            if (weaponManager == null)
                return;

            var perkManager = _perkComponentManagerMapper.Get(entity);
            var perkBonus = perkManager != null ? perkManager.Bonuses : new Structs.Perk();

            var transform = entity.Get<Transform2>();
            var lookDirection = Facing.Right;
            var orientation = Vector2.Zero;

            bool firedByEnemy = false;
            if (entity.Has<PlayerComponent>())
            {
                var p = entity.Get<PlayerComponent>();
                lookDirection = p.Facing;
                orientation = p.Orientation;
            }
            else if (entity.Has<EnemyComponent>())
            {
                var e = entity.Get<EnemyComponent>();
                lookDirection = e.Facing;
                orientation = e.Orientation;
                firedByEnemy = true;
            }

            var totalMilliseconds = (float)gameTime.ElapsedGameTime.TotalMilliseconds;

            foreach (var weapon in weaponManager.All().Where(w => w.Enabled))
            {
                weapon.ReloadDelayTimer += totalMilliseconds;

                Active(weapon, perkBonus);

                if (weapon.InAction)
                {
                    weapon.ProjectileDelayTimer += totalMilliseconds;

                    if (weapon.Data.ProjectileType == (int)WeaponProjectionType.Burst)
                    {
                        weapon.BurstDelayTimer += totalMilliseconds;

                        if (weapon.BurstDelayTimer < weapon.Data.DelayBetweenBurst)
                            continue;
                        else if (weapon.ProjectileCount == 0) // First shoot
                        {
                            if (weapon.Data.SoundOncePerBurst == true && weapon.Data.Sounds.Count > 0 && _gameData != null)
                            {
                                var soundEffect = ResourceManager.GetInstance().LoadSoundEffect(_entityFactory.GetContentManager(), weapon.Data.Sounds[RNG.Next(weapon.Data.Sounds.Count)]);
                                AudioMixer.GetInstance().Play(soundEffect, weapon.IsPrimary ? ResourceManager.MIXER[(int)Mixer.WeaponMain] : ResourceManager.MIXER[(int)Mixer.WeaponAdditional]);
                            }
                        }
                    }

                    if (weapon.Data.Type == (int)WeaponType.Area)
                    {
                        var weaponCopy = weapon.Clone();
                        _entityFactory.CreateWeaponArea(transform.Position, lookDirection, weaponCopy.Data, entity, firedByEnemy, 0, false, perkBonus);
                    }
                    else if (weapon.ProjectileDelayTimer
                            >= weapon.Data.DelayBetweenProjectiles
                            + MathExtended.Percentage(Global.GlobalStatisticsBonus.WeaponDelayBetweenProjectilePercentage, weapon.Data.DelayBetweenProjectiles)
                            + MathExtended.Percentage(perkBonus.WeaponDelayBetweenProjectilePercentage, weapon.Data.DelayBetweenProjectiles))
                    {
                        weapon.ProjectileDelayTimer = 0;

                        var loopIt = 1;

                        // If DelayBetweenProjectiles is 0, create all projectiles once
                        if (weapon.Data.DelayBetweenProjectiles == 0)
                            loopIt = weapon.Data.NumberOfProjectile;

                        for (var i = 0; i < loopIt; i++)
                        {
                            var positionCopy = new Vector2(transform.Position.X, transform.Position.Y);
                            var lookDirectionCopy = lookDirection;
                            var orientationCopy = orientation;
                            var newEntity = _entityFactory.GetWorld().CreateEntity();

                            var dir = WeaponHelper.CalculateProjectileDirection(_entityFactory, weapon, positionCopy, lookDirectionCopy, orientationCopy);
                            var weaponCopy = weapon.Clone();
                            _ = Task.Run(() => _entityFactory.CreateWeaponProjectile(newEntity, positionCopy, lookDirectionCopy, orientationCopy, weaponCopy, weaponCopy.ProjectileCount, dir, firedByEnemy, perkBonus));

                            weapon.ProjectileCount++;
                        }
                    }

                    Reset(weapon, perkBonus);
                }
            }

            weaponManager.InternalUpdate();
        }
    }
}
