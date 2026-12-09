
using System;

class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();

        while (true)
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("     LIBRARY MANAGEMENT SYSTEM");
            Console.WriteLine("==================================");
            Console.WriteLine("1. Add Book");
            Console.WriteLine("2. Display All Books");
            Console.WriteLine("3. Exit");
            Console.WriteLine("==================================");

            Console.Write("\nEnter your choice: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    try
                    {
                        Console.Write("\nEnter Book Title: ");
                        string title = Console.ReadLine() ?? "";

                        Console.Write("Enter Author Name: ");
                        string author = Console.ReadLine() ?? "";

                        Console.Write("Enter Number of Pages: ");

                        if (!int.TryParse(Console.ReadLine(), out int pages))
                        {
                            Console.WriteLine("Error: Please enter a valid number.");
                            break;
                        }

                        Book newBook = new Book(title, author, pages);

                        library.AddBook(newBook);
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine("\nValidation Error: " + ex.Message);
                    }

                    break;

                case "2":
                    library.DisplayBooks();
                    break;

                case "3":
                    Console.WriteLine("\nThank you for using Library Management System!");
                    return;

                default:
                    Console.WriteLine("\nInvalid choice! Please try again.");
                    break;
            }
        }
    }
}