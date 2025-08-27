using System;
using System.Collections.Generic;

namespace HotelBookingSystem.Models
{
    public class Reservation
    {
        public List<Person> Guests { get; set; }
        public Suite Suite { get; set; }
        public int ReservedDays { get; set; }

        public Reservation(int reservedDays)
        {
            ReservedDays = reservedDays;
            Guests = new List<Person>();
        }

        public void RegisterGuests(List<Person> guests)
        {
            if (Suite != null && Suite.Capacity >= guests.Count)
            {
                Guests = guests;
            }
            else
            {
                throw new Exception("The number of guests exceeds the suite's capacity or the suite has not been set.");
            }
        }

        public void RegisterSuite(Suite suite)
        {
            Suite = suite;
        }

        public int GetGuestCount()
        {
            return Guests.Count;
        }

        public decimal CalculateTotalValue()
        {
            decimal totalValue = ReservedDays * Suite.DailyRate;

            if (ReservedDays > 10)
            {
                decimal discount = totalValue * 0.10m;
                totalValue -= discount;
            }

            return totalValue;
        }
    }
}