using System.Collections.Generic;
using System.Linq;
using System.Text;
using CarDecisionSystem.Models;
using CarDecisionSystem.Services;
using CarDecisionSystem.Services.Strategies;
using CarDecisionSystem.Data.Interfaces;

namespace CarDecisionSystem.Controllers
{
    public class CarController
    {
        private readonly ICarRepository repo;
        private readonly CriteriaService criteriaService;
        private readonly ValidationService validator;
        private readonly ExplanationService explanationService = new();
        public CarController(ICarRepository repository)
        {
            repo = repository;
            criteriaService = new CriteriaService();
            validator = new ValidationService();
        }

        public List<Car> GetCars() => repo.GetAll();

        public List<Criterion> GetCriteria() => criteriaService.GetDefault();

        public void AddCar(string name, string price, string fuel,
                           string power, string comfort, string reliability)
        {
            var car = new Car
            {
                Name = name,
                Price = validator.ValidateDouble(price, "Ціна", 0, 1_000_000),
                FuelConsumption = validator.ValidateDouble(fuel, "Паливо", 0, 30),
                Power = validator.ValidateDouble(power, "Потужність", 1, 10),
                Comfort = validator.ValidateDouble(comfort, "Комфорт", 1, 10),
                Reliability = validator.ValidateDouble(reliability, "Надійність", 1, 10)
            };

            repo.Add(car);
        }

        public string Calculate(List<Criterion> criteria, string method)
        {
            var cars = repo.GetAll();

            var matrix = new EvaluationMatrix
            {
                Cars = cars,
                Criteria = criteria
            };

            matrix.Build();

            IDecisionStrategy strategy = method switch
            {
                "TOPSIS" => new TopsisStrategy(),
                "MULTI" => new MultiplicativeStrategy(),
                _ => new WeightedSumStrategy()
            };

            var scores = strategy.Calculate(matrix);

            var ranked = scores.OrderByDescending(x => x.Value).ToList();

            var sb = new StringBuilder();

            sb.AppendLine($"=== Рейтинг ({method}) ===");

            foreach (var r in ranked)
                sb.AppendLine($"{r.Key.Name} -> {r.Value:F3}");

            var best = ranked.First().Key;

            sb.AppendLine($"\n🏆 Кращий: {best.Name}\n");

            sb.AppendLine(explanationService.Explain(best, matrix));

            return sb.ToString();
        }
    }
}