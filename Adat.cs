using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ajto
{
	internal class Adat
	{
		public int Ora { get; private set; }
		public int Perc { get; private set; }
		public int Azonosito { get; private set; }
		public string Irany { get; private set; }

		public Adat(int ora, int perc, int azonosito, string irany)
		{
			Ora = ora;
			Perc = perc;
			Azonosito = azonosito;
			Irany = irany;
		}
	}
}
