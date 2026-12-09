using System;
using System.Collections.Generic;
using System.Text;
using System.Globalization;
using Lab3_1.Domain;

namespace Lab3_1.ConsoleApp
{
    public class ConsoleMenu
    {
        private readonly PersonService _service;

        public ConsoleMenu(PersonService service)
        {
            _service = service;
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n================ МЕНЮ ================");
                Console.WriteLine("1. Показати всі записи з файлу");
                Console.WriteLine("2. Додати нову особу");
                Console.WriteLine("3. Видалити особу за унікальним ID");
                Console.WriteLine("4. Пошук за прізвищем");
                Console.WriteLine("5. Пошук за унікальним ID");
                Console.WriteLine("6. [Варіант] Студенти з ідеальною вагою (Ріст - 110 = Вага)");
                Console.WriteLine("7. Демонстрація дій сутностей (Study, Work, RideBicycle)");
                Console.WriteLine("0. Вихід");
                Console.Write("Оберіть дію: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1": ShowAll(); break;
                        case "2": AddNewPerson(); break;
                        case "3": DeletePerson(); break;
                        case "4": SearchByLastName(); break;
                        case "5": SearchById(); break;
                        case "6": ShowIdealWeightStudents(); break;
                        case "7": DemonstrateBehaviors(); break;
                        case "0": return;
                        default: Console.WriteLine("Невірний вибір."); break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
            }
        }

        private void ShowAll()
        {
            Person[] all = _service.GetAll();
            if (all.Length == 0)
            {
                Console.WriteLine("База даних порожня.");
                return;
            }

            for (int i = 0; i < all.Length; i++)
                PrintPersonElementByElement(all[i]);
        }

        private void PrintPersonElementByElement(Person p)
        {
            Console.WriteLine("--------------------------------------");
            Console.WriteLine($"Тип: {p.GetType().Name}");
            Console.WriteLine($"Ім'я: {p.FirstName}");
            Console.WriteLine($"Прізвище: {p.LastName}");
            Console.WriteLine($"Паспорт: {p.Passport}");

            if (p is Student s)
            {
                Console.WriteLine($"Студентський квиток: {s.StudentId}");
                Console.WriteLine($"Курс: {s.Course}");
                Console.WriteLine($"Ріст: {s.Height} см");
                Console.WriteLine($"Вага: {s.Weight} кг");
            }
            else if (p is Librarian l)
            {
                Console.WriteLine($"ID бібліотекаря: {l.LibraryId}");
            }
            else if (p is SoftwareDeveloper d)
            {
                Console.WriteLine($"ID розробника: {d.EmployeeId}");
                Console.WriteLine($"Мова програмування: {d.ProgrammingLanguage}");
            }
        }

        private void AddNewPerson()
        {
            Console.WriteLine("Оберіть тип: 1 - Student, 2 - Librarian, 3 - SoftwareDeveloper");
            string typeChoice = Console.ReadLine();

            string firstName = ReadValidated("Ім'я (напр. Іван): ", Validator.IsValidName);
            string lastName = ReadValidated("Прізвище (напр. Петренко): ", Validator.IsValidName);
            string passport = ReadValidated("Паспорт (напр. КВ123456 або 123456789): ", Validator.IsValidPassport);

            if (typeChoice == "1")
            {
                string studentId = ReadValidated("Студентський квиток (напр. KB123456): ", Validator.IsValidStudentId);
                double height = ReadDouble("Ріст (см): ", Validator.IsValidHeight);
                double weight = ReadDouble("Вага (кг): ", Validator.IsValidWeight);
                Console.Write("Курс (1-6, Enter для 1): ");
                string courseInput = Console.ReadLine();
                int course = int.TryParse(courseInput, out int c) && c >= 1 && c <= 6 ? c : 1;

                _service.AddPerson(new Student(firstName, lastName, passport, studentId, height, weight, course));
            }
            else if (typeChoice == "2")
            {
                string libId = ReadValidated("ID бібліотекаря (напр. LIB-001): ", Validator.IsValidStaffId);
                _service.AddPerson(new Librarian(firstName, lastName, passport, libId));
            }
            else if (typeChoice == "3")
            {
                string devId = ReadValidated("ID розробника (напр. DEV-101): ", Validator.IsValidStaffId);
                Console.Write("Мова програмування (Enter для C#): ");
                string lang = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(lang)) lang = "C#";

                _service.AddPerson(new SoftwareDeveloper(firstName, lastName, passport, devId, lang));
            }
            else
            {
                Console.WriteLine("Невідомий тип сутності.");
                return;
            }

            Console.WriteLine("Запис успішно збережено у файл.");
        }

        private void DeletePerson()
        {
            Console.Write("Введіть унікальний ID для видалення: ");
            string id = Console.ReadLine();
            bool removed = _service.DeleteById(id);
            Console.WriteLine(removed ? "Запис видалено." : "Особу з таким ID не знайдено.");
        }

        private void SearchByLastName()
        {
            Console.Write("Введіть прізвище: ");
            string lastName = Console.ReadLine();
            Person[] found = _service.FindByLastName(lastName);

            if (found.Length == 0)
            {
                Console.WriteLine("Нікого не знайдено.");
                return;
            }

            for (int i = 0; i < found.Length; i++)
                PrintPersonElementByElement(found[i]);
        }

        private void SearchById()
        {
            Console.Write("Введіть унікальний ID: ");
            string id = Console.ReadLine();
            Person found = _service.FindById(id);

            if (found == null)
                Console.WriteLine("Особу не знайдено.");
            else
                PrintPersonElementByElement(found);
        }

        private void ShowIdealWeightStudents()
        {
            Student[] idealStudents = _service.GetStudentsWithIdealWeight();
            Console.WriteLine($"Кількість студентів з ідеальною вагою (Ріст - 110 = Вага): {idealStudents.Length}");

            for (int i = 0; i < idealStudents.Length; i++)
                PrintPersonElementByElement(idealStudents[i]);
        }

        private void DemonstrateBehaviors()
        {
            Person[] all = _service.GetAll();
            for (int i = 0; i < all.Length; i++)
            {
                Console.WriteLine($"--- {all[i].FirstName} {all[i].LastName} ---");
                Console.WriteLine("  " + all[i].Study());

                if (all[i] is IWorkable worker)
                    Console.WriteLine("  " + worker.Work());

                if (all[i] is IBicycleRider rider)
                    Console.WriteLine("  " + rider.RideBicycle());
            }
        }

        private string ReadValidated(string prompt, Func<string, bool> validator)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (validator(input)) return input;
                Console.WriteLine("Некоректний формат! Спробуйте ще раз.");
            }
        }

        private double ReadDouble(string prompt, Func<double, bool> validator)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine()?.Replace(',', '.');
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double val) && validator(val))
                    return val;
                Console.WriteLine("Некоректне числове значення! Спробуйте ще раз.");
            }
        }
    }
}