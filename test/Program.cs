Console.WriteLine("Введите N: ");
int N = int.Parse(Console.ReadLine()!);

int[,] A = new int[N, N];
for (int i = 0; i < N; i++)
{
    for (int j = 0; j < N; j++)
    {
        A[i, j] = Random.Shared.Next(-100, 101);
    }
}

Console.WriteLine("Массив до преобразования: ");
for (int i = 0; i < N; i++)
{
    for (int j = 0; j < N; j++)
    {
        Console.Write($"{A[i, j]} \t");
    }
    Console.WriteLine();
}

int max = A[0, 0];
int min = A[0, 0];


int imax = 0;
int jmax = 0;
int imin = 0;
int jmin = 0;

for (int i = 0; i < N; i++)
{
    for (int j = 0; j < N; j++)
    {
        if (A[i, j] % 2 != 0)
        {
            if (i == 0 || j == N || i == j)
            {
                if (A[i, j] > max)
                {
                    max = A[i, j];
                    imax = i;
                    imin = j;
                }
                if (A[i, j] < min)
                {
                    min = A[i, j];
                    imin = i;
                    jmin = j;
                }
            }
        }
    }
}
Console.WriteLine();
Console.WriteLine($"Максимум: {max} Координаты: {imax} {jmax}");
Console.WriteLine($"Минимум: {min} Координаты: {imin} {jmin}");

