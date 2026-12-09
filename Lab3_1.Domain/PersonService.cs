using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_1.Domain
{
    public class PersonService
    {
        private readonly IEntityRepository _repository;

        public PersonService(IEntityRepository repository)
        {
            _repository = repository;
        }

        public Person[] GetAll() => _repository.LoadAll();

        public void AddPerson(Person person)
        {
            Person[] current = _repository.LoadAll();
            Person[] updated = new Person[current.Length + 1];

            for (int i = 0; i < current.Length; i++)
            {
                if (current[i].GetUniqueId().Equals(person.GetUniqueId(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException($"Особа з ID {person.GetUniqueId()} вже існує.");
                updated[i] = current[i];
            }

            updated[current.Length] = person;
            _repository.SaveAll(updated);
        }

        public bool DeleteById(string id)
        {
            Person[] current = _repository.LoadAll();
            int indexToRemove = -1;

            for (int i = 0; i < current.Length; i++)
            {
                if (current[i].GetUniqueId().Equals(id, StringComparison.OrdinalIgnoreCase))
                {
                    indexToRemove = i;
                    break;
                }
            }

            if (indexToRemove == -1) return false;

            Person[] updated = new Person[current.Length - 1];
            int j = 0;
            for (int i = 0; i < current.Length; i++)
            {
                if (i == indexToRemove) continue;
                updated[j++] = current[i];
            }

            _repository.SaveAll(updated);
            return true;
        }

        public Person[] FindByLastName(string lastName)
        {
            Person[] all = _repository.LoadAll();
            int count = 0;

            for (int i = 0; i < all.Length; i++)
                if (all[i].LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase))
                    count++;

            Person[] result = new Person[count];
            int idx = 0;
            for (int i = 0; i < all.Length; i++)
                if (all[i].LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase))
                    result[idx++] = all[i];

            return result;
        }

        public Person FindById(string id)
        {
            Person[] all = _repository.LoadAll();
            for (int i = 0; i < all.Length; i++)
                if (all[i].GetUniqueId().Equals(id, StringComparison.OrdinalIgnoreCase))
                    return all[i];

            return null;
        }

        
        public Student[] GetStudentsWithIdealWeight()
        {
            Person[] all = _repository.LoadAll();
            int count = 0;

            for (int i = 0; i < all.Length; i++)
                if (all[i] is Student s && s.HasIdealWeight())
                    count++;

            Student[] result = new Student[count];
            int idx = 0;
            for (int i = 0; i < all.Length; i++)
                if (all[i] is Student s && s.HasIdealWeight())
                    result[idx++] = s;

            return result;
        }
    }
}