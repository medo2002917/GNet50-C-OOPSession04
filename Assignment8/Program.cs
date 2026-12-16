namespace Assignment8
{
    #region Part 01 - Theoretical Questions

    /*
    Question 1 - Abstraction

    A) What is Abstraction in Object-Oriented Programming?

    Answer:
    Abstraction means showing the important features of an object
    and hiding unnecessary implementation details.

    B) Why is abstraction considered one of the four pillars of OOP?

    Answer:
    It reduces complexity and allows us to use objects without
    knowing how their internal implementation works.
    It also defines common behavior for different types of objects.
    */

    /*
    Question 2 - Abstract Classes vs. Interfaces

    A) What is the difference between an Abstract Class and an Interface?

    Answer:
    An abstract class cannot be instantiated. It can have fields,
    constructors, properties, abstract members and implemented members.
    An interface mainly defines a contract that implementing classes follow.
    An interface cannot have instance fields or instance constructors.
    In C#, interfaces can also contain default implementations.

    B) When would you choose an Interface instead of an Abstract Class?

    Answer:
    We choose an interface when different classes need to share
    a common behavior without sharing the same base class or instance data.

    C) Can a class inherit from multiple abstract classes?
       Can it implement multiple interfaces?

    Answer:
    A class can inherit from only one class, even if it is abstract.
    A class can implement multiple interfaces.
    */

    #endregion

    #region DeliveryAddress

    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    #endregion

    #region Part 02 - Interfaces

    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }

    #endregion

    #region Abstract Shipment and UpdateWeight

    public abstract class Shipment
    {
        private string _trackingCode = "";
        private string _description = "";
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Tracking code cannot be null or whitespace");
                }

                _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        public abstract decimal EstimatedCost { get; }

        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();
        }

        public Shipment(string trackingCode, string description,
                        decimal weight, decimal deliveryFee,
                        DeliveryAddress? destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination ?? new DeliveryAddress();
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public abstract void PrintShipment();
    }

    #endregion

    #region Shipment Types

    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description,
                                decimal weight, decimal deliveryFee,
                                DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5; }
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get { return _extraFee; }
            set
            {
                if (value >= 0)
                {
                    _extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description,
                               decimal weight, decimal deliveryFee,
                               DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
        }
    }

    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get { return _destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get { return _customsFee; }
            set
            {
                if (value >= 0)
                {
                    _customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5 + CustomsFee; }
        }

        public InternationalShipment(string trackingCode, string description,
                                      decimal weight, decimal deliveryFee,
                                      DeliveryAddress destination,
                                      string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs Report: {TrackingCode}, {DestinationCountry}, {CustomsFee} EGP");
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
        }
    }

    #endregion

    #region Driver

    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    #endregion

    #region DeliveryCenter

    public class DeliveryCenter
    {
        private Shipment?[] _shipments;
        public string CenterName { get; set; }
        public Driver? Driver { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            _shipments = new Shipment?[20];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < _shipments.Length)
                    return _shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                    _shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipments.Length; i++)
                {
                    Shipment? shipment = _shipments[i];
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                        return shipment;
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    _shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];

                if (shipment is ITrackable)
                {
                    ITrackable trackable = (ITrackable)shipment;
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"\nDelivery Center: {CenterName}");
            if (Driver != null)
                Console.WriteLine($"Driver: {Driver.FullName}");

            for (int i = 0; i < _shipments.Length; i++)
            {
                Shipment? shipment = _shipments[i];
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("-------------------------");
                }
            }
        }
    }

    #endregion

    #region DeliveryReport

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            Console.WriteLine($"{shipment.GetType().Name} Insurance: {shipment.CalculateInsurance():F2} EGP");
        }
    }

    #endregion

    #region DeliveryHelper

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
        }
    }

    #endregion

    #region Sealed Class

    public sealed class CompletedShipment : Shipment, ITrackable, IInsurable
    {
        public CompletedShipment(string trackingCode, string description,
                                 decimal weight, decimal deliveryFee,
                                 DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + Weight * 5; }
        }

        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered.";
        }

        public decimal CalculateInsurance()
        {
            // Use the original basic shipment cost and the standard insurance rate.
            return EstimatedCost * 0.05m;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // class NewShipment : CompletedShipment { }
    // Compile-time error: CompletedShipment is sealed.

    #endregion

    #region Sealed Method

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description,
                                             decimal weight, decimal deliveryFee,
                                             DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee,
                   destination, destinationCountry, customsFee)
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Priority Shipment");
            base.PrintShipment();
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine("Priority Customs Report");
            base.GenerateCustomsReport();
        }
    }

    // A class can inherit PriorityInternationalShipment, but it cannot
    // override GenerateCustomsReport() again because it is sealed.

    #endregion

    #region Class Relationships

    // Inheritance: StandardShipment, ExpressShipment and InternationalShipment IS-A Shipment.
    // Aggregation: Driver is created outside DeliveryCenter and assigned to it.
    // Composition: Shipment owns its DeliveryAddress value (struct).
    // The address is stored by value, not as a shared address object.

    #endregion

    #region Main

    internal class Program
    {
        static void Main(string[] args)
        {
            string centerName;
            do
            {
                Console.Write("Enter Delivery Center Name: ");
                centerName = Console.ReadLine() ?? "";
            } while (string.IsNullOrWhiteSpace(centerName));

            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter(centerName);
            center.Driver = driver;

            Shipment[] shipments = new Shipment[3];

            for (int i = 0; i < 3; i++)
            {
                if (i == 0)
                    Console.WriteLine("\nEnter Standard Shipment Data");
                else if (i == 1)
                    Console.WriteLine("\nEnter Express Shipment Data");
                else
                    Console.WriteLine("\nEnter International Shipment Data");

                string trackingCode, description, city, street;
                decimal weight, deliveryFee;
                int buildingNumber;
                bool isValid;

                do
                {
                    Console.Write("Tracking Code: ");
                    trackingCode = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(trackingCode));

                do
                {
                    Console.Write("Description: ");
                    description = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(description));

                do
                {
                    Console.Write("Weight: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out weight);
                } while (!isValid || weight <= 0);

                do
                {
                    Console.Write("Delivery Fee: ");
                    isValid = decimal.TryParse(Console.ReadLine(), out deliveryFee);
                } while (!isValid || deliveryFee <= 0);

                do
                {
                    Console.Write("City: ");
                    city = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(city));

                do
                {
                    Console.Write("Street: ");
                    street = Console.ReadLine() ?? "";
                } while (string.IsNullOrWhiteSpace(street));

                do
                {
                    Console.Write("Building Number: ");
                    isValid = int.TryParse(Console.ReadLine(), out buildingNumber);
                } while (!isValid || buildingNumber <= 0);

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment;

                if (i == 0)
                {
                    shipment = new StandardShipment(trackingCode, description,
                                                   weight, deliveryFee, address);
                }
                else if (i == 1)
                {
                    decimal extraFee;
                    do
                    {
                        Console.Write("Extra Fee: ");
                        isValid = decimal.TryParse(Console.ReadLine(), out extraFee);
                    } while (!isValid || extraFee < 0);

                    shipment = new ExpressShipment(trackingCode, description,
                                                  weight, deliveryFee, address, extraFee);
                }
                else
                {
                    string country;
                    decimal customsFee;
                    do
                    {
                        Console.Write("Destination Country: ");
                        country = Console.ReadLine() ?? "";
                    } while (string.IsNullOrWhiteSpace(country));

                    do
                    {
                        Console.Write("Customs Fee: ");
                        isValid = decimal.TryParse(Console.ReadLine(), out customsFee);
                    } while (!isValid || customsFee < 0);

                    shipment = new InternationalShipment(trackingCode, description,
                                weight, deliveryFee, address, country, customsFee);
                }

                shipments[i] = shipment;

                if (center.AddShipment(shipment))
                    Console.WriteLine("Shipment Added Successfully.");
                else
                    Console.WriteLine("Shipment could not be added.");
            }

            #region Print All Shipments

            center.PrintAllShipments();

            #endregion

            #region Tracking Status and Insurance

            Console.WriteLine("\nTracking Status");
            center.PrintTrackingStatuses();

            Console.WriteLine("\nInsurance");
            for (int i = 0; i < shipments.Length; i++)
            {
                DeliveryReport.PrintInsurance((IInsurable)shipments[i]);
            }

            #endregion

            #region Interface Polymorphism

            ITrackable[] trackableShipments = new ITrackable[3];
            IInsurable[] insurableShipments = new IInsurable[3];

            for (int i = 0; i < shipments.Length; i++)
            {
                trackableShipments[i] = (ITrackable)shipments[i];
                insurableShipments[i] = (IInsurable)shipments[i];
            }

            Console.WriteLine("\nTracking Status Using ITrackable[]");
            foreach (ITrackable shipment in trackableShipments)
            {
                DeliveryReport.PrintShipment(shipment);
            }

            Console.WriteLine("\nInsurance Using IInsurable[]");
            foreach (IInsurable shipment in insurableShipments)
            {
                DeliveryReport.PrintInsurance(shipment);
            }

            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            #endregion

            #region DeliveryHelper

            Console.WriteLine("\nPrinting Using DeliveryHelper...");
            for (int i = 0; i < shipments.Length; i++)
            {
                DeliveryHelper.PrintShipmentDetails(shipments[i]);
                Console.WriteLine("-------------------------");
            }

            #endregion

            #region Method Overloading

            Console.WriteLine("\nUpdating Weight...");
            Console.WriteLine($"Original Weight: {shipments[0].Weight} KG");

            shipments[0].UpdateWeight(5);
            Console.WriteLine($"Updated Weight: {shipments[0].Weight} KG");

            shipments[0].UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {shipments[0].Weight} KG");

            #endregion

            #region Dynamic Binding Using Shipment Array

            Console.WriteLine("\nPrinting Using Shipment[]...");
            for (int i = 0; i < shipments.Length; i++)
            {
                shipments[i].PrintShipment();
                Console.WriteLine("-------------------------");
            }

            #endregion

            #region Sealed Class and Sealed Method

            CompletedShipment completed = new CompletedShipment(
                "SH004", "Book", 1, 50, new DeliveryAddress("Cairo", "Tahrir Street", 15));
            completed.PrintShipment();

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Camera", 2, 100,
                new DeliveryAddress("Berlin", "Main Street", 10), "Germany", 50);
            priority.GenerateCustomsReport();

            #endregion

            #region Search and Remove (Previous Assignment)

            Console.Write("\nEnter Tracking Code to Search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment? foundShipment = center[searchCode];

            if (foundShipment != null)
                foundShipment.PrintShipment();
            else
                Console.WriteLine("Shipment not found.");

            Console.Write("\nEnter Tracking Code to Remove: ");
            string removeCode = Console.ReadLine() ?? "";

            if (center.RemoveShipment(removeCode))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment not found.");

            Console.WriteLine("\nRemaining Shipments");
            center.PrintAllShipments();

            #endregion

            #region Struct Copy Test

            DeliveryAddress address1 = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress address2 = address1;
            address2.Street = "Makram Ebeid Street";
            address2.BuildingNumber = 20;

            Console.WriteLine("\nStruct Copy Test");
            Console.WriteLine($"Original Address: {address1.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {address2.GetFullAddress()}");

            #endregion
        }
    }

    #endregion
}
