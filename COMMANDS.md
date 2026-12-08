# Команды сборки и запуска

## C — `c/`
```bash
gcc -O0 -fno-stack-protector 01_overflow.c -o 01_overflow
./01_overflow hello
./01_overflow AAAAAAAAAAAA

gcc -O0 -g -fsanitize=address 01_overflow.c -o 01_overflow_asan
./01_overflow_asan AAAAAAAAAAAA

gcc -O0 02_uaf.c -o 02_uaf && ./02_uaf
gcc -O0 -g -fsanitize=address 02_uaf.c -o 02_uaf_asan && ./02_uaf_asan
```

## C# — `csharp/`
```bash
dotnet run 01_safe.cs -- hello
dotnet run 01_safe.cs -- AAAAAAAAAAAA

dotnet run 02_unsafe_overflow.cs -- AAAAAAAAAAAA

dotnet run 03_marshal_uaf.cs

gcc -shared -fPIC -fno-stack-protector native.c -o libnative.so
LD_LIBRARY_PATH=$PWD dotnet run 04_pinvoke.cs -- AAAAAAAAAAA
LD_LIBRARY_PATH=$PWD dotnet run 04_pinvoke.cs -- AAAAAAAAAAAA
```

## Python — `python/`
```bash
python3 01_safe.py AAAAAAAAAAAA
python3 02_ctypes_overflow.py AAAAAAAAAAAA
```

## Python C-расширение — `python/ext/`
```bash
gcc -shared -fPIC $(python3-config --includes) buggy.c -o buggy$(python3-config --extension-suffix)
python3 test_refcount.py
```

## Разовая установка (WSL)
```bash
sudo apt install -y build-essential gdb dotnet-sdk-10.0 python3-dev
```
