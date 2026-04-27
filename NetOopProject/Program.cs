using NetOopProject;

Person person = new("Sammy", 27);
person.Print();

Employee bob = new("Bobby", 31, 120000);
bob.Print();

person = new Employee("Jimmy", 25, 150000);
person.Print();

Animal[] zoo = { new Dog(), new Cat(), new Piggy() };
Animal[] ferma = new Animal[3];
ferma[0] = new Dog();
ferma[1] = new Cat();
ferma[2] = new Piggy();

foreach (var animal in zoo)
    //animal.Voice();
    Console.WriteLine(animal);

Console.WriteLine();

for(int i = 0; i < ferma.Length; i++)
    ferma[i].Voice();

Car car1 = new Car();
Car car2 = new Car();
Airplane airplane = new Airplane();
Console.WriteLine(car1.Equals(airplane));



class Person
{
    protected int value;
    public string Name { get; set; } = null!;
    public int Age { get; set; }

    //public Person() : this("Anonim") {}
    public Person(string name, int age = 0)
    {
        Name = name; 
        Age = age;
    }

    public virtual void Print()
    {
        Console.WriteLine($"Name: {Name}, Age: {Age}");
    }
}

class Employee : Person
{
    public decimal Salary { get; set; }
    public Employee(string  name, int age = 0, decimal salary = 0)
        : base(name, age) 
    {
        Salary = salary;
        value = 100;
    }

    public override void Print()
    {
        base.Print();
        Console.WriteLine($"Salary: {Salary}");
    }
}

class Manager : Employee
{
    public Manager(string name, int age = 0, decimal salary = 0) 
        : base(name, age, salary)
    {
    }

    public override void Print()
    {

    }
}

