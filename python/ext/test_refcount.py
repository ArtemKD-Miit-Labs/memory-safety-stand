import sys
import buggy

data = ["x"] * 1000
print("refcount до вызова:  ", sys.getrefcount(data))
buggy.decref(data)
print("refcount после вызова:", sys.getrefcount(data))
print(">>> счётчик ссылок занижен на 1 из-за лишнего Py_DECREF в C-расширении")
print(">>> если довести его до нуля при живой ссылке, объект освободится досрочно -> use-after-free")
