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

			//foreach (var item in result)
			//{
			//	Console.WriteLine(item);
			//}
		}
	}
}
