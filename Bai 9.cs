using System;

class Program
{
	static void Main()
	{
		Console.WriteLine("9. Calculate Area of Square");

		//Nhập cạnh của hình vuông
		Console.Write("Nhap canh: ");
		double a = Convert.ToDouble(Console.ReadLine());

		//Tính diện tích hình vuông và hiển thị kết quả
		Console.WriteLine("Dien tich hinh vuong= " + (a * a));
	}
}