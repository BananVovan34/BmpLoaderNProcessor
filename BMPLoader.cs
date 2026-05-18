using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BmpLoaderNProcessor
{
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct BitmapFileHeader
    {
        public ushort bfType;
        public uint bfSize;
        public ushort bfReserved1;
        public ushort bfReserved2;
        public uint bfOffBits;
    }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    public struct BitmapInfoHeader
    {
        public uint biSize;

        public int biWidth;
        public int biHeight;

        public ushort biPlanes;
        public ushort biBitCount;

        public uint biCompression;
        public uint biSizeImage;

        public int biXPelsPerMeter;
        public int biYPelsPerMeter;

        public uint biClrUsed;
        public uint biClrImportant;
    }

    public static class BmpLoader
    {
        public static Bitmap Load(string path)
        {
            using var reader = new BinaryReader(File.OpenRead(path));

            var fileHeader = ReadStruct<BitmapFileHeader>(reader);

            if (fileHeader.bfType != 0x4D42) throw new Exception("Not BMP");

            var infoHeader = ReadStruct<BitmapInfoHeader>(reader);

            int width = infoHeader.biWidth;
            int height = Math.Abs(infoHeader.biHeight);

            bool bottomUp = infoHeader.biHeight > 0;

            ushort bpp = infoHeader.biBitCount;

            Bitmap bmp = new Bitmap(width, height);

            Color[] palette = null;

            if (bpp <= 8)
            {
                int colors = infoHeader.biClrUsed != 0 ? (int)infoHeader.biClrUsed : 1 << bpp;

                palette = new Color[colors];

                for (int i = 0; i < colors; i++)
                {
                    byte b = reader.ReadByte();
                    byte g = reader.ReadByte();
                    byte r = reader.ReadByte();

                    reader.ReadByte();

                    palette[i] =
                        Color.FromArgb(r, g, b);
                }
            }

            reader.BaseStream.Seek( fileHeader.bfOffBits, SeekOrigin.Begin);

            int rowSize = ((width * bpp + 31) / 32) * 4;

            for (int y = 0; y < height; y++)
            {
                int realY = bottomUp ? height - 1 - y : y;

                long rowStart = reader.BaseStream.Position;

                for (int x = 0; x < width; x++)
                {
                    Color color;

                    switch (bpp)
                    {
                        case 1:
                            {
                                int byteIndex = x / 8;

                                reader.BaseStream.Position = rowStart + byteIndex;

                                byte value = reader.ReadByte();

                                int bit = 7 - (x % 8);

                                int index = (value >> bit) & 1;

                                color = palette[index];

                                break;
                            }

                        case 4:
                            {
                                int byteIndex =  x / 2;

                                reader.BaseStream.Position = rowStart + byteIndex;

                                byte value = reader.ReadByte();

                                int index = (x % 2 == 0) ? (value >> 4) : (value & 0x0F);

                                color = palette[index];

                                break;
                            }

                        case 8:
                            {
                                byte index = reader.ReadByte();

                                color = palette[index];

                                break;
                            }

                        case 16:
                            {
                                ushort pixel = reader.ReadUInt16();

                                int r = ((pixel >> 10) & 31) * 255 / 31;

                                int g = ((pixel >> 5) & 31) * 255 / 31;

                                int b = (pixel & 31) * 255 / 31;

                                color = Color.FromArgb(r, g, b);

                                break;
                            }

                        case 24:
                            {
                                byte b = reader.ReadByte();

                                byte g = reader.ReadByte();

                                byte r = reader.ReadByte();

                                color = Color.FromArgb(r, g, b);

                                break;
                            }

                        case 32:
                            {
                                byte b = reader.ReadByte();

                                byte g = reader.ReadByte();

                                byte r = reader.ReadByte();

                                reader.ReadByte();

                                color = Color.FromArgb(r, g, b);

                                break;
                            }

                        default:
                            throw new Exception($"Unsupported {bpp} bit BMP");
                    }

                    bmp.SetPixel(x, realY, color);
                }

                reader.BaseStream.Position = rowStart + rowSize;
            }

            return bmp;
        }

        private static T ReadStruct<T>(BinaryReader reader)
        {
            int size = Marshal.SizeOf<T>();

            byte[] bytes = reader.ReadBytes(size);

            GCHandle handle = GCHandle.Alloc(bytes, GCHandleType.Pinned);

            T result = Marshal.PtrToStructure<T>(handle.AddrOfPinnedObject());

            handle.Free();

            return result;
        }
    }
}
