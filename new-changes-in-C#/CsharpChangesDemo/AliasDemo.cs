using UserId = int;
using OrderId = int;
using ProductId = int;

// Simplifying complex generics

using UserPreferences = System.Collections.Generic.Dictionary<
                        string, System.Collections.Generic.List<
                        System.Tuple<int, System.DateTime, bool>>>;

//Making code more self-documenting

using Email = string;
using PhoneNumber = string;
using ZipCode = string;

//Tuple aliases for clarity
using Points = (int X, int Y);
using Coordinate = (double Latitude, double Longitude);
using PersonInfo = (string Name, int Age, string Email);

namespace CsharpChangesDemo;

internal class AliasDemo
{
    // Now you can't accidentally mix IDs:
    UserId userId = 42;
    OrderId orderId = 32;
    ProductId productId = 45;

    // Simplifying complex generics
    UserPreferences prefs = new UserPreferences();

    // Much clearer than just "string":
    Email userEmail = "user@example.com";
    PhoneNumber contact = "555-1234";
    ZipCode postalCode = "12345";

    // Instead of anonymous tuples:
    Points location = (10, 20);
    Coordinate gps = (40.7128, -74.0060);
    PersonInfo person = ("John", 30, "john@example.com");
}
