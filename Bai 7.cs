using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("7. Print ASCII Value");
		//Nhập một ký tự bất kỳ
		Console.Write("Nhap ky tu: ");

		//Chuyển ký tự đó sang kiểu char và lưu vào biến ch
		char ch = Convert.ToChar(Console.ReadLine());

		//In ra giá trị ASCII của ký tự đó bằng cách ép kiểu char sang int
		Console.WriteLine("ASCII = " + (int)ch);
	}
}