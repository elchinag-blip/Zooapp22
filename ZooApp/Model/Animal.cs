using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp.Model
{
    internal class Animal
    {
        public string? Name { get; set; }
        public int Age { get; set; }
        public string? Color { get; set; }
        public double Weight { get; set; }


        public virtual void Speak()
        {
            Console.WriteLine("Animal Sound");
        }
        public void Info()
        {
            Console.WriteLine($"{Name}, Age: {Age}, Color {Color}, Weight {Weight} kg");
        }
    }
}
