using Microsoft.Xna.Framework;
using System.Collections.Generic;
using System.Linq;

namespace SpartanSurvivors.Shared.Components
{
    public class PerkComponentManager
    {
        private readonly Dictionary<string, PerkComponent> _componentsByName = new Dictionary<string, PerkComponent>();

        public Structs.Perk Bonuses { get; private set; }
        public bool BonusesDirt { get; set; } = true;
        public int AdditionalMagnetism { get; set; } = 0;

        public void Attach(PerkComponent component)
        {
            if (!_componentsByName.ContainsKey(component.Data.StringId))
            {
                _componentsByName.Add(component.Data.StringId, component);
                CalculateBonuses();
            }
        }

        public bool Has(string name)
        {
            return _componentsByName.ContainsKey(name);
        }

        public bool IsEnabled(string name)
        {
            return _componentsByName[name].Enabled;
        }

        public PerkComponent Get(string name)
        {
            return _componentsByName[name];
        }

        public List<PerkComponent> All()
        {
            return _componentsByName.Select(pair => pair.Value).ToList();
        }

        public List<PerkComponent> AllFirstLevel()
        {
            return _componentsByName.Where(x => x.Value.Data.FirstLevel == true).Select(pair => pair.Value).ToList();
        }

        public void Update(GameTime gameTime, GameMain game)
        {
            var components = _componentsByName.ToList();
            components.ForEach(pair =>
            {
                var component = pair.Value;
                if (component.Enabled && component.Data.Duration > 0)
                {
                    component.Data.DurationTimer += gameTime.ElapsedGameTime.TotalMilliseconds;
                    if (component.Data.DurationTimer >= component.Data.Duration) // Expired, delete it
                    {
                        Remove(pair.Key);
                        game.GetWebView().SendStopOverlayEffect(pair.Key);
                    }
                }
            });
        }

        public void Remove(string name)
        {
            _componentsByName.Remove(name);
            CalculateBonuses();
        }

