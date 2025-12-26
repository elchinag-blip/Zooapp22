using System;
using System.Collections.Generic;
using System.Text;

namespace CarApp.Models
{
    internal class Sedan : Car
    {
        public Sedan(int id, string brand, string model, int year, string color, int horsePower, string engineType)
            :base(id, brand, model, year, color, horsePower, engineType) { }
      

        public override void Drive()
        {
            Console.WriteLine($"Sedan {Brand} {Model} drives smoothly with engine : {EngineType}");
        }
    }
}
