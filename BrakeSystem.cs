using System;
using System.Collections.Generic;
using System.Text;

namespace OOAPMOD2
{
    public class BrakeSystem
    {
        private List<string> leftParts = new List<string>();
        private List<string> rightParts = new List<string>();

        public BrakeSystem()
        {
            leftParts = new List<string> { "Барабан", "Колодки", "Пружини", "Регулятор" };
            rightParts = new List<string> { "Барабан", "Колодки", "Пружини", "Регулятор" };
        }

        // Зберегти стан лівої сторони у Memento
        public BrakeMemento SaveLeftSide()
        {
            return new BrakeMemento("Ліва", leftParts);
        }

        // Відновити ліву сторону 
        public void RestoreLeftSide(BrakeMemento memento)
        {
            if (memento.SideName != "Ліва")
            {
                Console.WriteLine("Помилка: невірний memento");
                return;
            }
            leftParts = new List<string>(memento.PartsOrder);
            Console.WriteLine("Ліву сторону відновлено за збереженим зразком");
        }

        // Розібрати ліву сторону
        public void DisassembleLeft()
        {
            Console.WriteLine("Розбираємо ліву сторону");
            leftParts.Clear();
        }

        // Зібрати ліву сторону використовуючи праву як зразок
        public void AssembleLeftUsingRightAsMemento()
        {
            Console.WriteLine("Збираємо ліву сторону дивлячись на праву");
            leftParts = new List<string>(rightParts);
        }

        // Розібрати праву сторону
        public void DisassembleRight()
        {
            Console.WriteLine("Розбираємо праву сторону");
            rightParts.Clear();
        }

        // Зібрати праву сторону використовуючи ліву як зразок
        public void AssembleRightUsingLeftAsMemento()
        {
            Console.WriteLine("Збираємо праву сторону дивлячись на ліву");
            rightParts = new List<string>(leftParts);
        }

        public void ShowState()
        {
            Console.WriteLine("Стан гальм");
            Console.WriteLine("Ліва: " + (leftParts.Count > 0 ? string.Join(", ", leftParts) : "розібрана"));
            Console.WriteLine("Права: " + (rightParts.Count > 0 ? string.Join(", ", rightParts) : "розібрана"));
        }
    }

}
