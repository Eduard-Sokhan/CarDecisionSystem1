using System.Collections.Generic;

namespace CarDecisionSystem.Models
{
    public class EvaluationMatrix
    {
        public List<Car> Cars { get; set; }
        public List<Criterion> Criteria { get; set; }

        public double[,] Matrix { get; set; }

        public void Build()
        {
            Matrix = new double[Cars.Count, Criteria.Count];

            for (int i = 0; i < Cars.Count; i++)
            {
                for (int j = 0; j < Criteria.Count; j++)
                {
                    Matrix[i, j] = GetValue(Cars[i], Criteria[j].Name);
                }
            }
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