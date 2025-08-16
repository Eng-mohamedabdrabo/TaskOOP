using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskOOP.Interfaces;

namespace TaskOOP.Classes
{
    public abstract class Animal : IFeedable
    {
        public int Age { get; set; }
        public string Name { get; set; }

        public Animal(string name, int age)
        {
            Age = age;
            Name = name;
        }
        public abstract void MakeSound();
        public virtual void DisplayData()
        {
            Console.WriteLine($"Name : {Name} Agw {Age}");
                
        }

        public abstract void Feed();
        
    }
}
