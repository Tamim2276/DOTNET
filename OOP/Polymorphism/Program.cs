Calculator calculator = new Calculator();

Console.WriteLine("Method overloading:");
Console.WriteLine(calculator.Add(10, 20));
Console.WriteLine(calculator.Add(10, 20, 30));
Console.WriteLine(calculator.Add(10.5, 20.5));

Console.WriteLine();

Console.WriteLine("Operator overloading:");
Money firstAmount = new Money(500);
Money secondAmount = new Money(300);
Money totalAmount = firstAmount + secondAmount;

Console.WriteLine(totalAmount);

Console.WriteLine();

Console.WriteLine("Dynamic polymorphism:");
Animal dog = new Dog();
Animal cat = new Cat();

dog.MakeSound();
cat.MakeSound();
