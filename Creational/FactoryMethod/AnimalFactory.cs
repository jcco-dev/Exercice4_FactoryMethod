using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Text;

namespace Exercice4_FactoryMethode.Creational.FactoryMethod
{
    internal abstract class AnimalFactory
    {
        public abstract IAnimal CreateAnimal();
    }
}
