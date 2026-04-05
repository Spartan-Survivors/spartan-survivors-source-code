using BathrobeCore.Helpers;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;

namespace BathrobeCore.Audio
{
    public class AudioMixer : Singleton<AudioMixer>
    {
        private float _masterVolume = 1.0f;
        public float MasterVolume
        {
            get => _masterVolume;
            set
            {
                _masterVolume = value;

                // Trigger update
                MusicVolume = MusicVolume;
                SoundVolume = SoundVolume;
            }
        }

        private float _musicVolume = 1.0f;
        public float MusicVolume
        {
            get => _musicVolume;
            set
            {
                _musicVolume = value;
                var finalVolume = _musicVolume * _masterVolume;
                foreach (var item in _musicList)
                {
                    item.SetVolume(finalVolume < 0 ? 0 : item.GetInternalVolume() * finalVolume);
                }
            }
        }

        private float _soundVolume = 1.0f;
        public float SoundVolume
        {
            get => _soundVolume;
            set
            {
                _soundVolume = value;

                var finalVolume = _soundVolume * _masterVolume;
#if !TOOLKIT
                SoundEffect.MasterVolume = finalVolume < 0 ? 0 : finalVolume;
#endif
            }
        }

        public void Play(SoundEffect effect, float volume = 1.0f)
        {
#if TOOLKIT
            effect?.Play(volume * _soundVolume * _masterVolume, 0.0f, 0.0f);
#else
            effect?.Play(volume, 0.0f, 0.0f);
#endif
        }

        private List<Music> _musicList = new List<Music>();

        public Music CreateMusic(ContentManager content, string name, float volume = 1.0f)
        {
            var music = new Music(content, name);
            music.SetInternalVolume(volume);
            music.SetVolume(volume * _musicVolume * _masterVolume);
            _musicList.Add(music);
            return music;
        }

        public void DeleteMusic(Music music)
        {
            _musicList.Remove(music);
        }
    }
}
