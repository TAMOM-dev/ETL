using System;
using System.Globalization;
using CsvHelper;
using ETL.CSV;

namespace ETL.Services;

public class OrderService
{
    public void readOrders(string filePath, string outputPath)
    {
        //Extract
        using var reader = new StreamReader(filePath);

        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

        var orders = csv.GetRecords<Orders>();

        //Trasnform
        var processedCustomers = orders.Select(c => new Orders
        {
            OrderID = c.OrderID,
            CustomerID = c.CustomerID,
            OrderDate = c.OrderDate
        });
    }
}
