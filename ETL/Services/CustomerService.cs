using System.Globalization;
using CsvHelper;
using Npgsql;

namespace ETL.Services;

public class CustomerService
{

    private readonly string _connectionString;

    public CustomerService(string connectionString)
    {
        _connectionString = connectionString;
    }
    public void readCustomers(string filePath)
    {
        //Extract
        using var reader = new StreamReader(filePath);

        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var customers = csv.GetRecords<Customers>();

        //Trasnform
        var processedCustomers = customers.Select(c => new Customers
        {
            CustomerID = c.CustomerID,
            FirstName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(c.FirstName.Trim().ToLower()),
            LastName = CultureInfo.CurrentCulture.TextInfo.ToTitleCase(c.LastName.Trim().ToLower()),
            Email = c.Email.Trim().ToLower(),
            Phone = c.Phone,
            City = c.City.Trim(),
            Country = c.Country.Trim()
        }).ToList();

        // foreach (var customer in customers)
        // {
        //     Console.WriteLine($"ID: {customer.CustomerID}, Full Name: {customer.FirstName} {customer.LastName}, Email: {customer.Email}, Phone: {customer.Phone}, City: {customer.City}, Country: {customer.Country}");
        // }

        //Load 
        using var conn = new NpgsqlConnection(_connectionString);
        conn.Open();

        foreach (var customer in processedCustomers)
        {
            using var cmd = new NpgsqlCommand(@"INSERT INTO customers (customer_id, first_name, last_name, email, phone, city, country) VALUES (@id, @first, @last, @email, @phone, @city, @country)
            ON CONFLICT (customer_id) DO NOTHING", conn);

            cmd.Parameters.AddWithValue("id", customer.CustomerID);
            cmd.Parameters.AddWithValue("first", customer.FirstName);
            cmd.Parameters.AddWithValue("last", customer.LastName);
            cmd.Parameters.AddWithValue("email", customer.Email);
            cmd.Parameters.AddWithValue("phone", (object?)customer.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("city", (object?)customer.City ?? DBNull.Value);
            cmd.Parameters.AddWithValue("country", (object?)customer.Country ?? DBNull.Value);

            cmd.ExecuteNonQuery();
        }
        
        Console.WriteLine($"Customers loaded");
    }
}
