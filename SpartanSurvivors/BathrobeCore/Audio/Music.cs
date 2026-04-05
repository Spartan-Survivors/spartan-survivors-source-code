using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Audio;

namespace BathrobeCore.Audio
{
    public class Music
    {
        private string _filePath;
        private float _internalVolume = 1.0f;
        private SoundEffectInstance _music;

        public Music(ContentManager contentManager, string filePath)
        {
            _filePath = filePath;
#if TOOLKIT
            _music = IResourceManager.GetInstance().LoadSong(contentManager, _filePath).CreateInstance();
#else
            _music = IResourceManager.GetInstance().LoadSoundEffect(contentManager, _filePath).CreateInstance();
#endif
        }

        public void Play(bool force = false)
        {
            if (_music != null)
                _music.Play();
        }

        public void Pause()
        {
            if (_music != null)
                _music.Pause();
        }

        public void Resume()
        {
            if (_music != null)
                _music.Resume();
        }

        public void Stop()
        {
            if (_music != null)
                _music.Stop();
        }

        public void Dispose()
        {
            _music.Dispose();
        }

        public void SetInternalVolume(float vol)
        {
            _internalVolume = vol;
        }

        public float GetInternalVolume()
        {
            return _internalVolume;
        }

        public void SetVolume(float vol)
        {
            _music.Volume = vol;
        }

        public float GetVolume()
        {
            return (int)_music.Volume;
        }

        public void IsRepeating(bool repeating)
        {
            _music.IsLooped = repeating;
        }

        public bool IsRepeating()
        {
            return _music.IsLooped;
        }

        public SoundEffectInstance GetSoundEffectInstance()
        {
            return _music;
        }

    }
}
