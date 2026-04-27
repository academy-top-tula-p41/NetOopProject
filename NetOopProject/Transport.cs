using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetOopProject
{
    abstract class Transport
    {
        public string Name { get; set; } = null!;
        public abstract string Type { set; get; }
        public Transport(string name)
        {
            Name = name;
        }

        public Transport() : this("Transport") { }

        public abstract void Move();

        public void Print()
        {
            Console.WriteLine($"Name: {Name}");
        }

        public override bool Equals(object? obj)
        {
            if (obj == null) return false;
            if (!(obj is Transport)) return false;
            return this.Name == ((Transport)obj).Name;
        }
    }

    class Car : Transport
    {
        public Car() : base("Car") { }
        public override string Type { get; set; }
        public override void Move()
        {
            Console.WriteLine("Car driving");
        }

        
    }

    class Airplane : Transport
    {
        public Airplane() : base("Airplane") { }
        public override string Type { get; set; }
        public override void Move()
        {
            Console.WriteLine("Airplane flying");
        }


    }
}
