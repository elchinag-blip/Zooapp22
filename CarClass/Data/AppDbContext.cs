using CarApp.Models;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CarApp.Data
{
    internal class AppDbContext
    {
        public Car[] cars;

        public AppDbContext()
        {
            cars = new Car[5];
            {
                new Sedan(1, "BMW", "X5", 2016, "Black", 300, "Diesel");
                new Suv(2, "Toyota", "Rav4", 2020, "White", 200, "Hybrid");
                new Truck(3, "Volovo", "FH16", 2018, "Blue", 540, "Diesel");
                new Sedan(4, "Mercedes", "E420", 2015, "Silver", 250, "Petrol");
                new Suv(5, "Hundai", "Tucson", 2019, "Red", 170, "Petrol");
            }
            ;

        }

        public void GetAlldatas()
        {
            foreach (var car in cars)
            {
                car.Info();
            }
        }

        public void GetById(int id)
        {
            foreach (var car in cars)
            {
                if (car.Id == id)
                {
                    car.Info();
                    return;
                }
            }
            Console.WriteLine("Car not faund");
        }


        public void GetByBrand(string brand)
        {
            foreach (var car in cars)
            {
                if (car.Brand.ToLower() == brand.ToLower())
                {
                    car.Info();
                    return;
                }
            }
        }

        public void GetByModel(string model)
        {
            foreach (var car in cars)
            {
                if (car.Model.ToLower() == model.ToLower())
                {
                    car.Info();
                    return;
                }
            }
        }

        public void GetByCarYear(int startYear, int endYear)
        {
            foreach (var car in cars)
            {
                if (car.Year >= startYear && car.Year <= endYear)
                {
                    car.Info();
                    return;
                }
            }
        }

        public Car GetCarById(int id)
        {
            foreach (var car in cars)
            {
                if (car.Id == id)
                {
                    return car;
                }
            }
            return null;
        }


    }
}


