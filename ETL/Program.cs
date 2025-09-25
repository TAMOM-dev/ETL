using System.Globalization;
using CsvHelper;
using ETL;
using ETL.CSV;
using ETL.Services;


//Paths
string filePath = @"C:\Users\Administrator\Downloads\customers.csv";

string connectionString = "postgresql://postgres:3195K4^!m7M4We7n3Rn3bXKZ@db.cvsswmssffmaoszkzoda.supabase.co:5432/sales";

if (!File.Exists(filePath))
{
    Console.WriteLine("File not found");
    return;
}
CustomerService customerService = new CustomerService(connectionString);
customerService.readCustomers(filePath);
