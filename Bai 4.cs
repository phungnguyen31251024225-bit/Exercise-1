using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("4. Convert feet to meter");

		//Nhập số feet
		Console.Write("Nhap feet: ");
		double feet = Convert.ToDouble(Console.ReadLine());

		//Chuyển đổi feet sang meter
		double meter = feet * 0.3048;

		//Hiển thị kết quả
		Console.WriteLine("Meter = " + meter);
	}
}