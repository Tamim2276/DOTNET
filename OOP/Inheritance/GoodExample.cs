class GoodExample
{
    public static void Run()
    {
        // Inheritance lets one class reuse code from another class.
        Dog myDog = new Dog("Buddy");

        myDog.Eat();   // Comes from the Animal class.
        myDog.Bark();  // Comes from the Dog class.
    }
}

class Animal
{
    public string Name { get; }

    public Animal(string name)
    {
        Name = name;
    }

    public void Eat()
    {
        Console.WriteLine($"{Name} is eating.");
    }
}

// Dog inherits the Name property and Eat method from Animal.
class Dog : Animal
{
    public Dog(string name) : base(name)
    {
    }

    public void Bark()
    {
        Console.WriteLine($"{Name} is barking.");
    }
}
