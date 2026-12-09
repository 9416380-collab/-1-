using System;
using System.IO;
using System.Text;
using Lab3_1.DataAccess;
using Lab3_1.Domain;

namespace Lab3_1.ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            string dbFilePath = "database.txt";

            IEntityRepository repository = new FileEntityRepository(dbFilePath);
            PersonService service = new PersonService(repository);

            if (!File.Exists(dbFilePath))
            {
                Person[] seedData = new Person[]
                {
                    new Student("Василь", "Пупкін", "КВ123456", "KB100001", 180, 70, 2),   
                    new Student("Олена", "Коваленко", "КВ654321", "KB100002", 168, 58, 3), 
                    new Student("Максим", "Сидоренко", "АА112233", "KB100003", 175, 80, 1), 
                    new Librarian("Марія", "Іваненко", "ВВ445566", "LIB-001"),
                    new SoftwareDeveloper("Олександр", "Ткаченко", "СМ778899", "DEV-101", "C#"),
                    new SoftwareDeveloper("Дмитро", "Бондаренко", "123456789", "DEV-102", "Python")
                };
                repository.SaveAll(seedData);
            }

            ConsoleMenu menu = new ConsoleMenu(service);
            menu.Run();
        }
    }
}