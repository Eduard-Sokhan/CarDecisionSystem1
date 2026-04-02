using System.Collections.Generic;
using System.Linq;
using CarDecisionSystem.Models;

namespace CarDecisionSystem.Services
{
    public class DecisionService
    {
        public Dictionary<Car, double> Calculate(List<Car> cars, List<Criterion> criteria)
        {
            var result = new Dictionary<Car, double>();

            foreach (var car in cars)
            {
                double score = 0;

                foreach (var c in criteria)
                {
                    double value = GetValue(car, c.Name);

                    double normalized = c.Type == "maximize"
                        ? value / 10.0
                        : 1.0 / (value + 1);

                    score += normalized * c.Weight;
                }

                result[car] = score;
            }

            return result;
        }

        private double GetValue(Car car, string criterion)
        {
            return criterion switch
            {
                "Price" => car.Price,
                "Fuel" => car.FuelConsumption,
                "Power" => car.Power,
                "Comfort" => car.Comfort,
                "Reliability" => car.Reliability,
                _ => 0
            };
        }
    }
}