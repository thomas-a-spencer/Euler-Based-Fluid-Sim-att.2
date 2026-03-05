using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Euler_Based_Fluid_Sim_att2
{
    public class Output_Manager
    {
        private static int gridWidth;
        private static int gridHeight;

        public Output_Manager(int width, int height)
        {
            gridWidth = width;
            gridHeight = height;
        }

        private static byte[] AddMetaData(byte[] byteMap)
        {
            // this code creates the bitmap file header
            // BM, in bytes, is the header field for windows 3.1x and is the one I have chosen to use
            byteMap[0] = Convert.ToByte('B');
            byteMap[1] = Convert.ToByte('M');

            byte[] bmpSize = BitConverter.GetBytes(Convert.ToInt32(gridWidth * gridHeight * 4 + 54)); // creates a 4 element byte array for the integer representing the files size
            byteMap[2] = bmpSize[0]; byteMap[3] = bmpSize[1]; byteMap[4] = bmpSize[2]; byteMap[5] = bmpSize[3]; // maps each element in the byte array bmpSize to the correct position in byteMap
            byteMap[6] = 0; byteMap[7] = 0; byteMap[8] = 0; byteMap[9] = 0; // these 4 elements in byteMap are best as 0
            byteMap[10] = 54; byteMap[11] = 0; byteMap[12] = 0; byteMap[13] = 0; // sets the offset amount in byteMap (will always be 54)

            // this code creates the DIB header, the specific header is "windows BITMAPINFOHEADER"

            byteMap[14] = 40; byteMap[15] = 0; byteMap[16] = 0; byteMap[17] = 0; // sets the size of the header which will always be 40
            byte[] bmpWidth = BitConverter.GetBytes(Convert.ToInt32(gridWidth)); // creates a 4 element byte array for the integer representing the image width
            byteMap[18] = bmpWidth[0]; byteMap[19] = bmpWidth[1]; byteMap[20] = bmpWidth[2]; byteMap[21] = bmpWidth[3]; // maps each element in the byte array to the correct position
            byte[] bmpHeight = BitConverter.GetBytes(Convert.ToInt32(gridHeight)); // creates a 4 element byte array for the integer representing the image height
            byteMap[22] = bmpHeight[0]; byteMap[23] = bmpHeight[1]; byteMap[24] = bmpHeight[2]; byteMap[25] = bmpHeight[3]; // maps each element in the byte array to the correct position
            byteMap[26] = 4; byteMap[27] = 0; // sets the number of colour plans (4 for rgba)
            byteMap[28] = 32; byteMap[29] = 0; // sets the colour depth (32 otherwise height must be less than width)
            byteMap[30] = 0; byteMap[31] = 0; byteMap[32] = 0; byteMap[33] = 0; // sets the compression method to BI_RGB (no compression)
            byteMap[34] = 0; byteMap[35] = 0; byteMap[36] = 0; byteMap[37] = 0; // sets the raw image size, 0 can be used for BI_RGB
            byte[] bmpHorizontalResolution = BitConverter.GetBytes(Convert.ToInt32(gridWidth)); // finds the horizontal resolution in PPM but multiplying the gridWidth by deltaX, a real world measurement
            byteMap[38] = bmpHorizontalResolution[0]; byteMap[39] = bmpHorizontalResolution[1]; byteMap[40] = bmpHorizontalResolution[2]; byteMap[41] = bmpHorizontalResolution[3];
            byte[] bmpVerticalResolution = BitConverter.GetBytes(Convert.ToInt32(gridHeight)); // finds the vertical resolution in PPM but multiplying the gridHeight by deltaX, a real world measurement
            byteMap[42] = bmpVerticalResolution[0]; byteMap[43] = bmpVerticalResolution[1]; byteMap[44] = bmpVerticalResolution[2]; byteMap[45] = bmpVerticalResolution[3];
            byte[] bmpColourPaletteCount = BitConverter.GetBytes(Convert.ToInt32(Math.Pow(gridWidth * gridHeight, 2))); // gets the number of colours (254*2 + 1 for white)
            byteMap[46] = bmpColourPaletteCount[0]; byteMap[47] = bmpColourPaletteCount[1]; byteMap[48] = bmpColourPaletteCount[2]; byteMap[49] = bmpColourPaletteCount[3];
            byteMap[50] = 0; byteMap[51] = 0; byteMap[52] = 0; byteMap[53] = 0;

            return byteMap;
        }

        static int GetBitmapIndex(int x, int y, int channel)
        {
            return 4 * (x + y * gridWidth) + channel + 54;

        }

        public void DisplayGrid(float[,] gridToDisplay)
        {
            byte[] display = new byte[gridWidth * gridHeight * 4 + 54];
            display = AddMetaData(display);


            for (int displayY = 0; displayY < gridHeight; displayY++)
            {
                for (int displayX = 0; displayX < gridWidth; displayX++)
                {
                    display[GetBitmapIndex(displayX, displayY, 2)] = Convert.ToByte(Math.Min(255 - BlueFormat(gridToDisplay[displayX,displayY]) + RedFormat(gridToDisplay[displayX,displayY]), 255));
                    display[GetBitmapIndex(displayX, displayY, 1)] = Convert.ToByte(255 - Math.Max(RedFormat(gridToDisplay[displayX,displayY]), BlueFormat(gridToDisplay[displayX,displayY])));
                    display[GetBitmapIndex(displayX, displayY, 0)] = Convert.ToByte(Math.Min(255 - RedFormat(gridToDisplay[displayX,displayY]) + BlueFormat(gridToDisplay[displayX,displayY]), 255));
                }
            }

            /*foreach (byte bite in display)
            {
                Console.WriteLine(bite);
            }*/

            string bitmapFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\FluidSimData";
            if (!Directory.Exists(bitmapFolder))
            {
                Directory.CreateDirectory(bitmapFolder);
            }

            File.WriteAllBytes(bitmapFolder + @"\GridDisplay.bmp", display);
        }

        // converts the divergence into a value for red if it's positive
        static int RedFormat(float unformatted)
        {
            int formatting = Convert.ToInt32(Math.Max(Math.Min(unformatted, 255), 0));
            return formatting;
        }

        // converts the divergence into a value for blue if it's negative
        static int BlueFormat(float unformatted)
        {
            int formatting = Convert.ToInt32(Math.Abs(Math.Min(Math.Max(unformatted, -255), 0)));
            return formatting;
        }
    }
}
