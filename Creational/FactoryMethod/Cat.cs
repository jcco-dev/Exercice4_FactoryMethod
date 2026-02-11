using System;
using System.Collections.Generic;
using System.Text;

namespace Exercice4_FactoryMethode.Creational.FactoryMethod
{
    internal class Cat : IAnimal
    {
        public void makeSound()
        {
            Console.WriteLine("Je suis un chat et je miaule...");
        }
    }
}
