
using System;
using System.Collections.Generic;

public class Library
{
    // Stores all book objects
    private List<Book> books = new List<Book>();

    // Add a new book
    public void AddBook(Book book)
    {
        books.Add(book);
        Console.WriteLine("\nBook added successfully!");
    }

    // Display all books
    public void DisplayBooks()
    {
        if (books.Count == 0)
        {
            Console.WriteLine("\nNo books available in the library.");
            return;
        }

        Console.WriteLine("\n========== LIBRARY BOOKS ==========");

        foreach (Book book in books)
        {
            book.DisplayDetails();
        }
    }
}