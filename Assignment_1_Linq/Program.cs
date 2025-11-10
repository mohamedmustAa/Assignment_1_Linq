using DemoG01.Data;
using System.Runtime.Intrinsics.Arm;
using System.Threading;

namespace Assignment_1_Linq
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LINQ - Restriction Operators
            #region question_1
            //var outStock = from p in ListGenerator.ProductList
            //               where p.UnitsInStock == 0
            //               select p;
            //foreach (var product in outStock) Console.WriteLine(product);
            #endregion
            #region question_2
            //var stockIn = from p in ListGenerator.ProductList
            //              where p.UnitsInStock> 0 && p.UnitPrice > 3
            //              select p;
            //foreach (var product in stockIn) Console.WriteLine($"{product.ProductName},{product.UnitPrice} ,{product.UnitsInStock}");
            #endregion
            #region question_3
            //String[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var shortName=from  d in Arr.Select((name,index)=> new {Name=name,Index=index})
            //              where d.Name.Length < d.Index
            //              select d;
            //foreach (var n in shortName) Console.WriteLine($"{n.Name} -{n.Index}");
            #endregion
            //LINQ - Ordering Operators
            #region question_1
            //var SortedProduct=from p in ListGenerator.ProductList
            //                   orderby p.ProductName
            //                   select p;
            //foreach(var n in SortedProduct) Console.WriteLine(n);
            #endregion
            #region question_2
            //String[] Arrs = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortWord=Arrs.OrderBy(w=> w, StringComparer.OrdinalIgnoreCase);
            //foreach(var word  in Arrs) Console.WriteLine(word);
            #endregion
            #region question_3
            //var HighToLow=from  p in ListGenerator.ProductList
            //              orderby p.UnitsInStock descending
            //              select p;
            //foreach(var p in HighToLow) Console.WriteLine(p.UnitsInStock);
            #endregion
            #region question_4
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var sortedDigits = from n in Arr
            //                   orderby n.Length, n
            //                   select n;
            //foreach (var n in sortedDigits) Console.WriteLine(n);
            #endregion
            #region question_5
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result =from f in Arr
            //            orderby f.Length,f.ToLower()
            //            select f;
            //foreach (var f in result) Console.WriteLine(f);
            #endregion
            #region question_6
            //var result = ListGenerator.ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in result) Console.WriteLine($"{item.ProductName}-{item.UnitPrice} - {item.Category}");
            #endregion
            #region question_7
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res = Arr.OrderBy(x => x.Length).ThenByDescending(x => x, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in res) Console.WriteLine($"{item}");
            #endregion
            #region question_8
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var res = Arr.Where(d => d.Length > 1 && d[1] == 'i').Reverse();
            //foreach (var item in res) Console.WriteLine(item);
            #endregion
            //LINQ – Transformation Operators
            #region question_1
            //var res = ListGenerator.ProductList.Select(x => x.ProductName);
            //foreach (var item in res) Console.WriteLine(item);

            #endregion
            #region question_2
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var res = words.Select(x => new
            //{
            //    upper = x.ToUpper(),
            //    lower = x.ToLower(),
            //});
            //foreach (var word in res) Console.WriteLine($"Upper -{word.upper} ,lower - {word.lower}");
            #endregion
            #region question_3
            //var sorted = ListGenerator.ProductList.OrderByDescending(x => x.UnitPrice);
            //foreach ( var item in sorted) Console.WriteLine(item.UnitPrice);
            #endregion
            #region question_4
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var res = from x in Arr
            //          orderby x.Length, x
            //          select x;
            //foreach (var x in Arr) Console.WriteLine(x);
            #endregion
            #region question_5
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res = from w in Arr
            //          orderby w.Length, w.ToLower()
            //          select w;
            //foreach ( var x in Arr ) Console.WriteLine(x);
            #endregion
            #region question_6
            //var res=ListGenerator.ProductList.OrderBy(x => x.Category).ThenByDescending(x=> x.UnitPrice);
            //foreach(var item in res) Console.WriteLine($"{item.Category} --{item.UnitPrice} --{item.ProductName}");
            #endregion
            #region question_7
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res = Arr.OrderBy(x => x.Length).ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in res) Console.WriteLine(item);

            #endregion
            #region question_8
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr.Where(w => w.Length > 1 && w[1] == 'i').Reverse();
            //foreach (var word in result)
            //    Console.WriteLine(word);
            #endregion
        }
    }
}
