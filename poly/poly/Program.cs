using System;

class Program
{
    static void Main(string[] args)
    {
        Animal myDog = new Dog();
        Dog dog = new Dog();
        dog.Speak();
        Animal myCat = new Cat();
        myDog.Speak(); // Output: Dog Barks! 🐕
        myCat.Speak(); // Output: Cat Meows! 🐈
    }
}

class Animal
{
    public virtual void Speak()
    {
        Console.WriteLine("Animal makes a sound");
    }
}

class Dog : Animal
{
}

class Cat : Animal
{
    public override void Speak()
    {
        Console.WriteLine("Cat Meows! 🐈");
    }
}