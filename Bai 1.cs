using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("1. Add / Sum Two Numbers");

		//Nhập hai số nguyên từ bàn phím
		Console.Write("Nhap a: ");
		int a = Convert.ToInt32(Console.ReadLine());
		Console.Write("Nhap b: ");
		int b = Convert.ToInt32(Console.ReadLine());

		//Tính tổng hai số và hiển thị kết quả
		Console.WriteLine("Tong a + b la = " + (a + b));
	}
}
