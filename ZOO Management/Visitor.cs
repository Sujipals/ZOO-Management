using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_Management
{
    class Visitor//Gæst klasse til at repræsentere en besøgende i zooen
    {
        //Egenskaber
        public string Name { get; set; }//Navn på gæsten
        public int Age { get; set; }//Alder på gæsten

        public Visitor(string name, int age)//Konstruktor med parametre
        {
            //Initialiserer egenskaber
            Name = name;
            Age = age;
        }
        //Metode til at besøge hele zooen
        public void VisitZoo(Zoo zoo)//Metode til at besøge hele zooen
        {
            //Besøger hele zooen og lister alle dyr
            Console.WriteLine(",,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,,");
            //Viser en linje for at adskille besøg
            Console.WriteLine($"{Name} is visiting the {zoo.Name} Zoo.\n");
            //Viser en besked om at gæsten besøger zooen
            zoo.ListAllAnimals();//Lister alle dyr i zooen
        }

        //Metode til at besøge en specifik indhegning
        public void VisitorEnclosure(Enclosure enclosure)
        {
            //Besøger en specifik indhegning og lister dyr i den
            Console.WriteLine();//Tom linje for bedre læsbarhed
            Console.WriteLine($"{Name} is visiting the {enclosure.Name} enclosure.\n");//Viser en besked om at gæsten besøger indhegningen
            
            enclosure.ListAnimals();//Lister alle dyr i den specifikke indhegning
        }
    }
}
