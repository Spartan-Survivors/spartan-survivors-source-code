#if TOOLKIT && TOOLKIT_GAME
using BathrobeCore;
using BathrobeCore.Audio;
using BathrobeCore.ECS;
using BathrobeCore.Input;
using BathrobeCore.Utilities;
using ImGuiNET;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using SpartanSurvivors.Shared.Components;
using SpartanSurvivors.Shared.Helpers.ImGuiHelper;
using SpartanSurvivors.Shared.Screens;
using SpartanSurvivors.Shared.Structs;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace SpartanSurvivors.Shared.Helpers
{
    public class DebugOverlay
    {
        private ImGuiRenderer _imguiRenderer;
        private bool _isOpen = true;

        static private RefBool _showHitbox = new RefBool(false);
        static private float _cameraZoom = 1.0f;
        static private bool _godMode = false;

        private InGameScreen InGame { get; }

        public DebugOverlay(Game owner, InGameScreen inGame)
        {
            _imguiRenderer = new ImGuiRenderer(owner);
            _imguiRenderer.RebuildFontAtlas();
            InGame = inGame;
        }

        public void Update()
        {
            var keyboardStateExtended = KeyboardExtended.GetState();
            if (keyboardStateExtended.WasKeyReleased(Keys.F3))
                _isOpen = !_isOpen;
        }

        public void Draw(GameTime gameTime, GraphicsDevice graphicsDevice,
            World world, GameMain game, Entity player, EntityFactory entityFactory,
            RefBool isPaused, Level level,
            int numberOfEnemies, string levelId, double gameDuration, OrthographicCamera camera)
        {
            if (_isOpen)
            {
                // ImGui
                _imguiRenderer.BeforeLayout(gameTime);
                ImGui.DockSpaceOverViewport(ImGui.GetMainViewport(),
                    ImGuiDockNodeFlags.PassthruCentralNode | ImGuiDockNodeFlags.NoDockingOverCentralNode);

                var io = ImGui.GetIO();

                {
                    ImGui.Begin("Statistics");
                    ImGui.Text($"Application average: {1000.0f / io.Framerate:F3} ms");
                    ImGui.Text($"Frame: {io.Framerate:F1} FPS");
                    ImGui.Text($"Volume: {AudioMixer.GetInstance().MasterVolume * 100}/100");
                    ImGui.Text($"Entity count: {world.EntityCount}");
                    ImGui.Text($"Enemies count: {numberOfEnemies}");
                    ImGui.Text($"Current wave index: {level.GetCurrentWaveIndex()}");
                    ImGui.Text($"Current wave name: {level.GetCurrentWave().Name}");

                    int totalMinutes = (int)(gameDuration / 60000);
                    int remainingSeconds = (int)(gameDuration % 60000) / 1000;
                    string timerStr = $"{totalMinutes:D2}:{remainingSeconds:D2}";

                    ImGui.Text($"Timer: {timerStr}");
                    ImGui.End();
                }

                {
                    var playerHealth = player.Get<ShieldComponent>();

                    ImGui.Begin("Debug");

                    if (ImGui.Button(isPaused.Value ? "Resume" : "Pause"))
                    {
                        isPaused.Value = !isPaused.Value;
                        if (isPaused.Value)
                            level.GetMusic()?.Pause();
                        else
                            level.GetMusic()?.Resume();
                    }
                    ImGui.SameLine();
                    if (ImGui.Button("Reload"))
                    {
                        game.GetMainThreadDispatcher().Invoke(() =>
                        {


                            game.LoadGameData();
                            game.ApplyGlobalVariables();
                            game.LoadInGame(levelId);
                        });
                        return;
                    }
                    ImGui.SameLine();
                    if (ImGui.Button("Kill player"))
                    {
                        playerHealth.AddDamage(999999999); // Kill shield
                        playerHealth.AddDamage(999999999); // Kill health
                        return;
                    }
                    if (ImGui.Button("Force Victory"))
                    {
                        InGame.StartVictory();
                    }

                    bool tempShowHitbox = _showHitbox.Value;
                    ImGui.Checkbox("Show Hitbox", ref tempShowHitbox);
                    _showHitbox.Value = tempShowHitbox;
                    ImGui.Text("Camera zoom"); ImGui.SameLine();
                    if (ImGui.DragFloat("##cameraZoom", ref _cameraZoom, 0.01f, 0.01f, 100.0f))
                    {
                        Config.REAL_VIRTUAL_HEIGHT = (int)(Config.VIRTUAL_HEIGHT * _cameraZoom);
                        Config.REAL_VIRTUAL_WIDTH = (int)(Config.VIRTUAL_WIDTH * _cameraZoom);
                        game.GenerateRenderTarget();
                    }
                    ImGui.Text($"Virtual resolution: {Config.REAL_VIRTUAL_WIDTH}X{Config.REAL_VIRTUAL_HEIGHT}");
                    if (ImGui.Button("Open save file folder"))
                    {
                        Process.Start("explorer.exe", Path.GetDirectoryName(Save.SaveFilePath));
                    }

                    ImGui.Text($"Camera Position X: {(int)camera.Position.X} / Y: {(int)camera.Position.Y}");
                    ImGui.Text($"Camera Center X: {(int)camera.Center.X} / Y: {(int)camera.Center.Y}");
                    ImGui.Text($"Camera Real Center X: {(int)camera.RealCenter.X} / Y: {(int)camera.RealCenter.Y}");
                    ImGui.Text($"Camera Viewport X: {(int)camera.GetViewportAdapter().VirtualWidth} / Y: {(int)camera.GetViewportAdapter().VirtualHeight}");
                    ImGui.End();
                }

                {
                    var playerHealth = player.Get<ShieldComponent>();
                    var playerLevel = player.Get<LevelComponent>();
                    var playerTranform = player.Get<Transform2>();

                    ImGui.Begin("Player");
                    ImGui.Text($"X: {(int)playerTranform.Position.X} / Y: {(int)playerTranform.Position.Y}");
                    ImGui.Text($"Shield: {playerHealth.ShieldPoints} / {playerHealth.MaximumShieldPoints}");
                    ImGui.Text($"Health: {playerHealth.Points} / {playerHealth.MaximumPoints}");
                    ImGui.Text($"XP: {playerLevel.Points} / {playerLevel.MaximumPoints}");
                    ImGui.Text($"Level: {playerLevel.Level}");
                    ImGui.Checkbox("God mode", ref _godMode);
                    if (ImGui.Button("Restore shield"))
                    {
                        playerHealth.AddShield(playerHealth.MaximumShieldPoints);
                    }
                    if (ImGui.Button("Restore health"))
                    {
                        playerHealth.AddHealth(playerHealth.MaximumPoints);
                    }
                    if (ImGui.Button("Level Up"))
                    {
                        playerLevel.AddXP(playerLevel.MaximumPoints - playerLevel.Points);
                    }
                    ImGui.End();
                }

                {
                    var weaponManager = player.Get<WeaponComponentManager>();

                    ImGui.Begin("Weapons");

                    var weaponsData = game.GetGameData().Weapons;
                    var defaultWeaponsData = game.GetGameData().DefaultWeapons;
                    for (int i = 0; i < weaponsData.Count; i++)
                    {
                        // First level
                        if (weaponsData[i].FirstLevel)
                        {
                            RenderWeapon(weaponsData[i], weaponManager, defaultWeaponsData);
                            Weapon tempWeapon = weaponsData[i];
                            bool lastChild = false;
                            float offset = 0;

                            while (!lastChild)
                            {
                                if (tempWeapon.EvolutionWeaponId != null && tempWeapon.EvolutionWeaponId.Length > 0)
                                {
                                    var evolutionWeapon = weaponsData.First(x => x.StringId == tempWeapon.EvolutionWeaponId);
                                    if (evolutionWeapon != null)
                                    {
                                        offset += 20.0f;
                                        ImGui.SetCursorPosX(offset);
                                        RenderWeapon(evolutionWeapon, weaponManager, defaultWeaponsData);
                                        tempWeapon = evolutionWeapon;
                                    }
                                    else
                                        lastChild = true;
                                }
                                else
                                    lastChild = true;
                            }
                            ImGui.Separator();
                        }
                    }

                    ImGui.End();
                }

                {
                    var perkManager = player.Get<PerkComponentManager>();

                    ImGui.Begin("Perks");

                    var perksData = game.GetGameData().Perks;
                    for (int i = 0; i < perksData.Count; i++)
                    {
                        // First level
                        if (perksData[i].FirstLevel)
                        {
                            RenderPerk(perksData[i], perkManager);
                            Perk tempWeapon = perksData[i];
                            bool lastChild = false;
                            float offset = 0;

                            while (!lastChild)
                            {
                                if (tempWeapon.EvolutionPerkId != null && tempWeapon.EvolutionPerkId.Length > 0)
                                {
                                    var evolution = perksData.FirstOrDefault(x => x.StringId == tempWeapon.EvolutionPerkId);
                                    if (evolution != null)
                                    {
                                        offset += 20.0f;
                                        ImGui.SetCursorPosX(offset);
                                        RenderPerk(evolution, perkManager);
                                        tempWeapon = evolution;
                                    }
                                    else
                                        lastChild = true;
                                }
                                else
                                    lastChild = true;
                            }
                            ImGui.Separator();
                        }
                    }

                    ImGui.End();
                }

                {
                    var playerTranform = player.Get<Transform2>();

                    ImGui.Begin("Drops");

                    if (ImGui.Button("Spawn Health Drop"))
                        entityFactory.CreateDrop(DropType.HEALTH, playerTranform.Position, InGame.GetLevel().GetMap());

                    if (ImGui.Button("Spawn Level Up Drop"))
                        entityFactory.CreateDrop(DropType.LEVEL_UP, playerTranform.Position, InGame.GetLevel().GetMap());

                    if (ImGui.Button("Spawn Fallout Drop"))
                        entityFactory.CreateDrop(DropType.FALLOUT, playerTranform.Position, InGame.GetLevel().GetMap());

                    if (ImGui.Button("Spawn Teleport Drop"))
                        entityFactory.CreateDrop(DropType.TELEPORT, playerTranform.Position, InGame.GetLevel().GetMap());

                    if (ImGui.Button("Spawn Magnet Drop"))
                        entityFactory.CreateDrop(DropType.MAGNET, playerTranform.Position, InGame.GetLevel().GetMap());

                    if (ImGui.Button("Spawn Damage Boost Drop"))
                        entityFactory.CreateDrop(DropType.DAMAGE_BOOST, playerTranform.Position, InGame.GetLevel().GetMap());

                    if (ImGui.Button("Spawn Speed Boost Drop"))
                        entityFactory.CreateDrop(DropType.SPEED_BOOST, playerTranform.Position, InGame.GetLevel().GetMap());

                    if (ImGui.Button("Spawn Overshield Drop"))
                        entityFactory.CreateDrop(DropType.OVERSHIELD, playerTranform.Position, InGame.GetLevel().GetMap());

                    ImGui.End();
                }

                {
                    ImGui.Begin("Global Bonus");

                    if (ImGui.CollapsingHeader("Player"))
                    {
                        ImGui.Text($"Health Amount: {Global.GlobalStatisticsBonus.PlayerHealthAmountPercentage}%%");
                        ImGui.Text($"Shield Amount: {Global.GlobalStatisticsBonus.PlayerShieldAmountPercentage}%%");
                        ImGui.Text($"Shield Recuperation: {Global.GlobalStatisticsBonus.PlayerShieldRecuperationPercentage}%%");
                        ImGui.Text($"Shield Recuperation Speed: {Global.GlobalStatisticsBonus.PlayerShieldRecuperationSpeedPercentage}%%");
                        ImGui.Text($"Speed: {Global.GlobalStatisticsBonus.PlayerSpeedPercentage}%%");
                        ImGui.Text($"Magnetism: {Global.GlobalStatisticsBonus.PlayerMagnetism}");
                    }

                    if (ImGui.CollapsingHeader("Weapons"))
                    {
                        ImGui.Text($"Damage: {Global.GlobalStatisticsBonus.WeaponDamagePercentage}%%");
                        ImGui.Text($"Speed: {Global.GlobalStatisticsBonus.WeaponSpeedPercentage}%%");
                        ImGui.Text($"Knockback: {Global.GlobalStatisticsBonus.WeaponKnockbackPercentage}%%");
                        ImGui.Text($"Projection per activation: {Global.GlobalStatisticsBonus.WeaponNumberOfProjectile}");
                        ImGui.Text($"Projectile per burst: {Global.GlobalStatisticsBonus.WeaponNumberOfProjectilePerBurst}");
                        ImGui.Text($"Additional burst: {Global.GlobalStatisticsBonus.WeaponNumberOfBurst}");
                        ImGui.Text($"AoE: {Global.GlobalStatisticsBonus.WeaponAoEPercentage}%%");
                        ImGui.Text($"Cooldown: {Global.GlobalStatisticsBonus.WeaponCooldownPercentage}%%");
                        ImGui.Text($"Delay Between Projectile: {Global.GlobalStatisticsBonus.WeaponDelayBetweenProjectilePercentage}%%");
                    }

                    if (ImGui.CollapsingHeader("Waves"))
                    {
                        ImGui.Text($"Health: {Global.GlobalStatisticsBonus.WaveHealthPercentage}%%");
                        ImGui.Text($"Damage: {Global.GlobalStatisticsBonus.WaveDamagePercentage}%%");
                        ImGui.Text($"Speed: {Global.GlobalStatisticsBonus.WaveSpeedPercentage}%%");
                        ImGui.Text($"Knockback resistance: {Global.GlobalStatisticsBonus.WaveKnockbackResistancePercentage}%%");
                        ImGui.Text($"Frequency (Spawn): {Global.GlobalStatisticsBonus.WaveFrequencySpawnPercentage}%%");
                        ImGui.Text($"Amount (Average & Max): {Global.GlobalStatisticsBonus.WaveAmountAverageAndMax}");
                        ImGui.Text($"Damage Cooldown: {Global.GlobalStatisticsBonus.WaveDamageCooldownPercentage}%%");
                        ImGui.Text($"Score value: {Global.GlobalStatisticsBonus.ScorePercentage}%%");
                    }

                    if (ImGui.CollapsingHeader("XP"))
                    {
                        ImGui.Text($"XP value: {Global.GlobalStatisticsBonus.XPPercentage}%%");
                        ImGui.Text($"XP spawn rate: {Global.GlobalStatisticsBonus.XPSpawnRatePercentage}%%");
                    }

                    ImGui.End();
                }

                {
                    var perkManager = player.Get<PerkComponentManager>();
                    ImGui.Begin("Player Bonus");

                    if (ImGui.CollapsingHeader("Player"))
                    {
                        ImGui.Text($"Health Amount: {perkManager.Bonuses.PlayerHealthAmountPercentage}%%");
                        ImGui.Text($"Shield Amount: {perkManager.Bonuses.PlayerShieldAmountPercentage}%%");
                        ImGui.Text($"Shield Recuperation: {perkManager.Bonuses.PlayerShieldRecuperationPercentage}%%");
                        ImGui.Text($"Shield Recuperation Speed: {perkManager.Bonuses.PlayerShieldRecuperationSpeedPercentage}%%");
                        ImGui.Text($"Speed: {perkManager.Bonuses.PlayerSpeedPercentage}%%");
                        ImGui.Text($"Magnetism: {perkManager.Bonuses.PlayerMagnetism}");
                    }

                    if (ImGui.CollapsingHeader("Weapons"))
                    {
                        ImGui.Text($"Damage: {perkManager.Bonuses.WeaponDamagePercentage}%%");
                        ImGui.Text($"Speed: {perkManager.Bonuses.WeaponSpeedPercentage}%%");
                        ImGui.Text($"Knockback: {perkManager.Bonuses.WeaponKnockbackPercentage}%%");
                        ImGui.Text($"Projection per activation: {perkManager.Bonuses.WeaponNumberOfProjectile}");
                        ImGui.Text($"Projectile per burst: {perkManager.Bonuses.WeaponNumberOfProjectilePerBurst}");
                        ImGui.Text($"Aditional burst: {perkManager.Bonuses.WeaponNumberOfBurst}");
                        ImGui.Text($"AoE: {perkManager.Bonuses.WeaponAoEPercentage}%%");
                        ImGui.Text($"Cooldown: {perkManager.Bonuses.WeaponCooldownPercentage}%%");
                        ImGui.Text($"Delay Between Projectile: {perkManager.Bonuses.WeaponDelayBetweenProjectilePercentage}%%");
                    }

                    ImGui.End();
                }

                _imguiRenderer.AfterLayout();
            }
        }

        private void RenderWeapon(Weapon weapon, WeaponComponentManager weaponManager, List<string> defaultWeaponsData)
        {
            bool has = weaponManager.Has(weapon.StringId);
            if (ImGui.Checkbox("##Checkbox" + weapon.StringId, ref has))
            {
                if (has)
                    weaponManager.Attach(new WeaponComponent { Data = weapon });
                else
                    weaponManager.Remove(weapon.StringId);
            }
            ImGui.SameLine();
            ImGui.Text($"{weapon.Name} "
                + (defaultWeaponsData.Contains(weapon.StringId) ? "(Available)" : "")
                + (weaponManager.IsEnabled(weapon.StringId) ? "(Active)" : ""));
        }

        private void RenderPerk(Perk perk, PerkComponentManager perkManager)
        {
            bool has = perkManager.Has(perk.StringId);
            if (ImGui.Checkbox("##Checkbox" + perk.StringId, ref has))
            {
                if (has)
                    perkManager.Attach(new PerkComponent { Data = perk });
                else
                    perkManager.Remove(perk.StringId);
            }
            ImGui.SameLine();
            ImGui.Text($"{perk.Name}" + (perk.Upgrade ? "(Upgrade)" : ""));
        }

        public RefBool GetShowHitbox()
        {
            return _showHitbox;
        }

        public bool GetGodMode()
        {
            return _godMode;
        }
    }
}
#endif