Console.WriteLine("Enter a 10 Numbers:");
int[] a = new int[10];

for(int i = 0; i < a.Length; i++)
{
    a[i] = Convert.ToInt32(Console.ReadLine());
    
}
Console.WriteLine("Array Elements are:");

for (int i = 0; i < a.Length; i++)
{
    Console.WriteLine(a[i]);
}

Array.Reverse(a);
Console.WriteLine("Reversed Array elements are:");

for(int i = 0; i < a.Length; i++)
{

    Console.WriteLine(a[i]);
}