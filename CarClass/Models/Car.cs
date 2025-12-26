using System;
using System.Collections.Generic;
using System.Text;

namespace CarApp.Models
{
    internal class Car
    {
        public int Id { get; set; }

        public string Brand { get; set; }

        public string Model { get; set; }

        public string Color { get; set; }

        public int Year { get; set; }

        private int _horsePower;

        public int HorsePower
        {
            get
            {
                return _horsePower;
            }

            set
            {
                if(value <= 0)
                {
                    Console.WriteLine("Horse power must be creater than 0");
                }
                else
                {
                    _horsePower = value;
                }
            }
        }

        protected string EngineType;

        public Car(int id, string brand, string model, int year, string color, int horsePower, string engineType)
        {
            this.Id = id;
            this.Brand = brand;
            this.Model = model;
            this.Year = year;
            this.Color = color;
            this.HorsePower = horsePower;
            this.EngineType = engineType;
        }


        public virtual void Info()
        {
            Console.WriteLine($"{Id}: {Brand}, {Model}, Year:{Year}, Color: {Color}, HP: {HorsePower}");
        }

        public virtual void Drive()
        {
            Console.WriteLine("Car for drive");
        }
    }
}
