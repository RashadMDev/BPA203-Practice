namespace BPA203_Practice;

public class Car
{
      public string brand;
      public string model;
      public int year;
      private double _price;
      public double Price
      {
            get { return _price; }
            set
            {
                  if (value >= 0)
                  {
                        System.Console.WriteLine("Setting price to: " + value);
                        _price = value;
                  }
                  else
                  {
                        System.Console.WriteLine("Price cannot be negative. Keeping previous value: " + _price);
                  }
            }
      }
      public string color;
      public double km;


      // public void GetPrice()
      // {
      //       System.Console.WriteLine("The price of the car is: " + _price);
      // }

      // public void SetPrice(double price)
      // {
      //       _price = price;
      // }

      public void GetInfo()
      {
            System.Console.WriteLine($"Car Info: {brand} {model}, Year: {year}, Color: {color}, KM: {km}, Price: {_price}");
      }

      // public Car(string brand, string model, int year, double price, string color, double km)
      // {
      //       this.brand = brand;
      //       this.model = model;
      //       this.year = year;
      //       _price = price;
      //       this.color = color;
      //       this.km = km;
      //       System.Console.WriteLine("Hello from Car's parameterized constructor!");
      // }

      // public Car()
      // {
      //       System.Console.WriteLine("Hello from Car's parameterless constructor!");
      // }
}