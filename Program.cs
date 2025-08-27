using System;
using System.Collections.Generic;
using HotelBookingSystem.Models;

Console.WriteLine("Welcome to the Hotel Booking System!");
Console.WriteLine("====================================");

Person guest1 = new Person(firstName: "Mary", lastName: "Jane");
Person guest2 = new Person(firstName: "Peter", lastName: "Parker");
List<Person> guestsForSuite1 = new List<Person> { guest1, guest2 };

Suite premiumSuite = new Suite(suiteType: "Premium", capacity: 2, dailyRate: 150.00m);

Reservation reservation1 = new Reservation(reservedDays: 12);
reservation1.RegisterSuite(premiumSuite);
try
{
    Console.WriteLine("\n--- RESERVATION 1 (WITH DISCOUNT) ---");
    Console.WriteLine($"Guests: {reservation1.GetGuestCount()}");
    Console.WriteLine($"Suite: {reservation1.Suite.SuiteType}");
    Console.WriteLine($"Reserved Days: {reservation1.ReservedDays}");
    Console.WriteLine($"Total Value: {reservation1.CalculateTotalValue():C}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error in Reservation 1: {ex.Message}");
}

Person guest3 = new Person(firstName: "John", lastName: "Smith");
List<Person> guestsForSuite2 = new List<Person> { guest3 };

Suite standardSuite = new Suite(suiteType: "Standard", capacity: 1, dailyRate: 80.00m);

Reservation reservation2 = new Reservation(reservedDays: 5);
reservation2.RegisterSuite(standardSuite);
try
{
    reservation2.RegisterGuests(guestsForSuite2);

    Console.WriteLine("\n--- RESERVATION 2 (NO DISCOUNT) ---");
    Console.WriteLine($"Guests: {reservation2.GetGuestCount()}");
    Console.WriteLine($"Suite: {reservation2.Suite.SuiteType}");
    Console.WriteLine($"Reserved Days: {reservation2.ReservedDays}");
    Console.WriteLine($"Total Value: {reservation2.CalculateTotalValue():C}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error in Reservation 2: {ex.Message}");
}