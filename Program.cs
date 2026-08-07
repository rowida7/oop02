using System.Runtime.InteropServices;

namespace oop02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            //Q1:
            //a) What is the difference between a class and a struct?
            // class is reference type stored in heap and can be null, support inheritence
            // struct is value type stored in stack and can't be null, doesn't support inheritence


            //b) Why are classes more suitable than structs for large applications?
            // because class creats objects that contains complex data which stored in heap for long time
            // support all oop pillars
            // support inheritance which make the code easier to reuse and extend.


            //Q2:
            //a) Which class is the parent class? Shipment
            //b) Which class is the child class? ExpressShipment
            //c) What members are inherited by ExpressShipment? TrackingCode
            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //easier to maintain, reuse and extend

            #endregion


            #region Practical Questions
            ////a.Create a DeliveryCenter.
            //DeliveryCenter deliveryCenter = new DeliveryCenter();

            ////b.Read data for three shipments from the user.

            //for (int i = 1; i <= 3; i++)
            //{

            //    Console.WriteLine($"Enter Shipment {i} Data");
            //    Console.WriteLine($"Enter the TrackingCode:");
            //    string? trackingCode = Console.ReadLine();

            //    Console.WriteLine($"Enter the Description:");
            //    string? description = Console.ReadLine();

            //    bool isParsed;
            //    double weight, deliveryFee;
            //    do
            //    {
            //        Console.WriteLine($"Enter the Weight:");
            //        isParsed = double.TryParse(Console.ReadLine(), out weight);
            //    }
            //    while (!isParsed);

            //    do
            //    {
            //        Console.WriteLine($"Enter the DeliveryFee:");
            //        isParsed = double.TryParse(Console.ReadLine(), out deliveryFee);
            //    }
            //    while (!isParsed);


            //    Console.WriteLine($"Enter the City:");
            //    string? city = Console.ReadLine();


            //    Console.WriteLine($"Enter the Street:");
            //    string? street = Console.ReadLine();
            //    int buildingNumber;

            //    do
            //    {
            //        Console.WriteLine($"Enter the BuildingNumber:");
            //        isParsed = int.TryParse(Console.ReadLine(), out buildingNumber);
            //    }
            //    while (!isParsed);

            //    DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, buildingNumber);
            //    //c.Create each Shipment and add it to the DeliveryCenter.
            //    Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, deliveryAddress);
            //    if (deliveryCenter.AddShipment(shipment))
            //        Console.WriteLine("Shipping Added Successfully");
            //}


            ////d.Print the three shipments using the integer indexer.
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"\n=== Shipping {i} Data === ");
            //    Console.WriteLine(deliveryCenter[i]);
            //}

            ////e.Ask the user to enter a tracking code.
            //Console.WriteLine($"\n\nEnter a tracking code to search:");
            //string? tCode = Console.ReadLine();

            ////f.Search for the shipment using the string indexer.
            ////g.Print the shipment if found; otherwise print:Shipment not found.
            //Shipment sh = deliveryCenter[tCode];

            //if (sh.TrackingCode != null)
            //{
            //    Console.Write("Shipment found: ");
            //    sh.PrintShipment();
            //}
            //else
            //{
            //    Console.WriteLine("Shipment not found.");
            //}


            ////Demonstrate the DeliveryAddress struct copy behavior
            //DeliveryAddress deliveryAddress1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            //DeliveryAddress deliveryAddress2;
            //deliveryAddress2 = deliveryAddress1; // it creats a new copy of the data [value type]
            //deliveryAddress2.BuildingNumber = 20;
            //deliveryAddress2.Street = "Makram Ebeid Street"; // it changes in just one copy
            //Console.WriteLine(deliveryAddress1.GetFullAddress());
            //Console.WriteLine(deliveryAddress2.GetFullAddress());

            #endregion

            #region Demonstrate Class Relationships
            DeliveryAddress address = new DeliveryAddress("Cairo", "Tahrir", 15);
            Shipment standard = new StandardShipment("S001","Books",2,50,address);
            Shipment express = new ExpressShipment("S001","Books",2,50,address,200);
            Shipment international = new InternationalShipment("S001","Books",2,50,address,"UAE", 1000);
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);
            deliveryCenter.PrintAllShipments();

            #endregion
        }
    }
}
