using System.Diagnostics.Tracing;
using System.Text;

namespace ConsoleProjectPlesko_ISP_231
{
    internal class Program
    {
        private static string word = "";
        private static string mistake = "";
        private static int mistakes = 0;
        private static bool loose = false;
        private static string guess = "";

        static void Main(string[] args)
        {
            Console.WriteLine("Добро пожаловать в игру Виселица. Вам предстоит угадать слово(или нет).\nВыберите уровень игры:\n1 - легкий\n2-средний\n3-сложный");
            int choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    EasyLevel();
                    break;
                case 2:
                    MediumLevel();
                    break;
                case 3:
                    HardLevel();
                    break;
                default:
                    Console.WriteLine("Неверный выбор, запускается легкий уровень");
                    EasyLevel();
                    break;
            }

            GameStarted();
        }

        private static void MakeMistake()
        {
            switch (mistakes)
            {
                case 1:
                    mistake = "___";
                    break;
                case 2:
                    mistake = "|\n|\n|___\n";
                    break;
                case 3:
                    mistake = "|-----\n|\n|\n|___\n";
                    break;
                case 4:
                    mistake = "|-----\n|   |\n|\n|___\n";
                    break;
                case 5:
                    mistake = "|-----\n|   |\n|   0\n|___\n";
                    break;
                case 6:
                    mistake = "|-----\n|   |\n|   0\n|__ l\n";
                    loose = true;
                    break;
            }
            Console.WriteLine(mistake);
        }

        private static void GameStarted()
        {
            Console.WriteLine($"Ваше слово состоит из {word.Length} букв.");
            StringBuilder sb = new StringBuilder(guess);

            while (!loose)
            {
                Console.WriteLine("\nВведите одну букву:");
                char letter = Console.ReadKey().KeyChar;
                Console.WriteLine();

                if (word.Contains(letter))
                {
                    bool found = false;
                    for (int i = 0; i < word.Length; i++)
                    {
                        if (word[i] == letter)
                        {
                            sb[i] = word[i];
                            found = true;
                        }
                    }

                    if (!found)
                    {
                        mistakes++;
                    }
                }
                else
                {
                    mistakes++;
                }

                Console.WriteLine($"\nСлово: {sb.ToString()}");
                MakeMistake();

                if (sb.ToString() == word)
                {
                    Console.WriteLine("\nВы победили! Поздравляю! Проект был выполнен студентом группы ИСП-231, Плеско Данилом");
                    return;
                }

                if (loose)
                {
                    Console.WriteLine("\nВы проиграли! Удачи в следующий раз! Проект был выполнен студентом группы ИСП-231, Плеско Данилом");
                    return;
                }
            }
        }

        private static void EasyLevel()
        {
            word = "машина";
            guess = "______";
        }

        private static void MediumLevel()
        {
            word = "госпиталь";
            guess = "_________";
        }

        private static void HardLevel()
        {
            word = "жизнеобеспечение";
            guess = "________________";
        }
    }
}