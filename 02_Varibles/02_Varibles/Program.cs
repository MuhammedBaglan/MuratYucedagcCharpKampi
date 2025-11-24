using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _02_Varibles
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Double Degiskenler
            //double number = 4.75;
            //Console.WriteLine(number);
            //Console.Read();

            //double ApplePrice = 14.85;
            //double OrangePrice = 20.95;
            //double StrawberryPrice = 45;
            //double PotatoPrice = 9.74;
            //double TomatoPrice = 6.88;

            //Console.WriteLine("**** Fiyat Listesi ****");
            //Console.WriteLine();
            //Console.WriteLine("Elma Birim Fiyatı: " + ApplePrice + "TL");
            //Console.WriteLine("Portakal Birim Fiyatı: " + OrangePrice + "TL");
            //Console.WriteLine("Çilek Birim Fiyatı: " + StrawberryPrice + "TL");
            //Console.WriteLine("Patates Birim Fiyatı: " + PotatoPrice + "TL");
            //Console.WriteLine("Domates Birim Fiyatı: " + TomatoPrice + "TL");
            //Console.WriteLine();
            //Console.WriteLine();

            //double AppleGram = 1.245;
            //double OrangeGram = 2.650;
            //double StrawberryGram = 0.750;
            //double PotatoGram = 4.859;
            //double TomatoGram = 3.745;

            //double AppleTotalPrice = ApplePrice * AppleGram;
            //double OrangeTotalPrice = OrangeGram * OrangePrice;
            //double StrawberryTotalPrice = StrawberryGram * StrawberryPrice;
            //double PotatoTotalPrice = PotatoGram * PotatoPrice; ;
            //double TomatoTotalPrice = TomatoGram * TomatoPrice;
            //Console.WriteLine("Elmanın Toplam Fiyatı: " + AppleTotalPrice + "TL");
            //Console.WriteLine("Portakalın Toplam Fiyatı: " + OrangeTotalPrice + "TL");
            //Console.WriteLine("Çileğin Toplam Fiyatı: " + StrawberryTotalPrice + "TL");
            //Console.WriteLine("Patatesin Toplam Fiyatı: " + PotatoTotalPrice + "TL");
            //Console.WriteLine("Domatesin Toplam Fiyatı: " + TomatoTotalPrice + "TL");
            //Console.WriteLine();

            //double TotalPrice = AppleTotalPrice + OrangeTotalPrice + StrawberryTotalPrice + PotatoTotalPrice + TomatoTotalPrice;
            //Console.WriteLine("Ödenecek Tutar: " + TotalPrice + "TL");
            //Console.ReadLine();

            #endregion


            #region Char Degiskenler

            //char değişkenler " ile tanımlanmaz ' ile tanımlanır

            //char symbol = 'a';

            //Console.WriteLine(symbol);

            //Console.ReadKey();

            #endregion

            #region Klavyeden Veri Girişleri String

            //Console.WriteLine("**** CSharp Hava Yolları Yolcu Bilgisi ****");
            //Console.WriteLine();

            //string Name, Surname, District, City, Age, IdendityNumber;

            //Console.Write("Yolcu Adı: ");
            //Name = Console.ReadLine();

            //Console.Write("Yolcu Soyadı: ");
            //Surname = Console.ReadLine();

            //Console.Write("Yolcu İlçesi: ");
            //District= Console.ReadLine();

            //Console.Write("Yolcu Şehri: ");
            //City= Console.ReadLine();

            //Console.Write("Yolcu Yaşı: ");
            //Age= Console.ReadLine();

            //Console.Write("Yolcu Numarası: ");
            //IdendityNumber= Console.ReadLine();

            //Console.WriteLine("------------------------------");
            //Console.WriteLine("-Yolcu Adı Soyadı: " + Name + " " + Surname + " -Adres: " + District + "/" + City + " -Yolcu Yaşı: " + Age + " -Yolcu Kimlik No: " + IdendityNumber);

            #endregion

            #region Klavyeden Veri Girişi Int

            //int ShoesPrice, ComputerPrice, TvPrice, ChairPrice;

            //ShoesPrice = 1000;
            //ComputerPrice = 20000;
            //TvPrice = 5000;
            //ChairPrice = 12000;

            //int ShoesCount, ComputerCount, TvCount, ChairCount;

            //Console.Write("Lütfen aldığınız ayakkabı sayısını giriniz: ");
            //ShoesCount=int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız bilgisayar sayısını giriniz: ");
            //ComputerCount=int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız televizyonun sayısını giriniz: ");
            //TvCount=int.Parse(Console.ReadLine());

            //Console.Write("Lütfen aldığınız sandalyenin sayısını giriniz: ");
            //ChairCount=int.Parse(Console.ReadLine());


            //int ShoesTotal = ShoesPrice * ShoesCount;
            //int ComputerTotal = ComputerPrice * ComputerCount;
            //int TvTotal = TvPrice * TvCount;
            //int ChairTotal=ChairPrice * ChairCount;

            //Console.WriteLine("Toplam Tutarınız: " + (ShoesTotal + ComputerTotal + TvTotal + ChairTotal));

            #endregion

            #region OndalikliSayiIslemleri

            //double Exam1, Exam2, Exam3, Result;

            //Console.Write("Birinci Sınav Sonucunu Giriniz: ");
            //Exam1=double.Parse(Console.ReadLine());

            //Console.Write("İkinci Sınav Sonucunu Giriniz: ");
            //Exam2 = double.Parse(Console.ReadLine());

            //Console.Write("Üçüncü Sınav Sonucunu Giriniz: ");
            //Exam3 = double.Parse(Console.ReadLine());

            //double Average = (Exam1 + Exam2 + Exam3) / 3;

            //Console.WriteLine();
            //Console.WriteLine("Sınav Ortalaması:" + Average);

            #endregion

            #region Klavyeden Karakter Girisleri

            char secim;

            Console.Write("Bir Harf Giriniz: ");
                secim=char.Parse(Console.ReadLine());

            Console.WriteLine("Girdiğiniz Harf: " + secim);           
            #endregion
            Console.Read();
        }
    }
}
