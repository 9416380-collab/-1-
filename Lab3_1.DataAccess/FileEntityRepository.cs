using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Lab3_1.Domain;

namespace Lab3_1.DataAccess
{
    public class FileEntityRepository : IEntityRepository
    {
        private readonly string _filePath;

        public FileEntityRepository(string filePath)
        {
            _filePath = filePath;
        }

        public void SaveAll(Person[] entities)
        {
            using (FileStream fs = new FileStream(_filePath, FileMode.Create, FileAccess.Write))
            using (StreamWriter writer = new StreamWriter(fs, Encoding.UTF8))
            {
                for (int i = 0; i < entities.Length; i++)
                {
                    WriteEntity(writer, entities[i]);
                }
            }
        }

        private void WriteEntity(StreamWriter writer, Person p)
        {
            string typeName = p.GetType().Name;
            string objectName = $"{p.FirstName}{p.LastName}";

            writer.WriteLine($"{typeName} {objectName}");
            writer.WriteLine($"{{ \"firstname\": \"{p.FirstName}\",");
            writer.WriteLine($"  \"lastname\": \"{p.LastName}\",");
            writer.WriteLine($"  \"passport\": \"{p.Passport}\",");

            if (p is Student s)
            {
                writer.WriteLine($"  \"studentId\": \"{s.StudentId}\",");
                writer.WriteLine($"  \"height\": \"{s.Height.ToString(CultureInfo.InvariantCulture)}\",");
                writer.WriteLine($"  \"weight\": \"{s.Weight.ToString(CultureInfo.InvariantCulture)}\",");
                writer.WriteLine($"  \"course\": \"{s.Course}\" }};");
            }
            else if (p is Librarian l)
            {
                writer.WriteLine($"  \"libraryId\": \"{l.LibraryId}\" }};");
            }
            else if (p is SoftwareDeveloper d)
            {
                writer.WriteLine($"  \"employeeId\": \"{d.EmployeeId}\",");
                writer.WriteLine($"  \"language\": \"{d.ProgrammingLanguage}\" }};");
            }
        }

        public Person[] LoadAll()
        {
            if (!File.Exists(_filePath))
                return new Person[0];

            string content;
            using (FileStream fs = new FileStream(_filePath, FileMode.Open, FileAccess.Read))
            using (StreamReader reader = new StreamReader(fs, Encoding.UTF8))
            {
                content = reader.ReadToEnd();
            }

            if (string.IsNullOrWhiteSpace(content))
                return new Person[0];

            
            string[] blocks = content.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
            Person[] temp = new Person[blocks.Length];
            int count = 0;

            for (int i = 0; i < blocks.Length; i++)
            {
                Person parsed = ParseBlock(blocks[i].Trim());
                if (parsed != null)
                {
                    temp[count++] = parsed;
                }
            }

            Person[] result = new Person[count];
            for (int i = 0; i < count; i++)
                result[i] = temp[i];

            return result;
        }

        private Person ParseBlock(string block)
        {
            if (string.IsNullOrWhiteSpace(block)) return null;

            int braceStart = block.IndexOf('{');
            int braceEnd = block.LastIndexOf('}');
            if (braceStart == -1 || braceEnd == -1) return null;

            string header = block.Substring(0, braceStart).Trim();
            string typeName = header.Split(new[] { ' ', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries)[0];

            string body = block.Substring(braceStart + 1, braceEnd - braceStart - 1);
            string[] pairs = body.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);

            string firstName = "", lastName = "", passport = "";
            string studentId = "", libraryId = "", employeeId = "", language = "C#";
            double height = 0, weight = 0;
            int course = 1;

            for (int i = 0; i < pairs.Length; i++)
            {
                int colonIdx = pairs[i].IndexOf(':');
                if (colonIdx == -1) continue;

                string key = pairs[i].Substring(0, colonIdx).Trim().Trim('"');
                string val = pairs[i].Substring(colonIdx + 1).Trim().Trim('"');

                switch (key)
                {
                    case "firstname": firstName = val; break;
                    case "lastname": lastName = val; break;
                    case "passport": passport = val; break;
                    case "studentId": studentId = val; break;
                    case "height": double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out height); break;
                    case "weight": double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out weight); break;
                    case "course": int.TryParse(val, out course); break;
                    case "libraryId": libraryId = val; break;
                    case "employeeId": employeeId = val; break;
                    case "language": language = val; break;
                }
            }

            switch (typeName)
            {
                case nameof(Student):
                    return new Student(firstName, lastName, passport, studentId, height, weight, course);
                case nameof(Librarian):
                    return new Librarian(firstName, lastName, passport, libraryId);
                case nameof(SoftwareDeveloper):
                    return new SoftwareDeveloper(firstName, lastName, passport, employeeId, language);
                default:
                    return null;
            }
        }
    }
}