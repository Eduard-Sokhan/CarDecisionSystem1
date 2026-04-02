using System.Text;
using CarDecisionSystem.Models;

namespace CarDecisionSystem.Services
{
    public class ExplanationService
    {
        public string Explain(Car car, EvaluationMatrix matrix)
        {
            var sb = new StringBuilder();

            int i = matrix.Cars.IndexOf(car);

            sb.AppendLine($"🔍 Аналіз авто: {car.Name}");
            sb.AppendLine("--------------------------------");

            double total = 0;

            for (int j = 0; j < matrix.Criteria.Count; j++)
            {
                var c = matrix.Criteria[j];
                double value = matrix.Matrix[i, j];

                double normalized = c.Type == "maximize"
                    ? value / 10
                    : 1 / (value + 1);

                double contribution = normalized * c.Weight;
                total += contribution;

                sb.AppendLine($"{c.Name}:");
                sb.AppendLine($"  значення = {value}");
                sb.AppendLine($"  нормалізація = {normalized:F3}");
                sb.AppendLine($"  вага = {c.Weight}");
                sb.AppendLine($"  внесок = {contribution:F3}");
                sb.AppendLine();
            }

            sb.AppendLine($"Загальний бал: {total:F3}");

            return sb.ToString();
        }
    }
}