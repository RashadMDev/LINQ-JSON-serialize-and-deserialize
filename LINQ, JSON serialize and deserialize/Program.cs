namespace LINQ__JSON_serialize_and_deserialize;

using System.Formats.Asn1;
using System.Text.Json;
using Newtonsoft.Json;

class Program
{
    static void Main(string[] args)
    {

        string path = @"/Users/rashad/Desktop/LINQ, JSON serialize and deserialize/LINQ, JSON serialize and deserialize/People.json";
        List<Person> people = new List<Person>();

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            if (!string.IsNullOrWhiteSpace(json))
            {
                people = JsonConvert.DeserializeObject<List<Person>>(json) ?? new List<Person>();
                System.Console.WriteLine($"📂 Fayldan {people.Count} istifadəçi oxundu.");
                // foreach (var item in people)
                // {
                //     System.Console.WriteLine($"Ad: {item.Name}, Yaş: {item.Age}");
                // }
                Console.WriteLine("📂 Mövcud istifadəçilər fayldan oxundu.");
            }
            else
            {
                System.Console.WriteLine("📂 Fayl boşdur, yeni məlumatlar əlavə ediləcək.");
            }
        }
        else
        {
            System.Console.WriteLine("📂 Fayl mövcud deyil, yeni fayl yaradılacaq.");
        }

        Person newPerson = new Person
        {
            Name = "Aysel",
            Age = 28
        };
        Person newPerson2 = new Person
        {
            Name = "Kamran",
            Age = 32
        };
        Person newPerson3 = new Person
        {
            Name = "Elvin",
            Age = 24
        };
        Person newPerson4 = new Person
        {
            Name = "Leyla",
            Age = 29
        };
        Person newPerson5 = new Person
        {
            Name = "Murad",
            Age = 31
        };
        Person newPerson6 = new Person
        {
            Name = "Rashad",
            Age = 31
        };

        people.AddRange(newPerson, newPerson2, newPerson3, newPerson4, newPerson5, newPerson6);

        string updatedJson = JsonConvert.SerializeObject(people, Formatting.Indented);
        // File.WriteAllText(path, updatedJson);

        // using (StreamWriter writer = new StreamWriter(path))
        // {
        //     writer.Write(updatedJson);
        // }

        using (StreamWriter writer = new StreamWriter(path))
        {
            writer.Write(updatedJson);
        }


        Console.WriteLine("📂 İstifadəçilər fayla yazıldı.");

        #region JSON intro
        // string json = "{ \"Name\":\"Rashad\",\"Age\":26}";
        // System.Console.WriteLine(json);
        // Person person = new Person
        // {
        //     Name = "Nihad",
        //     Age = 26
        // };
        // person = JsonSerializer.Deserialize<Person>(json);
        // System.Console.WriteLine(person.Name);
        // System.Console.WriteLine(person.Age);
        // System.Console.WriteLine($"{person.Name}{person.Age}");
        // System.Console.WriteLine(person.Name);
        // System.Console.WriteLine(person.Age);
        // string json = JsonSerializer.Serialize(person);

        // System.Console.WriteLine(json);




        //



        // Person person = new Person
        // {
        //     Name = "Rashad",
        //     Age = 26
        // };

        // string json = JsonConvert.SerializeObject(person, Formatting.Indented);
        // System.Console.WriteLine(json);
        #endregion

        #region LINQ examples
        // List<int> numbers = new List<int> { 10, 1, 9, 20, 87, 45, 38, 49, 100, 56 };

        // var oddNumbers = from num in numbers
        //                  where num % 2 == 1
        //                  orderby num
        //                  select num;
        // var result = numbers
        //     .Where(n => n % 2 == 1)
        //     .OrderBy(n => n)
        //     .Select(n => n);

        // foreach (var item in result)
        // {
        //     Console.WriteLine(item);
        // }

        // List<int> nums = new() { 4, 9, 2, 18, 7, 11 };

        // int min = nums.Min();
        // int max = nums.Max();

        // Console.WriteLine($"Min: {min}, Max: {max}");


        // List<int> nums = new() { 10, 20, 30, 40 };

        // double avg = nums.Average();
        // Console.WriteLine($"Orta: {avg}");





        // Console.WriteLine("Odd Numbers:");
        // foreach (var number in oddNumbers)
        // {
        //     Console.WriteLine(number);
        // }

        //         var people = new[]
        // {
        //     new { Name = "Ali", Age = 20 },
        //     new { Name = "Rashad", Age = 25 },
        //     new { Name = "Leyla", Age = 20 },
        //     new { Name = "Leyla", Age = 30 },
        //     new { Name = "Leyla", Age = 25 },
        //     new { Name = "Leyla", Age = 1 },
        // };

        //         var grouped = from p in people
        //                       group p by p.Age into ageGroup
        //                       select new { Age = ageGroup.Key, People = ageGroup };

        //         foreach (var g in grouped)
        //         {
        //             Console.WriteLine($"Yaş: {g.Age}");
        //             foreach (var person in g.People)
        //             {
        //                 Console.WriteLine($"  {person.Name}");
        //             }
        //         }
        #endregion
    }
}
