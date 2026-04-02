using System;
using System.Collections.Generic;
using CarDecisionSystem.Models;

namespace CarDecisionSystem.Services.Strategies
{
    public class MultiplicativeStrategy : IDecisionStrategy
    {
        public Dictionary<Car, double> Calculate(EvaluationMatrix matrix)
        {
            var result = new Dictionary<Car, double>();

            for (int i = 0; i < matrix.Cars.Count; i++)
            {
                double score = 1;

                for (int j = 0; j < matrix.Criteria.Count; j++)
                {
                    var c = matrix.Criteria[j];
                    double value = matrix.Matrix[i, j];

                    double normalized = c.Type == "maximize"
                        ? value / 10
                        : 1 / (value + 1);

                    score *= Math.Pow(normalized, c.Weight);
                }

                result[matrix.Cars[i]] = score;
            }

            return result;
        }
    }
}