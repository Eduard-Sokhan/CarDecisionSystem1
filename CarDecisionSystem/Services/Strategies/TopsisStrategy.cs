using System;
using System.Collections.Generic;
using System.Linq;
using CarDecisionSystem.Models;

namespace CarDecisionSystem.Services.Strategies
{
    public class TopsisStrategy : IDecisionStrategy
    {
        public Dictionary<Car, double> Calculate(EvaluationMatrix matrix)
        {
            int m = matrix.Cars.Count;
            int n = matrix.Criteria.Count;

            double[,] norm = new double[m, n];

            for (int j = 0; j < n; j++)
            {
                double sumSq = 0;
                for (int i = 0; i < m; i++)
                    sumSq += Math.Pow(matrix.Matrix[i, j], 2);

                double denom = Math.Sqrt(sumSq);

                for (int i = 0; i < m; i++)
                    norm[i, j] = matrix.Matrix[i, j] / denom;
            }

            double[] ideal = new double[n];
            double[] antiIdeal = new double[n];

            for (int j = 0; j < n; j++)
            {
                var column = Enumerable.Range(0, m).Select(i => norm[i, j]);

                if (matrix.Criteria[j].Type == "maximize")
                {
                    ideal[j] = column.Max();
                    antiIdeal[j] = column.Min();
                }
                else
                {
                    ideal[j] = column.Min();
                    antiIdeal[j] = column.Max();
                }
            }

            var result = new Dictionary<Car, double>();

            for (int i = 0; i < m; i++)
            {
                double dPlus = 0;
                double dMinus = 0;

                for (int j = 0; j < n; j++)
                {
                    dPlus += Math.Pow(norm[i, j] - ideal[j], 2);
                    dMinus += Math.Pow(norm[i, j] - antiIdeal[j], 2);
                }

                dPlus = Math.Sqrt(dPlus);
                dMinus = Math.Sqrt(dMinus);

                double score = dMinus / (dPlus + dMinus);

                result[matrix.Cars[i]] = score;
            }

            return result;
        }
    }
}