using System;
using System.Collections.Generic;
using System.Text;

namespace Lab3_1.Domain
{
    public interface IStudyable
    {
        string Study();
    }

    public interface IBicycleRider
    {
        string RideBicycle();
    }

    public interface IWorkable
    {
        string Work();
    }

    public interface IEntityRepository
    {
        void SaveAll(Person[] entities);
        Person[] LoadAll();
    }
}