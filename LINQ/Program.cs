using static LINQ.DataSources.Source;
namespace LINQ
{
	internal class Program
	{
		static void Main(string[] args)
		{

			#region Q01 to Q10

			//1.
			//var result = ProductList.OrderByDescending(p=>p.UnitPrice).Take(3);




			//2.
			//var result=ProductList.Skip(5).Take(5);




			//3.
			//var result = ProductList.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);




			//4.
			//bool check = ProductList.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
			//Console.WriteLine(check);




			//5.
			//  int[] ids = { 3, 9, 13, 18 };
			//var result = ids.Any(id => id == 9);
			//Console.WriteLine(result);




			//6.
			//var result = ProductList.GroupBy(p => p.Category).
			//	Select(g => new { Category = g.Key, count = g.Count() });




			//7.
			//var result = ProductList.GroupBy(p => p.Category);
			//foreach(var group in result)
			//{
			//	Console.WriteLine($"Category: {group.Key}:");
			//	foreach(var item in group)
			//	{
			//		Console.WriteLine(item.ProductName);
			//	}
			//}




			//8.
			//var result = ProductList.GroupBy(p => p.Category).Where(g => g.Count() > 3).
			//	Select(g => g.Key);




			//9.
			//var result = from c in CustomerList group c by c.Country into g
			//					select new{
			//						Country = g.Key,Count = g.Count(),TotalOrderValue = g.Sum(c => c.Orders.Sum(o => o.Total))
			//					};




			//10.

			//var result =ProductList.Sum(p=>p.UnitsInStock);
			//Console.WriteLine(result);

			#endregion


			#region Q11 to END

			//11.
			//var minPrice = ProductList.Min(p => p.UnitPrice);
			//var maxPrice = ProductList.Max(p => p.UnitPrice);
			//Console.WriteLine($"Min Price: {minPrice}, Max Price: {maxPrice}");





			//12.
			//var result = ProductList.Select(p => p.Category).Distinct();




			//13.
			//int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
			//int[] setB = { 3, 6, 9, 12, 15, 13 };
			//var result = setA.Except(setB);




			//14.
			//string[] list1 = { "Germany", "France", "UK", "Spain" };
			//string[] list2 = { "france", "SPAIN", "Italy" };
			//var result = list1.Except(list2, StringComparer.OrdinalIgnoreCase);



			//15.

			//var result = ProductList.ToDictionary(p => p.ProductID);
			//Console.WriteLine(result[8]);



			//16.
			//var result = ProductList.First(p => p.UnitPrice > 50);
			//Console.WriteLine(result);


			//17.

			//var result = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
			//Console.WriteLine(result);




			//18.
			//var result = Enumerable.Range(1, 12).Select(n => $"{n} x 7 = {n * 7}");


			//19.

			//var result = Enumerable.Range(1, 30).Where(n => n % 2 == 0);



			//20.

			//var result = ProductList.Select(p=>p.ProductName).Take(3)
			//	.Concat(CustomerList.Select(c => c.CompanyName).Take(3));







			//21. 

			//var result = ProductList.Zip(CustomerList, (p, c) => $"{p.ProductName} sold to {c.CompanyName}"); 







			#endregion

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
		}
	}
}
