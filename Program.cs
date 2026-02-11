using Exercice4_FactoryMethode.Creational.FactoryMethod;

Console.WriteLine("Demo Design Pattern");

AnimalFactory factory = new CatFactory();

var animal = factory.CreateAnimal();
animal.makeSound();

factory = new DogFactory();
animal = factory.CreateAnimal();
animal.makeSound();