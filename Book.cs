
using System;

public class Book
{
    // Properties (private set prevents external modification)
    public string Title { get; private set; }
    public string Author { get; private set; }
    public int Pages { get; private set; }

    // Constructor with input validation
    public Book(string title, string author, int pages)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Book title cannot be empty.");
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            throw new ArgumentException("Author name cannot be empty.");
        }

        if (pages <= 0)
        {
            throw new ArgumentException("Pages must be greater than zero.");
        }

        Title = title;
        Author = author;
        Pages = pages;
    }

    // Display book information
    public void DisplayDetails()
    {
        Console.WriteLine("--------------------------------");
        Console.WriteLine("Book Title : " + Title);
        Console.WriteLine("Author     : " + Author);
        Console.WriteLine("Pages      : " + Pages);
        Console.WriteLine("--------------------------------");
    }
}