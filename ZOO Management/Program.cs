using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Xml;


namespace ZOO_Management
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Opret dyr
            Lion simba = new Lion("Simba", new DateTime(2015, 5, 1));
            Elephant dumbo = new Elephant("Dumbo", new DateTime(2010, 3, 14));
            Giraffe melman = new Giraffe("Melman", new DateTime(2012, 11, 5));
            Penguin skipper = new Penguin("Skipper", new DateTime(2018, 7, 2));

            //Opret bur og tilføj dyr
            Enclosure savanne = new Enclosure("Savanne", 500);
            savanne.AddAnimal(simba);
            savanne.AddAnimal(melman);
            savanne.AddAnimal(dumbo);

            Enclosure isHus = new Enclosure("Ishus", 200);
            isHus.AddAnimal(skipper);

            //Opret zoo
            Zoo zoo = new Zoo("-Copenhagen Zoo-");
            zoo.AddEnclosure(savanne);
            zoo.AddEnclosure(isHus);

            //Opret dyrepasser
            Zookeeper bob = new Zookeeper("Bob", 35, savanne);

            //Opret besøgende
            Visitor alice = new Visitor("Alice", 28);

            int choice = -1;
            while (choice != 0)
            {
                Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~~~~~");
                Console.WriteLine("   === Copenhagen Zoo ===");
                Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                Console.WriteLine("1. List all animals");
                Console.WriteLine("2. Feed animals (Bob)");
                Console.WriteLine("3. Clean enclosure (Bob)");
                Console.WriteLine("4. Visitor (Alice) visits Zoo");
                Console.WriteLine("5. Visitor (Alice) visits Enclosure");
                Console.WriteLine("6. Make animals sound");
                Console.WriteLine("7. Daily routine (feed + clean + sounds)");
                Console.WriteLine("8. Save zoo to file (zoo.json)");
                Console.WriteLine("9. Load zoo from file (zoo.json)");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    continue;
                }

                Console.Clear();

                switch (choice)
                {
                    case 1:
                        zoo.ListAllAnimals();
                        break;
                    case 2:
                        bob.FeedAnimals();
                        break;
                    case 3:
                        bob.CleanEnclosure();
                        break;
                    case 4:
                        alice.VisitZoo(zoo);
                        break;
                    case 5:
                        alice.VisitorEnclosure(isHus);
                        break;
                    case 6:
                       foreach(var enc in zoo.Enclosures)
                            foreach(var animal in enc.Animals)
                                animal.MakeSound();
                        break;
                    case 7:
                         bob.FeedAnimals();
                         bob.CleanEnclosure();
                            foreach (var enc in zoo.Enclosures)
                                foreach (var animal in enc.Animals)
                                    animal.MakeSound();
                        break;
                    case 8:
                        zoo.SaveToFile("zoo.json");
                        break;
                    case 9:
                            Zoo loadedZoo = Zoo.LoadFromFile("zoo.json");
                            if (loadedZoo != null)
                            {
                            zoo = loadedZoo;
                            Console.WriteLine("Zoo loaded successfully from file.");
                            Console.WriteLine($"Welcome back to {zoo.Name}!");
                            Console.WriteLine("\nCurrent Enclosures and Animals:");
                            zoo.ListAllAnimals();

                            //List enclosure and animals to verify
                            foreach (var enclosure in zoo.Enclosures)
                            {
                                Console.WriteLine($"\nEnclosure: {enclosure.Name} ({enclosure.Size} m²)");
                                enclosure.ListAnimals();
                                if (enclosure.Animals.Count == 0)
                                {
                                    Console.WriteLine("No animals in this enclosure.");
                                }
                                else
                                {
                                    foreach (var animal in enclosure.Animals)
                                    {
                                        Console.WriteLine($"- {animal.Name} the {animal.Species}, Age: {animal.GetAge()} years");
                                    }
                                }
                            }
                            Console.WriteLine("\n---Tip: YOu can choose '1.List all animals' anything to see this again ");
                        }
                        else
                            {
                                Console.WriteLine("Failed to load zoo from file.");
                            }
                        break;
                    case 0:
                        Console.WriteLine("Exiting the Zoo... Goodbye!");
                        break;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }
    }
}
