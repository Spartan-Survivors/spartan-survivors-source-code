using Microsoft.Xna.Framework;
using SpartanSurvivors.Shared.Structs;

namespace SpartanSurvivors.Shared.Components
{
    public class Raindrop
    {
        public Vector2 Velocity;
        public Vector2 Size = new Vector2(1.0f, 16);
        public Color Color = Color.AliceBlue;
        public SceneWeather Type = SceneWeather.Rainy;
    }
}
