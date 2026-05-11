using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ajto
{
	internal class Program
	{
		static void Main(string[] args)
		{
			//1. feladat
			List<Adat> adatok = new List<Adat>();

			foreach (string sor in File.ReadAllLines("ajto.txt"))
			{
				string[] db = sor.Split(' ');

				adatok.Add(new Adat(int.Parse(db[0]), int.Parse(db[1]), int.Parse(db[2]), db[3]));
			}

			//2. feladat
			Console.WriteLine("2. feladat");

			int elsoBelepo = 0;
			int utolsoKilepo = 0;
			foreach (var adat in adatok)
			{
				if (adat.Irany == "be")
				{
					elsoBelepo = adat.Azonosito;
					break;
				}
			}

			for (int i = adatok.Count - 1; i >= 0; i--)
			{
				if (adatok[i].Irany == "ki")
				{
					utolsoKilepo = adatok[i].Azonosito;
					break;
				}
			}

			Console.WriteLine($"Az első belépő: {elsoBelepo}");
			Console.WriteLine($"Az utolsó kilépő: {utolsoKilepo}");

			//3. feladat
			Dictionary<int, int> dbok = new Dictionary<int, int>();

			foreach (var adat in adatok)
			{
				if (!dbok.ContainsKey(adat.Azonosito))
				{
					dbok[adat.Azonosito] = 0;
				}
				dbok[adat.Azonosito]++;
			}

			StreamWriter sw = new StreamWriter("athaladas.txt");

			foreach (var elem in dbok.OrderBy(x => x.Key))
			{
				sw.WriteLine($"{elem.Key} {elem.Value}");
			}
			sw.Close();

			//4. feladat

			Console.WriteLine("4. feladat");

			HashSet<int> bent = new HashSet<int>();

			foreach (var adat in adatok)
			{
				if (adat.Irany == "be")
				{
					bent.Add(adat.Azonosito);
				}
				else
				{
					bent.Remove(adat.Azonosito);
				}
			}
			Console.WriteLine($"A végén a társalgóban voltak: ");

			foreach (int id in bent.OrderBy(x => x))
			{
				Console.Write(id + " ");
			}
			
			Console.WriteLine();

			//5. feladat
			Console.WriteLine("5. feladat");

			int aktualis = 0;
			int max = 0;
			string ido = "";

			foreach (var adat in adatok)
			{
				if (adat.Irany == "be")
				{
					aktualis++;
				}
				else
				{
					aktualis--;
				}
				if (aktualis > max)
				{
					max = aktualis;
					ido = $"{adat.Ora}:{adat.Perc}";
				}
			}

			Console.WriteLine($"A legtöbben {ido}-kor voltak bent: {max} fő");

			// 6. feladat

			Console.WriteLine("6. feladat");

			Console.Write("Adja meg a személy azonosítóját! ");
			int keresett = int.Parse(Console.ReadLine());

			// 7. feladat
			Console.WriteLine("7. feladat");

			int belepesOra = 0;
			int belepesPerc = 0;

			foreach (var adat in adatok){
				if (adat.Azonosito == keresett)
				{
					if (adat.Irany == "be")
					{
						belepesOra = adat.Ora;
						belepesPerc = adat.Perc;

					}
					else{
						Console.WriteLine($"{belepesOra}:{belepesPerc}-{adat.Ora}:{adat.Perc}");
					}
				}
			}

			if (bent.Contains(keresett))
			{
				Console.WriteLine($"{belepesOra}:{belepesPerc}-");
			}

			//8. feladat
			Console.WriteLine("8. feladat");

			int osszesPerc = 0;
			int belepesIdo = 0;

			foreach(var adat in adatok) {
				if (adat.Azonosito == keresett)
				{ 
					int perc = adat.Ora * 60 + adat.Perc;

					if (adat.Irany == "be")
					{
						belepesIdo = perc;
					}
					else
					{
						osszesPerc += perc - belepesIdo;
					}
				}
			}

			if (bent.Contains(keresett))
			{
				osszesPerc += (15 * 60) - belepesIdo;
			}

			Console.Write($"A(z) {keresett} azonosítójú személy összesen {osszesPerc} percet volt bent, ");

			if (bent.Contains(keresett)){
				Console.WriteLine("a megfigyelés végén a társalgóban volt.");
			}else{
				Console.WriteLine("a megfigyelés végén nem volt a társalgóban.");
			}
		}
	}
}
