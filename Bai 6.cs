using System;
class Program
{
	static void Main()
	{
		Console.WriteLine("6. Find the Size of data types");

		//Kiểu số nguyên
		Console.WriteLine("int: " + sizeof(int));

		//Kiểu số thực
		Console.WriteLine("float: " + sizeof(float));

		//Kiểu số thực có độ chính xác cao
		Console.WriteLine("double: " + sizeof(double));

		//Kiểu ký tự
		Console.WriteLine("char: " + sizeof(char));
	}
}