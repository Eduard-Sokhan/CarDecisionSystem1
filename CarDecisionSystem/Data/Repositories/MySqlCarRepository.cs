using System.Collections.Generic;
using MySql.Data.MySqlClient;
using CarDecisionSystem.Models;
using CarDecisionSystem.Data.Interfaces;
using CarDecisionSystem.Data.Db;

namespace CarDecisionSystem.Data.Repositories
{
    public class MySqlCarRepository : ICarRepository
    {
        public List<Car> GetAll()
        {
            var list = new List<Car>();

            using var conn = DbConnectionFactory.Create();
            conn.Open();

            var cmd = new MySqlCommand("SELECT * FROM Cars", conn);
            var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Car
                {
                    Id = reader.GetInt32("Id"),
                    Name = reader.GetString("Name"),
                    Price = reader.GetDouble("Price"),
                    FuelConsumption = reader.GetDouble("FuelConsumption"),
                    Power = reader.GetDouble("Power"),
                    Comfort = reader.GetDouble("Comfort"),
                    Reliability = reader.GetDouble("Reliability")
                });
            }

            return list;
        }

        public void Add(Car car)
        {
            using var conn = DbConnectionFactory.Create();
            conn.Open();

            var cmd = new MySqlCommand(
                "INSERT INTO Cars(Name, Price, FuelConsumption, Power, Comfort, Reliability) " +
                "VALUES(@n,@p,@f,@pow,@c,@r)", conn);

            cmd.Parameters.AddWithValue("@n", car.Name);
            cmd.Parameters.AddWithValue("@p", car.Price);
            cmd.Parameters.AddWithValue("@f", car.FuelConsumption);
            cmd.Parameters.AddWithValue("@pow", car.Power);
            cmd.Parameters.AddWithValue("@c", car.Comfort);
            cmd.Parameters.AddWithValue("@r", car.Reliability);

            cmd.ExecuteNonQuery();
        }
    }
}