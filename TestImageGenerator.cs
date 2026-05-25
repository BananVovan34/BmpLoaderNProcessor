using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BmpLoaderNProcessor
{
    public static class TestImageGenerator
    {
        public static Bitmap Create()
        {
            Bitmap bmp = new Bitmap(512, 512);

            for (int y = 0; y < bmp.Height; y++){
                for (int x = 0; x < bmp.Width; x++)
                {
                    int value = x / 2;

                    bmp.SetPixel(
                        x,
                        y,
                        Color.FromArgb(
                            value,
                            value,
                            value
                        )
                    );
                }
            }

            return bmp;
        }
    }
}
