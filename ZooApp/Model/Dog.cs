using System;
using System.Collections.Generic;
using System.Text;

namespace ZooApp.Model
{
    internal class Dog : Animal
    {
        public override void Speak() => Console.WriteLine("Dog sound hamham");
    }
}
