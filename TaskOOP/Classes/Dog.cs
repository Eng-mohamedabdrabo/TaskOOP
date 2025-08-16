using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskOOP.Classes
{
    internal class Dog : Animal
    {
        public string Breed { get; set; }

        public Dog(string name, int age, string breed) : base(name, age)
        {
            Breed = breed;
        }

        public override void Feed()
        {
            Console.WriteLine("Dog eats meat");
        }

        public override void MakeSound()
        {
            Console.WriteLine($"{Name} barks");
        }
        public override void DisplayData()
        {
            Console.WriteLine($"Dog: {Name}, Age: {Age}, Breed: {Breed}");
        }
        public void Play()
        {
            Console.WriteLine($"{Name} is playing happily!");
        }

        public void Play(string toy)
        {
            Console.WriteLine($"{Name} is playing with a {toy}!");
        }

        public void Play(int minutes)
        {
            Console.WriteLine($"{Name} is playing for {minutes} minutes!");
        }
    }
}
