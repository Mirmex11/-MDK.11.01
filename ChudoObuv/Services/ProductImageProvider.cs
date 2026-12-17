using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;

namespace ChudoObuv.Services
{
    public static class ProductImageProvider
    {
        private static readonly string ImagesFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");

        private static readonly Dictionary<string, Image> Cache = new Dictionary<string, Image>();

        public static Image GetImage(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                return AppResources.Placeholder;
            }

            Image image;

            if (!Cache.TryGetValue(fileName, out image))
            {
                image = LoadImage(fileName);
                Cache.Add(fileName, image);
            }

            return image;
        }

        private static Image LoadImage(string fileName)
        {
            string path = Path.Combine(ImagesFolder, Path.GetFileName(fileName));

            if (!File.Exists(path))
            {
                return AppResources.Placeholder;
            }

            try
            {
                // Копия в памяти не удерживает файл на диске открытым.
                using (Image source = Image.FromFile(path))
                {
                    return new Bitmap(source);
                }
            }
            catch (OutOfMemoryException)
            {
                // Так GDI+ сообщает о повреждённом файле или неподдерживаемом формате.
                return AppResources.Placeholder;
            }
        }
    }
}
