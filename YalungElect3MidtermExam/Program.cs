using System;
using System.Collections.Generic;

namespace HOA_Management_System
{
    enum MenuOption
    {
        AddHousehold = 1,
        ViewAllHouseholds,
        SearchHousehold,
        DisplayTotalHouseholds,
        DisplayTotalResidents,
        Exit
    }

    class Household
    {
        public string HouseNumber { get; set; }
        public string OwnerName { get; set; }
        public int NumberOfResidents { get; set; }
        public string ContactNumber { get; set; }

        public Household(string houseNumber, string ownerName, int numResidents, string contactNumber)
        {
            HouseNumber = houseNumber;
            OwnerName = ownerName;
            NumberOfResidents = numResidents;
            ContactNumber = contactNumber;
        }

        public override string ToString()
        {
            return $"[{HouseNumber}] Owner: {OwnerName}, Residents: {NumberOfResidents}, Contact: {ContactNumber}";
        }
    }

    class Program
    {
        static List<Household> households = new List<Household>();

        static void Main(string[] args)
        {
            Console.Title = "🏡 HOA Management System";
            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("============================================");
                Console.WriteLine("   Homeowners Association Management System");
                Console.WriteLine("============================================");
                Console.ResetColor();

                Console.WriteLine("1. Add New Household");
                Console.WriteLine("2. View All Households");
                Console.WriteLine("3. Search Household by House Number");
                Console.WriteLine("4. Display Total Number of Households");
                Console.WriteLine("5. Display Total Number of Residents");
                Console.WriteLine("6. Exit");
                Console.WriteLine("============================================");
                Console.Write("Enter your choice: ");

                string input = Console.ReadLine();
                if (int.TryParse(input, out int choice) && Enum.IsDefined(typeof(MenuOption), choice))
                {
                    Console.Clear();
                    switch ((MenuOption)choice)
                    {
                        case MenuOption.AddHousehold:
                            AddHousehold();
                            break;
                        case MenuOption.ViewAllHouseholds:
                            ViewAllHouseholds();
                            break;
                        case MenuOption.SearchHousehold:
                            SearchHouseholdByNumber();
                            break;
                        case MenuOption.DisplayTotalHouseholds:
                            DisplayTotalHouseholds();
                            break;
                        case MenuOption.DisplayTotalResidents:
                            DisplayTotalResidents();
                            break;
                        case MenuOption.Exit:
                            running = false;
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("\nExiting program... Goodbye!");
                            Console.ResetColor();
                            break;
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\nInvalid input. Please select a valid option.");
                    Console.ResetColor();
                    Pause();
                }
            }
        }

        static void AddHousehold()
        {
            Console.WriteLine("=== Add New Household ===");
            Console.Write("Enter House Number: ");
            string houseNumber = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(houseNumber))
            {
                ShowError("House number cannot be empty.");
                return;
            }

            Console.Write("Enter Owner Name: ");
            string ownerName = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ownerName))
            {
                ShowError("Owner name cannot be empty.");
                return;
            }

            Console.Write("Enter Number of Residents: ");
            if (!int.TryParse(Console.ReadLine(), out int numResidents) || numResidents <= 0)
            {
                ShowError("Invalid number of residents. Must be a positive number.");
                return;
            }

            Console.Write("Enter Contact Number: ");
            string contactNumber = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(contactNumber) || contactNumber.Length < 7)
            {
                ShowError("Invalid contact number.");
                return;
            }

            households.Add(new Household(houseNumber, ownerName, numResidents, contactNumber));
            ShowSuccess("Household added successfully!");
        }

        static void ViewAllHouseholds()
        {
            Console.WriteLine("=== List of Households ===");
            if (households.Count == 0)
            {
                ShowError("No households registered yet.");
                return;
            }

            foreach (var h in households)
            {
                Console.WriteLine(h);
            }
            Pause();
        }

        static void SearchHouseholdByNumber()
        {
            Console.WriteLine("=== Search Household ===");
            Console.Write("Enter House Number to Search: ");
            string houseNumber = Console.ReadLine();
            Household found = households.Find(h => h.HouseNumber.Equals(houseNumber, StringComparison.OrdinalIgnoreCase));

            if (found != null)
            {
                ShowSuccess("Household Found:");
                Console.WriteLine(found);
            }
            else
            {
                ShowError("No household found with that house number.");
            }
            Pause();
        }

        static void DisplayTotalHouseholds()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Total Number of Households: {households.Count}");
            Console.ResetColor();
            Pause();
        }

        static void DisplayTotalResidents()
        {
            int totalResidents = 0;
            foreach (var h in households)
            {
                totalResidents += h.NumberOfResidents;
            }
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"Total Number of Residents: {totalResidents}");
            Console.ResetColor();
            Pause();
        }

        // Utility methods
        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("⚠ " + message);
            Console.ResetColor();
            Pause();
        }

        static void ShowSuccess(string message)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(message);
            Console.ResetColor();
            Pause();
        }

        static void Pause()
        {
            Console.ForegroundColor = ConsoleColor.DarkGray;
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ResetColor();
            Console.ReadKey();
        }
    }
}
