using day10_G01;

namespace LinqAssignmentDay02
{
    class Program
    {
        static void Main()
        {
            #region problem 1
            //var outOfStockProducts = ListGenerators.ProductList
            //                                .Where(p => p.UnitsInStock == 0);

            //foreach (var product in outOfStockProducts)
            //{
            //    Console.WriteLine(product.ProductName);
            //}

            ////========================================================
            //var expensiveInStockProducts = ListGenerators.ProductList
            //                                  .Where(p => p.UnitsInStock > 0
            //                                           && p.UnitPrice > 3.00m);

            //foreach (var product in expensiveInStockProducts)
            //{
            //    Console.WriteLine($"{product.ProductName} - {product.UnitPrice}");
            //}
            ////=========================================================================

            //string[] Arr =
            //{ "zero", "one", "two", "three", "four",
            //"five", "six", "seven", "eight", "nine"
            //};

            //var result = Arr.Where((digit, index) => digit.Length < index);

            //foreach (var digit in result)
            //{
            //    Console.WriteLine(digit);
            //}
            #endregion
            //=========================================================================
            #region problem 2
            //var firstOutOfStock = ListGenerators.ProductList
            //                             .First(p => p.UnitsInStock == 0);

            //Console.WriteLine(firstOutOfStock.ProductName);
            ////=========================================================================

            //var expensiveProduct = ListGenerators.ProductList
            //                          .FirstOrDefault(p => p.UnitPrice > 1000m);

            //if (expensiveProduct != null)
            //    Console.WriteLine(expensiveProduct.ProductName);
            //else
            //    Console.WriteLine("No product found");
            ////=========================================================================

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var secondNumberGreaterThan5 = Arr
            //                               .Where(n => n > 5)
            //                               .Skip(1)
            //                               .First();

            //Console.WriteLine(secondNumberGreaterThan5); 
            #endregion
            //=========================================================================
            #region problem 3
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int oddCount = Arr.Count(n => n % 2 != 0);

            //Console.WriteLine(oddCount);
            ////=========================================================================
            //var customersOrdersCount = ListGenerators.CustomerList
            //    .Select(c => new
            //    {
            //        c.Name,
            //        OrdersCount = c.Orders.Count()
            //    });

            //foreach (var item in customersOrdersCount)
            //{
            //    Console.WriteLine($"{item.Name} - {item.OrdersCount}");
            //}
            ////=========================================================================
            //var categoriesProductsCount = ListGenerators.ProductList
            //  .GroupBy(p => p.Category)
            //  .Select(g => new
            //  {
            //      Category = g.Key,
            //      ProductsCount = g.Count()
            //  }); 
            #endregion
            //=========================================================================
            #region problem 4
            //var sortedByName = ListGenerators.ProductList
            //    .OrderBy(p => p.ProductName);

            //foreach (var p in sortedByName)
            //{
            //    Console.WriteLine(p.ProductName);
            //}
            ////=========================================================================
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedIgnoreCase = Arr
            //    .OrderBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedIgnoreCase)
            //{
            //    Console.WriteLine(word);
            //}
            ////=========================================================================
            //var sortedByStockDesc = ListGenerators.ProductList
            //    .OrderByDescending(p => p.UnitsInStock);

            //foreach (var p in sortedByStockDesc)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            //}
            ////=========================================================================
            //string[] Arr2 = { "zero", "one", "two", "three", "four",
            //      "five", "six", "seven", "eight", "nine" };

            //var sortedDigits = Arr2
            //    .OrderBy(d => d.Length)
            //    .ThenBy(d => d);

            //foreach (var digit in sortedDigits)
            //{
            //    Console.WriteLine(digit);
            //}
            ////=========================================================================
            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = words
            //    .OrderBy(w => w.Length)
            //    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedWords)
            //{
            //    Console.WriteLine(word);
            //}
            ////=========================================================================
            //var sortedProducts = ListGenerators.ProductList
            //   .OrderBy(p => p.Category)
            //   .ThenByDescending(p => p.UnitPrice);

            //foreach (var p in sortedProducts)
            //{
            //    Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            //}
            ////=========================================================================
            //string[] Arr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedDesc = Arr3
            //    .OrderBy(w => w.Length)
            //    .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedDesc)
            //{
            //    Console.WriteLine(word);
            //}
            ////=========================================================================
            //string[] Arr4 = { "zero", "one", "two", "three", "four",
            //      "five", "six", "seven", "eight", "nine" };

            //var result = Arr4
            //    .Where(d => d.Length > 1 && d[1] == 'i')
            //    .Reverse();

            //foreach (var digit in result)
            //{
            //    Console.WriteLine(digit);
            //} 
            #endregion
            //=========================================================================
            #region Problem 5
            //var productNames = ListGenerators.ProductList
            //       .Select(p => p.ProductName);

            //foreach (var name in productNames)
            //{
            //    Console.WriteLine(name);
            //}
            ////=========================================================================
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var upperLower = words
            //    .Select(w => new
            //    {
            //        Upper = w.ToUpper(),
            //        Lower = w.ToLower()
            //    });

            //foreach (var item in upperLower)
            //{
            //    Console.WriteLine($"{item.Upper} - {item.Lower}");
            //}
            ////=========================================================================
            //var productInfo = ListGenerators.ProductList
            //   .Select(p => new
            //   {
            //       p.ProductName,
            //       p.Category,
            //       Price = p.UnitPrice
            //   });

            //foreach (var p in productInfo)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.Category} - {p.Price}");
            //}
            ////=========================================================================
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr
            //    .Select((number, index) => new
            //    {
            //        Number = number,
            //        InPlace = number == index
            //    });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Number}: {item.InPlace}");
            //}
            ////=========================================================================
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = numbersA
            //    .SelectMany(a => numbersB
            //        .Where(b => a < b)
            //        .Select(b => new { A = a, B = b }));

            //Console.WriteLine("Pairs where a < b:");

            //foreach (var pair in pairs)
            //{
            //    Console.WriteLine($"{pair.A} is less than {pair.B}");
            //}
            ////=========================================================================
            //var smallOrders = ListGenerators.CustomerList
            //   .SelectMany(c => c.Orders)
            //   .Where(o => o.Total < 500);

            //foreach (var order in smallOrders)
            //{
            //    Console.WriteLine(order.Id);
            //}
            ////=========================================================================
            //var recentOrders = ListGenerators.CustomerList
            //   .SelectMany(c => c.Orders)
            //   .Where(o => o.OrderDate.Year >= 1998);

            //foreach (var order in recentOrders)
            //{
            //    Console.WriteLine($"{order.Id} - {order.OrderDate}");
            //} 
            #endregion
            //=========================================================================
            #region problem 6
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //int oddCount = Arr.Count(n => n % 2 != 0);

            //Console.WriteLine(oddCount);
            ////=========================================================================
            //var customersOrdersCount = ListGenerators.CustomerList
            //   .Select(c => new
            //   {
            //   c.Name,
            //   OrdersCount = c.Orders.Count()
            //   });
            ////=========================================================================
            //var categoriesProductsCount = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .Select(g => new
            //   {
            //   Category = g.Key,
            //   ProductsCount = g.Count()
            //   });
            ////=========================================================================
            //int total = Arr.Sum();

            //Console.WriteLine(total);
            ////=========================================================================
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //int totalChars = words.Sum(w => w.Length);

            //Console.WriteLine(totalChars);
            ////=========================================================================
            //var totalUnitsPerCategory = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .Select(g => new
            //   {
            //    Category = g.Key,
            //    TotalUnits = g.Sum(p => p.UnitsInStock)
            //   });
            ////=========================================================================
            //int shortestLength = words.Min(w => w.Length);

            //Console.WriteLine(shortestLength);
            ////=========================================================================
            //var cheapestPricePerCategory = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .Select(g => new
            //   {
            //    Category = g.Key,
            //    CheapestPrice = g.Min(p => p.UnitPrice)
            //   });
            ////=========================================================================
            //var cheapestProducts = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .SelectMany(g =>
            //   {
            //    var minPrice = g.Min(p => p.UnitPrice);
            //    return g.Where(p => p.UnitPrice == minPrice);
            //   });
            ////=========================================================================
            //int longestLength = words.Max(w => w.Length);

            //Console.WriteLine(longestLength);
            ////=========================================================================
            //var mostExpensivePerCategory = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .Select(g => new
            //   {
            //   Category = g.Key,
            //   MaxPrice = g.Max(p => p.UnitPrice)
            //   });
            ////=========================================================================
            //var mostExpensiveProducts = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .SelectMany(g =>
            //   {
            //    var maxPrice = g.Max(p => p.UnitPrice);
            //    return g.Where(p => p.UnitPrice == maxPrice);
            //   });
            ////=========================================================================
            //double averageLength = words.Average(w => w.Length);

            //Console.WriteLine(averageLength);
            ////=========================================================================
            //var averagePricePerCategory = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .Select(g => new
            //   {
            //    Category = g.Key,
            //    AveragePrice = g.Average(p => p.UnitPrice)
            //   }); 
            #endregion
            //=========================================================================
            #region Problem 7
            //var sortedByName = ListGenerators.ProductList
            //   .OrderBy(p => p.ProductName);

            //foreach (var p in sortedByName)
            //{
            //    Console.WriteLine(p.ProductName);
            //}
            ////=========================================================================
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedIgnoreCase = Arr
            //    .OrderBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedIgnoreCase)
            //{
            //    Console.WriteLine(word);
            //}
            ////=========================================================================
            //var sortedByStockDesc = ListGenerators.ProductList
            //   .OrderByDescending(p => p.UnitsInStock);

            //foreach (var p in sortedByStockDesc)
            //{
            //    Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");
            //}
            ////=========================================================================
            //string[] digits = { "zero", "one", "two", "three", "four",
            //        "five", "six", "seven", "eight", "nine" };

            //var sortedDigits = digits
            //    .OrderBy(d => d.Length)
            //    .ThenBy(d => d);

            //foreach (var digit in sortedDigits)
            //{
            //    Console.WriteLine(digit);
            //}
            ////=========================================================================
            //string[] Arr2 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = Arr2
            //    .OrderBy(w => w.Length)
            //    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedWords)
            //{
            //    Console.WriteLine(word);
            //}
            ////=========================================================================
            //var sortedProducts = ListGenerators.ProductList
            //   .OrderBy(p => p.Category)
            //   .ThenByDescending(p => p.UnitPrice);

            //foreach (var p in sortedProducts)
            //{
            //    Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");
            //}
            ////=========================================================================
            //string[] Arr3 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedDesc = Arr3
            //    .OrderBy(w => w.Length)
            //    .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in sortedDesc)
            //{
            //    Console.WriteLine(word);
            //} 
            #endregion
            //=========================================================================
            #region problem 8
            //var first3OrdersWA = ListGenerators.CustomerList
            //   .Where(c => c.Country == "WA")
            //   .SelectMany(c => c.Orders)
            //   .Take(3);

            //foreach (var order in first3OrdersWA)
            //{
            //    Console.WriteLine($"{order.Id} - {order.Id}");
            //}
            ////=========================================================================
            //var skip2OrdersWA = ListGenerators.CustomerList
            //   .Where(c => c.Country == "WA")
            //   .SelectMany(c => c.Orders)
            //   .Skip(2);

            //foreach (var order in skip2OrdersWA)
            //{
            //    Console.WriteLine($"{order.Id} - {order.Id}");
            //}
            ////=========================================================================
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers
            //    .TakeWhile((n, index) => n >= index);

            //foreach (var n in result)
            //{
            //    Console.WriteLine(n);
            //}
            ////=========================================================================
            //var startDiv3 = numbers
            //   .SkipWhile(n => n % 3 != 0);

            //foreach (var n in startDiv3)
            //{
            //    Console.WriteLine(n);
            //}
            ////=========================================================================
            //var startLessThanIndex = numbers
            //    .SkipWhile((n, index) => n >= index);

            //foreach (var n in startLessThanIndex)
            //{
            //    Console.WriteLine(n);
            //} 
            #endregion
            //=========================================================================
            #region Problem 9
            //var first3OrdersWA = ListGenerators.CustomerList
            //       .Where(c => c.Country == "WA")
            //       .SelectMany(c => c.Orders)
            //       .Take(3);

            //foreach (var order in first3OrdersWA)
            //{
            //    Console.WriteLine($"{order.Id} - {order.Id}");
            //}
            ////=========================================================================
            //var skip2OrdersWA = ListGenerators.CustomerList
            //   .Where(c => c.City == "WA")
            //   .SelectMany(c => c.Orders)
            //   .Skip(2);

            //foreach (var order in skip2OrdersWA)
            //{
            //    Console.WriteLine($"{order.Id} - {order.Id}");
            //}
            ////=========================================================================
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var takeUntilLessThanIndex = numbers
            //    .TakeWhile((n, index) => n >= index);

            //foreach (var n in takeUntilLessThanIndex)
            //{
            //    Console.WriteLine(n);
            //}
            ////=========================================================================
            //var startFromDiv3 = numbers
            //   .SkipWhile(n => n % 3 != 0);

            //foreach (var n in startFromDiv3)
            //{
            //    Console.WriteLine(n);
            //}
            ////=========================================================================
            //var startFromLessThanIndex = numbers
            //   .SkipWhile((n, index) => n >= index);

            //foreach (var n in startFromLessThanIndex)
            //{
            //    Console.WriteLine(n);
            //} 
            #endregion
            //=========================================================================
            #region Problem 10
            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //bool anyContainsEi = words.Any(w => w.Contains("ei"));

            //Console.WriteLine(anyContainsEi ? "Yes" : "No");
            ////=========================================================================
            //var categoriesWithOutOfStock = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .Where(g => g.Any(p => p.UnitsInStock == 0));

            //foreach (var g in categoriesWithOutOfStock)
            //{
            //    Console.WriteLine($"Category: {g.Key}");
            //    foreach (var p in g)
            //    {
            //        Console.WriteLine($"  {p.ProductName} - {p.UnitsInStock}");
            //    }
            //}
            ////=========================================================================
            //var categoriesAllInStock = ListGenerators.ProductList
            //   .GroupBy(p => p.Category)
            //   .Where(g => g.All(p => p.UnitsInStock > 0));

            //foreach (var g in categoriesAllInStock)
            //{
            //    Console.WriteLine($"Category: {g.Key}");
            //    foreach (var p in g)
            //    {
            //        Console.WriteLine($"  {p.ProductName} - {p.UnitsInStock}");
            //    }
            //} 
            #endregion
            //=========================================================================



        }
    }
}
