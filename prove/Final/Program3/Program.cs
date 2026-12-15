using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create addresses
        Address address1 = new Address(
            "100 College Avenue",
            "Rexburg",
            "Idaho",
            "USA"
        );

        Address address2 = new Address(
            "250 Main Street",
            "Rexburg",
            "Idaho",
            "USA"
        );

        Address address3 = new Address(
            "500 Park Road",
            "Idaho Falls",
            "Idaho",
            "USA"
        );

        // Create events
        Lecture lecture = new Lecture(
            "Technology and the Future",
            "A lecture about new technology and its impact.",
            "January 15, 2027",
            "10:00 AM",
            address1,
            "Dr. Smith",
            150
        );

        Reception reception = new Reception(
            "Winter Welcome Reception",
            "An evening to meet new people.",
            "January 20, 2027",
            "6:00 PM",
            address2,
            "rsvp@example.com"
        );

        OutdoorGathering outdoor = new OutdoorGathering(
            "Summer Picnic",
            "An outdoor picnic with food and games.",
            "June 12, 2027",
            "12:00 PM",
            address3,
            "Sunny with a high of 75 degrees."
        );

        // Put all events in one list
        List<Event> events = new List<Event>();

        events.Add(lecture);
        events.Add(reception);
        events.Add(outdoor);

        // Display event information
        foreach (Event eventItem in events)
        {
            Console.WriteLine("==============================");
            Console.WriteLine("STANDARD DETAILS");
            Console.WriteLine(eventItem.GetStandardDetails());

            Console.WriteLine("\nFULL DETAILS");
            Console.WriteLine(eventItem.GetFullDetails());

            Console.WriteLine("\nSHORT DESCRIPTION");
            Console.WriteLine(eventItem.GetShortDescription());
            Console.WriteLine();
        }
    }
}
