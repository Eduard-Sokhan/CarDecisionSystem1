using System.Collections.Generic;
using CarDecisionSystem.Models;

namespace CarDecisionSystem.Services
{
    public class CriteriaService
    {
        public List<Criterion> GetDefault()
        {
            return new List<Criterion>
            {
                new Criterion { Name = "Price", Weight = 5, Type = "minimize" },
                new Criterion { Name = "Fuel", Weight = 5, Type = "minimize" },
                new Criterion { Name = "Power", Weight = 5, Type = "maximize" },
                new Criterion { Name = "Comfort", Weight = 5, Type = "maximize" },
                new Criterion { Name = "Reliability", Weight = 5, Type = "maximize" }
            };
        }
    }
}