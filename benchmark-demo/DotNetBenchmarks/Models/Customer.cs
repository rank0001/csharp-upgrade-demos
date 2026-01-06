using System.Text.Json.Serialization;

namespace DotNetBenchmarks.Models;

/// <summary>
/// Sample customer model for JSON serialization benchmarks
/// </summary>
public class Customer
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; }
    public Address Address { get; set; } = new();
    public List<Order> Orders { get; set; } = new();
}

public class Address
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public string ZipCode { get; set; } = string.Empty;
    public string Country { get; set; } = string.Empty;
}

public class Order
{
    public int OrderId { get; set; }
    public DateTime OrderDate { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public List<OrderItem> Items { get; set; } = new();
}

public class OrderItem
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}

/// <summary>
/// Factory to create sample data
/// </summary>
public static class SampleDataFactory
{
    public static Customer CreateSampleCustomer()
    {
        return new Customer
        {
            Id = 12345,
            FirstName = "John",
            LastName = "Smith",
            Email = "john.smith@example.com",
            DateOfBirth = new DateTime(1985, 6, 15),
            Address = new Address
            {
                Street = "123 Main Street",
                City = "New York",
                State = "NY",
                ZipCode = "10001",
                Country = "USA"
            },
            Orders = new List<Order>
            {
                new Order
                {
                    OrderId = 1001,
                    OrderDate = DateTime.Now.AddDays(-30),
                    TotalAmount = 299.99m,
                    Status = "Delivered",
                    Items = new List<OrderItem>
                    {
                        new() { ProductId = 1, ProductName = "Laptop Stand", Quantity = 1, UnitPrice = 49.99m },
                        new() { ProductId = 2, ProductName = "USB-C Hub", Quantity = 2, UnitPrice = 79.99m },
                        new() { ProductId = 3, ProductName = "Webcam HD", Quantity = 1, UnitPrice = 89.99m }
                    }
                },
                new Order
                {
                    OrderId = 1002,
                    OrderDate = DateTime.Now.AddDays(-7),
                    TotalAmount = 159.97m,
                    Status = "Processing",
                    Items = new List<OrderItem>
                    {
                        new() { ProductId = 4, ProductName = "Keyboard", Quantity = 1, UnitPrice = 129.99m },
                        new() { ProductId = 5, ProductName = "Mouse Pad", Quantity = 1, UnitPrice = 29.98m }
                    }
                }
            }
        };
    }

    public static List<Customer> CreateCustomerList(int count)
    {
        var customers = new List<Customer>();
        for (int i = 0; i < count; i++)
        {
            var customer = CreateSampleCustomer();
            customer.Id = i;
            customer.Email = $"customer{i}@example.com";
            customers.Add(customer);
        }
        return customers;
    }
}
