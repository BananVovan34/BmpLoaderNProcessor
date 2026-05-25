using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BmpLoaderNProcessor
{
    public static class ImageProcessor
    {
        public static Bitmap ToGray(Bitmap source)
        {
            Bitmap result = new Bitmap(source);

            for (int y = 0; y < result.Height; y++){
                for (int x = 0; x < result.Width; x++)
                {
                    Color c = result.GetPixel(x, y);

                    int gray = (int)(0.3 * c.R + 0.59 * c.G + 0.11 * c.B);

                    result.SetPixel(
                        x,
                        y,
                        Color.FromArgb(gray, gray, gray)
                     );
                }
            }

            return result;
        }

        public static Bitmap Brightness(Bitmap source, int b)
        {
            Bitmap result = new Bitmap(source);

            for (int y = 0; y < result.Height; y++){
                for (int x = 0; x < result.Width; x++)
                {
                    Color c = result.GetPixel(x, y);

                    result.SetPixel(
                        x,
                        y,
                        Color.FromArgb(
                            Clamp(c.R + b),
                            Clamp(c.G + b),
                            Clamp(c.B + b))
                    );
                }
            }

            return result;
        }

        public static Bitmap Negative(Bitmap source)
        {
            Bitmap result = new Bitmap(source);

            for (int y = 0; y < result.Height; y++)
                for (int x = 0; x < result.Width; x++)
                {
                    Color c = result.GetPixel(x, y);

                    result.SetPixel(
                        x,
                        y,
                        Color.FromArgb(
                            255 - c.R,
                            255 - c.G,
                            255 - c.B)
                    );
                }

            return result;
        }

        public static Bitmap Threshold(Bitmap source, int p)
        {
            Bitmap gray = ToGray(source);

            for (int y = 0; y < gray.Height; y++){
                for (int x = 0; x < gray.Width; x++)
                {
                    int value = gray.GetPixel(x, y).R;

                    value = value >= p ? 255 : 0;

                    gray.SetPixel(
                        x,
                        y,
                        Color.FromArgb(value, value, value)
                    );
                }
            }

            return gray;
        }

        public static int[] BuildHistogram(Bitmap bmp)
        {
            var H = new int[256];

            Bitmap gray = ToGray(bmp);

            for (int y = 0; y < gray.Height; y++){
                for (int x = 0; x < gray.Width; x++)
                {
                    int v = gray.GetPixel(x, y).R;

                    H[v]++;
                }
            }

            return H;
        }

        public static Bitmap StretchContrast(Bitmap bmp, int q1, int q2)
        {
            return Map(
                bmp,
                v => Clamp((v - q1) * 255 / (q2 - q1))
            );
        }

        public static Bitmap ShrinkContrast(Bitmap bmp, int q1, int q2)
        {
            return Map(
                bmp,
                v => Clamp(q1 + v * (q2 - q1) / 255)
            );
        }

        public static Bitmap Gamma(Bitmap bmp, double gamma)
        {
            return Map(
                bmp,
                v => Clamp(
                    (int)(255 *
                    Math.Pow(v / 255.0, gamma)))
            );
        }

        private static Bitmap Map(
            Bitmap source,
            Func<int, int> transform)
        {
            Bitmap result = new Bitmap(source);

            for (int y = 0; y < result.Height; y++){
                for (int x = 0; x < result.Width; x++)
                {
                    Color c = result.GetPixel(x, y);

                    result.SetPixel(
                        x,
                        y,
                        Color.FromArgb(
                            transform(c.R),
                            transform(c.G),
                            transform(c.B))
                    );
                }
            }

            return result;
        }

        private static int Clamp(int v)
        {
            return Math.Max(0, Math.Min(255, v));
        }
    }
}
