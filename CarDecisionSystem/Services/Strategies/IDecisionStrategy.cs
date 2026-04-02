using System.Collections.Generic;
using CarDecisionSystem.Models;

namespace CarDecisionSystem.Services.Strategies
{
    public interface IDecisionStrategy
    {
        Dictionary<Car, double> Calculate(EvaluationMatrix matrix);
    }
}