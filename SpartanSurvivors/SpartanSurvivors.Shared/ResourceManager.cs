using Microsoft.Xna.Framework.Input;

namespace SpartanSurvivors.Shared
{
    public class ResourceManager : BathrobeCore.IResourceManager
    {
        public static string MENU_MUSIC;
        public static string BUTTON_SOUND;

        public static string ENEMY_HURT_SOUND;
        public static string ENEMY_DEATH_SOUND;

        public static float SCORE_DURATION;
        public static float SCORE_YOFFSET;
        public static float SCORE_SCALE;
        public static float SCORE_COLOR_R;
        public static float SCORE_COLOR_G;
        public static float SCORE_COLOR_B;

        public static string IMPACT_EFFECT;
        public static string XP_ANIM_TEXTURE;
        public static string BIG_XP_ANIM_TEXTURE;
        public static string LEVEL_UP_SOUND;
        public static string RANK_UP_SOUND;
        public static string VICTORY_SOUND;
        public static string GAME_OVER_SOUND;

        public static string XP_SOUND;
        public static float XP_INITIAL_STEP;
        public static float XP_MULTIPLICATOR;

        public static float GAMEPAD_DEAD_ZONE;
        public static float GAMEPAD_AIMING_DEAD_ZONE;

        public static int XP_MAXIMUM_ORB;
        public static float XP_TIMER_ORB;

        public static int RESPAWN_MAXIMUM;
        public static int RESPAWN_TOTAL_ACTIVATION;
        public static float RESPAWN_TIMER;

        public static float DECAL_DURATION;
        public static float DECAL_DURATION_LOW_END;

        public static string DEFAULT_EXPLOSION_TEXTURE;
        public static string DEFAULT_EXPLOSION_CRATER_TEXTURE;
        public static string BLOOD_DECAL;
        public static string BLOOD_SPLASH;
        public static readonly string SPLASH_LOGO = "splash_screen.jpg";

        public static float[] MIXER;

        public static int MAXIMUM_XP;
        public static int FORCE_XP_MERGE;

        public static Keys UP_KEY;
        public static Keys DOWN_KEY;
        public static Keys LEFT_KEY;
        public static Keys RIGHT_KEY;

        public static int DROP_DAMAGE_BOOST_VALUE;
        public static float DROP_DAMAGE_BOOST_DURATION;
        public static float DROP_DAMAGE_BOOST_R;
        public static float DROP_DAMAGE_BOOST_G;
        public static float DROP_DAMAGE_BOOST_B;
        public static float DROP_DAMAGE_BOOST_A;

        public static int DROP_SPEED_BOOST_VALUE;
        public static float DROP_SPEED_BOOST_DURATION;
        public static float DROP_SPEED_BOOST_R;
        public static float DROP_SPEED_BOOST_G;
        public static float DROP_SPEED_BOOST_B;
        public static float DROP_SPEED_BOOST_A;

        public static int DROP_OVERSHIELD_VALUE;
        public static int DROP_OVERSHIELD_DECAY;
        public static int DROP_OVERSHIELD_TIMER;

        public ResourceManager()
        { }
    }
}
