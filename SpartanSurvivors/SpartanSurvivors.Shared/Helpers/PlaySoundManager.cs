using BathrobeCore.Audio;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using SpartanSurvivors.Shared.Structs;

namespace SpartanSurvivors.Shared.Helpers
{
    public class PlaySoundManager
    {
        // Global Sounds
        protected SoundEffect _clickSoundEffect;

        public void LoadContent(ContentManager Content)
        {
            _clickSoundEffect = ResourceManager.GetInstance().LoadSoundEffect(Content, ResourceManager.BUTTON_SOUND);
        }

        public void Play(string name)
        {
            switch (name)
            {
                case "Click":
                    AudioMixer.GetInstance().Play(_clickSoundEffect, ResourceManager.MIXER[(int)Mixer.UI]);
                    break;
            }
        }
    }
}
