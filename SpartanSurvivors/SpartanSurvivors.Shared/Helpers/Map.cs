using BathrobeCore;
using BathrobeCore.Tiled;
using BathrobeCore.Tiled.Renderers;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.IO;
using System.Linq;

namespace SpartanSurvivors.Shared.Helpers
{
    public class Map
    {
        private TiledMap _tiledMap;
        private TiledMapRenderer _tiledRenderer;

        public Map(GraphicsDevice graphicsDevice, ContentManager contentManager, EntityFactory entityFactory, string path)
        {
            string directoryName = Path.GetDirectoryName(path);
            string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(path);
            string fullPathWithoutExtension = Path.Combine(directoryName, fileNameWithoutExtension);

            try
            {
                _tiledMap = contentManager.Load<TiledMap>(fullPathWithoutExtension);
                _tiledRenderer = new TiledMapRenderer(graphicsDevice, _tiledMap);

                GenerateCollisions(entityFactory);
            }
            catch (Exception e)
            {
                Console.WriteLine($"ASSET FATAL ERROR: Can't load TiledMap '{path}', {e}.");
                Environment.Exit(-1);
            }
        }

        private void GenerateCollisions(EntityFactory entityFactory)
        {
            // Add invisible collision boxes
            var objectLayer = _tiledMap.ObjectLayers.FirstOrDefault(x => x.Name == "Collisions");
            if (objectLayer != null)
            {
                for (var x = 0; x < objectLayer.Objects.Length; x++)
                {
                    entityFactory.CreateTile(
                        (int)objectLayer.Objects[x].Position.X,
                        (int)objectLayer.Objects[x].Position.Y,
                        (int)objectLayer.Objects[x].Size.Width,
                        (int)objectLayer.Objects[x].Size.Height
                    );
                }
            }
        }

        public void Update(GameTime gameTime)
        {
            _tiledRenderer.Update(gameTime);
        }

        public void Draw(OrthographicCamera camera)
        {
            _tiledRenderer.Draw(camera.GetViewMatrix());
        }

        public Vector2 GetCenter()
        {
            return new Vector2(_tiledMap.Width / 2 * _tiledMap.TileWidth, _tiledMap.Height / 2 * _tiledMap.TileWidth);
        }

        public Vector2 GetSpawnPoint()
        {
            var dataLayer = _tiledMap.ObjectLayers.FirstOrDefault(x => x.Name == "Data");
            if (dataLayer != null)
            {
                var spawnPoint = dataLayer.Objects.FirstOrDefault(x => x.Type == "SpawnPoint");
                return spawnPoint?.Position ?? GetCenter();
            }
            return GetCenter();
        }

        public int GetWidth()
        {
            return _tiledMap.TileLayers[0].Width * _tiledMap.TileWidth;
        }

        public int GetHeight()
        {
            return _tiledMap.TileLayers[0].Height * _tiledMap.TileHeight;
        }

        public TiledMap GetTiledMap()
        {
            return _tiledMap;
        }

        public TiledMapObjectLayer? GetDataObjectLayer()
        {
            return _tiledMap.ObjectLayers.FirstOrDefault(x => x.Name == "Data");
        }
    }
}
