using System;

namespace MyCarDiary
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Vehicle myCar = new Vehicle("Alfa Romeo", "Giulia",
                "2.0 GME 280 HP", 2018, 85000);
            
            
            List<ServiceRecord> history = new List<ServiceRecord>();

            
            history.Add(new OilChange(1, DateTime.Now.AddMonths(-2), 450m, 
                "Wymiana okresowa", "0W-30", "Fiat 9.55535-GS1", 85000));
            history.Add(new InsurancePolicy(2, DateTime.Now, 1200m, "Podstawowe OC", 
                "OC", DateTime.Now.AddYears(1)));

            bool isRunning = true;

           
            while (isRunning) 
            {
                Console.WriteLine($"\n=== MyCarDiary: {myCar.Make} {myCar.Model} ===");
                Console.WriteLine("1. Wyświetl historię serwisową swojego auta");
                Console.WriteLine("2. Dodaj wymianę oleju");
                Console.WriteLine("3. Dodaj naprawę serwisową");
                Console.WriteLine("4. Dodaj polisę ubezpieczeniową");
                Console.WriteLine("0. Wyjście");
                Console.Write("Wybierz opcję: ");

                string choice = Console.ReadLine();

                
                switch (choice) 
                {
                    case "1":
                        DisplayHistory(history);
                        break;
                    case "2":
                        AddOilChange(history);
                        break;
                    case "3":
                        AddRepairService(history);
                        break;
                    case "4":
                        AddInsurancePolicy(history);
                        break;
                    case "0":
                        isRunning = false;
                        Console.WriteLine("Zamykanie programu...");
                        break;
                    default:
                        Console.WriteLine("Nieprawidłowy wybór. Wybierz numer od 0 do 4");
                        break;
                }
            }
        }

        

        static void DisplayHistory(List<ServiceRecord> history)
        {
            Console.WriteLine("\n--- HISTORIA SERWISOWA ---");
            if (history.Count == 0)
            {
                Console.WriteLine("Brak wpisów w historii.");
                return;
            }

            foreach (var record in history)
            {
                
                Console.WriteLine(record.GetDetails()); 
            }
        }

        static void AddOilChange(List<ServiceRecord> history)
        {
            Console.WriteLine("\n--- DODAJ WYMIANĘ OLEJU ---");
            
            Console.Write("Podaj koszt (PLN): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal cost))
            {
                Console.WriteLine("Błąd: Nieprawidłowy format kwoty! Użyj odpowiedniego znaku ułamka.");
                return;
            }

            Console.Write("Podaj specyfikację oleju (np. 0W-30): ");
            string oilSpec = Console.ReadLine();

            Console.Write("Podaj aktualny przebieg: ");
            if (!int.TryParse(Console.ReadLine(), out int mileage))
            {
                Console.WriteLine("Błąd: Przebieg musi być liczbą całkowitą!");
                return;
            }

            int newId = history.Count + 1; 
            OilChange newRecord = new OilChange(newId, DateTime.Now, cost,
                "Wymiana wprowadzona ręcznie", oilSpec, "Brak/Inna", mileage);
            history.Add(newRecord);
            
            Console.WriteLine("Pomyślnie dodano nowy wpis!");
        }

        
        static void AddRepairService(List<ServiceRecord> history)
        {
            Console.WriteLine("\n--- DODAJ NAPRAWĘ SERWISOWĄ ---");

            Console.Write("Podaj koszt naprawy (PLN): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal cost))
            {
                Console.WriteLine("Błąd: Nieprawidłowy format kwoty!");
                return;
            }

            Console.Write("Podaj kategorię (np. Silnik, Zawieszenie, Hamulce): ");
            string category = Console.ReadLine();

            Console.Write("Podaj krótki opis naprawy: ");
            string description = Console.ReadLine();

            Console.Write("Podaj wymienione części (oddzielone przecinkiem, lub wciśnij Enter jeśli brak): ");
            string partsInput = Console.ReadLine();

            int newId = history.Count + 1;
            RepairService newRepair = new RepairService(newId, DateTime.Now, cost, description, category);

           
            if (!string.IsNullOrWhiteSpace(partsInput))
            {
                
                string[] parts = partsInput.Split(',');
                foreach (string part in parts)
                {
                    newRepair.ReplacedParts.Add(part.Trim());
                }
            }

            history.Add(newRepair);
            Console.WriteLine("Pomyślnie dodano nową naprawę!");
        }

        
        static void AddInsurancePolicy(List<ServiceRecord> history)
        {
            Console.WriteLine("\n--- DODAJ POLISĘ UBEZPIECZENIOWĄ ---");

            Console.Write("Podaj koszt polisy (PLN): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal cost))
            {
                Console.WriteLine("Błąd: Nieprawidłowy format kwoty!");
                return;
            }

            Console.Write("Podaj rodzaj polisy (np. OC lub AC): ");
            string type = Console.ReadLine();

            Console.Write("Podaj nazwę ubezpieczyciela: ");
            string description = Console.ReadLine();

            Console.Write("Podaj datę wygaśnięcia polisy (format RRRR-MM-DD): ");
            
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime expirationDate))
            {
                Console.WriteLine("Błąd: Nieprawidłowy format daty! Prawidłowy format to np. 2027-05-20.");
                return;
            }

            int newId = history.Count + 1;
            InsurancePolicy newPolicy = new InsurancePolicy(newId, DateTime.Now, cost, description, type, expirationDate);
            
            history.Add(newPolicy);
            Console.WriteLine("Pomyślnie dodano nową polisę!");
        }
    }
}