using System;
class Program
{
    public static void Main(string[] args)
    {
        Person p1 = new Person("Takis", "Papadopoulos", new DateTime(2004, 12, 25));
        Person p2 = new Person("James", "Parker", new DateTime(1990, 5, 5));

        List<Person> people = [p1, p2];

        p1.Pets.Add(new Dog("jason"));
        p2.Pets.Add(new Cat("Lily"));

        foreach (Person p in people)
        {
            Console.WriteLine($"{p}");
            foreach(Pet pet in p.Pets)
            {
                Console.WriteLine($"{pet}");
            }
        }

        Console.ReadKey();
    }

    public class Person(string fname, string lname, DateTime birthday)
    {
        public string FirstName { get; } = fname;
        public string LastName { get; }  = lname;
        public DateTime Birthday { get; } = birthday;
        public List<Pet> Pets { get; } = new();

        public override string ToString()
        {
            return $"{FirstName} {LastName}";
        }
    }

    public abstract class Pet(string fullname)
    {
        public  string FullName { get; } = fullname;
        public abstract string MakeNoise();

        public override string ToString()
        {
            return $"My Name is {FullName} and I'm a {GetType().Name}";
        }
    }

    public class Cat(string fullname): Pet(fullname)
    {
        public override string MakeNoise()
        {
            return "Mewooow";
        }
    }

    public class Dog(string fullname): Pet(fullname)
    {
        public override string MakeNoise()
        {
            return "Woof";
        }
    }
}