using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_Management
{
    class Zookeeper//klasse til dyrepasser
    {//Egenskaber
        public string Name { get; set; }//Navn på dyrepasseren
        public int Age { get; set; }//Alder på dyrepasseren
        public Enclosure AssignedEnclosure { get; set; }//Indhegning tildelt dyrepasseren
        
        public Zookeeper(string name, int age, Enclosure assignedEnclosure)//Konstruktor med parametre
        {//Initialiserer egenskaber
            Name = name;//Initialiserer egenskaber
            Age = age;//Initialiserer egenskaber
            AssignedEnclosure = assignedEnclosure;//Initialiserer egenskaber
        }
        //Metoder til at dyrepasseren kan udføre
        public void FeedAnimals()//metode til at fodre dyr
        {
            //Fodrer alle dyr i den tildelte indhegning
            Console.WriteLine($"{Name} - The Zoo Keeper is feeding animals in the {AssignedEnclosure.Name} enclosure.");
            foreach (var animal in AssignedEnclosure.Animals)//Går igennem alle dyr i den tildelte indhegning
            {
                animal.Eat();//Kalder Eat metoden på hvert dyr
            }
        }//Kalder Eat metoden på hvert dyr

        //Metode til at rengøre indhegningen
        public void CleanEnclosure()
        {
            //Rengør den tildelte indhegning
            Console.WriteLine($"{Name} - The Zoo Keeper is cleaning the {AssignedEnclosure.Name} enclosure.");
        }//Rengør den tildelte indhegning
    }
}
