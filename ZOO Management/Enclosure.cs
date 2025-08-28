using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_Management
{
    class Enclosure//klassen til at repræsentere et indhegning i zoologisk have
    {//Egenskaber
        public  string Name { get; set; }//Navn på indhegningen
        public int Size { get; set; } // in square meters
        public List<Animal> Animals { get; set; }//Liste af dyr i indhegningen

        public Enclosure(string name, int size)//Konstruktor med parametre
        {
            Name = name;//Initialiserer egenskaber
            Size = size;//Initialiserer egenskaber
            Animals = new List<Animal>();//Initialiserer egenskaber noget er tomme liste det kan inholde dyr 
        }//Initialiserer egenskaber noget er tomme liste det kan inholde dyr

        public void AddAnimal(Animal animal)//Metode til at tilføje et dyr til indhegningen
        {
            Animals.Add(animal);//Tilføjer dyret til listen
            Console.WriteLine($"{animal.Name} the {animal.Species} has been added to the {Name} enclosure.");//Tilføjer dyret til listen
        }

        public void RemoveAnimal(Animal animal)//Metode til at fjerne et dyr fra indhegningen
        {
            if (Animals.Remove(animal))//Fjerner dyret fra listen
            {
                //konsole besked til at bekræfte fjernelse
                Console.WriteLine($"{animal.Name} the {animal.Species} has been removed from the {Name} enclosure.");
            }
            //Hvis dyret ikke findes i listen
            else
            {
                //konsole besked til at informere om at dyret ikke findes
                Console.WriteLine($"{animal.Name} the {animal.Species} is not found in the {Name} enclosure.");
            }
        }

        //Metode til at liste alle dyr i indhegningen
        public void ListAnimals()// metode til at liste dyr
        {
            //Lister alle dyr i indhegningen
            Console.WriteLine($"Animals in the {Name} enclosure:");
            //Hvis der ingen dyr er i indhegningen
            foreach (var animal in Animals)//Går igennem alle dyr i indhegningen
            {
                //Lister dyrets navn, art og alder
                Console.WriteLine($"- {animal.Name} the {animal.Species}, Age: {animal.GetAge()} years");
            }
        }
    }
}
