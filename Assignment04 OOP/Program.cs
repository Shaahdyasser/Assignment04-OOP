namespace Assignment04_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /*
             * a) What is Abstraction in Object-Oriented Programming?
            بنظهر للمستخدم المعلومات المهمة، ونخفي عنه التفاصيل الداخلية اللي مش محتاج يعرفها.
            b) Why is abstraction considered one of the four pillars of OOP?
              complexity  عشان من خلالها بنقدر نقلل ال 
              ونخفي التفاصيل الداخليه ونخلي اليوزر يتعامل مع الاوامر اللى اسمح بيها فقط
            */
            #endregion

            #region Q2
            /*
             *a) What is the difference between an Abstract Class and an Interface?
             *Abstract Class:
               بشكل مباشر object بتكون كلاس مش بقدر اعمل منها 
               وبستخدمها كلاس اساسي للكلاسس التانيه
            *Interface:
               اللي الكلاس لازم يوفر تنفيذها Methods بيحدد مجموعة من  Contract عبارة عن الـ  
           
             b) When would you choose an Interface instead of an Abstract Class?
            لما نحتاج كذا كلاس مختلف يكونوا بيعملوا نفس الشىء

            c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            في نفس الوقت Abstract Class لا الكلاس ميقدرش يورث من اكتر من 
            في نفس الوقت interface لاكتر من implement بس يقدر يعمل 
             */
            #endregion

            string line = new string('=', 42);

            var driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            var center = new DeliveryCenter();
            center.Driver = driver;

           
            var standard = new StandardShipment("SH001", "Laptop", 3m, 80m,
                new DeliveryAddress("Cairo", "Tahrir Street", 15));

            var express = new ExpressShipment("SH002", "Mobile Phone", 2m, 60m,
                new DeliveryAddress("Giza", "Nile Corniche", 5), 30m);

            var international = new InternationalShipment("SH003", "Television", 8m, 120m,
                new DeliveryAddress("Berlin", "Hauptstrasse", 10), "Germany", 100m);

          
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            var report = new DeliveryReport();

           
          
            Console.WriteLine("Delivery Center");
            center.PrintAllShipments();

            
         
            Console.WriteLine("Tracking Status");
            center.PrintTrackingStatuses();

           
            Console.WriteLine("Insurance");
            center.PrintInsuranceValues(report);
          

        
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable t in trackables)
                report.PrintShipment(t);

           
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable i in insurables)
                report.PrintInsurance(i);

            Console.WriteLine(line);
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            
        }

       
        static void ShowPreviousFeatures(StandardShipment standard, ExpressShipment express,
                                         InternationalShipment international, DeliveryCenter center)
        {
            string line = new string('=', 42);

        
            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;
            Console.WriteLine("Original Address: " + original.GetFullAddress());
            Console.WriteLine("Copied Address: " + copy.GetFullAddress());

            Console.WriteLine("--- Indexers ---");
            Console.WriteLine("center[0]: " + center[0].TrackingCode);
            Shipment found = center["SH002"];
            Console.WriteLine(found != null ? $"Found: {found.TrackingCode} - {found.Description}" : "Shipment not found.");

            Console.WriteLine("--- DeliveryHelper ---");
            DeliveryHelper.PrintShipmentDetails(standard);

            Console.WriteLine("--- Updating Weight ---");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            Console.WriteLine("\n--- Shipment[] (mixed types) ---");
            Shipment[] all = { standard, express, international };
            foreach (Shipment s in all)
                s.PrintShipment();

            Console.WriteLine("--- Sealed class / sealed method ---");
          
            var priority = new PriorityInternationalShipment("SH004", "Camera", 2m, 90m,
                new DeliveryAddress("Paris", "Rue de Rivoli", 3), "France", 40m);
            priority.GenerateCustomsReport();
        }
    }
}
