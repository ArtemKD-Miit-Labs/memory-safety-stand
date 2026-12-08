#define PY_SSIZE_T_CLEAN
#include <Python.h>

static PyObject *decref(PyObject *self, PyObject *args) {
    PyObject *obj;
    if (!PyArg_ParseTuple(args, "O", &obj))
        return NULL;
    Py_DECREF(obj);
    Py_RETURN_NONE;
}

static PyMethodDef methods[] = {
    {"decref", decref, METH_VARARGS, NULL},
    {NULL, NULL, 0, NULL}
};

static struct PyModuleDef moduledef = {
    PyModuleDef_HEAD_INIT, "buggy", NULL, -1, methods
};

PyMODINIT_FUNC PyInit_buggy(void) {
    return PyModule_Create(&moduledef);
}
