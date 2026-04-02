using System.Collections.Generic;
using CarDecisionSystem.Models;

namespace CarDecisionSystem.Data.Interfaces
{
    public interface ICarRepository
    {
        List<Car> GetAll();
        void Add(Car car);
    }
}