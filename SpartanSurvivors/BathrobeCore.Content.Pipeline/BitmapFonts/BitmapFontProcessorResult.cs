using System.Collections.Generic;

namespace BathrobeCore.Content.Pipeline.BitmapFonts
{
    public class BitmapFontProcessorResult
    {
        public List<string> TextureAssets { get; private set; }
        public BitmapFontFile FontFile { get; private set; }

        public BitmapFontProcessorResult(BitmapFontFile fontFile)
        {
            FontFile = fontFile;
            TextureAssets = new List<string>();
        }
    }
}