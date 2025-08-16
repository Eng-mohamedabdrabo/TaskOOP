using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskOOP.Interfaces;

namespace TaskOOP.Classes
{
   

    public class Zoo
    {
        public string Name { get; set; }
        private List<Animal> animals;

        public Zoo(string name)
        {
            Name = name;
            animals = new List<Animal>();
        }

        public void AddAnimal(Animal animal)
        {
            animals.Add(animal);
            Console.WriteLine($"{animal.Name} has been added to {Name}.");
        }

        public void ShowAllAnimals()
        {
            Console.WriteLine($"Animals in {Name}");
            foreach (var animal in animals)
            {
                animal.DisplayData();

                animal.MakeSound();

                if (animal is IFeedable feedable)
                {
                    feedable.Feed();
                }

                Console.WriteLine("-----------------------------");
            }
        }
    }
}


