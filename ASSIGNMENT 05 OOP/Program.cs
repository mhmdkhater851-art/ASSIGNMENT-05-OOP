namespace ASSIGNMENT_05_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            // Object Copying
            // a) What happens when you assign one object variable to another object variable?
            // When you assign one object variable to another you are not copying the object itself
            // you are copying the reference -- Both variables now point to the same object
            // if you modify the object's state through one variable the change is visible through the other variable

            // b) Does assigning one object to another create a new object? Explain
            // No, It just Make an another reference for the object in heap
            // Both variables now point to the same object if you modify the object's state through one variable the change is visible through the other variable

            // c) What is the difference between copying an object and copying its reference?
            // Copying the reference means creating a new variable that points to the same existing object in memory —> no new object is created
            // Copying the object means creating an independent object in memory and copying the field values from the original into it
            // The two objects now have separate identities --> changing one does not affect the other
            #endregion

            #region Q02
            // a) What is a Shallow Copy?
            // Shallow Copy means  create a new object and copies all value type fields -- for reference type fields only the references are copied

            // b) What is a Deep Copy?
            //  A deep copy creates a new object and copies all nested objects -- the original and the copy are completely independent

            // c) What happens to reference-type members when a Shallow Copy is created?
            // for reference type members only the references are copied

            // d) What happens to reference-type members when a Deep Copy is created?
            // for reference type members new independent copies of the nested objects are created

            // e) Give one situation where Deep Copy would be safer than Shallow Copy
            // when the copied object needs to modify its nested object without accidentally affecting the original data
            #endregion

            #region Q03
            // Static Members
            // a) What is a static field, and how is it different from an instance field?
            // static field belongs to the class not to any instance (object) --> this is the different
            // and there is only one copy of a static field shared by all objects

            // b) What is a static method? Can a static method directly access instance members?
            // a static method belongs to the class itself not to any object instance
            // it's called using the class name without creating an object
            // No, it can't directly access instance members because there is no object for it to work with

            // c) What is a static constructor, and when is it executed?
            // The static constructor has no access modifier and cannot be called ==> the call is made by the CLR the first time we use the class
            // and Its primary and ultimate fuction is  ==> Intialize static Attributes

            // d) What is a static class? Can you create an object from a static class?
            // a static class is a class that cannot be instantiated and contains only static members
            // no, you cannot create an object from a static class
            #endregion

            #region Q04
            // Extension Methods

            // a) What is an Extension Method?
            // extension methods let you "add" new methods to existing types without modifying the original type or creating a new derived type

            // b) What keyword must be used in the first parameter of an extension method?
            // This keyword

            // c) Where must an extension method be declared?
            // must be declared in static class

            // d) Can an extension method access private members of the class it extends?
            // no, an extension method cannot access private members
            // it's just a static method that only works with accessible members of the type
            #endregion

            #region Q05
            // Partial Classes and Partial Methods

            // a) What is a Partial Class?
            // a partial class allows you to split the definition of a class into multiple files
            // all parts are combined by the compiler into a single class

            // b) Why would a developer split one class into multiple files?
            // To organize large classes across multiple fiels
            // to separate auto generated code from custom code
            // this makes the code easier to read, maintain, and work on with other developers without conflicts

            // c) What is a Partial Method? 
            // a partial method is a method declaration without an implementation in the class
            // it can be optionally implemented in another part

            // d) What happens if a declared partial method has no implementation?
            // if a void partial method has no implementation the compiler simply removes it and any calls to it - no error happens
            // but a partial method with a return type must have an implementation ==> it's a compile-time error
            #endregion

            #region Object Copying
            // 1. Reference Assignment
            //Shipment shipment1 = new StandardShipment("SH-123", "IDEAPAD", 24, 22, new DeliveryAddress("Cairo", "6", 9));
            //Shipment shipment2 = shipment1;
            //Console.WriteLine($"Original Shipment : {shipment1.Description}");
            //Console.WriteLine($"Assigned Shipment : {shipment2.Description}");
            //shipment2.Description = "phone";
            //Console.WriteLine("After Changing :");
            //Console.WriteLine($"Original Shipment : {shipment1.Description}");
            //Console.WriteLine($"Assigned Shipment : {shipment2.Description}");

            //Shipment shipment3 = shipment1.CopyShipment();
            //shipment3.Description = "PC";
            //Console.WriteLine($"Copied Shipment : {shipment3.Description}");
            //Console.WriteLine($"Original Shipment : {shipment1.Description}");
            #endregion

            #region Shallow Copy
            //Shipment shallowCopy = shipment1.ShallowCopy();
            //Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            //Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");

            //shallowCopy.Destination.City = "Giza";
            //Console.WriteLine("After Changing :");
            //Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            //Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            #endregion

            #region Deep Copy
            //Shipment deepCopy = shipment1.DeepCopy();
            //Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            //Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");

            //deepCopy.Destination = new DeliveryAddress("Giza", deepCopy.Destination.Street, deepCopy.Destination.BuildingNumber);
            //Console.WriteLine("After Changing :");
            //Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            //Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            #endregion

            #region Static Method

            //Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            #endregion

            #region Static Class
            //DeliveryUtilities.PrintSeparator();
            //DeliveryUtilities.PrintSystemTitle("Delivery Center");
            //DeliveryUtilities.PrintSeparator();
            #endregion

            #region Main() Checklist & Expected Output

            // Create the three core shipments used throughout this section
            Shipment shipment1 = new StandardShipment("SH001", "Laptop", 3, 80, new DeliveryAddress("Cairo", "Tahrir", 15));
            Shipment shipment2Obj = new ExpressShipment("SH002", "Mobile Phone", 2, 60, new DeliveryAddress("Giza", "Haram", 10), 30);
            Shipment shipment3Obj = new InternationalShipment("SH003", "Television", 8, 120, new DeliveryAddress("Alex", "Corniche", 5), "Germany", 100);

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Console.WriteLine();
            Console.WriteLine("Shipment System Initialized");
            Console.WriteLine();
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Standard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created");
            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            Shipment shipment2 = shipment1;
            Console.WriteLine($"Original Shipment : {shipment1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.TrackingCode}");

            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();
            Shipment shallowCopy = shipment1.ShallowCopy();
            
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, shallowCopy.Destination)}");
            Console.WriteLine();

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();
            Shipment deepCopy = shipment1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine("Changing copied shipment address...");
            Console.WriteLine();
            deepCopy.Destination.City = "Alexandria";
            Console.WriteLine($"Original Shipment Address : {shipment1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(shipment1.Destination, deepCopy.Destination)}");
            Console.WriteLine();

            shipment2Obj.UpdateTrackingStatus("Out For Delivery");
            shipment3Obj.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine(shipment1.GetSummary());
            Console.WriteLine(shipment2Obj.GetSummary());
            Console.WriteLine(shipment3Obj.GetSummary());

            Console.WriteLine($"SH001 Is Delivered : {shipment1.IsDelivered()}");
            Console.WriteLine($"SH002 Is Delivered : {shipment2Obj.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {shipment3Obj.IsDelivered()}");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();
            shipment2Obj.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Console.WriteLine("------------------------------------------");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            shipment3Obj.UpdateTrackingStatus("Delivered");

            Console.WriteLine();
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
            #endregion

        }
    }
}
