// CppLib.cpp : This file contains the 'main' function. Program execution begins and ends there.
//

#include <iostream>
#include "Calculator.h"

extern "C"
{
    __declspec(dllexport) Calculator* CreateCalculator()
    {
        return new Calculator();
    }

    __declspec(dllexport) void DeleteCalculator(Calculator* obj)
    {
        delete obj;
    }

    __declspec(dllexport) int Add(Calculator* obj, int a, int b)
    {
        return obj->Add(a, b);
    }
}
