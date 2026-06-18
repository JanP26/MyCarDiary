# MyCarDiary - aplikacja konsolowa do ewidencji serwisowej własnego auta

## Opis aplikacji
MyCarDiary to aplikacja konsolowa napisaną w języku C# przy użyciu JetBrains Rider.  Program rozwiązuje problem użytkowy, mianowicie pełni funkcję cyfrowego dziennika serwisowego dla własnego pojazdu, pozwala na uporządkowanie historii eksploatacji samochodu, ułatwiając śledzenie kosztów napraw, pilnowanie interwałów wymiany oleju oraz kontrolowanie terminów ważności polis ubezpieczeniowych w jednym, czytelnym miejscu. Aplikacji została zaprojektowana z myślą o późniejszą rozbudowę o interfejs graficzny, bazę danych(np. JSON) lub załączanie np. plików PDF faktur.

## Lista funkcji
* **Podgląd historii serwisowej:** Chronologiczne wyświetlanie (każda operacja ma nadany ID) wszystkich zdarzeń powiązanych z samochodem 

* **Rejestr wymian oleju:** Zapisywanie informacji o kosztach, aktualnym przebiegu oraz specyfikacji lepkościowej

* **Katalogowanie napraw:** Dodawanie wizyt w warsztacie z podziałem na kategorie (np. Silnik, Zawieszenie) wraz z możliwością wprowadzenia szczegółowej listy wymienionych części.

* **Zarządzanie ubezpieczeniami:** Ewidencja polis ubezpieczeniowych (OC/AC) pozwalająca na śledzenie daty ich wygaśnięcia.

* **Walidacja danych wejściowych:** Program na bieżąco weryfikuje wprowadzane dane przy użyciu 'TryParse' (np. poprawne formaty kwot, liczb całkowitych dla przebiegu czy dat), zabezpieczając aplikację przed zamknięciem z powodu wprowadzenia błędnego formatu danych


## Struktura klas
* 'ServiceRecord.cs'  - bazowa klasa abstrakcyjna, z której dziedziczą poszczególne typy wpisów (`OilChange`, `RepairService`, `InsurancePolicy`).

* `OilChange`, `RepairService`, `InsurancePolicy` - klasy pochodne( dziedziczące) z klasy 'ServiceRecord'

* 'Program.cs' - obsługuje wejścia/wyjścia w konsoli oraz walidację danych.

## Użyte elementy OOP
* Wdrożono sensowny podział odpowiedzialności - kod nie jest przetrzymywany w całości w pliku `Program.cs`

* Zastosowano **klasę abstrakcyjną** (`ServiceRecord`), z której **dziedziczą** poszczególne typy wpisów (`OilChange`, `RepairService`, `InsurancePolicy`).

* Wykorzystano **polimorfizm** – obiekty same decydują o swoim sposobie wyświetlania poprzez nadpisanie metody `GetDetails()`, a program zarządza nimi wszystkimi na jednej, wspólnej liście `List<ServiceRecord>`.




## Instrukcja uruchomienia
1. Sklonuj repozytorium na swój dysk lokalny.
2. Otwórz program **JetBrains Rider** lub **Visual Studio** lub **Visual Studio Code**
3. Wybierz kolejno Open => Open Folder => znajdź na dysku i otwórz folder z repozytorium MyCarDiary
4. Uruchom aplikację(konsolę) za pomocą przycisku **Run** w IDE
5. Program ma już wprowadzone dane auta, za pomocą wyboru cyfr od 0 do 4 można wybierać z menu konsoli poszczególne 
Opcje typu dodanie wymiany oleju lub wyświetlenie historii wpisów.




## Jan Piróg
Nr albumu 16565