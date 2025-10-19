

//


///////


//class Program
//{
//    static void Main(string[] args)
//    {
//        // Car obyektləri yaradılır
//        Car car1 = new Car("BMW", "X5", "Black", 10);
//        Car car2 = new Car("Toyota", "Camry", "White", 45000);
//        Car car3 = new Car("Hyundai", "Elantra", "Blue", 300);

//        // Məlumatlar göstərilir
//        car1.ShowInfo();
//        car2.ShowInfo();
//        car3.ShowInfo();

//        Console.ReadLine(); 
//    }
//}

//public class Car
//{
//    public string Brand;
//    public string Model;
//    public string Color;
//    public decimal Price;

//    // Constructor (optional, rahatlıq üçün)
//    public Car(string brand, string model, string color, decimal price)
//    {
//        Brand = brand;
//        Model = model;
//        Color = color;
//        Price = price;
//    }

//    // Məlumatı göstərmək üçün metod
//    public void ShowInfo()
//    {
//        Console.WriteLine($"Brand: {Brand}");
//        Console.WriteLine($"Model: {Model}");
//        Console.WriteLine($"Color: {Color}");
//        Console.WriteLine($"Price: {Price} AZN");
//        Console.WriteLine(new string('-', 30)); 
//    }
//}

//public class Car
//{
//    public string Brand;
//    public string Model;
//    public string Color;
//    public decimal Price;

//    public Car(string brand, string model, string color, decimal price)
//    {
//        Brand = brand;
//        Model = model;
//        Color = color;
//        Price = price;
//    }

//    public void ShowInfo()
//    {
//        Console.WriteLine($"Brand: Brand");
//        Console.WriteLine($"Model: Model");
//        Console.WriteLine($"Color: Color");
//        Console.WriteLine($"Price: Price AZN");
//        Console.WriteLine(new string('-', 30));
//    }
//}

//class Program
//{

//    public static bool CheckIfBrandExists(List<Car> cars, string brandToSearch)
//    {

//        return cars.Any(car => car.Brand.Equals(brandToSearch, StringComparison.OrdinalIgnoreCase));
//    }
//    static void Main(string[] args)
//    {

//    List<Car> cars = new List<Car>
//    {
//        new Car("BMW", "X5", "Black", 65000),
//        new Car("Toyota", "Camry", "White", 45000),
//        new Car("Hyundai", "Elantra", "Blue", 30000),
//    };      
//      Console.Write("Axtarmaq istədiyin maşının markasını daxil et: ");
//      string inputBrand = Console.ReadLine();



///
//class program
    //{
        
    //    static List<string> allowedBrands = new List<string>
    //    {
    //        "Toyota", "BMW", "Mercedes", "Audi", "Hyundai", "Kia"
    //    };

        
    //    static bool CheckIfBrandEligible(string brand)
    //    {
    //        if (string.IsNullOrWhiteSpace(brand))
    //            return false;

         
    //        return allowedBrands.Contains(brand.Trim(), StringComparer.OrdinalIgnoreCase);
    //    }

    //    static void Main(string[] args)
    //    {
    //        Console.Write("btrndi masinin ");
    //        string userInput = Console.ReadLine();

    //        bool isEligible = CheckIfBrandEligible(userInput);

    //        if (isEligible)
    //            Console.WriteLine(" brend uygundu.");
    //        else
    //            Console.WriteLine(" brend  uyğun deyil.");
    //    }
    //}



