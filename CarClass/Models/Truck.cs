using System;
using System.Collections.Generic;
using System.Text;

namespace CarApp.Models
{
    internal class Truck : Car
    {
        public Truck(int id, string brand, string model, int year, string color, int horsePower, string engineType)
    : base(id, brand, model, year, color, horsePower, engineType) { }


    }
}
