using BathrobeCore;
using BathrobeCore.Audio;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using SpartanSurvivors.Shared.Structs;

namespace SpartanSurvivors.Shared.Helpers
{
    public class Level
    {
        private Scene _scene;
        private int _currentWaveIndex;
        private Map _map;
        private Music _music = null;

        public Level(Scene scene, GraphicsDevice graphicsDevice, ContentManager contentManager, EntityFactory entityFactory)
        {
            _scene = scene;
            _currentWaveIndex = 0;
            _map = new Map(graphicsDevice, contentManager, entityFactory, _scene.Map);

            if (_scene.Music != null && _scene.Music.Length > 0)
            {
                _music = AudioMixer.GetInstance().CreateMusic(contentManager, _scene.Music, ResourceManager.MIXER[(int)Mixer.MusicScene]);
                _music.IsRepeating(true);
            }
        }

        public void Destroy()
        {
            if (_music != null)
            {
                _music.Stop();
                AudioMixer.GetInstance().DeleteMusic(_music);
                _music.Dispose();
            }
            _music = null;
        }

        public void Update(GameTime gameTime)
        {
            _map.Update(gameTime);
        }

        public void Draw(GameTime gameTime, OrthographicCamera camera)
        {
            _map.Draw(camera);
        }

        public void ResetWaves()
        {
            _currentWaveIndex = 0;
        }

        public bool NextWave()
        {
            if (!(_currentWaveIndex + 1 >= _scene.Waves.Count))
            {
                _currentWaveIndex++;
                return true;
            }
            return false;
        }

        public Map GetMap()
        {
            return _map;
        }

        public bool GetCurrentWeather()
        {
            return _scene.Weather;
        }

        public Scene GetScene()
        {
            return _scene;
        }

        public Wave GetCurrentWave()
        {
            return _scene.Waves[_currentWaveIndex];
        }

        public int GetCurrentWaveIndex()
        {
            return _currentWaveIndex;
        }

        public Music GetMusic()
        {
            return _music;
        }
    }
}
