using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Euler_Based_Fluid_Sim_att2
{
    internal class Program
    {
        #region Assigning Variables
        private static Conjugate_Gradient pressureSolver;

        private static int gridHeight = 50;
        private static int gridWidth = 100;

        public const float deltaX = 1f; // width/height of a cell in metres
        public const float density = 1f;
        public const float deltaTime = 0.01f; // the time step

        // each creates a grid of 0f based on the gridWidth and gridHeight variables
        private static float[,] divergenceGrid = new float[gridWidth, gridHeight];
        private static bool[,] solidGrid = new bool[gridWidth, gridHeight];
        private static float[,] pressureGrid = new float[gridWidth, gridHeight];
        private static float[,] verticalVelocities = new float[gridWidth, gridHeight + 1];
        private static float[,] horizontalVelocities = new float[gridWidth + 1, gridHeight];
        #endregion Assigning Variables


        static void Main(string[] args)
        {
            pressureSolver = new Conjugate_Gradient(gridWidth, gridHeight, deltaTime / (deltaX * density));
            verticalVelocities[2, 2] = 3;
            UpdateDivergenceGrid();
            DateTime start = DateTime.UtcNow;
            pressureGrid = pressureSolver.UpdatePressure(divergenceGrid);
            Console.WriteLine(DateTime.UtcNow - start);
            pressureSolve();
            Console.Write("\n\n\n");
            //DisplayGrid(divergenceGrid);
            Console.Write("\n\n\n");
            UpdateDivergenceGrid();
            Console.Write("\n");
            Console.WriteLine(divergenceGrid.Cast<float>().Max());
            //DisplayGrid(divergenceGrid);
            //Output_Manager thing = new Output_Manager(gridWidth, gridHeight);
            //thing.DisplayGrid(divergenceGrid);

        }



        static void UpdateDivergenceGrid()
        {
            // creates the variables for each side of the cell being measured
            float leftVelocity;
            float topVelocity;
            float bottomVelocity;
            float rightVelocity;

            for (int dY = 0; dY < gridHeight; dY++)
            {
                leftVelocity = horizontalVelocities[0, dY]; // left needs to be assigned for the leftmost cell of each row

                for (int dX = 0; dX < gridWidth; dX++)
                {
                    topVelocity = verticalVelocities[dX, dY + 1];
                    bottomVelocity = verticalVelocities[dX, dY];
                    rightVelocity = horizontalVelocities[dX + 1, dY];
                    //rightVelocity = horizontalVelocities[dX + 1, 0];

                    // gets the changes in velocity across the cell to measure divergence
                    float gradX = (rightVelocity - leftVelocity) / deltaX;
                    float gradY = (topVelocity - bottomVelocity) / deltaX;

                    divergenceGrid[dX, dY] = gradX + gradY; // divergence is the sum of the change in velocity across the cell

                    leftVelocity = rightVelocity; // the right velocity of one cell is the same as the left velocity of the other
                }
            }
        }

        static void pressureSolve()
        {
            int horizontalWidth = horizontalVelocities.GetLength(0);
            int horizontalHeight = horizontalVelocities.GetLength(1);
            int verticalWidth = verticalVelocities.GetLength(0);
            int verticalHeight = verticalVelocities.GetLength(1);
            int pressureWidth = pressureGrid.GetLength(0);
            int presureHeight = pressureGrid.GetLength(1);
            float constant = deltaTime / (deltaX * density);

            for (int x = 0; x < horizontalWidth; x++)
            {
                for (int y = 0; y < horizontalHeight; y++)
                {
                    if (x > 0 && x < pressureWidth)
                    {
                        horizontalVelocities[x, y] -= (pressureGrid[x, y] - pressureGrid[x - 1, y]) * constant;
                    }
                    else if (x == 0)
                    {
                        horizontalVelocities[x, y] -= pressureGrid[x, y] * constant;
                    }
                    else
                    {
                        horizontalVelocities[x, y] += pressureGrid[x - 1, y] * constant;
                    }
                }
            }

            for (int x = 0; x < verticalWidth; x++)
            {
                for (int y = 0; y < verticalHeight; y++)
                {
                    if (y > 0 && y < presureHeight)
                    {
                        verticalVelocities[x, y] -= (pressureGrid[x, y] - pressureGrid[x, y - 1]) * constant;
                    }
                    else if (y == 0)
                    {
                        verticalVelocities[x, y] -= pressureGrid[x, y] * constant;
                    }
                    else
                    {
                        verticalVelocities[x, y] += pressureGrid[x, y - 1] * constant;
                    }
                }
            }

        }

        static void DisplayGrid(float[,] grid)
        {
            for (int y = grid.GetLength(1) - 1; y >= 0; y--)
            {
                for (int x = 0; x < grid.GetLength(0); x++)
                {
                    Console.Write(grid[x, y]);
                    for (int i = 0; i < 15 - grid[x, y].ToString().Length; i++)
                    {
                        Console.Write(" ");
                    }
                }
                Console.WriteLine();
            }
        }
    }
}
