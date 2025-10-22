using System;
using System.IO;
namespace MeuPrograma
{
    class Program
    {
        static void Main(string[] args)
        {
            Menu();
        }


        static void Menu()
        {
            Console.Clear();
            Console.WriteLine("Oque você deseja fazer?");
            Console.WriteLine("1 - Abrir arquivo");
            Console.WriteLine("2 - Criar novo arquivo");
            Console.WriteLine("0 - sair");
            short options = short.Parse(Console.ReadLine());

            switch (options)
            {
                case 0: System.Environment.Exit(0); break;
                case 1: Open(); break;
                case 2: Edit(); break;
                default: Menu(); break;
            }
        }

        static void Open()
        {
            Console.Clear();
            Console.WriteLine("Qual caminho está o arquivo");

            string path = Console.ReadLine();

            using (var file = new StreamReader(path))
            {
                string text = file.ReadToEnd();
                Console.WriteLine(text);
            }
            Console.WriteLine("");
            Console.ReadLine();
            Menu();
        }
            static void Edit()
            {
                Console.Clear();
                Console.WriteLine("Digite o seu texto;");
                Console.WriteLine("Após terminar aperte ESC para sair.");
                Console.WriteLine("------------------------------------");
                string text = "";

                do
                {
                    text += Console.ReadLine();
                    text += Environment.NewLine;
                }

                while (Console.ReadKey().Key != ConsoleKey.Escape);

                Save(text);
            }

            static void Save(string text)
            {
                Console.Clear();
                Console.WriteLine("  que caminho você deseja salvar?");
                var path = Console.ReadLine();
                Thread.Sleep(1000);
                using (var file = new StreamWriter(path))
                {
                    file.Write(text);
                }

                Console.WriteLine($"Arquivo {path} salvo com sucesso ");
                Console.ReadLine();
                Menu();
            }

        

    }
}
