class BadExample
{
    public static void Run()
    {
        // This example shows a drawback of inheritance:
        // a child class can break what the parent class promises.
        Bird sparrow = new Sparrow();
        Bird penguin = new Penguin();
        MakeBirdFly(sparrow);
        MakeBirdWalk(sparrow);
        MakeBirdWalk(penguin);
        MakeBirdFly(penguin); // This breaks the expected behavior.

    }

    private static void MakeBirdWalk(Bird bird)
    {
        bird.TypeOfBird();
        bird.Walk();
    }


    public static void MakeBirdFly(Bird bird)
    {
        bird.TypeOfBird();
        bird.Fly();
    }
}

class Bird
{
    public void Walk()
    {
        Console.WriteLine("The bird is walking.");
    }
    public void Fly()
    {
        Console.WriteLine("The bird is flying.");
    }
    public virtual void TypeOfBird()
    {
        Console.WriteLine("This is a bird.");
    }
}

class Sparrow : Bird
{
    public override void TypeOfBird()
    {
        Console.WriteLine("This is a sparrow.");
    }
}

class Penguin : Bird
{
    public override void TypeOfBird()
    {
        Console.WriteLine("This is a penguin.");
    }

    // Penguins can't fly, but they inherit the Fly method from Bird.
    // This breaks the expected behavior of the Fly method.
}
