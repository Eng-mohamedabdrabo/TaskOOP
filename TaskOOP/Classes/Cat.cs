using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskOOP.Classes
{
    internal class Cat : Animal
    {
        public string Color { get; set; }
        public Cat(string name, int age, string color) : base(name, age)
        {
            Color = color;
        }

        public override void Feed()
        {
            Console.WriteLine("Cats Eat Cats Food");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name}'s Sound is Meow");
        }

        public override void DisplayData()
        {
            Console.WriteLine($"Cat: {Name}, Age: {Age}, Color: {Color}");
        }
    }
}
