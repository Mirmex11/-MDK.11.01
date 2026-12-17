using System.Drawing;
using System.IO;

namespace ChudoObuv.Services
{
    // Логотип, иконка и картинка-заглушка встроены в исполняемый файл.
    public static class AppResources
    {
        public static readonly Icon AppIcon = LoadIcon("app.ico");

        public static readonly Image Logo = LoadImage("logo.png");

        public static readonly Image Placeholder = LoadImage("picture.png");

        private static Stream OpenResource(string fileName)
        {
            return typeof(AppResources).Assembly.GetManifestResourceStream("ChudoObuv.Resources." + fileName);
        }

        private static Icon LoadIcon(string fileName)
        {
            using (Stream stream = OpenResource(fileName))
            {
                return new Icon(stream);
            }
        }

        private static Image LoadImage(string fileName)
        {
            using (Stream stream = OpenResource(fileName))
            using (Image source = Image.FromStream(stream))
            {
                return new Bitmap(source);
            }
        }
    }
}
