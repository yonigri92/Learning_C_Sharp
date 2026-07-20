using System;
using System.Collections.Generic;
namespace Learning_C_Sharp
{
    internal class Program
    {
        private static void Main(string[] args)
                {
                    int[][] grid = new int[][]
                    {
                        new int[] { 1, 2, 3 },
                        new int[] { 4, 5, 6 },
                        new int[] { 7, 8, 9 }
                    };

                    Solution sol = new Solution();
                    IList<IList<int>> result = sol.ShiftGrid(grid, 1);

                    // Print output
                    foreach (var r in result)
                    {
                        Console.WriteLine(string.Join(", ", r));
                    }
                }
        public class Solution {
            public IList<IList<int>> ShiftGrid(int[][] grid, int k) {
                //initialise a new matrix with the same size
                int row = grid.Length;
                int col = grid[0].Length;
                int[][] newGrid = new int[row][];
                int totalElements = row * col;
                for(int i = 0; i < row; i++)
                {
                    newGrid[i] = new int[col];
                }
                int newrow,newcol;
                // for each item in the original matrix place it in the new location in the new matrix

                for(int i = 0; i < row; i++)
                {
                    for(int j = 0; j < col; j++)
                    {
                        int currentlocation = i*col+j;
                        newcol = (currentlocation+k)%col;
                        //newrow =  (currentlocation+k)/col;// error here! out of bounds need to add [1]
                        newrow =  ((currentlocation+k)%totalElements)/col;
                        newGrid[newrow][newcol] = grid[i][j];
                    }
                }
                //return newGrid;
                // Convert int[][] to List<IList<int>> for LeetCode's expected return type
                List<IList<int>> result = new List<IList<int>>();
                for (int i = 0; i < row; i++)
                {
                    result.Add(new List<int>(newGrid[i]));
                }

                return result;
            }
        }
    }
}