using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("10. Convert days to years, weeks and days");

		//Nhập số ngày muốn đổi	
		Console.Write("Nhap so ngay: ");
		int days = Convert.ToInt32(Console.ReadLine());

		//Tính số năm, tuần và ngày
		int years = days / 365;
		days = days % 365;

		int weeks = days / 7;
		days = days % 7;

		//Hiển thị kết quả
		Console.WriteLine("Nam: " + years);
		Console.WriteLine("Tuan: " + weeks);
		Console.WriteLine("Ngay: " + days);
	}
}
