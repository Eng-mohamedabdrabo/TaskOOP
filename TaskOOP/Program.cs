using TaskOOP.Classes;

namespace TaskOOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Zoo myZoo = new Zoo("Cairo Zoo");

            Dog dog = new Dog("Rex", 3, "German Shepherd");
            Cat cat = new Cat("Mimi", 2, "White");

            ProcessAdding(myZoo, dog);
            ProcessAdding(myZoo, cat);

            myZoo.ShowAllAnimals();

            Console.WriteLine("\n--- Playing with Dog ---");
            dog.Play();
            dog.Play("ball");
            dog.Play(15);
        }

        static void ProcessAdding(Zoo zoo, Animal animal)
        {
            zoo.AddAnimal(animal);
            Console.WriteLine($"{animal.Name} has been successfully added to {zoo.Name}!");
        }
    }
}
