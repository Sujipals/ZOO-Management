using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_Management
{
   public class Giraffe : Animal//Arv fra Animal klassen
    {//Subklasse af Animal
        public Giraffe(string name, DateTime birthDate) //Konstruktor med parametre
            : base(name, "Giraffe", birthDate) { }//    Kalder base konstruktøren med art som "Giraffe"
        public override void MakeSound() => Console.WriteLine($"{Name} hums: Mmmmmm!");//Overskriver den abstrakte metode fra Animal klassen

        public void ReachLeaves() => Console.WriteLine($"{Name} is reaching high leaves with its long neck.");//Specifik metode for giraffer

    }//Subklasse af Animal
}//Namespace afslutning
