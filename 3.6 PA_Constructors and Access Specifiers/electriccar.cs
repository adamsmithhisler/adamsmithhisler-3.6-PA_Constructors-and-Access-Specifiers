
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Constructors and Access Specifiers
 *
 * ElectricCar inherits from Car.
 *
 * Demonstrates a public no-argument constructor that
 * initializes the inherited fuel and engine properties
 * with appropriate values for an electric vehicle.
 *******************************************************************/

public class ElectricCar : Car
{
    public ElectricCar()
        : base("Electricity", "Electric Motor")
    {
    }
}
