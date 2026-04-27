using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetOopProject
{
    abstract class Animal
    {
        public string Name { get; set; } = null!;

        public Animal(string name) 
        { 
            Name = name;
        }
        public abstract void Voice();
        
    }

    class Dog : Animal
    {
        public Dog() : base("Dog") { }
        public override void Voice()
        {
            Console.WriteLine("Gaf-Gaf!");
        }

        public override string ToString()
        {
            return "Gaf-Gaf!";
        }
    }

    class Cat : Animal
    {
        public Cat() : base("Cat") { }
        public override void Voice()
        {
            Console.WriteLine("Myau-Myau!");
        }

        public override string ToString()
        {
            return "Myau-Myau!";
        }
    }

    sealed class Piggy : Animal
    {
        public Piggy() : base("Piggy") { }
        public override void Voice()
        {
            Console.WriteLine("Hru-Hru!");
        }

        public override string ToString()
        {
            return "Hru-Hru!";
        }
    }
}