        public void CalculateBonuses()
        {
            var components = _componentsByName.ToList();

            // Calculate global bonuses
            Global.GlobalStatisticsBonus = new Structs.Perk(); // ToDo: Reset because only one player, but with multiple it is a problem
            components.ForEach(pair =>
            {
                if (pair.Value.Enabled && pair.Value.Data.Global)
                {
                    // Player properties that may be affected
                    Global.GlobalStatisticsBonus.PlayerHealthAmountPercentage += pair.Value.Data.PlayerHealthAmountPercentage;
                    Global.GlobalStatisticsBonus.PlayerShieldAmountPercentage += pair.Value.Data.PlayerShieldAmountPercentage;
                    Global.GlobalStatisticsBonus.PlayerShieldRecuperationPercentage += pair.Value.Data.PlayerShieldRecuperationPercentage;
                    Global.GlobalStatisticsBonus.PlayerShieldRecuperationSpeedPercentage += pair.Value.Data.PlayerShieldRecuperationSpeedPercentage;
                    Global.GlobalStatisticsBonus.PlayerSpeedPercentage += pair.Value.Data.PlayerSpeedPercentage;
                    Global.GlobalStatisticsBonus.PlayerMagnetism += pair.Value.Data.PlayerMagnetism;

                    // Weapon properties that can be affected
                    Global.GlobalStatisticsBonus.WeaponDamagePercentage += pair.Value.Data.WeaponDamagePercentage;
                    Global.GlobalStatisticsBonus.WeaponSpeedPercentage += pair.Value.Data.WeaponSpeedPercentage;
                    Global.GlobalStatisticsBonus.WeaponKnockbackPercentage += pair.Value.Data.WeaponKnockbackPercentage;
                    Global.GlobalStatisticsBonus.WeaponNumberOfProjectile += pair.Value.Data.WeaponNumberOfProjectile;
                    Global.GlobalStatisticsBonus.WeaponNumberOfProjectilePerBurst += pair.Value.Data.WeaponNumberOfProjectilePerBurst;
                    Global.GlobalStatisticsBonus.WeaponNumberOfBurst += pair.Value.Data.WeaponNumberOfBurst;
                    Global.GlobalStatisticsBonus.WeaponAoEPercentage += pair.Value.Data.WeaponAoEPercentage;
                    Global.GlobalStatisticsBonus.WeaponCooldownPercentage += pair.Value.Data.WeaponCooldownPercentage;
                    Global.GlobalStatisticsBonus.WeaponDelayBetweenProjectilePercentage += pair.Value.Data.WeaponDelayBetweenProjectilePercentage;

                    // Properties of enemies & waves that can be affected
                    Global.GlobalStatisticsBonus.WaveDamagePercentage += pair.Value.Data.WaveDamagePercentage;
                    Global.GlobalStatisticsBonus.WaveSpeedPercentage += pair.Value.Data.WaveSpeedPercentage;
                    Global.GlobalStatisticsBonus.WaveHealthPercentage += pair.Value.Data.WaveHealthPercentage;
                    Global.GlobalStatisticsBonus.WaveKnockbackResistancePercentage += pair.Value.Data.WaveKnockbackResistancePercentage;
                    Global.GlobalStatisticsBonus.WaveFrequencySpawnPercentage += pair.Value.Data.WaveFrequencySpawnPercentage;
                    Global.GlobalStatisticsBonus.WaveAmountAverageAndMax += pair.Value.Data.WaveAmountAverageAndMax;
                    Global.GlobalStatisticsBonus.WaveDamageCooldownPercentage += pair.Value.Data.WaveDamageCooldownPercentage;

                    Global.GlobalStatisticsBonus.XPPercentage += pair.Value.Data.XPPercentage;
                    Global.GlobalStatisticsBonus.XPSpawnRatePercentage += pair.Value.Data.XPSpawnRatePercentage;
                    Global.GlobalStatisticsBonus.ScorePercentage += pair.Value.Data.ScorePercentage;
                }
            });

            // Calculate local bonuses
            Bonuses = new Structs.Perk(); // Reset
            BonusesDirt = true;
            components.ForEach(pair =>
            {
                if (pair.Value.Enabled && !pair.Value.Data.Global)
                {
                    // Player properties that may be affected
                    Bonuses.PlayerHealthAmountPercentage += pair.Value.Data.PlayerHealthAmountPercentage;
                    Bonuses.PlayerShieldAmountPercentage += pair.Value.Data.PlayerShieldAmountPercentage;
                    Bonuses.PlayerShieldRecuperationPercentage += pair.Value.Data.PlayerShieldRecuperationPercentage;
                    Bonuses.PlayerShieldRecuperationSpeedPercentage += pair.Value.Data.PlayerShieldRecuperationSpeedPercentage;
                    Bonuses.PlayerSpeedPercentage += pair.Value.Data.PlayerSpeedPercentage;
                    Bonuses.PlayerMagnetism += pair.Value.Data.PlayerMagnetism;

                    // Weapon properties that can be affected
                    Bonuses.WeaponDamagePercentage += pair.Value.Data.WeaponDamagePercentage;
                    Bonuses.WeaponSpeedPercentage += pair.Value.Data.WeaponSpeedPercentage;
                    Bonuses.WeaponKnockbackPercentage += pair.Value.Data.WeaponKnockbackPercentage;
                    Bonuses.WeaponNumberOfProjectile += pair.Value.Data.WeaponNumberOfProjectile;
                    Bonuses.WeaponNumberOfProjectilePerBurst += pair.Value.Data.WeaponNumberOfProjectilePerBurst;
                    Bonuses.WeaponNumberOfBurst += pair.Value.Data.WeaponNumberOfBurst;
                    Bonuses.WeaponAoEPercentage += pair.Value.Data.WeaponAoEPercentage;
                    Bonuses.WeaponCooldownPercentage += pair.Value.Data.WeaponCooldownPercentage;
                    Bonuses.WeaponDelayBetweenProjectilePercentage += pair.Value.Data.WeaponDelayBetweenProjectilePercentage;
                }
            });
            Bonuses.PlayerMagnetism += AdditionalMagnetism;
        }
    }
}
