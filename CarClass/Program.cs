
using CarApp.Data;
using CarApp.Models;
using System.Runtime.InteropServices;


AppDbContext context = new();

while (true)
{
    Console.WriteLine("\n === Cars Menu ===");
    Console.WriteLine("1 Get all cars");
    Console.WriteLine("2 Get car by Id");
    Console.WriteLine("3 Get cars by Brand");
    Console.WriteLine("4 Get cars by Model");
    Console.WriteLine("5 Get cars by Year Range");
    Console.WriteLine("6 Test Drive");
    Console.WriteLine("0 Exit");
    Console.WriteLine("Choose option");

    string choice = Console.ReadLine();

        switch (choice)
    {
        case "1":
            context.GetAlldatas();
            break;
        case "2":
            Console.WriteLine("add Id: ");
            int id = int.Parse(Console.ReadLine().Trim());
            context.GetById(id);
            break;

        case "3":
            Console.WriteLine("add brand: ");
            string brand = Console.ReadLine().Trim();
            context.GetByBrand(brand);
            break;


        case "4":
            Console.WriteLine("add model: ");
            string model = Console.ReadLine().Trim();
            context.GetByModel(model);
            break;


        case "5":
            Console.WriteLine("add start year: ");
            int startYear = int.Parse(Console.ReadLine().Trim());
            Console.WriteLine("add end year");
            int endYear = int.Parse(Console.ReadLine().Trim());
            context.GetByCarYear(startYear, endYear);
            break;

        case "6":
            Console.WriteLine("add id for test drive");
            int driveId = int.Parse(Console.ReadLine().Trim());
            var car = context.GetCarById(driveId);

    }
}