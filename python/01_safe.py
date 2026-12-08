#!/usr/bin/env python3
# Пример без переполнения hello
# Привер с переподнением AAAAAAAAAAAA

import sys

authorized = 0
buffer = [0] * 8

data = (sys.argv[1] if len(sys.argv) > 1 else "hello").encode("ascii")
print(f'Ввод: {data.decode()!r} ({len(data)} байт), buffer на {len(buffer)} элементов')

try:
    for i in range(len(data)):
        buffer[i] = data[i]
    print("Скопировано без выхода за границу.")
except IndexError as e:
    print(f">>> IndexError: {e}")
    print(">>> Запись за границу перехвачена рантаймом — порча памяти не произошла.")

print(f"authorized = {authorized}  (в C здесь было 0x41414141 = 1094795585)")
