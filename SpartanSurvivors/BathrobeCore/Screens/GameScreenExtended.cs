using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace BathrobeCore.Screens
{
    public abstract class GameScreenExtended : ScreenExtended
    {
        public Game Game { get; }

        public ContentManager Content => Game.Content;

        public GraphicsDevice GraphicsDevice => Game.GraphicsDevice;

        public GameServiceContainer Services => Game.Services;

        protected GameScreenExtended(Game game)
        {
            Game = game;
        }
    }
}
