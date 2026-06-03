using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

using HttpClient client = new HttpClient();

Console.WriteLine("Fetching live data...");

string url = "https://openlibrary.org";
var response = await client.GetFromJsonAsync<ApiResponse>(url);

foreach (var book in response?.Works ?? new List<Book>())
{
    Console.WriteLine($"Title: {book.Title}");
    Console.WriteLine($"Key: {book.Key}");
    Console.WriteLine($"Availability: {book.Availability.Status}"); 
    Console.WriteLine($"Updated: {book.LastModified.ToShortDateString()}"); 
    Console.WriteLine(new string('-', 30));
}

public enum LoanStatus { Open, Borrowable, Restricted, Unknown }

public class ApiResponse
{
    public List<Book> Works { get; set; } = new();
}

public class Book
{
    public string Title { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    
    public DateTime LastModified { get; set; } 
    
    public BookStatus Availability { get; set; } = new();
}

public class BookStatus
{
    public LoanStatus Status { get; set; }
}
