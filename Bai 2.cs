using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("2. Swap Values of Two Variables");

		//Nhập giá trị cho a và b
		Console.Write("Nhap a: ");
		int a = Convert.ToInt32(Console.ReadLine());
		Console.Write("Nhap b: ");
		int b = Convert.ToInt32(Console.ReadLine());

		//Hoán đổi giá trị của a và b
		int temp = a;
		a = b;
		b = temp;

		//In kết quả sau khi hoán đổi
		Console.WriteLine("Sau khi hoan doi:");
		Console.WriteLine("a = " + a);
		Console.WriteLine("b = " + b);
	}
}