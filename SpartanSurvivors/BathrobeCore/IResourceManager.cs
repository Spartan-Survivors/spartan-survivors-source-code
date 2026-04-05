using BathrobeCore.Helpers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using BathrobeCore.Sprites;
using BathrobeCore.TextureAtlases;

#if TOOLKIT
using BathrobeCore.Serialization;
using NAudio.Wave;
#else
using BathrobeCore.Serialization;
using BathrobeCore.Content;
using Microsoft.Xna.Framework.Media;
#endif

namespace BathrobeCore
{
    public class IResourceManager : Singleton<IResourceManager>
    {
#if TOOLKIT
        public static bool CacheEnabled = true;
        private Dictionary<string, object> _cache = new Dictionary<string, object>();
#endif

        public string ContentRoot { get; set; } = "Content/";

        private Texture2D _notFoundTexture;
        private SoundEffect _notFoundSoundEffect;
        private AnimatedSprite _notFoundAnimatedSprite;

        public IResourceManager()
        { }

        public void Initialize(GraphicsDevice graphicsDevice)
        {
            LoadNotFoundTexture(graphicsDevice);
            LoadNotFoundSound();
        }

        private void LoadNotFoundTexture(GraphicsDevice graphicsDevice)
        {
            _notFoundTexture = new Texture2D(graphicsDevice, 32, 32);
            Color[] colors = new Color[_notFoundTexture.Width * _notFoundTexture.Height];
            for (int i = 0; i < colors.Length; i++)
                colors[i] = Color.Magenta;
            _notFoundTexture.SetData(colors);

            Dictionary<string, Rectangle> regions = new Dictionary<string, Rectangle>
            {
                { "idle", new Rectangle(0, 0, 32, 32) },
                { "walk", new Rectangle(0, 0, 32, 32) },
                { "death", new Rectangle(0, 0, 32, 32) },
                { "anim", new Rectangle(0, 0, 32, 32) },
            };
            var textureAtlas = new TextureAtlas("notFoundTextureAtlas", _notFoundTexture, regions);

            var spriteSheet = new SpriteSheet();
            spriteSheet.TextureAtlas = textureAtlas;
            spriteSheet.Cycles.Add("idle", new SpriteSheetAnimationCycle());
            spriteSheet.Cycles.Add("walk", new SpriteSheetAnimationCycle());
            spriteSheet.Cycles.Add("death", new SpriteSheetAnimationCycle());
            spriteSheet.Cycles.Add("anim", new SpriteSheetAnimationCycle());

            _notFoundAnimatedSprite = new AnimatedSprite(spriteSheet);
        }

        private void LoadNotFoundSound()
        {
            // Create a 1 second blank sound at 44.1kHz sample rate
            int sampleRate = 44100;
            float[] samples = new float[sampleRate];
            for (int i = 0; i < sampleRate; i++)
            {
                float amplitude = 0.0f; // silent sound
                samples[i] = amplitude;
            }

            // Convert float array to byte array
            byte[] byteBuffer = new byte[samples.Length * 2];
            for (int i = 0; i < samples.Length; i++)
            {
                short temp = (short)(samples[i] * short.MaxValue);
                byteBuffer[i * 2] = (byte)(temp & 0xff);
                byteBuffer[i * 2 + 1] = (byte)((temp >> 8) & 0xff);
            }

            // Create SoundEffect
            _notFoundSoundEffect = new SoundEffect(byteBuffer, sampleRate, AudioChannels.Mono);
        }

        private string GetFilePathAndNameWithoutExtension(string filePath)
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string directoryPath = Path.GetDirectoryName(filePath);
            string newFilePath = Path.Combine(directoryPath, fileName);
            return newFilePath;
        }

        public AnimatedSprite LoadAnimatedSprite(ContentManager contentManager, GraphicsDevice graphicsDevice, string path, string? playAnimation = null, bool relative = true)
        {
            try
            {
#if TOOLKIT
                if (CacheEnabled && _cache.TryGetValue(relative ? ContentRoot + path : path, out var cachedSpriteSheet))
                {
                    return new AnimatedSprite((SpriteSheet)cachedSpriteSheet, playAnimation);
                }
                else
                {
                    var animatedSprite = _notFoundAnimatedSprite;
                    if (File.Exists(relative ? ContentRoot + path : path))
                    {
                        var spriteSheet = new JsonLoader().Load<SpriteSheet>(contentManager, graphicsDevice, relative ? ContentRoot + path : path);
                        if (CacheEnabled) _cache.Add(relative ? ContentRoot + path : path, spriteSheet);

                        animatedSprite = new AnimatedSprite(spriteSheet, playAnimation);
                    }
                    else
                        throw new Exception($"Not found: {path}");

                    return animatedSprite;
                }
#else
                var spriteSheet = contentManager.Load<SpriteSheet>(path, new JsonContentLoader());
                return new AnimatedSprite(spriteSheet, playAnimation);
#endif
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ASSET ERROR: Can't load animated sprite 'Content/{path}'. {ex.Message}");
                return _notFoundAnimatedSprite;
            }
        }

