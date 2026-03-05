using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Euler_Based_Fluid_Sim_att2
{
    public class Conjugate_Gradient
    {
        private float[,] coefficientArray;
        private bool[,] SolidGrid;
        private float tolerance = (float) Math.Pow(10, -6);

        private int divergenceWidth;
        private int divergenceHeight;
        private float Constant;

        public Conjugate_Gradient(int gridWidth, int gridHeight, bool[,] solids)
        {
            divergenceWidth = gridWidth;
            divergenceHeight = gridHeight;
            Constant = Program.deltaTime / (Program.deltaX * Program.deltaX * Program.density);
            SolidGrid = solids;
            BuildCoefficientArray();
        }

        public float[,] UpdatePressure(float[,] divergenceGrid)
        {
            //float[,] test = new float[,] { { 6, 3, 0 }, { 7, 4, 1 }, { 8, 5, 2 } };
            //float[,] test2 = new float[,] { { 1 }, { 2 }, { 3 }, { 4 }, { 5 } };
            //float[,] transposedTest = new float[,] { { 5, 4, 3 }, { 2, 1, 0 } };
            //FloatMatrix floatMatrix = new FloatMatrix(test);
            //FloatMatrix floatMatrix1 = new FloatMatrix(test2);
            //displayGrid(floatMatrix.GetProduct(floatMatrix1).MatrixArray);

            float[,] divergences = ArrayFlattening(divergenceGrid);

            /*float[,] test2 = { { 0, 1, 2, 3, 4, 5, 6, 7, 8 } };
            
            DisplayGrid(ArrayChonkifying(test2));*/

            // create matrices
            FloatMatrix pressureMatrices = new FloatMatrix(new float[1, divergenceWidth * divergenceHeight]);
            FloatMatrix divergenceMatrices = new FloatMatrix(divergences);
            FloatMatrix coefficientMatrices = new FloatMatrix(coefficientArray);
            //coefficientMatrices = coefficientMatrices.GetProduct(Constant);
            divergenceMatrices = divergenceMatrices.GetProduct(-1);


            /*coefficientMatrices = new FloatMatrix(new float[,] { { -0.0113f, 2.5409f }, { 0.5287f, -0.0113f } });
            divergenceMatrices = new FloatMatrix(new float[,] { { 0.3719f, 1.3864f } });
            pressureMatrices = new FloatMatrix(new float[,] { { -4f, -3f } });*/

            /*coefficientMatrices = new FloatMatrix(new float[,] { { -0.0851f, 0.0572f, 0.4738f }, { -0.5055f, 3.4858f, 0.0572f }, { 0.7444f, -0.5055f, -0.0851f } });
            divergenceMatrices = new FloatMatrix(new float[,] { { -0.0043f,  2.2501f,  0.2798f } });
            pressureMatrices = new FloatMatrix(new float[,] { { -7f, 1f, 3f } });*/

            /*coefficientMatrices = new FloatMatrix(new float[,] { { 1, 4 }, { 3, 1 } });
            divergenceMatrices = new FloatMatrix(new float[,] { { 2, 1 } });
            pressureMatrices = new FloatMatrix(new float[,] { { 1, 2 } });*/

            /*DisplayGrid(coefficientMatrices.MatrixArray);
            DisplayGrid(divergenceMatrices.MatrixArray);
            DisplayGrid(pressureMatrices.MatrixArray);*/

            FloatMatrix residualMatrices;
            FloatMatrix newResidualMatrices;
            FloatMatrix angleMatrices;
            float moveDistance;
            float angleSlider;

            // algorithm setup
            //Console.Write("\n"); DisplayGrid(divergenceMatrices.MatrixArray); Console.Write("\n"); DisplayGrid(coefficientMatrices.GetProduct(pressureMatrices).MatrixArray); Console.Write("\n");
            residualMatrices = divergenceMatrices.GetSum(coefficientMatrices.GetProduct(pressureMatrices), true);
            angleMatrices = residualMatrices;
            //DisplayGrid(residualMatrices.MatrixArray); Console.Write("\n");
            //newResidualMatrices = residualMatrices;
            //DisplayGrid(residualMatrices.MatrixArray);
            /*
            DateTime counter;
            counter = DateTime.UtcNow;
            int loops = 100;

            for (int i = 0; i < loops; i++)
            {
                angleMatrices.GetTransposedV2().GetProductV2(coefficientMatrices);
                Console.WriteLine(i);
            }

            
            TimeSpan timeSpan = DateTime.UtcNow - counter;

            Console.Write("\n\n\n");
            Console.WriteLine(timeSpan.TotalSeconds/loops);
            Console.Write("\n\n\n");

            counter = DateTime.UtcNow;

            for (int i = 0; i < loops; i++)
            {
                angleMatrices.GetTransposed().GetProduct(coefficientMatrices);
                Console.WriteLine(i);
            }
            
            timeSpan = DateTime.UtcNow - counter;
            Console.Write("\n\n\n");
            Console.WriteLine(timeSpan.TotalSeconds / loops);*/

            // loop

            while (residualMatrices.FindLInfNorm() > tolerance)
            {
                moveDistance = residualMatrices.GetTransposed().GetProduct(residualMatrices).GetScalar() / angleMatrices.GetTransposed().GetProduct(coefficientMatrices).GetProduct(angleMatrices).GetScalar();
                pressureMatrices = pressureMatrices.GetSum(angleMatrices.GetProduct(moveDistance), false);
                newResidualMatrices = divergenceMatrices.GetSum(coefficientMatrices.GetProduct(pressureMatrices), true);
                angleSlider = newResidualMatrices.GetTransposed().GetProduct(newResidualMatrices).GetScalar() / residualMatrices.GetTransposed().GetProduct(residualMatrices).GetScalar();
                angleMatrices = newResidualMatrices.GetSum(angleMatrices.GetProduct(angleSlider), false);
                residualMatrices = newResidualMatrices;
                Console.WriteLine(residualMatrices.FindLInfNorm());
            }

            float[,] pressureGrid = ArrayChonkifying(pressureMatrices.MatrixArray);
            //DisplayGrid(pressureGrid);
            return pressureGrid;
        }

        
        private void BuildCoefficientArray()
        {
            int sideLength = divergenceWidth * divergenceHeight;
            coefficientArray = new float[sideLength,sideLength];

            BuildCoefficientCorners(sideLength);
            BuildCoefficientEdges(sideLength);

            // building the centers

            int squarePos;
            for (int squareY = 1; squareY < divergenceHeight - 1; squareY++)
            {
                for (int squareX = 1; squareX < divergenceWidth - 1; squareX++)
                {
                    squarePos = squareX + squareY * divergenceWidth;

                    coefficientArray[squarePos, sideLength - (squarePos + 1)] = 4 * Constant;
                    coefficientArray[squarePos + 1, sideLength - (squarePos + 1)] = -1 * Constant;
                    coefficientArray[squarePos - 1, sideLength - (squarePos + 1)] = -1 * Constant;
                    coefficientArray[squarePos + divergenceWidth, sideLength - (squarePos + 1)] = -1 * Constant;
                    coefficientArray[squarePos - divergenceWidth, sideLength - (squarePos + 1)] = -1 * Constant;
                }
            }
        }

        private void BuildCoefficientCorners(int sideLength)
        {
            // sideLength minus these numbers gives the correct y
            // these numbers minus 1 gives the correct x
            // the numbers are their position counting from 0,0 to divergenceWidth,divergenceHeight
            int[] cornerPositions = new int[] {0 + 1, divergenceWidth, sideLength - divergenceWidth + 1, sideLength};

            // for the first -1 value, 1 is added or removed from te x to find the first adjacent position
            // for the second -1 value the divergenceWidth is added or removed to move up or down in y (and hence find the adjacent position)
            coefficientArray[cornerPositions[0] - 1, sideLength - cornerPositions[0]] = 4 * Constant;
            coefficientArray[cornerPositions[0], sideLength - cornerPositions[0]] = -1 * Constant; coefficientArray[cornerPositions[0] + divergenceWidth - 1, sideLength - cornerPositions[0]] = -1 * Constant;
            coefficientArray[cornerPositions[1] - 1, sideLength - cornerPositions[1]] = 4 * Constant;
            coefficientArray[cornerPositions[1] - 2, sideLength - cornerPositions[1]] = -1 * Constant; coefficientArray[cornerPositions[1] + divergenceWidth - 1, sideLength - cornerPositions[1]] = -1 * Constant;
            coefficientArray[cornerPositions[2] - 1, sideLength - cornerPositions[2]] = 4 * Constant;
            coefficientArray[cornerPositions[2], sideLength - cornerPositions[2]] = -1 * Constant; coefficientArray[cornerPositions[2] - divergenceWidth - 1, sideLength - cornerPositions[2]] = -1 * Constant;
            coefficientArray[cornerPositions[3] - 1, sideLength - cornerPositions[3]] = 4 * Constant;
            coefficientArray[cornerPositions[3] - 2, sideLength - cornerPositions[3]] = -1 * Constant; coefficientArray[cornerPositions[3] - divergenceWidth - 1, sideLength - cornerPositions[3]] = -1 * Constant;
        }

        private void BuildCoefficientEdges(int sideLength)
        {
            // same idea for x and y as used in corners

            // Top Edges
            int topOffset = divergenceWidth * (divergenceHeight - 1);
            for (int edge = 1; edge < divergenceWidth - 1; edge++)
            {
                coefficientArray[topOffset + edge, sideLength - (topOffset + edge + 1)] = 4 * Constant;
                coefficientArray[topOffset + edge - 1, sideLength - (topOffset + edge + 1)] = -1 * Constant;
                coefficientArray[topOffset + edge + 1, sideLength - (topOffset + edge + 1)] = -1 * Constant;
                coefficientArray[topOffset + edge - divergenceWidth, sideLength - (topOffset + edge + 1)] = -1 * Constant;
            }

            // Bottom Edges
            for (int edge = 1; edge < divergenceWidth - 1; edge++)
            {
                coefficientArray[edge, sideLength - (edge + 1)] = 4 * Constant;
                coefficientArray[edge - 1, sideLength - (edge + 1)] = -1 * Constant;
                coefficientArray[edge + 1, sideLength - (edge + 1)] = -1 * Constant;
                coefficientArray[edge + divergenceWidth, sideLength - (edge + 1)] = -1 * Constant;
            }

            // Left Edges
            int edgePos;
            for (int edge = 1; edge < divergenceHeight - 1; edge++)
            {
                edgePos = edge * divergenceWidth;

                coefficientArray[edgePos, sideLength - (edgePos + 1)] = 4 * Constant;
                coefficientArray[edgePos + 1, sideLength - (edgePos + 1)] = -1 * Constant;
                coefficientArray[edgePos + divergenceWidth, sideLength - (edgePos + 1)] = -1 * Constant;
                coefficientArray[edgePos - divergenceWidth, sideLength - (edgePos + 1)] = -1 * Constant;
            }

            // Right Edges
            for (int edge = 1; edge < divergenceHeight - 1; edge++)
            {
                edgePos = (edge + 1) * divergenceWidth - 1;

                coefficientArray[edgePos, sideLength - (edgePos + 1)] = 4 * Constant;
                coefficientArray[edgePos - 1, sideLength - (edgePos + 1)] = -1 * Constant;
                coefficientArray[edgePos + divergenceWidth, sideLength - (edgePos + 1)] = -1 * Constant;
                coefficientArray[edgePos - divergenceWidth, sideLength - (edgePos + 1)] = -1 * Constant;
            }
        }
        


        private void DisplayGrid(float[,] grid)
        {
            int count = 0;
            for (int y = grid.GetLength(1) - 1; y >= 0; y--)
            {
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    if (grid[x, y] != 0)
                    {
                        Console.Write(count);
                        Console.Write(" ");
                        Console.Write(grid[x, y]);
                        Console.Write("  ");
                        count = 0;
                    }
                    else
                    {
                        count += 1;
                    }
                }
                Console.WriteLine();
            }
            Console.Write(count);
        }

        private float[,] ArrayFlattening(float[,] divergenceGrid)
        {
            float[,] divergenceArray = new float[1,divergenceGrid.Length];

            for (int x = 0; x < divergenceWidth; x++)
            {
                for (int y = 0; y < divergenceHeight; y++)
                {
                    divergenceArray[0, y * divergenceWidth + x] = divergenceGrid[divergenceWidth - (x + 1),y];
                    //divergenceArray[0, y * divergenceWidth + x] = divergenceGrid[x, divergenceHeight - (y + 1)];
                    //divergenceArray[0, y * divergenceWidth + x] = divergenceGrid[x, y];
                    //divergenceArray[0, y * divergenceWidth + x] = divergenceGrid[divergenceWidth - (x + 1), divergenceHeight - (y + 1)];
                }
            }
            return divergenceArray;
        }

        private float[,] ArrayChonkifying(float[,] pressureArray)
        {
            float[,] pressureGrid = new float[divergenceWidth, divergenceHeight];

            for (int x = 0; x < divergenceWidth; x++)
            {
                for (int y = 0; y < divergenceHeight; y++)
                {
                    pressureGrid[divergenceWidth - (x + 1), y] = pressureArray[0, y * divergenceWidth + x];
                    //pressureGrid[x, divergenceHeight - (y + 1)] = pressureArray[0, y * divergenceWidth + x];
                    //pressureGrid[x, y] = pressureArray[0, y * divergenceWidth + x];
                    //pressureGrid[divergenceWidth - (x + 1), divergenceHeight - (y + 1)] = pressureArray[0, y * divergenceWidth + x];
                }
            }

            return pressureGrid;
        }
    }
}
