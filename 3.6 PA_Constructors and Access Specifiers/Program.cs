
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Constructors and Access Specifiers
 *
 * Main application demonstrating protected constructors,
 * constructor overloading, inheritance, and composition.
 *
 * Creates one electric car and two gasoline cars, adds them
 * to a ParkingLot, and displays all vehicle information.
 *******************************************************************/

using System;

public class ConstructorsAccessSpecifiersPA
{
    public static void Main(string[] args)
    {
        Console.WriteLine(
            "Adam Smithhisler - Week 3 Constructors & Access Specifiers Performance Assessment\n");

        // Create a ParkingLot object.
        ParkingLot parkingLot = new ParkingLot();

        // Create an electric car with the no-argument constructor.
        ElectricCar electricCar = new ElectricCar();

        // Add the electric car to the parking lot.
        parkingLot.Cars.Add(electricCar);

        // Create a gasoline car with the two-parameter constructor.
        GasCar gasCar1 = new GasCar(
            "Unleaded Regular",
            "4-Cylinder");

        // Add the first gasoline car.
        parkingLot.Cars.Add(gasCar1);

        // Create another gasoline car using the one-parameter constructor.
        GasCar gasCar2 = new GasCar("V6 DOHC");

        // Update the fuel type using the public method.
        gasCar2.UpdateFuel("Unleaded Premium");

        // Add the second gasoline car.
        parkingLot.Cars.Add(gasCar2);

        // Display all vehicles in the parking lot.
        Console.WriteLine("Cars in the parking lot:\n");

        foreach (Car car in parkingLot.Cars)
        {
            Console.WriteLine(car.ToString());
            Console.WriteLine();
        }
    }
}
