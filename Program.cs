using System;
using System.Threading;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Nightmare
{
    internal class Program
    {
        static void DrawInventory(string[] inventory)
        {
            int invX = 62;
            int invWidth = 24;
            int invHeight = 20;

            Console.SetCursorPosition(invX, 0);
            Console.Write(new string('-', invWidth));
            string invEmpty = new string(' ', invWidth - 4);
            for (int i = 1; i < invHeight; i++)
            {
                Console.SetCursorPosition(invX, i);
                Console.Write($"| {invEmpty} |");
            }
            Console.SetCursorPosition(invX, invHeight + 1);
            Console.Write(new string ('-', invWidth));

            Console.SetCursorPosition (invX + 7, 1);
            string title = "инвентарь";
            title = title.ToUpper();
            Console.Write(title);

            Console.SetCursorPosition(invX + 2, 2);
            Console.Write(new string('-', invWidth - 4));

            if (inventory != null)
            {
                int itemY = 4;
                for (int i = 0; i < inventory.Length; i++)
                {
                    if (!string.IsNullOrEmpty(inventory[i]))
                    {
                        Console.SetCursorPosition(invX + 3, itemY);
                        Console.Write($"- {inventory[i]}");
                        itemY++;
                    }
                }
            }
        }

        static void PrintTitle(char border, string frame = "", bool hasInventory = false, string[] inventory = null)
        {
            Console.Clear();
            int gameWight = 60, gameHeight = 20;
            string probel = new string(' ', gameWight - 4);

            for (int i = 0; i < gameWight; i++)
            {
                Console.Write(border);
            }
            Console.WriteLine();
            for (int j = 0; j < gameHeight; j++)
            {
                Console.WriteLine($"| {probel} |");
            }
            for (int i = 0; i < gameWight; i++)
            {
                Console.Write(border);
            }
            if (!string.IsNullOrEmpty(frame))
            {
                Console.SetCursorPosition(17, 3);
                Console.WriteLine(frame);
            }
            if (hasInventory)
            {
                DrawInventory(inventory);
            }
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;

            int heroHealth = 50, heroDamage = 5, enemyHealth = 50,
                enemyDamage = 5, posX = 0, posY = 0;
            string playerName = "";
            bool hasInventory = false;
            string[] inventory = new string[5];

            #region добро пожаловать
            PrintTitle('-', "Добро пожаловать в Кошмар!");

            Console.SetCursorPosition(23, 15);
            Console.WriteLine("Хотите начать?");

            Console.SetCursorPosition(20, 17);
            Console.WriteLine("Да [А]      Нет [D]");
            #endregion

            #region выбор кнопок
            bool gamestarted = false;
            bool choice = true;
            while (choice)
            {
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.A:
                        Console.SetCursorPosition(20, 17);
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write("Да [А]");
                        Console.ResetColor();
                        Thread.Sleep(500);
                        gamestarted = true;
                        choice = false;
                        break;

                    case ConsoleKey.D:
                        Console.SetCursorPosition(32, 17);
                        Console.BackgroundColor = ConsoleColor.Green;
                        Console.ForegroundColor = ConsoleColor.Black;
                        Console.Write("Нет [D]");
                        Console.ResetColor();
                        Thread.Sleep(500);
                        gamestarted = false;
                        choice = false;
                        break;
                }


            }

            if (!gamestarted)
            {
                PrintTitle('-');

                Console.SetCursorPosition(17, 9);
                Console.Write("Возвращайтесь,");

                Console.SetCursorPosition(18, 10);
                Console.Write("когда будете готовы");

                Console.SetCursorPosition(19, 11);
                Console.Write("взглянуть кошмару в глаза");

                Console.SetCursorPosition(0, 22);

                return;
            }

            #endregion

            #region имя
            PrintTitle('-');

            Console.SetCursorPosition(17, 9);
            Console.Write("Назови своё имя, человек: ");

            int maxNameLenght = 12;
            while ((string.IsNullOrWhiteSpace(playerName)) || (playerName.Trim().Length > maxNameLenght))
            {
                Console.SetCursorPosition(17, 10);
                playerName = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(playerName))
                {
                    Console.SetCursorPosition(17, 10);
                    Console.Write("..." + new string(' ', playerName.Length));
                    Thread.Sleep(1500);
                    PrintTitle('-');
                    Console.SetCursorPosition(17, 9);
                    Console.Write("Назови своё имя, человек: ");
                }
                else if (playerName.Trim().Length > maxNameLenght)
                {
                    PrintTitle('-');
                    Console.SetCursorPosition(15, 9);
                    Console.Write("Предел 12 символов, герой");
                    Thread.Sleep(2000);

                    PrintTitle('-');
                    Console.SetCursorPosition(17, 9);
                    Console.Write("Назови своё имя, человек: ");
                }
                else
                {
                    playerName = playerName.Trim();
                    break;
                }
            }

                PrintTitle('-');

                Console.SetCursorPosition(10, 9);
                Console.WriteLine($"Значит, твоё имя {playerName}...ещё увидимся");
                Console.SetCursorPosition(15, 18);
            Thread.Sleep(2000);
            #endregion

                PrintTitle('-');
            string storyText = " ";
            //TODO: придумать начальный экран с сюжетом 
            PrintTitle('-');
            string storytext2 = "\tОткрываю глаза — я лежу посреди леса. Не то,\n" + "что можно ожидать увидеть после аварии. Когда\n" + 
                "думаешь о смерти, представляешь себе пустоту,\n" + "ад или рай...а передо мной расстилалась лесная\n" + "роща: солнечный свет пробивался сквозь деревья,\n"
                 + "птицы напевали свою мелодию, кусты ягод маниили\n" + "к себе. Неужели так выглядит рай?";
            string[] lines = storytext2.Split('\n');
            int y = 3;
            for (int i = 0; i < lines.Length; i++)
            {
                Console.SetCursorPosition(4, y + i);
                Console.Write(lines[i]);
            }

           /* Console.SetCursorPosition(2, 3);
            Console.Write(storytext2);*/
            Console.SetCursorPosition(23, 18);
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Write("[Продолжить]");
            Console.ResetColor();
            Console.ReadKey(true);
            PrintTitle('-');
            string storytext3 = "Возле меня лежал какой-то небольшой мешок";
            Console.SetCursorPosition (4, 3);
            Console.WriteLine(storytext3);
            Console.SetCursorPosition(25, 18);
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Write("[Взять]");
            Console.ResetColor ();
            Console.ReadKey(true);

            hasInventory = true;
            inventory[0] = "Яблоко";

            PrintTitle('-', "", hasInventory, inventory);
            Console.SetCursorPosition(4, 3);
            string storytext4 = "В мешке обнаружилось яблоко. Что ж, уже неплохо";
            Console.Write(storytext4);
            Console.SetCursorPosition(0, 22);
            Console.ReadKey(true);




        }



        }
    }


