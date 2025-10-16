using System;

class Program
{
    static void Main(string[] args)
    {
        EventManager eventManager = new EventManager();
        bool running = true;

        while (running)
        {
            Console.WriteLine("Event Attendee Manager");
            Console.WriteLine("1. Add Attendee");
            Console.WriteLine("2. Remove Attendee");
            Console.WriteLine("3. Display All Attendees");
            Console.WriteLine("4. Exit");
            Console.Write("Please enter your choice: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.Write("Enter the name of the attendee to add: ");
                    string addName = Console.ReadLine();
                    eventManager.AddAttendee(addName);
                    break;
                case "2":
                    Console.Write("Enter the name of the attendee to remove: ");
                    string removeName = Console.ReadLine();
                    eventManager.RemoveAttendee(removeName);
                    break;
                case "3":
                    eventManager.DisplayAllAttendees();
                    break;
                case "4":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }
        }
    }
}