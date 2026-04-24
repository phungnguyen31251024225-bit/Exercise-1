using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("5. Convert Celsius to Fahrenheit and vice versa");

		// Nhap do C
		Console.Write("Nhap do C: ");
		double c = Convert.ToDouble(Console.ReadLine());

		// Cong thuc doi sang F
		double f = (c * 9 / 5) + 32;
		Console.WriteLine("Vay do F = " + f);

		// Nhap do F
		Console.Write("Nhap do F: ");
		f = Convert.ToDouble(Console.ReadLine());

		// Cong thuc doi sang C
		c = (f - 32) * 5 / 9;
		Console.WriteLine("Vay do C = " + c);
	}
}