        public Texture2D LoadTexture2D(ContentManager contentManager, GraphicsDevice graphicsDevice, string path, bool relative = true)
        {
            try
            {
#if TOOLKIT
                if (CacheEnabled && _cache.TryGetValue(relative ? ContentRoot + path : path, out var cachedSprite))
                {
                    return (Texture2D)cachedSprite;
                }
                else
                {
                    var tex = _notFoundTexture;
                    if (File.Exists(relative ? ContentRoot + path : path))
                    {
                        Stream fileStream = File.OpenRead(relative ? ContentRoot + path : path);
                        tex = Texture2D.FromStream(graphicsDevice, fileStream);
                        if (CacheEnabled) _cache.Add(relative ? ContentRoot + path : path, tex);
                    }
                    else
                        throw new Exception($"Not found: {path}");

                    return tex;
                }
#else
                return contentManager.Load<Texture2D>(GetFilePathAndNameWithoutExtension(path));
#endif
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ASSET ERROR: Can't load texture 'Content/{path}'. {ex.Message}");
                return _notFoundTexture;
            }
        }

        public Texture2D LoadTexture2DFromFile(GraphicsDevice graphicsDevice, string path, bool relative = true)
        {
            string fullPath = relative ? ContentRoot + path : path;

            try
            {
                using (var stream = File.OpenRead(fullPath))
                {
                    Texture2D texture = Texture2D.FromStream(graphicsDevice, stream);

                    // Get raw pixel data
                    Color[] data = new Color[texture.Width * texture.Height];
                    texture.GetData(data);

                    // Premultiply alpha
                    for (int i = 0; i < data.Length; i++)
                    {
                        var c = data[i];
                        data[i] = new Color(
                            (c.R * c.A) / 255,
                            (c.G * c.A) / 255,
                            (c.B * c.A) / 255,
                            c.A);
                    }

                    // Apply back to the texture
                    texture.SetData(data);

                    return texture;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ASSET ERROR: Can't load texture from file '{fullPath}'. {ex.Message}");
                return _notFoundTexture;
            }
        }

#if TOOLKIT
        public SoundEffect LoadSong(ContentManager contentManager, string path)
        {
            try
            {
                var soundEffect = _notFoundSoundEffect;
                if (File.Exists(ContentRoot + path))
                {
                    var mp3file = File.OpenRead(ContentRoot + path);
                    var reader = new Mp3FileReader(mp3file);
                    var pcmStream = WaveFormatConversionStream.CreatePcmStream(reader);

                    var memStream = new MemoryStream();
                    pcmStream.CopyTo(memStream);
                    memStream.Position = 0;

                    AudioChannels audioChannels = pcmStream.WaveFormat.Channels == 1 ? AudioChannels.Mono : AudioChannels.Stereo;
                    soundEffect = new SoundEffect(memStream.ToArray(), pcmStream.WaveFormat.SampleRate, audioChannels);

                    memStream.Close();
                    reader.Close();
                    mp3file.Close();
                }

                return soundEffect;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ASSET ERROR: Can't load Song 'Content/{path}'. {ex.Message}");
                return _notFoundSoundEffect;
            }
        }
#else
        public Song LoadSong(ContentManager contentManager, string path)
        {
            try
            {
                return contentManager.Load<Song>(GetFilePathAndNameWithoutExtension(path));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ASSET ERROR: Can't load Song 'Content/{path}'. {ex.Message}");
                return null;
            }
        }
#endif

        public SoundEffect LoadSoundEffect(ContentManager contentManager, string path)
        {
            try
            {
#if TOOLKIT
                if (_cache.TryGetValue(ContentRoot + path, out var cachedSoundEffect))
                {
                    return (SoundEffect)cachedSoundEffect;
                }
                else
                {
                    var soundEffect = _notFoundSoundEffect;
                    if (File.Exists(ContentRoot + path))
                    {
                        var mp3file = File.OpenRead(ContentRoot + path);
                        var reader = new Mp3FileReader(mp3file);
                        var pcmStream = WaveFormatConversionStream.CreatePcmStream(reader);

                        var memStream = new MemoryStream();
                        pcmStream.CopyTo(memStream);
                        memStream.Position = 0;

                        AudioChannels audioChannels = pcmStream.WaveFormat.Channels == 1 ? AudioChannels.Mono : AudioChannels.Stereo;
                        soundEffect = new SoundEffect(memStream.ToArray(), pcmStream.WaveFormat.SampleRate, audioChannels);

                        memStream.Close();
                        reader.Close();
                        mp3file.Close();
                    }

                    _cache.Add(ContentRoot + path, soundEffect);

                    return soundEffect;
                }
#else
                return contentManager.Load<SoundEffect>(GetFilePathAndNameWithoutExtension(path));
#endif
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ASSET ERROR: Can't load SoundEffect 'Content/{path}'. {ex.Message}");
                return _notFoundSoundEffect;
            }
        }
    }
}
