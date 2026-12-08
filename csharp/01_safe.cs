// Пример без переполнения hello
// Привер с переподнением AAAAAAAAAAAA

using System.Text;

int authorized = 0;
byte[] buffer = new byte[8];

string input = args.Length > 0 ? args[0] : "hello";
byte[] data = Encoding.ASCII.GetBytes(input);

Console.WriteLine($"Ввод: \"{input}\" ({data.Length} байт), buffer рассчитан на {buffer.Length} байт");

try
{
    for (int i = 0; i < data.Length; i++)
    {
        buffer[i] = data[i];
    }
    Console.WriteLine("Скопировано без выхода за границу.");
}
catch (IndexOutOfRangeException ex)
{
    Console.WriteLine($">>> IndexOutOfRangeException: {ex.Message}");
    Console.WriteLine(">>> Запись за границу перехвачена рантаймом — порча памяти не произошла.");
}

Console.WriteLine($"authorized = {authorized}  (в C здесь было 0x41414141 = 1094795585)");
