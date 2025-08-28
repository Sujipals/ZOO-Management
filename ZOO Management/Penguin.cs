using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_Management
{
    public class Penguin: Animal//Arv fra Animal klassen
    {
        //Subklasse af Animal
        public Penguin(string name, DateTime birthDate) //Konstruktor med parametre
            : base(name, "Penguin", birthDate) { }//Kalder base konstruktøren med art som "Penguin"
        public override void MakeSound() => Console.WriteLine($"{Name} squawks: Squawk!");//Overskriver den abstrakte metode fra Animal klassen

        public void Swim() => Console.WriteLine($"{Name} is swimming.");//Specifik metode for pingviner
    }//Subklasse af Animal
}//Namespace afslutning
