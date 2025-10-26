namespace BPA203_Practice;


public class Person
{
      public string Name { get; set; }
      public int Age { get; set; }
      public string City { get; set; }


      public Person(string name)
      {
            Name = name;
            System.Console.WriteLine("Sadəcə name set olundu.");
      }

      public Person(string name, int age) : this(name)
      {
            Age = age;
            System.Console.WriteLine("Sadəcə name və age set olundu.");
      }

      public Person(string name, int age, string city) : this(name, age)
      {
            City = city;
            System.Console.WriteLine("Name, age və city set olundu.");
      }
}