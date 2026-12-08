#!/usr/bin/env python3
import ctypes
import sys


class Box(ctypes.Structure):
    _fields_ = [
        ("buffer", ctypes.c_char * 8),
        ("authorized", ctypes.c_int),
    ]


box = Box()
box.authorized = 0

data = (sys.argv[1] if len(sys.argv) > 1 else "hello").encode("ascii")
print(f'Ввод: {data.decode()!r} ({len(data)} байт), buffer рассчитан на 8 байт')

ctypes.memmove(ctypes.addressof(box), data, len(data))

print(f"authorized = {box.authorized}")
if box.authorized != 0:
    print(">>> authorized испорчен — порча памяти в Python через ctypes, без IndexError")
else:
    print(">>> authorized не изменился")
