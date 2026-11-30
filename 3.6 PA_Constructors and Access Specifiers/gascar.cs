
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Constructors and Access Specifiers
 *
 * GasCar inherits from Car.
 *
 * Demonstrates constructor overloading by allowing a gasoline
 * car to be created with either a fuel and engine type or
 * only an engine type.
 *
 * UpdateFuel provides controlled access to the inherited
 * protected Fuel setter.
 *******************************************************************/

public class GasCar : Car
{
    // Two-parameter constructor.
    public GasCar(string fuel, string engine)
        : base(fuel, engine)
    {
    }

    // One-parameter constructor.
    // Uses a default fuel type.
    public GasCar(string engine)
        : this("Unleaded Regular", engine)
    {
    }

    // Public method for updating the protected Fuel property.
    public void UpdateFuel(string fuel)
    {
        Fuel = fuel;
    }
}
