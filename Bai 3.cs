using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("3. Multiply two Floating Point Numbers");

		//Nhập hai số thực
		Console.Write("Nhap a= ");
		double a = Convert.ToDouble(Console.ReadLine());

		Console.Write("Nhap b= ");
		double b = Convert.ToDouble(Console.ReadLine());

		//Tính tích và in kết quả
		Console.WriteLine("Tich cua a va b là: " + (a * b));
	}
}