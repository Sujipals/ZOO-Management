using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Xml;


namespace ZOO_Management
{    
    internal class Program// klassen til programmet
    {
        //Hovedmetode - entry point for programmet
        static void Main(string[] args)
        {
            //Opret dyr bruger konstruktører
            Lion simba = new Lion("Simba", new DateTime(2015, 5, 1));//Opret løve
            Elephant dumbo = new Elephant("Dumbo", new DateTime(2010, 3, 14));//Opret elefant
            Giraffe melman = new Giraffe("Melman", new DateTime(2012, 11, 5));//Opret giraf
            Penguin skipper = new Penguin("Skipper", new DateTime(2018, 7, 2));//Opret pingvin

            //Opret bur og tilføj dyr
            Enclosure savanne = new Enclosure("Savanne", 500);//Opret savanne indhegning
            savanne.AddAnimal(simba);
            savanne.AddAnimal(melman);//Tilføj dyr til savanne indhegning
            savanne.AddAnimal(dumbo);
            //Tilføj dyr til savanne indhegning
            Enclosure isHus = new Enclosure("Ishus", 200);//Opret ishus indhegning
            isHus.AddAnimal(skipper);//Tilføj pingvin til ishus indhegning

            //Opret zoo
            Zoo zoo = new Zoo("-Copenhagen Zoo-");//Opret zoo med navn
            zoo.AddEnclosure(savanne);//Tilføj savanne indhegning til zoo
            zoo.AddEnclosure(isHus);//Tilføj ishus indhegning til zoo

            //Opret dyrepasser og tildel indhegning
            //metode til at rengøre indhegningen
            Zookeeper bob = new Zookeeper("Bob", 35, savanne);

            //Opret besøgende og tildel alder
            //metode til at besøge indhegning
            Visitor alice = new Visitor("Alice", 28);

            int choice = -1;//Variabel til at gemme brugerens valg
            while (choice != 0)//Loop indtil brugeren vælger at afslutte
            {
                //Vis menu til brugeren og få deres valg 
                Console.WriteLine("\n~~~~~~~~~~~~~~~~~~~~~~~~~~");//tilføj visuel adskillelse
                Console.WriteLine("   === Copenhagen Zoo ===");//Titel
                Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~");//tilføj visuel adskillelse
                Console.WriteLine("1. List all animals");//List alle dyr i zoo
                Console.WriteLine("2. Feed animals (Bob)");//Fodre dyr med Bob
                Console.WriteLine("3. Clean enclosure (Bob)");//Rengør indhegning med Bob
                Console.WriteLine("4. Visitor (Alice) visits Zoo");//Besøgende Alice besøger zoo
                Console.WriteLine("5. Visitor (Alice) visits Enclosure");//Besøgende Alice besøger indhegning
                Console.WriteLine("6. Make animals sound");//Få dyr til at lave lyd 
                Console.WriteLine("7. Daily routine (feed + clean + sounds)");//Daglig rutine (fodre + rengør + lyde)
                Console.WriteLine("8. Save zoo to file (zoo.json)");//Gem zoo til fil som zoo.json for at kunne indlæse den igen
                Console.WriteLine("9. Load zoo from file (zoo.json)");//Indlæs zoo fra fil som zoo.json format
                Console.WriteLine("0. Exit");//Afslut program
                Console.Write("Enter your choice: ");//Prompt bruger for valg

                //Prøv at parse brugerens input til et heltal
                if (!int.TryParse(Console.ReadLine(), out choice))//Hvis parsing fejler, vis fejlmeddelelse og fortsæt loop
                {
                    // meddelelse til bruger om ugyldigt input 
                    Console.WriteLine("Invalid input. Please enter a number.");//Fejlmeddelelse til bruger
                    continue;//Fortsæt til næste iteration af loop
                }

                //Ryd konsollen for at gøre det mere læsbart for brugeren
                Console.Clear();

                //Håndter brugerens valg med switch statement 
                switch (choice)//Switch statement til at håndtere brugerens valg
                {
                    //Kald relevante metoder baseret på brugerens valg
                    case 1://List alle dyr i zoo
                        zoo.ListAllAnimals();//Kald ListAllAnimals metode på zoo objektet
                        break;//Afslut case
                    case 2://Fodre dyr med Bob
                        bob.FeedAnimals();//Kald FeedAnimals metode på bob objektet
                        break;
                    case 3://Rengør indhegning med Bob
                        bob.CleanEnclosure();//Kald CleanEnclosure metode på bob objektet
                        break;
                    case 4://Besøgende Alice besøger zoo
                        alice.VisitZoo(zoo);//Kald VisitZoo metode på alice objektet
                        break;
                    case 5://Besøgende Alice besøger indhegning
                        alice.VisitorEnclosure(isHus);//Kald VisitorEnclosure metode på alice objektet med isHus indhegning som parameter
                        break;
                    case 6://Få dyr til at lave lyd
                        foreach (var enc in zoo.Enclosures)//Loop igennem alle indhegninger i zoo 
                            foreach (var animal in enc.Animals)//Loop igennem alle dyr i indhegningen 
                                animal.MakeSound();//Kald MakeSound metode på hvert dyr 
                        break;
                    case 7://Daglig rutine (fodre + rengør + lyde)
                        Console.WriteLine($"---Daily Routine started at  {DateTime.Now:HH:mm:ss} ---\n");
                        Console.WriteLine($"[{DateTime.Now:HH.mm:ss}] Bob starts feeding animals...");
                        bob.FeedAnimals();//Kald FeedAnimals metode på bob objektet 
                        Thread.Sleep(2000);//vent 2 sekunder

                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Bob starts cleaning enclosure...");
                        bob.CleanEnclosure();//Kald CleanEnclosure metode på bob objektet
                        Thread.Sleep(2000); // venter 2 sekunder
                        
                        Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] Animals start making sounds...");
                        foreach (var enc in zoo.Enclosures)//Loop igennem alle indhegninger i zoo
                        {
                            foreach (var animal in enc.Animals)//Loop igennem alle dyr i indhegningen
                            {
                                Thread.Sleep(1500);// venter 1,5 sekunder mellem dyrene
                                Console.Write($"[{DateTime.Now:HH:mm:ss}] ");
                                animal.MakeSound();//Kald MakeSound metode på hvert dyr
                            }
                        }
                        Console.WriteLine($"\n--- Daily Routine finished at {DateTime.Now:HH:mm:ss} ---");
                        break;
                    case 8://Gem zoo til fil som zoo.json for at kunne indlæse den igen
                        zoo.SaveToFile("zoo.json");//Kald SaveToFile metode på zoo objektet med filnavn som parameter
                        break;
                    case 9://Indlæs zoo fra fil som zoo.json format
                        Zoo loadedZoo = Zoo.LoadFromFile("zoo.json");//Kald LoadFromFile metode på Zoo klassen med filnavn som parameter
                        if (loadedZoo != null)//Hvis indlæsning lykkedes, opdater zoo objektet og vis succesmeddelelse
                        {//Hvis indlæsning lykkedes, opdater zoo objektet og vis succesmeddelelse
                            zoo = loadedZoo;//Opdater zoo objektet med indlæst zoo
                            Console.WriteLine("Zoo loaded successfully from file.");//Vis succesmeddelelse til bruger
                            Console.WriteLine($"Welcome back to {zoo.Name}!");//Vis velkomstmeddelelse med zoo navn til bruger
                            Console.WriteLine("\nCurrent Enclosures and Animals:");//Vis overskrift for nuværende indhegninger og dyr
                            zoo.ListAllAnimals();//Kald ListAllAnimals metode på zoo objektet

                            //List enclosure and animals to verify
                            foreach (var enclosure in zoo.Enclosures)//Loop igennem alle indhegninger i zoo
                            {//Loop igennem alle indhegninger i zoo
                                Console.WriteLine($"\nEnclosure: {enclosure.Name} ({enclosure.Size} m²)");//Vis indhegning navn og størrelse
                                enclosure.ListAnimals();//Kald ListAnimals metode på indhegning objektet
                                if (enclosure.Animals.Count == 0)//Hvis der ingen dyr er i indhegningen, vis meddelelse
                                {
                                    //Hvis der ingen dyr er i indhegningen, vis meddelelse til bruger
                                    Console.WriteLine("No animals in this enclosure.");//Vis meddelelse til bruger
                                }
                                //Hvis der er dyr i indhegningen, list dem
                                else
                                {
                                    //Hvis der er dyr i indhegningen, list dem til bruger
                                    foreach (var animal in enclosure.Animals)//Loop igennem alle dyr i indhegningen
                                    {
                                        //Loop igennem alle dyr i indhegningen og vis deres detaljer
                                        Console.WriteLine($"- {animal.Name} the {animal.Species}, Age: {animal.GetAge()} years");
                                    }
                                }
                            }
                            //Tip til bruger om at kunne se menu igen
                            Console.WriteLine("\n---Tip: YOu can choose '1.List all animals' anything to see this again ");
                        }
                        //Hvis indlæsning fejlede, vis fejlmeddelelse
                        else
                        {
                            //Hvis indlæsning fejlede, vis fejlmeddelelse til bruger
                            Console.WriteLine("Failed to load zoo from file.");//Vis fejlmeddelelse til bruger
                        }
                        break;
                    case 0://Afslut program
                        //Vis afskedsmeddelelse til bruger
                        Console.WriteLine("Exiting the Zoo... Goodbye!");
                        break;
                    default://Hvis brugerens valg ikke er gyldigt, vis fejlmeddelelse
                        Console.WriteLine("Invalid choice. Please try again.");//Vis fejlmeddelelse til bruger
                        break;//Afslut case
                }
            }
        }
    }
}
