using ZooApp;
using ZooApp.Helpers;
using ZooApp.Model;



AnimalName: Console.WriteLine("Add animal name");
string? name = Console.ReadLine();

if (string.IsNullOrEmpty(name))
{
    ExtensionMessage.EmptyInput();
    goto AnimalName;
}



AnimalAge: Console.WriteLine("Add animal age");
string? ageInput = Console.ReadLine();

if (string.IsNullOrEmpty(ageInput))
{
    ExtensionMessage.EmptyInput();
    goto AnimalAge;
}

int age = int.Parse(ageInput.Trim());

if(age <= 0)
{
    Console.WriteLine("Age must be greater than 0");
    goto AnimalAge;
}


AnimalColor: Console.WriteLine("Add animal color");
string? color = Console.ReadLine();

if (string.IsNullOrEmpty(color))
{
    ExtensionMessage.EmptyInput();
    goto AnimalColor;
}

AnimalWeight: Console.WriteLine("Add animal weight");
string? weightInput = Console.ReadLine();

if (string.IsNullOrEmpty(weightInput))
{
    ExtensionMessage.EmptyInput();
    goto AnimalWeight;
}

double weight = double.Parse(weightInput.Trim());


AnimalType: Console.WriteLine("Choose animal type(dog,cat,horse)");
string? type = Console.ReadLine().Trim().ToLower();

if (string.IsNullOrEmpty(type))
{
    ExtensionMessage.EmptyInput();
    goto AnimalType;
}


Animal animal;

switch (type)
{
    case "dog":
        animal = new Dog { Name = name.Trim(), Age = age, Color = color.Trim(), Weight = weight };
        break;

          case "cat":
        animal = new Dog { Name = name.Trim(), Age = age, Color = color.Trim(), Weight = weight };
        break;

          case "horse":
        animal = new Dog { Name = name.Trim(), Age = age, Color = color.Trim(), Weight = weight };
        break;

    default:
        Console.WriteLine("Unkown type");
        return;

};

animal.Info();
animal.Speak();








