namespace BathrobeCore.ECS.Systems
{
    public interface ISystem : IDisposable
    {
        void Initialize(World world);
    }
}