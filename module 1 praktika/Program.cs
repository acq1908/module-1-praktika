
using System;
using System.Collections.Generic;

public abstract class Vehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }

    public Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }

    public virtual void StartEngine()
    {
        Console.WriteLine($"{Brand} {Model} ({Year}) — двигатель запущен.");
    }

    public virtual void StopEngine()
    {
        Console.WriteLine($"{Brand} {Model} ({Year}) — двигатель остановлен.");
    }

    public override string ToString()
    {
        return $"{Brand} {Model} ({Year})";
    }
}

public class Car : Vehicle
{
    public int Doors { get; set; }
    public string Transmission { get; set; }

    public Car(string brand, string model, int year, int doors, string transmission)
        : base(brand, model, year)
    {
        Doors = doors;
        Transmission = transmission;
    }

    public override string ToString()
    {
        return base.ToString() + $" — Автомобиль, дверей: {Doors}, трансмиссия: {Transmission}";
    }
}

public class Motorcycle : Vehicle
{
    public string BodyType { get; set; }
    public bool HasBox { get; set; }

    public Motorcycle(string brand, string model, int year, string bodyType, bool hasBox)
        : base(brand, model, year)
    {
        BodyType = bodyType;
        HasBox = hasBox;
    }

    public override string ToString()
    {
        return base.ToString() + $" — Мотоцикл, тип кузова: {BodyType}, бокс: {(HasBox ? "есть" : "нет")}";
    }
}

public class Garage
{
    public string Name { get; set; }
    private List<Vehicle> vehicles = new List<Vehicle>();

    public Garage(string name)
    {
        Name = name;
    }

    public void AddVehicle(Vehicle vehicle)
    {
        vehicles.Add(vehicle);
        Console.WriteLine($"В гараж {Name} добавлено: {vehicle}");
    }

    public void RemoveVehicle(Vehicle vehicle)
    {
        if (vehicles.Remove(vehicle))
            Console.WriteLine($"Из гаража {Name} удалено: {vehicle}");
        else
            Console.WriteLine("Транспортное средство не найдено в гараже.");
    }

    public List<Vehicle> GetVehicles()
    {
        return vehicles;
    }

    public override string ToString()
    {
        return $"Гараж {Name} ({vehicles.Count} транспортных средств)";
    }
}

public class Fleet
{
    private List<Garage> garages = new List<Garage>();

    public void AddGarage(Garage garage)
    {
        garages.Add(garage);
        Console.WriteLine($"Добавлен гараж: {garage}");
    }

    public void RemoveGarage(Garage garage)
    {
        if (garages.Remove(garage))
            Console.WriteLine($"Удален гараж: {garage.Name}");
        else
            Console.WriteLine("Гараж не найден.");
    }

    public void FindVehicle(string brand, string model)
    {
        foreach (var garage in garages)
        {
            foreach (var vehicle in garage.GetVehicles())
            {
                if (vehicle.Brand == brand && vehicle.Model == model)
                {
                    Console.WriteLine($"Найдено: {vehicle} в {garage.Name}");
                    return;
                }
            }
        }
        Console.WriteLine("Транспортное средство не найдено.");
    }

    public void ShowAll()
    {
        Console.WriteLine("\nАвтопарк:");
        foreach (var garage in garages)
        {
            Console.WriteLine(garage);
            foreach (var v in garage.GetVehicles())
                Console.WriteLine("  - " + v);
        }
    }
}

class Program
{
    static void Main()
    {
        Car car1 = new Car("Toyota", "Camry", 2020, 4, "Автомат");
        Car car2 = new Car("BMW", "X5", 2021, 5, "Механика");
        Motorcycle moto1 = new Motorcycle("Yamaha", "R1", 2019, "Спорт", false);
        Motorcycle moto2 = new Motorcycle("Harley-Davidson", "Street 750", 2022, "Круизер", true);

        Garage garage1 = new Garage("Гараж №1");
        Garage garage2 = new Garage("Гараж №2");

        garage1.AddVehicle(car1);
        garage1.AddVehicle(moto1);

        garage2.AddVehicle(car2);
        garage2.AddVehicle(moto2);

        Fleet fleet = new Fleet();
        fleet.AddGarage(garage1);
        fleet.AddGarage(garage2);

        fleet.ShowAll();

        fleet.FindVehicle("BMW", "X5");

        garage1.RemoveVehicle(moto1);
        fleet.ShowAll();

        fleet.RemoveGarage(garage2);
        fleet.ShowAll();
    }
}

