namespace oop3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Q1
            /* a) What is the difference between Method Overloading and Method Overriding?
               Answer: Overloading = several methods with the same name but different parameters
               in the same class (resolved at compile time). Overriding = a child class gives a new
               body to a virtual method of its parent with the same signature (resolved at runtime).

               b) What is the difference between Static Binding and Dynamic Binding?
               Answer: Static binding: the method to call is decided at compile time (overloading,
               non-virtual methods). Dynamic binding: it is decided at runtime from the real object
               type (virtual/override methods), so Shipment s = new ExpressShipment(...) runs the
               ExpressShipment version. */
            #endregion

            #region Q2
            /* a) What is the purpose of the sealed keyword when applied to a class?
               Answer: It prevents any other class from inheriting from it.

               b) What is the difference between a sealed class and a sealed method?
               Answer: A sealed class cannot be inherited at all. A sealed method (it must be an
               override) can not be overridden again, but its class can still be inherited.

               c) Can a sealed method be overridden? Why?
               Answer: No. sealed stops the override chain on purpose, to keep that behavior
               fixed in all the classes below. */
            #endregion


            #region a. Create a Driver
            Console.WriteLine("--- Driver Data ---");
            Driver driver = ReadDriver();
            Console.WriteLine();
            #endregion

            #region b. Create a DeliveryCenter
            DeliveryCenter deliveryCenter = new DeliveryCenter();
            deliveryCenter.CenterName = InputHelper.ReadNonEmptyString("Enter Delivery Center Name: ");
            Console.WriteLine();
            #endregion

            #region c. Assign the Driver to the DeliveryCenter
            deliveryCenter.Driver = driver;
            #endregion

            #region d, e, f. Create the three shipments
            Console.WriteLine("--- Standard Shipment Data ---");
            StandardShipment standardShipment = ReadStandardShipment();

            Console.WriteLine("--- Express Shipment Data ---");
            ExpressShipment expressShipment = ReadExpressShipment();

            Console.WriteLine("--- International Shipment Data ---");
            InternationalShipment internationalShipment = ReadInternationalShipment();
            #endregion

            #region g. Add all shipments to the DeliveryCenter
            AddToCenter(deliveryCenter, standardShipment);
            AddToCenter(deliveryCenter, expressShipment);
            AddToCenter(deliveryCenter, internationalShipment);
            Console.WriteLine();
            #endregion

            #region h. Print all shipments using PrintAllShipments()
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center : " + deliveryCenter.CenterName);
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine("Driver : " + deliveryCenter.Driver!.FullName);
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();
            deliveryCenter.PrintAllShipments();
            #endregion

            #region i. DeliveryHelper.PrintShipmentDetails() for each shipment
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(standardShipment);
            Console.WriteLine("Standard Shipment Printed Successfully.");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(expressShipment);
            Console.WriteLine("Express Shipment Printed Successfully.");
            Console.WriteLine();

            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            Console.WriteLine("International Shipment Printed Successfully.");
            Console.WriteLine();
            #endregion

            #region j. Demonstrate both versions of UpdateWeight()
            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine();
            Console.WriteLine("Original Weight : " + standardShipment.Weight + " KG");

            standardShipment.UpdateWeight(5);
            Console.WriteLine("Updated Weight : " + standardShipment.Weight + " KG");

            standardShipment.UpdateWeight(5, 0.5m);
            Console.WriteLine("Updated Weight After Packing : " + standardShipment.Weight + " KG");
            Console.WriteLine();
            #endregion


            #region k. Shipment[] with mixed types
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine();

            Shipment[] mixedShipments = { standardShipment, expressShipment, internationalShipment };
            foreach (Shipment currentShipment in mixedShipments)
            {
                currentShipment.PrintShipment();
                Console.WriteLine();
            }
            Console.WriteLine("==========================================");
            #endregion


            #region l. Sealed class and sealed method
            // Sealed class: CompletedShipment can be used, but nothing can inherit from it.
            CompletedShipment completedShipment = new CompletedShipment(
                "SH100", "Books", 2, 40, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            completedShipment.PrintShipment();
            Console.WriteLine();

            // class MyShipment : CompletedShipment { }   // compile-time error: CompletedShipment is sealed

            // Sealed method: PriorityInternationalShipment seals GenerateCustomsReport().
            PriorityInternationalShipment priorityShipment = new PriorityInternationalShipment(
                "SH200", "Medicine", 1, 90, new DeliveryAddress("Cairo", "Tahrir Street", 15),
                "France", 50);
            priorityShipment.GenerateCustomsReport();

            // A class that inherits from PriorityInternationalShipment can NOT do this:
            // public override void GenerateCustomsReport() { }   // compile-time error: the method is sealed
            #endregion


        }
        #region Helper methods
        static Driver ReadDriver()
        {
            int driverId = InputHelper.ReadPositiveInt("Driver Id: ");
            string fullName = InputHelper.ReadNonEmptyString("Full Name: ");
            string phoneNumber = InputHelper.ReadNonEmptyString("Phone Number: ");
            return new Driver(driverId, fullName, phoneNumber);
        }

        static DeliveryAddress ReadAddress()
        {
            string city = InputHelper.ReadNonEmptyString("City: ");
            string street = InputHelper.ReadNonEmptyString("Street: ");
            int buildingNumber = InputHelper.ReadPositiveInt("Building Number: ");
            return new DeliveryAddress(city, street, buildingNumber);
        }

        static StandardShipment ReadStandardShipment()
        {
            string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
            string description = InputHelper.ReadNonEmptyString("Description: ");
            decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
            decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();
            Console.WriteLine();

            return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
        }

        static ExpressShipment ReadExpressShipment()
        {
            string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
            string description = InputHelper.ReadNonEmptyString("Description: ");
            decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
            decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();
            decimal extraFee = InputHelper.ReadNonNegativeDecimal("Extra Fee: ");
            Console.WriteLine();

            return new ExpressShipment(trackingCode, description, weight, deliveryFee, destination, extraFee);
        }

        static InternationalShipment ReadInternationalShipment()
        {
            string trackingCode = InputHelper.ReadNonEmptyString("Tracking Code: ");
            string description = InputHelper.ReadNonEmptyString("Description: ");
            decimal weight = InputHelper.ReadPositiveDecimal("Weight: ");
            decimal deliveryFee = InputHelper.ReadPositiveDecimal("Delivery Fee: ");
            DeliveryAddress destination = ReadAddress();
            string destinationCountry = InputHelper.ReadNonEmptyString("Destination Country: ");
            decimal customsFee = InputHelper.ReadNonNegativeDecimal("Customs Fee: ");
            Console.WriteLine();

            return new InternationalShipment(trackingCode, description, weight, deliveryFee,
                                             destination, destinationCountry, customsFee);
        }

        static void AddToCenter(DeliveryCenter deliveryCenter, Shipment shipment)
        {
            if (deliveryCenter.AddShipment(shipment))
            {
                Console.WriteLine("Shipment Added Successfully.");
            }
            else
            {
                Console.WriteLine("Delivery center is full.");
            }
        }
        #endregion
    }
}
