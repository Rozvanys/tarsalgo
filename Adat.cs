using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ajto
{
	internal class Adat
	{
		private int ora;
		private int perc;
		private int azonosito;
		private string irany;

		public Adat(int ora, int perc, int azonosito, string irany)
		{
			this.Ora = ora;
			this.Perc = perc;
			this.Azonosito = azonosito;
			this.Irany = irany;
		}

		public int Ora { get => ora; set => ora = value; }
		public int Perc { get => perc; set => perc = value; }
		public int Azonosito { get => azonosito; set => azonosito = value; }
		public string Irany { get => irany; set => irany = value; }
		
	}
}
