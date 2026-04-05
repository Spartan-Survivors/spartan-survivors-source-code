using BathrobeCore.Audio;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace SpartanSurvivors.Shared.Components
{
    public class AudioSourceEffectComponent
    {
        public string _filePath;
        private SoundEffect _soundEffect;

        public string Name { get; private set; }

        public AudioSourceEffectComponent(string name, string filePath, ContentManager content)
        {
            Name = name;
            _filePath = filePath;
            _soundEffect = ResourceManager.GetInstance().LoadSoundEffect(content, filePath);
        }

        public void Play(float volume = 1.0f)
        {
            AudioMixer.GetInstance().Play(_soundEffect, volume);
        }

        public SoundEffect GetSoundEffect()
        {
            return _soundEffect;
        }
    }
}
