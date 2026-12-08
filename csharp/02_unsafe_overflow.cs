#:property AllowUnsafeBlocks=true

using System.Text;

string input = args.Length > 0 ? args[0] : "hello";
byte[] data = Encoding.ASCII.GetBytes(input);

Console.WriteLine($"Ввод: \"{input}\" ({data.Length} байт), buffer рассчитан на 8 байт");

unsafe
{
    Box box = default;
    byte* p = box.buffer;

    for (int i = 0; i < data.Length; i++)
    {
        p[i] = data[i];
    }

    Console.WriteLine($"authorized = {box.authorized}");
    if (box.authorized != 0)
        Console.WriteLine(">>> authorized испорчен — порча памяти в C#, без исключения (как в C)");
    else
        Console.WriteLine(">>> authorized не изменился");
}

unsafe struct Box
{
    public fixed byte buffer[8];
    public int authorized;
}
