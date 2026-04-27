using System;
using System.Collections.Generic;
using System.Text;

namespace OOAPMOD2
{
    public class Mechanic
    {
        private BrakeSystem brakeSystem;

        public Mechanic(BrakeSystem system)
        {
            brakeSystem = system;
        }

        public void Repair()
        {
            brakeSystem.ShowState();

            Console.WriteLine("Крок 1: Розбираємо ліву сторону права як нагадування ");
            brakeSystem.DisassembleLeft();
            brakeSystem.ShowState();

            Console.WriteLine("Крок 2: Збираємо ліву сторону використовуючи праву як Memento");
            brakeSystem.AssembleLeftUsingRightAsMemento();
            brakeSystem.ShowState();

            Console.WriteLine("Крок 3: Розбираємо праву сторону");
            brakeSystem.DisassembleRight();
            brakeSystem.ShowState();

            Console.WriteLine("Крок 4: Збираємо праву сторону, використовуючи ліву як Memento");
            brakeSystem.AssembleRightUsingLeftAsMemento();
            brakeSystem.ShowState();
        }
    }
}
