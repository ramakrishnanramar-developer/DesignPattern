using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPattern.Structural
{
    public class SeatType
    {
        public string Icon;
        public string Color;
        public SeatType(string icon, string color)
        {
            Icon = icon;
            Icon = color;
        }
        public void Render(string seatNumber, bool isBooked)
        {
            Console.WriteLine($"{seatNumber} - {Color} Seat - Booked: {isBooked}");
        }
    }
    public class SeatFactory
    {
        private static Dictionary<string, SeatType> seats = new();
        public static SeatType GetSeatType(string type)
        {
            if (!seats.ContainsKey(type))
            {
                if (type == "Window")
                {
                    seats[type] = new SeatType("WindowIcon", "Blue");
                }
                else if (type == "Arisile")
                {
                    seats[type] = new SeatType("ArisileIcon", "Green");
                }
                else if (type == "Middle")
                {
                    seats[type] = new SeatType("MiddleIcon", "Grey");
                }
            }
            return seats[type];
        }
    }
}
