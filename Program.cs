using System;
namespace SmartDeliveryManagementSystem
{
    public class DeliveryAddress
    {
        public string City { get; set; }

        public DeliveryAddress(string city)
        {
            City = city;
        }
    }

    public partial class Shipment
    {
        private static int _totalShipmentsCreated;

        public string TrackingCode { get; set; }
        public string ShipmentType { get; set; }
        public double Weight { get; set; }
        public string TrackingStatus { get; private set; }
        public DeliveryAddress DeliveryAddress { get; set; }

        public double EstimatedCost
        {
            get { return Weight * 10; }
        }

        static Shipment()
        {
            _totalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
            Console.WriteLine();
        }

        public Shipment(string trackingCode, string shipmentType, double weight,
                        string trackingStatus, DeliveryAddress deliveryAddress)
        {
            TrackingCode = trackingCode;
            ShipmentType = shipmentType;
            Weight = weight;
            TrackingStatus = trackingStatus;
            DeliveryAddress = deliveryAddress;
            _totalShipmentsCreated++;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"{TrackingCode} | {ShipmentType} | {Weight} KG | {TrackingStatus}");
        }

        public static int GetTotalShipmentsCreated()
        {
            return _totalShipmentsCreated;
        }

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public Shipment DeepCopy()
        {
            return new Shipment(
                TrackingCode,
                ShipmentType,
                Weight,
                TrackingStatus,
                new DeliveryAddress(DeliveryAddress.City));
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        public string GetTrackingStatus()
        {
            return TrackingStatus;
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }

    public partial class Shipment
    {
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }

    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.ShipmentType} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.GetTrackingStatus() == "Delivered";
        }
    }

    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("========================================");
        }

        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Delivery Center");
            PrintSeparator();
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();

            Shipment shipment1 = new Shipment(
                "SH001", "Standard", 3, "In Transit",
                new DeliveryAddress("Cairo"));

            Shipment shipment2 = new Shipment(
                "SH002", "Express", 2, "Out For Delivery",
                new DeliveryAddress("Alexandria"));

            Shipment shipment3 = new Shipment(
                "SH003", "International", 8, "Delivered",
                new DeliveryAddress("Giza"));

            Console.WriteLine("Standard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created");
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment assignedShipment = shipment1;
            Console.WriteLine();
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object: {ReferenceEquals(shipment1, assignedShipment)}");

            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("----------------------------------------");

            Shipment shallowCopy = shipment1.ShallowCopy();
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.DeliveryAddress.City}");

            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.DeliveryAddress.City = "Giza";

            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.DeliveryAddress.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.DeliveryAddress, shallowCopy.DeliveryAddress)}");

            Console.WriteLine();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("----------------------------------------");

            Shipment deepCopy = shipment1.DeepCopy();
            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.DeliveryAddress.City}");

            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            deepCopy.DeliveryAddress.City = "Giza";

            Console.WriteLine();
            Console.WriteLine($"Original Shipment Address : {shipment1.DeliveryAddress.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.DeliveryAddress.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.DeliveryAddress, deepCopy.DeliveryAddress)}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine();
            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2.GetSummary());
            Console.WriteLine(shipment3.GetSummary());

            Console.WriteLine();
            Console.WriteLine($"SH001 Is Delivered: {shipment1.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered: {shipment3.IsDelivered()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();

            shipment2.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();

            shipment3.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
        }
    }
}

namespace assignment_05
{
    internal class Program
    {
        static void Main(string[] args)
        {
          //  Q1 - Object Copying

/* a) Assigning one object variable to another copies the reference,
   so both variables refer to the same object.

b) No.Assignment does not create a new object; it copies the reference only.

c) Object copying creates an independent object, while reference copying
   makes two variables point to the same object.


Q2 - Shallow Copy vs Deep Copy

a) Shallow Copy creates a copy of the object, but reference - type members
   still refer to the same inner objects.

b) Deep Copy creates an independent copy of the object and its
   referenced inner objects.

c) In a Shallow Copy, the original and the copy share the same
   referenced inner object.

d) In a Deep Copy, a new inner object is created for the copy.

e) Deep Copy is more suitable when changes to inner objects in the copy
   must not affect the original.


Q3 - Static Members

a) A Static Field is shared by all objects of the class, while each
   object has its own Instance Field.

b) A Static Method belongs to the class and does not require an object.
   It cannot directly access instance members without an object.

c) A Static Constructor initializes static members and runs automatically
   once before the class is first used.

d) A Static Class contains only static members, and objects cannot be
   created from it.


Q4 - Extension Methods

a) An Extension Method adds a method-like capability to an existing type
   without changing its original definition.

b) The keyword "this" must appear before the first parameter's type.

c) It must be declared inside a static class, and the method itself
   must be static.

d) It cannot directly access private members; it can access members
   available to it.


Q5 - Partial Classes and Partial Methods

a) A Partial Class allows the same class definition to be split across
   multiple files using the "partial" keyword.

b) It helps organize code and separate responsibilities while the parts
   are combined into one class at compile time.

c) A Partial Method is a method whose declaration and implementation
   can be split between parts of a partial class.

d) In modern C#, an erasable partial method without an implementation
   has its calls removed by the compiler.Partial methods that require
   an implementation must provide one.

*/


        }
    }
}
