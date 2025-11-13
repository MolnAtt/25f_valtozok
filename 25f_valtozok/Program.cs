using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _25f_valtozok
{
	internal class Program
	{
		static void Main(string[] args)
		{

			string szoveg;  // egy új karakterlánc típusú változót deklaráltunk.
			szoveg = "kicsi szoveg"; // értékadás

			string szoveg2 = "ez itt az üzenet"; // ez egyszerre deklarál és ad neki értéket.

			Console.Write("ez itt az első üzenet.");

			Console.WriteLine(szoveg);
			Console.WriteLine(szoveg + " " + szoveg2);

			/**/

			int a;
			a = 0;
	
			int b = 1;

			/**/

			Console.WriteLine(a + b);

			UInt16 c = 5;
			//UInt16 d = -5;

			// számtípusok: int, short, uint, ushort, long, ulong, ... előjeles vagy előjel nélküli, 16bit, 32bit, 64 bit...

			float e = 5;
			double f = 10.3;

			char g = 'a';

			bool h = true;
			bool h2 = false;

			Console.WriteLine(h && h2);
			Console.WriteLine(h || h2);
			Console.WriteLine(!h);
			Console.WriteLine(a == b);
			Console.WriteLine(!(a == b));
			Console.WriteLine(a != b); // ez ugyanaz, mint az előbb, csak olvashatóbb

			int x = 10;
			int y = 3;

			Console.WriteLine("x = " + x.ToString());  // ez jelenjen meg a képernyőn: x = 10
			Console.WriteLine("y = " + y.ToString());  // ez jelenjen meg a képernyőn: y = 3

			Console.WriteLine(x + y);
			Console.WriteLine(x - y);
			Console.WriteLine(x * y);
			Console.WriteLine(x / y); // ez maradékos osztás eredménye
			Console.WriteLine(x % y); // ez maradékos osztás maradéka









		}
	}
}
