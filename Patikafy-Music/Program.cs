

using Patikafy_Music;
using System.Text.RegularExpressions;

// listemizi sınıfımızın içeriğine göre dolduruyoruz
List<Singer> singers = new List<Singer>
{
    new Singer("Ajda Pekkan", "Pop", 1968, 20),
    new Singer("Sezen Aksu", "Türk Halk Müziği/Pop", 1968, 10),
    new Singer("Funda Arar", "Pop", 1968, 3),
    new Singer("Sertab Erener", "Pop", 1968, 5),
    new Singer("Sıla", "Pop", 2009, 3),
    new Singer("Serdar Ortaç", "Pop", 1968, 10),
    new Singer("Tarkan", "Pop", 1968, 40),
    new Singer("Hanede Yener", "Pop", 1968, 7),
    new Singer("Hadise", "Pop", 1968, 5),
    new Singer("Gülben Ergen", "Pop/Türk Halk Müziği", 1968, 10),
    new Singer("Neşet Ertaş", "Türk Halk Müziği/Türk Sanat Müziği", 1968, 2),
};

//listeyi baş harfi a olanı filtreleyerek ekrana yazdırıyoruz
var initial = singers.Where(singer => singer.Name.StartsWith("a") || singer.Name.StartsWith("A"));
Console.WriteLine("İsmi 'A' ile başlayan sanatçılar...");
foreach (var singer in initial)
{
    Console.WriteLine(singer);
}

Console.WriteLine("------------------------------");

//listemizi satış miktarı 10 milyondan fazla olan sanatçıları filtreleyerek ekrana yazdırıyoruz
var sales = singers.Where(singer => singer.Sales > 10);
Console.WriteLine("10 Milyondan fazla satan sanatçılar...");
foreach (var singer in sales)
{
    Console.WriteLine(singer.Name);
}

Console.WriteLine("------------------------------");

//listemizi 2000 yılından önce çıkan pop sanatçılarını çıkış yıllarına göre alfabetik sıraya göre gruplayıp yazdırıyoruz.
var year = singers
    .Where(singer => singer.Year<2000 && singer.Type.ToLower().Contains("pop"))
    .GroupBy(singer=> singer.Year)
    .OrderBy(singer => singer.Key);

foreach (var group in year)
{
    Console.WriteLine($"2000 yılından önce çıkan pop sanatçıları:");
    foreach (var singer in group.OrderBy(x => x.Name))
    {
        Console.WriteLine(singer.Name);
    }
}

Console.WriteLine("------------------------------");

//listemizi satış miktarına göre azalan sırada sıralayıp ilk elemanı alıyoruz
var bestSelling = singers.OrderByDescending(singer => singer.Sales).First();

Console.WriteLine($"En çok albüm satan sanatçı --> {bestSelling.Name}. Satılan albüm sayısı {bestSelling.Sales} Milyon ");

Console.WriteLine("------------------------------");

//listemizi çıkış yılına göre azalan sırada sıralayıp ilk elemanı alıyoruz
var latest = singers.OrderByDescending(singer => singer.Year).First();
Console.WriteLine($"En son çıkan sanatçı --> {latest.Name}. Çıkış yılı {latest.Year} ");

Console.WriteLine("------------------------------");
// listemizi çıkış yılına göre artan sırada sıralayıp ilk elemanı alıyoruz
var oldest = singers.OrderBy(singer => singer.Year).First();
Console.WriteLine($"En eski çıkan sanatçı --> {oldest.Name}. Çıkış yılı {oldest.Year} ");