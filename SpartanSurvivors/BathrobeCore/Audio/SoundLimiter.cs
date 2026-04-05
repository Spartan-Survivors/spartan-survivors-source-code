using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;

namespace BathrobeCore.Audio
{
    public enum SoundLimiterTypes
    {
        ByNumber = 0,
        ByTimer = 1,
    };

    public struct SoundLimiterByNumberInit
    {
        public SoundEffect? SoundEffect { get; set; }
        public int MaxInstance { get; set; }
    }

    public struct SoundLimiterByTimerInit
    {
        public SoundEffect? SoundEffect { get; set; }
        public float TimeBetweenInstance { get; set; }
    }

    public class SoundLimiter
    {
        // Common
        private readonly SoundLimiterTypes _type;
        private SoundEffect? _soundEffect;

        // ByNumber
        private SoundEffectInstance[] _soundInstArray;
        private int _maxInstance;

        // ByTimer
        private float _timeBetweenInstance;
        private float _timerElapsed;

        public SoundLimiter(SoundLimiterByNumberInit init)
        {
            _type = SoundLimiterTypes.ByNumber;
            _soundEffect = init.SoundEffect;
            _maxInstance = init.MaxInstance;
            _soundInstArray = new SoundEffectInstance[init.MaxInstance];
        }

        public SoundLimiter(SoundLimiterByTimerInit init)
        {
            _type = SoundLimiterTypes.ByTimer;
            _soundEffect = init.SoundEffect;
            _timeBetweenInstance = init.TimeBetweenInstance;
            _timerElapsed = init.TimeBetweenInstance;
            _soundInstArray = null;
        }

        private SoundEffectInstance? GetValidInstance()
        {
            SoundEffectInstance instance = null;

            if (_type == SoundLimiterTypes.ByNumber)
            {
                for (int i = 0; i < _maxInstance; i++)
                {
                    if (_soundInstArray[i] == null || _soundInstArray[i]?.State == SoundState.Stopped)
                    {
                        if (_soundEffect != null)
                        {
                            _soundInstArray[i] = _soundEffect.CreateInstance();
                            instance = _soundInstArray[i];
                        }
                        break;
                    }
                }
            }

            return instance;
        }

        public void PlaySound(float volume = 1.0f)
        {
            if (_type == SoundLimiterTypes.ByNumber)
            {
                if (_soundInstArray.Length != _maxInstance)
                {
                    Array.Resize(ref _soundInstArray, _maxInstance);
                }

                var instance = GetValidInstance();
                if (instance == null)
                    return;

#if TOOLKIT
                instance.Volume = volume * AudioMixer.GetInstance().MasterVolume * AudioMixer.GetInstance().SoundVolume;
#endif
                instance.Play();
            }
            else
            {
                if (_timerElapsed < _timeBetweenInstance)
                    return;

                if (_soundEffect != null)
                    AudioMixer.GetInstance().Play(_soundEffect, volume);
                _timerElapsed = 0;
            }
        }

        public void Update(GameTime gameTime)
        {
            _timerElapsed += (float)gameTime.ElapsedGameTime.TotalMilliseconds;
        }

        public SoundLimiterTypes Type()
        {
            return _type;
        }

        public int MaxInstances()
        {
            return _maxInstance;
        }

        public float TimeBetweenInstance()
        {
            return _timeBetweenInstance;
        }

        public float TimerElapsed()
        {
            return _timerElapsed;
        }

        public void SetSoundEffect(SoundEffect soundEffect)
        {
            _soundEffect = soundEffect;
        }
    }
}
