using Rentals.Models;

ElectricVehicle carro = new ElectricVehicle("Tesla");

int opcion = 0;

while (opcion != 3)
{
    Console.WriteLine("\n--- Sistema de Gestión de Vehículos ---");
    Console.WriteLine("1. Conducir");
    Console.WriteLine("2. Recargar batería");
    Console.WriteLine("3. Salir");
    Console.Write("Elige una opción: ");

    if (!int.TryParse(Console.ReadLine(), out opcion))
    {
        Console.WriteLine("Opción no válida.");
        continue;
    }

    if (opcion == 1)
    {
        Console.Write("¿Cuántos kilómetros vas a conducir? ");
        if (!double.TryParse(Console.ReadLine(), out double km))
        {
            Console.WriteLine("Valor no válido.");
            continue;
        }
        carro.Drive(km);
        Console.WriteLine($"Kilómetros recorridos. Kilometraje actual: {carro.Mileage} km");
    }
    else if (opcion == 2)
    {
        carro.ChargeBattery();
        Console.WriteLine($"Batería recargada. Nivel actual: {carro.BatteryLevel}%");
    }
    else if (opcion == 3)
    {
        Console.WriteLine("Saliendo...");
    }
    else
    {
        Console.WriteLine("Opción no válida.");
    }
}
