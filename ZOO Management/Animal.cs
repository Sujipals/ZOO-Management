using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZOO_Management
{
    public abstract class Animal//Abstrakt klasse for dyr
    {
        public string Name { get; set; }//Navn på dyret
        public string Species { get; set; }//Art af dyret
        public DateTime BirthDate { get; set; }//Fødselsdato

        public Animal(string name, string species, DateTime birthDate) //Konstruktor med parametre
        {//Initialiserer egenskaber
            Name = name;//Initialiserer egenskaber
            Species = species;//Initialiserer egenskaber
            BirthDate = birthDate;//Initialiserer egenskaber
        }

        public abstract void MakeSound();//Skal implementeres i subklasser med override

        public virtual void Eat() => Console.WriteLine($"{Name} the {Species} is eating.");//Virtuel metode, kan overskrives i subklasser med override
        public virtual void Sleep() => Console.WriteLine($"{Name} the {Species} is sleeping.");//Virtuel metode, kan overskrives i subklasser med override

        public int GetAge()//Beregner dyrets alder baseret på fødselsdato metode til at få dyrets alder
        {
            int age = DateTime.Now.Year - BirthDate.Year;//Beregner alderen
            
            if (DateTime.Now.DayOfYear < BirthDate.DayOfYear)//Hvis dyrets fødselsdag i år ikke er passeret endnu, trækker vi 1 fra alderen
                age--;//Hvis dyrets fødselsdag i år ikke er passeret endnu, trækker vi 1 fra alderen
            return age;//Returnerer alderen
        }
    }
}
