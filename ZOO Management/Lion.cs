using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_Management
{
    public class Lion : Animal//Subklasse af Animal
    {//Arv fra Animal klassen
        public Lion(string name, DateTime birthDate) //Konstruktor med parametre
            : base(name, "Lion", birthDate) { }//Kalder base konstruktøren med art som "Lion"
        public override void MakeSound() => Console.WriteLine($"{Name} roars: Roarrr!");//Overskriver den abstrakte metode fra Animal klassen
        //Specifik metode for løver
        public void Hunt() => Console.WriteLine($"{Name} is hunting.");//Specifik metode for løver

    }//Subklasse af Animal
}//Namespace afslutning
