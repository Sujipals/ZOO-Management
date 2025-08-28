using System;
using System.Collections.Generic;
using System.IO;//tilføjet for fil håndtering
using Newtonsoft.Json;//tilføjet for JSON serialization
using Newtonsoft.Json.Serialization;//tilføjet for JSON serialization settings


namespace ZOO_Management
{
    class Zoo//Zoo klasse til at administrere hele zooen
    {
        public string Name { get; set; }//Navn på zooen
        public List<Enclosure> Enclosures { get; set; }//Liste af indhegninger i zooen

        //Konstruktor med parametre
        public Zoo(string name)//Konstruktor med parametre til at initialisere egenskaber
        {
            //Initialiserer egenskaber
            Name = name;
            Enclosures = new List<Enclosure>();//Initialiserer egenskaber noget er tomme liste det kan inholde indhegninger
        }
        //Metode til at tilføje en indhegning til zooen

        public void AddEnclosure(Enclosure enclosure)
        {
            //Tilføjer indhegningen til listen
            Enclosures.Add(enclosure);//Tilføjer indhegningen til listen
            Console.WriteLine($"{enclosure.Name} enclosure has been added to {Name} Zoo.");//Tilføjer indhegningen til listen
        }//Tilføjer indhegningen til listen
        public void ListAllAnimals()//metode til at liste alle dyr i zooen
        {//Lister alle dyr i zooen
            Console.WriteLine($"Listing all animals in {Name} Zoo:");//Listing all animals in {Name} Zoo:
            foreach (var enclosure in Enclosures)//Går igennem alle indhegninger i zooen
            {
                enclosure.ListAnimals();//Kalder ListAnimals metoden på hver indhegning
            }            
        }
        //Metode til at gemme zoo data til en fil
        public void SaveToFile(string filename)//metode til at gemme zoo data til en fil
        {//Bruger JSON serialization til at gemme data
            var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };//Indstiller JSON serialization settings
            string json = JsonConvert.SerializeObject(this, Formatting.Indented, settings);//Gemmer zoo objektet som JSON string
            File.WriteAllText(filename, json);//Skriver JSON stringen til en fil
            Console.WriteLine($"Zoo data saved to {filename}");//Besked til at bekræfte at data er gemt
        }

        public static Zoo LoadFromFile(string filename)//metode til at indlæse zoo data fra en fil
        {
            //Bruger JSON deserialization til at indlæse data
            if (!File.Exists(filename))//Tjekker om filen findes
            {
                //Hvis filen ikke findes, returneres null
                Console.WriteLine($"File {filename} does not exist.");//Besked om at filen ikke findes
                return null;//Hvis filen ikke findes, returneres null
            }
            //Hvis filen findes, læses indholdet
            var settings = new JsonSerializerSettings { TypeNameHandling = TypeNameHandling.All };//Indstiller JSON deserialization settings
            string json = File.ReadAllText(filename);//Læser indholdet af filen
            Zoo zoo = JsonConvert.DeserializeObject<Zoo>(json, settings);//Deserialiserer JSON stringen til et Zoo objekt
            Console.WriteLine($"Zoo data loaded from {filename}");//Besked til at bekræfte at data er indlæst
            return zoo;//Returnerer det indlæste Zoo objekt
        }
    }
}
