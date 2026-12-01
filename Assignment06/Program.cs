#region  Part 01 : Theoretical Questions 

// Q1:A: What is the difference between a class and a struct?
// structs are value types, while classes are reference types. This means that when you create an instance of a struct, it is stored on the stack, and when you create an instance of a class, it is stored on the heap. Additionally, structs cannot have a default constructor or destructors, and they cannot inherit from other classes or structs. Classes can have constructors, destructors, and can inherit from other classes.
// Q1:B: Why are classes more suitable than structs for large applications?
// Classes are more suitable than structs for large applications because they provide more flexibility and functionality. Since classes are reference types, they can be easily passed around and shared between different parts of an application without the overhead of copying data. This is especially important for large objects or complex data structures. Additionally, classes support inheritance and polymorphism, allowing for more organized and reusable code. Structs, on the other hand, are better suited for small, simple data structures that do not require the overhead of a class.

// Q2:A: parent class: Shipment
// Q2:B: child class: ExpressShipment
// inheritance: TrackingCode
// because inheritance provides better readability than duplication, and it allows for code reuse. By creating a child class that inherits from a parent class, we can avoid duplicating code and instead build upon the existing functionality of the parent class. This makes the code more maintainable and easier to understand, as changes made to the parent class will automatically be reflected in the child class. 

#endregion


using Assignment06;
using Assinment06; 

DeliveryCenter center = new DeliveryCenter();

Console.Write("Enter Delivery Center Name: ");
center.CenterName = Console.ReadLine();

#region // Standard Shipment
Console.WriteLine("\nEnter Standard Shipment Data");

Console.Write("Tracking code: ");
string trackingCode = Console.ReadLine();

Console.Write("Description: ");
string description = Console.ReadLine();

Console.Write("Weight: ");
decimal weight = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city = Console.ReadLine();

Console.Write("Street: ");
string street = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber = int.Parse(Console.ReadLine());

DeliveryAddress destination =
    new DeliveryAddress(city, street, buildingNumber);

StandardShipment standardShipment = new StandardShipment(
    trackingCode, description, weight, deliveryFee, destination);

Console.WriteLine(center.AddShipment(standardShipment)
    ? "Shipment added successfully."
    : "Could not add shipment.");
#endregion




#region//Express Shipment
Console.WriteLine("\nEnter Express Shipment Data");

Console.Write("Tracking code: ");
string trackingCode02 = Console.ReadLine();

Console.Write("Description: ");
string description02 = Console.ReadLine();

Console.Write("Weight: ");
decimal weight02 = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee02 = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city02 = Console.ReadLine();

Console.Write("Street: ");
string street02 = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber02 = int.Parse(Console.ReadLine());

DeliveryAddress destination02 =
    new DeliveryAddress(city02, street02, buildingNumber02);

Console.Write("Extra fee: ");
decimal extraFee02 = decimal.Parse(Console.ReadLine());

ExpressShipment expressShipment = new ExpressShipment(
    trackingCode02,
    description02,
    weight02,
    deliveryFee02,
    destination02,
    extraFee02);

Console.WriteLine(center.AddShipment(expressShipment)
    ? "Shipment added successfully."
    : "Could not add shipment.");
#endregion





#region// International Shipment
Console.WriteLine("\nEnter International Shipment Data");

Console.Write("Tracking code: ");
string trackingCode03 = Console.ReadLine();

Console.Write("Description: ");
string description03 = Console.ReadLine();

Console.Write("Weight: ");
decimal weight03 = decimal.Parse(Console.ReadLine());

Console.Write("Delivery fee: ");
decimal deliveryFee03 = decimal.Parse(Console.ReadLine());

Console.Write("City: ");
string city03 = Console.ReadLine();

Console.Write("Street: ");
string street03 = Console.ReadLine();

Console.Write("Building number: ");
int buildingNumber03 = int.Parse(Console.ReadLine());

DeliveryAddress destination03 =
    new DeliveryAddress(city03, street03, buildingNumber03);

Console.Write("Destination country: ");
string destinationCountry = Console.ReadLine();

Console.Write("Customs fee: ");
decimal customsFee = decimal.Parse(Console.ReadLine());

InternationalShipment internationalShipment =
    new InternationalShipment(
        trackingCode03,
        description03,
        weight03,
        deliveryFee03,
        destination03,
        destinationCountry,
        customsFee);

Console.WriteLine(center.AddShipment(internationalShipment)
    ? "Shipment added successfully."
    : "Could not add shipment.");
#endregion






#region// Print shipments using the integer indexer
Console.WriteLine("\n--- All Shipments ---");

for (int i = 0; i < 3; i++)
{
    Shipment shipment = center[i];

    if (shipment != null)
    {
        shipment.PrintShipment();
        Console.WriteLine();
    }
}
#endregion






#region// Search using the string indexer
Console.Write("\nEnter tracking code to search: ");
string searchCode = Console.ReadLine();

Shipment found = center[searchCode];

if (found != null)
{
    Console.WriteLine("Shipment found:");
    found.PrintShipment();
}
else
{
    Console.WriteLine("Shipment not found.");
}
#endregion


#region// Remove a shipment
Console.Write("\nEnter tracking code to remove: ");
string removeCode = Console.ReadLine();

Console.WriteLine(center.RemoveShipment(removeCode)
    ? "Shipment removed successfully."
    : "Shipment not found.");

// Print remaining shipments
Console.WriteLine("\n--- Remaining Shipments ---");

for (int i = 0; i < 3; i++)
{
    Shipment shipment = center[i];

    if (shipment != null)
    {
        shipment.PrintShipment();
        Console.WriteLine();
    }
    else
    {
        Console.WriteLine($"Shipment at index {i} .");
    }
}

#endregion