using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Euler_Based_Fluid_Sim_att2
{
    public class FloatMatrix
    {
        public float[,] MatrixArray { get; }

        private int Width;
        private int Height;
        private int count;

        public FloatMatrix(float[,] array)
        {
            this.MatrixArray = array;

            Width = array.GetLength(0);
            Height = array.GetLength(1);
        }

        
        /*public FloatMatrix GetProductV2(FloatMatrix multiplicandMatrix)
        {
            if (this.Width == multiplicandMatrix.Height)
            {
                // transposes to get easier access to the array
                float[,] multiplierMatrixArray = GetTransposed().MatrixArray;
                float[,] productArray = new float[multiplicandMatrix.Width, this.Height];

                // where each row/column in matrix multiplication
                float[,] multipliers = new float[1,this.Width];
                float[,] multiplicands = new float[1, multiplicandMatrix.Height];

                
                for (int multiplierRow = 0; multiplierRow < this.Height; multiplierRow++)
                {
                    // gets the row of the multiplier
                    Array.Copy(multiplierMatrixArray, multiplierRow * this.Width, multipliers, 0, this.Width);
                    for (int multiplicandColumn = 0; multiplicandColumn < multiplicandMatrix.Width; multiplicandColumn++)
                    {
                        // gets the column f the multiplicand
                        Array.Copy(multiplicandMatrix.MatrixArray, multiplicandColumn * multiplicandMatrix.Height, multiplicands, 0, multiplicandMatrix.Height);

                        // gets the sum of the row times the column
                        for (int multiplication = 0; multiplication < this.Width; multiplication++) { productArray[multiplicandColumn, this.Height - (multiplierRow + 1)] += multiplicands[0, multiplication] * multipliers[0, multiplication]; }
                    }
                }

                return new FloatMatrix(productArray);
            }
            throw new ArgumentException("this.Width != multiplicandMatrix.Height");
        }
        */

        
        public FloatMatrix GetProduct(FloatMatrix multiplicandMatrix)
        {
            if (this.Width == multiplicandMatrix.Height)
            {
                // transposes to get easier access to the array
                float[,] multiplierMatrixArray = this.MatrixArray;
                float[,] multiplicandMatrixArray = multiplicandMatrix.MatrixArray;
                float[,] productArray = new float[multiplicandMatrix.Width, this.Height];

                Parallel.For(0, multiplicandMatrix.Width, x =>
                {
                    for (int y = 0; y < this.Height; y++)
                    {
                        for (int step = 0; step < this.Width; step++)
                        {
                            productArray[x, y] += multiplierMatrixArray[step, y] * multiplicandMatrixArray[x, this.Width - (step + 1)];
                        };
                    };
                });
                return new FloatMatrix(productArray);
            }
            throw new ArgumentException("this.Width != multiplicandMatrix.Height");
        }

        // overflow for scalar
        public FloatMatrix GetProduct(float multiplier)
        {
            float[,] productArray = new float[Width, Height];

            for (int x = 0; x < Width; x++)
            {
                for (int y = 0; y < Height; y++)
                {
                    productArray[x, y] = MatrixArray[x, y] * multiplier;
                }
            }
            return new FloatMatrix(productArray);
        }

        public FloatMatrix GetTransposedV2()
        {
            float[,] transposedArray = new float[Height, Width];
            for (int arrayX = 0; arrayX < Width; arrayX++)
            {
                for (int arrayY = 0; arrayY < Height; arrayY++)
                {
                    transposedArray[Height - (arrayY + 1), Width - (arrayX + 1)] = MatrixArray[arrayX, arrayY];
                }
            }
            return new FloatMatrix(transposedArray);
        }

        public FloatMatrix GetTransposed()
        {
            float[,] transposedArray = new float[Height, Width];
            Parallel.For(0, Width, x =>
            {
                for (int y = 0; y < Height; y++)
                {
                    transposedArray[Height - (y + 1), Width - (x + 1)] = MatrixArray[x, y];
                }
            });
            return new FloatMatrix(transposedArray);
        }

        public float GetScalar()
        {
            if (Width == 1 && Height == 1)
            {
                return MatrixArray[0,0];
            }
            throw new ArgumentException("only a 1 by 1 array can be converted to a scalar");
        }

        public FloatMatrix GetSum(FloatMatrix summandMatrix, bool isNegative)
        {
            if (this.Width == summandMatrix.Width && this.Height == summandMatrix.Height)
            {

                float mathmaticalNegative = 1 - Convert.ToInt32(isNegative) * 2;
                float[,] sumArray = new float[this.Width, this.Height];

                for (int x = 0; x < this.Width; x++)
                {
                    for (int y = 0; y < this.Height; y++)
                    {
                        sumArray[x, y] = summandMatrix.MatrixArray[x, y] * mathmaticalNegative + this.MatrixArray[x, y];
                    }
                }

                return new FloatMatrix(sumArray);
            }
            throw new ArgumentException("widths and heights must match");
        }

        public float FindLInfNorm()
        {
            if (Height == 1 || Width == 1)
            {
                float max = 0;
                foreach (float component in this.MatrixArray) { if (Math.Abs(component) > max) { max = Math.Abs(component); } }
                return max; // returns LInfNorm*/
            }
            throw new ArgumentNullException("must be a vector");
        }

    }
}
