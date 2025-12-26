using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace ZooApp.Model
{
    internal class Cat : Animal
    {
        public override void Speak() => Console.WriteLine("Cat sound Miyauu");
        
    }
}
