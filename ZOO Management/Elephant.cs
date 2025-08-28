using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_Management
{
    public class Elephant: Animal//Subklasse af Animal
    {//Arv fra Animal klassen

        public Elephant(string name, DateTime birthDate) //Konstruktor med parametre
            : base(name, "Elephant", birthDate) { }//Kalder base konstruktøren med art som "Elephant"

        public override void MakeSound() => Console.WriteLine($"{Name} trumpets: Pawoo!");//Overskriver den abstrakte metode fra Animal klassen

        public void SprayWater() => Console.WriteLine($"{Name} is spraying water with its trunk.");//Specifik metode for elefanter
    }//Subklasse af Animal
}//Namespace afslutning
