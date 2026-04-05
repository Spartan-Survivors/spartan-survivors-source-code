namespace SpartanSurvivors.Shared
{
    public struct Achievement
    {
        public static string THANKS_BATHROBE = ""; // Done
        public static string I_NEED_A_WEAPON = ""; // Done
        public static string WERE_IT_SO_EASY = ""; // Done
        public static string YOU_KNOW_HOW_EXPENSIVE_THIS_GEAR_IS_SON = ""; // Done
        public static string I_THOUGHT_YOU_WHERE_STRONGER = ""; // Done
        public static string ROOKIE = ""; // Done
        public static string SOLDIER = ""; // Done
        public static string SPARTAN = ""; // Done
        public static string LEGEND = ""; // Done
        public static string MYTH = ""; // Done
        public static string HAVE_FUN = ""; // Done
        public static string NOT_BAD = ""; // Done
        public static string IMPRESSIVE = ""; // Done
        public static string HAIL_TO_THE_KING = ""; // Done
        public static string DEMON = ""; // Done
        public static string FORERUNNER = ""; // Done
        public static string RECLAIMER = ""; // Done
        public static string APEX_PREDATOR_INCOMING = ""; // Done
        public static string BLOODBATH = ""; // Done
        public static string OOHRAH = ""; // Done
        public static string WORT = ""; // Done
        public static string OH_THATS_HOW_YOU_SURVIVED = ""; // Done
        public static string BRAWLER = ""; // Done
        public static string THE_GREAT_JOURNEY = ""; // Done
        public static string SURVIVOR = ""; // Done
        public static string INFECTION = ""; // Done
        public static string ENDGAME = ""; // Done
    }

    public class GamePlatformAPI
    {
        protected int m_nTotalGamesPlayed;
        protected int m_nTotalKill;
        protected int m_nTotalMeleeKill;

        public virtual bool Initialize()
        {
            return false;
        }

        public virtual string GetUsername()
        {
            return "";
        }

        public virtual void Update()
        {
        }

        public virtual void UnlockAchievement(string id)
        {
        }

        public virtual void IncreaseGame()
        {
        }

        public virtual void IncreaseKill(int value)
        {
        }

        public virtual void IncreaseMeleeKill(int value)
        {
        }

        public virtual bool IsLogin()
        {
            return true;
        }
    }
}
