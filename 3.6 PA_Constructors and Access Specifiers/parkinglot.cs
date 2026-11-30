
/*******************************************************************
 * Name: Adam Smithhisler
 * Date: November 29, 2026
 * Assignment: SDC320 Week 3 PA - Constructors and Access Specifiers
 *
 * ParkingLot contains a collection of Car objects.
 *
 * Demonstrates composition and the ability to store
 * different derived vehicle types in one List<Car>.
 *******************************************************************/

using System.Collections.Generic;

public class ParkingLot
{
    public List<Car> Cars { get; set; } = new List<Car>();
}
