using Microsoft.Xna.Framework;

namespace BathrobeCore
{
    public interface IRectangular
    {
        Rectangle BoundingRectangle { get; }
    }

    public interface IRectangularF
    {
        RectangleF BoundingRectangle { get; }
    }
}
