using System.Runtime.InteropServices;
using System.Text;

IntPtr a = Marshal.AllocHGlobal(16);
byte[] secretA = Encoding.ASCII.GetBytes("secret-A\0");
Marshal.Copy(secretA, 0, a, secretA.Length);
Console.WriteLine($"a = \"{Marshal.PtrToStringAnsi(a)}\"   (адрес 0x{a.ToInt64():x})");

Marshal.FreeHGlobal(a);

IntPtr b = Marshal.AllocHGlobal(16);
byte[] dataB = Encoding.ASCII.GetBytes("data-B\0");
Marshal.Copy(dataB, 0, b, dataB.Length);
Console.WriteLine($"b = \"{Marshal.PtrToStringAnsi(b)}\"   (адрес 0x{b.ToInt64():x})");

Console.WriteLine($"a = \"{Marshal.PtrToStringAnsi(a)}\"   <-- use-after-free через старый указатель");

Marshal.FreeHGlobal(b);
