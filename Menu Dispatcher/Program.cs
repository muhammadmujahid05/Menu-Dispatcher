using System;

class MenuDispatcher
{
    static void Main()
    {
        Console.WriteLine("=== MENU DISPATCHER ===");
        Console.WriteLine("1. Add Item");
        Console.WriteLine("2. Delete Item");
        Console.WriteLine("3. View Item");
        Console.WriteLine("4. Update Item");
        Console.WriteLine("5. Exit");
        Console.WriteLine("========================");
        Console.Write("Enter your choice (1-5): ");

        string input = Console.ReadLine();
        int choice;

        if (int.TryParse(input, out choice))
        {
            switch (choice)
            {
                case 1:
                    Console.WriteLine("You chose to Add an item.");
                    // Add item logic here
                    break;

                case 2:
                    Console.WriteLine("You chose to Delete an item.");
                    // Delete item logic here
                    break;

                case 3:
                    Console.WriteLine("You chose to View an item.");
                    // View item logic here
                    break;

                case 4:
                    Console.WriteLine("You chose to Update an item.");
                    // Update item logic here
                    break;

                case 5:
                    Console.WriteLine("Exiting program. Goodbye!");
                    break;

                default:
                    Console.WriteLine("Invalid choice! Please select a number between 1 and 5.");
                    break;
            }
        }
        else
        {
            Console.WriteLine("Invalid input! Please enter a valid number.");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}
