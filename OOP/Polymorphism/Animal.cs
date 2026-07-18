class Animal
{
    // virtual means child classes are allowed to replace this method.
    public virtual void MakeSound()
    {
        Console.WriteLine("The animal makes a sound.");
    }
}
