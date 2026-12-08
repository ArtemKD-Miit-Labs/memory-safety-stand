using System.Runtime.InteropServices;

string input = args.Length > 0 ? args[0] : "hello";
Console.WriteLine($"Ввод: \"{input}\" ({input.Length} символов), buf в C рассчитан на 8 байт");

int authorized = Native.copy_and_check(input);

Console.WriteLine($"authorized (вернула нативная функция) = {authorized}");
if (authorized != 0)
    Console.WriteLine(">>> нативный код затёр authorized — C# передал данные и не контролировал, что C с ними сделал");
else
    Console.WriteLine(">>> authorized не изменился");

static class Native
{
    [DllImport("libnative.so")]
    public static extern int copy_and_check(string src);
}
