
using System;
using System.Collections.Generic;
using System.Linq;

namespace MagazinPieseAuto
{
    class PiesaAuto
    {
        public int Id { get; set; }
        public string Denumire { get; set; }
        public string Categorie { get; set; }
        public string MarcaCompatibila { get; set; }
        public double Pret { get; set; }
        public int Stoc { get; set; }

        public PiesaAuto(int id, string denumire, string categorie, string marcaCompatibila, double pret, int stoc)
        {
            Id = id;
            Denumire = denumire;
            Categorie = categorie;
            MarcaCompatibila = marcaCompatibila;
            Pret = pret;
            Stoc = stoc;
        }

        public void Afisare()
        {
            Console.WriteLine($"ID: {Id}, Denumire: {Denumire}, Categorie: {Categorie}, Marca: {MarcaCompatibila}, Pret: {Pret} lei, Stoc: {Stoc}");
        }
    }

    class Magazin
    {
        private List<PiesaAuto> piese = new List<PiesaAuto>();

        public void AdaugaPiesa(PiesaAuto piesa)
        {
            piese.Add(piesa);
        }

        public void AfiseazaPiese()
        {
            if (piese.Count == 0)
            {
                Console.WriteLine("Nu exista piese in magazin.");
                return;
            }

            foreach (var piesa in piese)
            {
                piesa.Afisare();
            }
        }

        public void CautaDupaDenumire(string denumire)
        {
            var rezultate = piese.Where(p => p.Denumire.ToLower().Contains(denumire.ToLower())).ToList();

            if (rezultate.Count == 0)
            {
                Console.WriteLine("Nu s-a gasit nicio piesa.");
                return;
            }

            foreach (var piesa in rezultate)
            {
                piesa.Afisare();
            }
        }

    }

    class Program
    {
        static void Main(string[] args)
        {
            Magazin magazin = new Magazin();
            int optiune;

            do
            {
                Console.WriteLine("\n--- MAGAZIN PIESE AUTO ---");
                Console.WriteLine("1. Adauga piesa");
                Console.WriteLine("2. Afiseaza piese");
                Console.WriteLine("3. Cauta piesa dupa denumire");
                Console.WriteLine("4. Vinde piesa");
                Console.WriteLine("0. Iesire");
                Console.Write("Alege o optiune: ");
                optiune = int.Parse(Console.ReadLine());

                switch (optiune)
                {
                    case 1:
                        Console.Write("ID: ");
                        int id = int.Parse(Console.ReadLine());

                        Console.Write("Denumire: ");
                        string denumire = Console.ReadLine();

                        Console.Write("Categorie: ");
                        string categorie = Console.ReadLine();

                        Console.Write("Marca compatibila: ");
                        string marca = Console.ReadLine();

                        Console.Write("Pret: ");
                        double pret = double.Parse(Console.ReadLine());

                        Console.Write("Stoc: ");
                        int stoc = int.Parse(Console.ReadLine());

                        magazin.AdaugaPiesa(new PiesaAuto(id, denumire, categorie, marca, pret, stoc));
                        Console.WriteLine("Piesa adaugata cu succes.");
                        break;

                    case 2:
                        magazin.AfiseazaPiese();
                        break;

                    case 3:
                        Console.Write("Introdu denumirea: ");
                        string cautare = Console.ReadLine();
                        magazin.CautaDupaDenumire(cautare);
                        break;

                    case 4:
                        Console.Write("Introdu ID piesa: ");
                        break;

                    case 0:
                        Console.WriteLine("La revedere!");
                        break;

                    default:
                        Console.WriteLine("Optiune invalida.");
                        break;
                }

            } while (optiune != 0);
        }
    }
}
