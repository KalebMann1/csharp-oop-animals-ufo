using System;

namespace FirstCSOop
{
    // ===== Part 1: Animal Inheritance =====

    class Animal
    {
        public void Move()
        {
            Console.WriteLine("The animal moves.");
        }

        public void Sleep()
        {
            Console.WriteLine("The animal sleeps.");
        }

        public void Eat()
        {
            Console.WriteLine("The animal eats.");
        }
    }

    class Dog : Animal
    {
        public void Sing()
        {
            Console.WriteLine("The dog howls.");
        }

        public void Wash()
        {
            Console.WriteLine("The dog shakes off water after a bath.");
        }

        public void TurnAround()
        {
            Console.WriteLine("The dog turns around in a circle.");
        }
    }

    class Cat : Animal
    {
        public void Sing()
        {
            Console.WriteLine("The cat meows melodically.");
        }

        public void Wash()
        {
            Console.WriteLine("The cat licks its fur clean.");
        }

        public void TurnAround()
        {
            Console.WriteLine("The cat spins gracefully.");
        }
    }

    class Bird : Animal
    {
        public void Sing()
        {
            Console.WriteLine("The bird chirps a tune.");
        }

        public void Wash()
        {
            Console.WriteLine("The bird splashes in a water dish.");
        }

        public void TurnAround()
        {
            Console.WriteLine("The bird twirls on its perch.");
        }
    }

    // ===== Part 2: IUFO Interface and Implementing Classes =====

    interface IUFO
    {
        void Fly();
        void GoToHyperspace();
        void Land();
    }

    class SmallCraft : IUFO
    {
        public void Fly()
        {
            Console.WriteLine("SmallCraft takes off and zips through the sky.");
        }

        public void GoToHyperspace()
        {
            Console.WriteLine("SmallCraft jumps to hyperspace in a flash!");
        }

        public void Land()
        {
            Console.WriteLine("SmallCraft gently lands on the pad.");
        }
    }

    class LargeCraft : IUFO
    {
        public void Fly()
        {
            Console.WriteLine("LargeCraft slowly lifts off with powerful thrusters.");
        }

        public void GoToHyperspace()
        {
            Console.WriteLine("LargeCraft activates its warp drive for hyperspace.");
        }

        public void Land()
        {
            Console.WriteLine("LargeCraft descends steadily onto the space dock.");
        }
    }

    class BossCraft : IUFO
    {
        public void Fly()
        {
            Console.WriteLine("BossCraft roars as it takes flight.");
        }

        public void GoToHyperspace()
        {
            Console.WriteLine("BossCraft rips through space into hyperspace mode!");
        }

        public void Land()
        {
            Console.WriteLine("BossCraft lands with a thunderous boom.");
        }
    }

    // ===== Program Entry Point =====

    class Program
    {
        static void Main(string[] args)
        {
            // Animals
            Console.WriteLine("--- Dog ---");
            Dog dog = new Dog();
            dog.Move();
            dog.Sleep();
            dog.Eat();
            dog.Sing();
            dog.Wash();
            dog.TurnAround();

            Console.WriteLine("\n--- Cat ---");
            Cat cat = new Cat();
            cat.Move();
            cat.Sleep();
            cat.Eat();
            cat.Sing();
            cat.Wash();
            cat.TurnAround();

            Console.WriteLine("\n--- Bird ---");
            Bird bird = new Bird();
            bird.Move();
            bird.Sleep();
            bird.Eat();
            bird.Sing();
            bird.Wash();
            bird.TurnAround();

            // UFOs
            Console.WriteLine("\n--- SmallCraft ---");
            SmallCraft small = new SmallCraft();
            small.Fly();
            small.GoToHyperspace();
            small.Land();

            Console.WriteLine("\n--- LargeCraft ---");
            LargeCraft large = new LargeCraft();
            large.Fly();
            large.GoToHyperspace();
            large.Land();

            Console.WriteLine("\n--- BossCraft ---");
            BossCraft boss = new BossCraft();
            boss.Fly();
            boss.GoToHyperspace();
            boss.Land();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
