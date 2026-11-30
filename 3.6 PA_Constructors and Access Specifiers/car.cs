
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Constructors and Access Specifiers
 *
 * Car serves as the base class for gasoline and electric cars.
 * It demonstrates public getters, protected setters, and a
 * protected constructor.
 *
 * The ToString method displays each vehicle's type,
 * engine information, and fuel type.
 *******************************************************************/

public class Car
{
    public string Fuel { get; protected set; }

    public string Engine { get; protected set; }

    // Protected constructor:
    // Accessible to Car and derived classes.
    protected Car(string fuel, string engine)
    {
        Fuel = fuel;
        Engine = engine;
    }

    public override string ToString()
    {
        return string.Format(
            "Car Type: {0}\n" +
            "Engine Type: {1}\n" +
            "Fuel Type: {2}",
            GetType().Name,
            Engine,
            Fuel);
    }
}
