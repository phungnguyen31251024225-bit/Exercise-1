using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("8. Calculate Area of Circle");

		//Nhập bán kính hình tròn
		Console.Write("Nhap ban kinh: ");
		double r = Convert.ToDouble(Console.ReadLine());

		//Tính diện tích hình tròn
		double area = Math.PI * r * r;

		//Hiển thị kết quả
		Console.WriteLine("Dien tich = " + area);
	}
}
