#include<iostream>
#include "Geometry.h"

extern "C" __declspec(dllexport)
double Area(double width, double height)
{
    return width * height;
}