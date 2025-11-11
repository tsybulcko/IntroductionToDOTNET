//#define DATA_TYPES
//#define CONSTANTS
#define TYPE_CONVERSIONS

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataTypes
{
	internal class Program
	{
		const string delimiter = "\n------------------------------\n";
		static void Main(string[] args)
		{
#if DATA_TYPES
			Console.WriteLine($"bool занимает {sizeof(bool)} Байт памяти, класс-обвертка Boolean;");
			Console.WriteLine(bool.FalseString);
			Console.WriteLine(bool.TrueString);
			Console.WriteLine(typeof(bool)); //typeof возвращает класс-обвертку для типа данных;
			Console.WriteLine(delimiter);
			///////////////////////////////////////////////////////////////////////////////////////////////////////////////
			Console.WriteLine
				(
				  $@"Тип данных char занимает {sizeof(char)} Байт памаяти и принимает значения в диапазоне
                  от {(int)char.MinValue} до {(int)char.MaxValue}. Класс-обвертка {typeof(char)}"
				);
			Console.WriteLine
				(
				  @" Это RAW-строка, игнорирует все специальные символы и Esc-последовательности -\n\t, т.е. воспринимается
                  как еть"
				);
			Console.WriteLine(delimiter);
			///////////////////////////////////////////////////////////////////////////////////////////////////////////////
			Console.WriteLine
				(
				  $@"byte занимает {sizeof(byte)} Байт памяти и принимает значения в диапазоне от {byte.MinValue} до {byte.MaxValue},
                  класс-обвертка {typeof(byte)}"
				);
			Console.WriteLine(delimiter);

			Console.WriteLine
				(
				  $@"sbyte занимает {sizeof(sbyte)} Байт памяти и принимает значения в диапазоне от {sbyte.MinValue} до {sbyte.MaxValue},
                  класс-обвертка {typeof(sbyte)}"
				);
			Console.WriteLine(delimiter);

			Console.WriteLine
				(
				$@"float занимает {sizeof(float)} Байт памяти"
				);
			Console.WriteLine(delimiter);

			Console.WriteLine
				(
				$@"decimal занимает {sizeof(decimal)} Байт памяти"
				);
			Console.WriteLine(delimiter);

#endif
			//////////////////////////////////////////////////////////////////////////////////////////////////////////////

#if CONSTANTS
			Console.WriteLine("Hello".GetType()); // Так определяется тип любого значения;
			Console.WriteLine(5.GetType());
			Console.WriteLine(5.0.GetType());
			Console.WriteLine(delimiter);
#endif
#if TYPE_CONVERSIONS

			int n = 5;
			while (n-- > 0)
			{
				Console.WriteLine(n);
			}
			Console.WriteLine(delimiter);

			//ushort b = 2;
			//Console.WriteLine(b);

			int a = 2;
			short b = (short)a;
			Console.WriteLine(b);

			double A = 2.2;   // Явное преобразовании с потерей данных;
			short B = (short)a;
			Console.WriteLine(b);
#endif     // C-like notation (type)value - используется для явных преобразований на аппаратном уровне (делает процессор);

			//bool rain = Convert.ToBoolean("True"); // преобразование типов при помощи класс 'Convert';
			bool rain = bool.Parse("false"); // преобразование типов при помощи 'Rarse';

			Console.WriteLine(rain);
		}
	}
} 
