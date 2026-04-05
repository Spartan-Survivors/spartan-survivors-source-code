using SpartanSurvivors.Shared;
using Steamworks;
using System;
using System.Diagnostics;
using System.Windows.Forms;

namespace SpartanSurvivors.Windows
{
    public class Steamworks : GamePlatformAPI, IDisposable
    {
        private readonly AppId_t APP_ID = (AppId_t)3997630;
        private bool m_bInitialized;

        public void Dispose()
        {
            SteamAPI.Shutdown();
        }

        public override bool Initialize()
        {
            try
            {
                if (SteamAPI.RestartAppIfNecessary(APP_ID))
                {
                    Console.Out.WriteLine("Game wasn't started by Steam-client. Restarting.");
                    return false;
                }

                m_bInitialized = SteamAPI.Init();
                if (!m_bInitialized)
                {
                    Debug.WriteLine(
                        "[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.",
                        this);
                    return false;
                }

                SteamUserStats.RequestCurrentStats();

                // Load stats
                SteamUserStats.GetStat("NumKill", out m_nTotalKill);
                SteamUserStats.GetStat("NumKillMelee", out m_nTotalMeleeKill);

                // Setup achievements
                Achievement.THANKS_BATHROBE = "BATHROBE";
                Achievement.I_NEED_A_WEAPON = "NEED_WEAPON";
                Achievement.WERE_IT_SO_EASY = "WERE_IT_SO_EASY";
                Achievement.YOU_KNOW_HOW_EXPENSIVE_THIS_GEAR_IS_SON = "EXPENSIVE_GEAR";
                Achievement.I_THOUGHT_YOU_WHERE_STRONGER = "YOU_WERE_STRONGER";
                Achievement.ROOKIE = "ROOKIE";
                Achievement.SOLDIER = "SOLDIER";
                Achievement.SPARTAN = "SPARTAN";
                Achievement.LEGEND = "LEGEND";
                Achievement.MYTH = "MYTH";
                Achievement.HAVE_FUN = "HAVE_FUN";
                Achievement.NOT_BAD = "NOT_BAD";
                Achievement.IMPRESSIVE = "IMPRESSIVE";
                Achievement.HAIL_TO_THE_KING = "HAIL_TO_THE_KING";
                Achievement.DEMON = "DEMON";
                Achievement.FORERUNNER = "FORERUNNER";
                Achievement.RECLAIMER = "RECLAIMER";
                Achievement.APEX_PREDATOR_INCOMING = "APEX_PREDATOR";
                Achievement.BLOODBATH = "BLOODBATH";
                Achievement.OOHRAH = "OOHRAH";
                Achievement.WORT = "WORT_WORT_WORT";
                Achievement.OH_THATS_HOW_YOU_SURVIVED = "YOU_SURVIVED";
                Achievement.BRAWLER = "BRAWLER";
                Achievement.THE_GREAT_JOURNEY = "THE_GREAT_JOURNEY";
                Achievement.SURVIVOR = "SURVIVOR";
                Achievement.INFECTION = "INFECTION";
                Achievement.ENDGAME = "ENDGAME";
            }
            catch (DllNotFoundException e)
            {
                MessageBox.Show(
                    "Steamworks.NET could not find the steam_api.dll. Please ensure that it is located in the same directory as the executable.",
                    "Steamworks Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Console.WriteLine("[Steamworks.NET] Could not load steam_api.dll: " + e);
                return false;
            }
            catch (Exception e)
            {
                MessageBox.Show(
                    "An error occurred while initializing Steamworks.NET. " + e,
                    "Steamworks Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                Console.WriteLine("[Steamworks.NET] General exception on Init: " + e);
                return false;
            }

            return true;
        }

        public override string GetUsername()
        {
            return SteamFriends.GetPersonaName();
        }

        public override void Update()
        {
            if (!m_bInitialized)
                return;

            SteamAPI.RunCallbacks();
        }

        public override void UnlockAchievement(string id)
        {
            if (m_bInitialized)
            {
                bool achievementCompleted;
                SteamUserStats.GetAchievement(id, out achievementCompleted);

                if (achievementCompleted == false)
                {
                    if (SteamUserStats.SetAchievement(id) == false)
                    {
                        Debug.WriteLine("SetAchievement Failed " + id);
                        return;
                    }

                    SteamUserStats.StoreStats();
                }
            }
        }

        private void SetStat(string id, int value)
        {
            SteamUserStats.SetStat(id, value);
            SteamUserStats.StoreStats();
        }

        public override void IncreaseKill(int value)
        {
            m_nTotalKill += value;
            SetStat("NumKill", m_nTotalKill);

            switch (m_nTotalKill)
            {
                case 100000:
                    UnlockAchievement(Achievement.APEX_PREDATOR_INCOMING);
                    break;
                case 1000000:
                    UnlockAchievement(Achievement.BLOODBATH);
                    break;
            }
        }

        public override void IncreaseMeleeKill(int value)
        {
            m_nTotalMeleeKill += value;
            SetStat("NumKillMelee", m_nTotalMeleeKill);
            UnlockAchievement(Achievement.BRAWLER);
        }

        public override bool IsLogin()
        {
            return true;
        }
    }
}
