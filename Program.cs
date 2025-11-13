﻿// ¿Existe un par en un array ordenado que sume 0?
int[] array = { -5, -2, -1, 1, 1, 10 };
bool flag = GetSumEqualZero(array);
Console.WriteLine("¿Existe un par que sume 0?: " + flag);

static bool GetSumEqualZero(int[] arr)
{
    // Si el arreglo tiene menos de dos elementos, no hay pares posibles
    if (arr.Length < 2)
        return false;

    // Punteros iniciales
    int left = 0;
    int right = arr.Length - 1;

    // Mientras los punteros no se crucen
    while (left < right)
    {
        int leftValue = arr[left];
        int rightValue = arr[right];
        int sum = leftValue + rightValue;

        if (sum == 0)
            return true;

        if (sum > 0)
            right--; // Si la suma es muy grande, mover puntero derecho
        else
            left++; // Si la suma es muy pequeña, mover puntero izquierdo
    }

    // Si terminamos el ciclo sin encontrar un par, no existe tal par
    return false;
}