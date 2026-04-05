using Microsoft.Xna.Framework;
using System.Diagnostics;
using System.Runtime.Serialization;

namespace BathrobeCore.Utilities
{
    public static class Serializer
    {
        public static T FromFile<T>(string path)
        {
            try
            {
                Stream stream;
#if TOOLKIT
                if (Path.IsPathRooted(path))
                    stream = File.OpenRead(path);
                else
#endif
                stream = TitleContainer.OpenStream(path);

                var serializer = new DataContractSerializer(typeof(T));
                T instance = (T)serializer.ReadObject(stream);
                return instance;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
