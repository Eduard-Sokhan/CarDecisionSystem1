using System;

namespace CarDecisionSystem.Services
{
    public class ValidationService
    {
        public double ValidateDouble(string input, string fieldName, double min, double max)
        {
            if (!double.TryParse(input, out double value))
                throw new Exception($"{fieldName}: некоректне число");

            if (value < min || value > max)
                throw new Exception($"{fieldName}: має бути від {min} до {max}");

            return value;
        }
    }
}