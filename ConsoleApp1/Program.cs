using L2O___D09;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //LINQ - Restriction Operators 
            //Find all products that are out of stock. 
            var productsOutOfStock =ListGenerators.ProductList.Where(i=>i.UnitsInStock==0).ToList();
            foreach (var item in productsOutOfStock)
            {
                Console.WriteLine(item);
            }
            //Find all products that are in stock and cost more than 3.00 per unit. 
            var productsCostMoreThan3 = ListGenerators.ProductList.Where(i => i.UnitsInStock > 0).Where(x => x.UnitPrice > 3).ToList();
            foreach (var item in productsCostMoreThan3)
            {
                Console.WriteLine(item);
            }
            // Returns digits whose name is shorter than their value. 
            string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result = Arr
            .Select((name, i) => i)        
            .Where(i => Arr[i].Length < i); 
            Console.WriteLine(string.Join(", ", result));

            //LINQ - Element Operators 
            //1. Get first Product out of Stock  
            var FirstProduct = ListGenerators.ProductList.FirstOrDefault();
            Console.WriteLine(FirstProduct);

            //2. Produce a Sequence containing the unique first letter from both product and customer names. 
            var FLCN = ListGenerators.ProductList.Select(p => p.ProductName[0])
                                                 .Union(ListGenerators.CustomerList.Select(x => x.CompanyName[0]));
            Console.WriteLine("\nUnion");
            foreach (var letter in FLCN)
            {
                Console.Write(letter + ", ");
            }

            // 3.Create one sequence that contains the common first letter from both product and customer names.
            var FLCNC = ListGenerators.ProductList.Select(p => p.ProductName[0])
                                                 .Intersect(ListGenerators.CustomerList.Select(x => x.CompanyName[0]));
            Console.WriteLine("\nIntersect");
            foreach (var letter in FLCNC)
            {
                Console.Write(letter + ", ");
            }

            //4. Create one sequence that contains the first letters of product names that are not also first letters of customer names. 

            var FLCNE = ListGenerators.ProductList.Select(p => p.ProductName[0])
                                                 .Except(ListGenerators.CustomerList.Select(x => x.CompanyName[0]));
            Console.WriteLine("\nExcept");
            foreach (var letter in FLCNE)
            {
                Console.Write(letter + ", ");
            }

            //5. Create one sequence that contains the last Three Characters in each names of all customers and products, including any duplicates 
            var result2 = ListGenerators.ProductList
                 .Select(p => p.ProductName)           
                 .Concat(ListGenerators.CustomerList
                 .Select(c => c.CompanyName))         
                 .Select(name => name.Length >= 3 ? name.Substring(name.Length - 3) : name);
            Console.WriteLine("\n  last Three Characters in each names");
            foreach (var letter in result2)
            {
                Console.Write(letter + ", ");
            }
            //LINQ - Aggregate Operators 
            //1. Uses Count to get the number of odd numbers in the array 
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            Console.WriteLine("\n  Count of odd numbers");
            var result3 = Arr2.Count(x => x % 2 == 1);
            Console.WriteLine(result3);
            //2. Return a list of customers and how many orders each has. 
            Console.WriteLine("\n  Count of orders and customers names");
            var result4 = ListGenerators.CustomerList.Select(c => new
            {
                CustomerName = c.CompanyName,
                OrdersCount = c.Orders.Count()
            });
            foreach (var item in result4)
            {
                Console.WriteLine($"{item.CustomerName} - {item.OrdersCount} orders");
            }
            //3. Return a list of categories and how many products each has 
            Console.WriteLine("\n  Count of categories and productsCount");
            var result5 = ListGenerators.ProductList.Select(c => new
            {
                categories = c.Category,
                productsCount = c.ProductID
            });
            foreach (var item in result5)
            {
                Console.WriteLine($"{item.categories} - {item.productsCount} products");
            }
            //4. Get the total of the numbers in an array. 
            int[] Arr3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            Console.WriteLine("\nCount of Numbers in the array:");
            Console.WriteLine(Arr3.Length);
            //5. Get the total number of characters of all words in dictionary_english.txt
            //(Read dictionary_english.txt into Array of String First). 
            string[] words = File.ReadAllLines(@"D:\ITI 2025\LinQ\Lab\dictionary_english.txt");
            int totalChars = words.Sum(w => w.Length);
            Console.WriteLine("Total number of characters = " + totalChars);
            //6. Get the total units in stock for each product category. 
            var result6 = ListGenerators.ProductList
                                        .GroupBy(p => p.Category)                           
                                        .Select(g => new
                                        {
                                            Category = g.Key,                              
                                            TotalUnits = g.Sum(p => p.UnitsInStock)         
                                        });
            Console.WriteLine("total units in stock for each product category");
            foreach (var item in result6)
            {
                Console.WriteLine($"{item.Category} => {item.TotalUnits} units");
            }
            //7. Get the length of the shortest word in dictionary_english.txt
            //(Read dictionary_english.txt into Array of String First). 
            int shortestLength = words.Min(w => w.Length);
            Console.WriteLine("Length of the shortest word = " + shortestLength);
            //8. Get the cheapest price among each category's products 
            var result8 = ListGenerators.ProductList
                                        .GroupBy(p => p.Category)                     
                                        .Select(g => new
                                        {
                                            Category = g.Key,                         
                                            CheapestPrice = g.Min(p => p.UnitPrice)   
                                        });

            foreach (var item in result8)
            {
                Console.WriteLine($"{item.Category} => {item.CheapestPrice}");
            }
            //10. Get the length of the longest word in dictionary_english.txt
            //(Read dictionary_english.txt into Array of String First). 
            int longesttLength = words.Max(w => w.Length);
            Console.WriteLine("Length of the longest word = " + longesttLength);
            //11. Get the most expensive price among each category's products. 
            var result9 = ListGenerators.ProductList
                                        .GroupBy(p => p.Category)
                                        .Select(g => new
                                        {
                                            Category = g.Key,
                                            expensivePrice = g.Max(p => p.UnitPrice)
                                        });

            foreach (var item in result9)
            {
                Console.WriteLine($"{item.Category} => {item.expensivePrice}");
            }
            //12. Get the products with the most expensive price in each category.
            Console.WriteLine("===========================================================");
            var result10 = ListGenerators.ProductList
                                            .GroupBy(p => p.Category)
                                            .SelectMany(g =>
                                            {
                                                var maxPrice = g.Max(p => p.UnitPrice);
                                                return g.Where(p => p.UnitPrice == maxPrice)
                                                        .Select(p => new { g.Key, p.ProductName, p.UnitPrice });
                                            });

            foreach (var item in result10)
            {
                Console.WriteLine($"{item.Key} => {item.ProductName} ({item.UnitPrice})");
            }
            //13. Get the average length of the words in dictionary_english.txt
            //(Read dictionary_english.txt into Array of String First). 
            Console.WriteLine("===========================================================");
            double averageLength = words.Average(w => w.Length);
            Console.WriteLine($"Average word length = {averageLength}");
            Console.WriteLine("===========================================================");
            //14. Get the average price of each category's products. 
            var result11 = ListGenerators.ProductList
                                        .GroupBy(p => p.Category)
                                        .Select(g => new
                                        {
                                            Category = g.Key,
                                            AveragePrice = g.Average(p => p.UnitPrice)
                                        });

            foreach (var item in result11)
            {
                Console.WriteLine($"{item.Category} => {item.AveragePrice}");
            }
            //LINQ - Ordering Operators 
            //1. Sort a list of products by name 
            Console.WriteLine("===========================================================");
            var result12 = ListGenerators.ProductList.OrderBy(x => x.ProductName).ToList();
            foreach (var item in result12)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //2. Uses a custom comparer to do a case-insensitive sort of the words in an array. 
            string[] Arr4 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            Array.Sort(Arr4, StringComparer.OrdinalIgnoreCase);

            foreach (var word in Arr4)
            {
                Console.WriteLine(word);
            }
            Console.WriteLine("===========================================================");
            //3. Sort a list of products by units in stock from highest to lowest. 
            var result13 = ListGenerators.ProductList.OrderByDescending(x => x.UnitsInStock).ToList();
            foreach(var item in result13)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself. 
            string[] Arr5 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result14 = Arr5.OrderBy(x=>x.Length).ThenBy(x=>x).ToList();
            foreach (var item in result14)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //5. Sort first by word length and then by a case-insensitive sort of the words in an array. 
            string[] words1 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result15 = words1.OrderBy(x => x.Length).ThenBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var item in result15)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //6. Sort a list of products, first by category, and then by unit price, from highest to lowest. 
            var result16=ListGenerators.ProductList.OrderBy(x=>x.Category).ThenByDescending(z=>z.UnitPrice).ToList();
            foreach (var item in result16)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //7. Sort first by word length and then by a case-insensitive descending sort of the words in an array. 
            string[] Arr6 = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            var result17 = words1.OrderBy(x => x.Length).ThenByDescending(x => x, StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var item in result17)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //8. Create a list of all digits in the array whose second letter is 'i'
            //that is reversed from the order in the original array. 
            string[] Arr7 = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            var result18 = Arr7.Where(x => x.Length>1 && x[1]=='i').Reverse().ToList();
            foreach (var item in result18) 
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //LINQ - Partitioning Operators 
            //1. Get the first 3 orders from customers in Washington 
            var result19 = ListGenerators.CustomerList.Where(x => x.City == "Washington").Take(3).ToList();
            foreach (var item in result19)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //2. Get all but the first 2 orders from customers in Washington. 
            var result20 = ListGenerators.CustomerList.Where(x => x.City == "Washington").SelectMany(g => g.Orders).Skip(2).ToList();
            foreach (var item in result20)
            {
                Console.WriteLine(item);
            }
            Console.WriteLine("===========================================================");
            //3. Return elements starting from the beginning of the array until a number
            //is hit that is less than its position in the array. 
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result21 = numbers.TakeWhile((num, index) => num >= index);
            foreach (var n in result21)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("===========================================================");
            //4. Get the elements of the array starting from the first element divisible by 3. 
            int[] numbers2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result22=numbers2.Where(x=>x%3 == 0).ToList();
            foreach (var n in result22)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("===========================================================");
            //5. Get the elements of the array starting from the first element less than its position. 
            int[] numbers3 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var result23 = numbers3.SkipWhile((num, index) => num >= index);

            foreach (var n in result23)
            {
                Console.WriteLine(n);
            }
            Console.WriteLine("===========================================================");
            //LINQ - Projection Operators
            //1
            var names = ListGenerators.ProductList.Select(p => new { p.ProductName });
            foreach (var name in names)
            {
                Console.WriteLine(name.ProductName);
            }
            //2
            var products = ListGenerators.ProductList.Select(p => new { upper = p.ProductName.ToUpper(), lower = p.ProductName.ToLower() });
            foreach (var product in products)
            {
                Console.WriteLine($"upper :{product.upper} , lower :{product.lower} ");
            }
            //3
            var productslist = ListGenerators.ProductList
                                    .Select(p => new
                                    {
                                        p.ProductName,
                                        Price = p.UnitPrice,
                                        Instock = p.UnitsInStock
                                    });
            foreach (var product in productslist)
            {
                Console.WriteLine($"name :{product.ProductName} , price :{product.Price} , stock : {product.Instock} ");
            }
            //4
            Console.WriteLine("==================================================");
            int[] Arrints = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var resultArr = Arrints
                        .Select((value, i) => new
                        {
                            Number = value,
                            InPlace = value == i
                        });
            foreach (var item in resultArr)
            {
                Console.WriteLine($"{item.Number} in place : {item.InPlace}");
            }
            //5
            Console.WriteLine("==================================================");
            int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            int[] numbersB = { 1, 3, 5, 7, 8 };
            var resultAB = numbersA
                .SelectMany(a => numbersB
                    .Where(b => a < b)
                    .Select(b => new { A = a, B = b }));
            foreach (var pair in resultAB)
            {
                Console.WriteLine($"{pair.A} < {pair.B}");
            }
            //6
            Console.WriteLine("==================================================");
            var smallOrders = ListGenerators.CustomerList
                .SelectMany(c => c.Orders)
                .Where(o => o.Total < 500.00m);

            foreach (var order in smallOrders)
            {
                Console.WriteLine($"OrderID: {order.OrderID}, Total: {order.Total}");
            }
            //7
            Console.WriteLine("==================================================");

            var recentOrders = ListGenerators.CustomerList
            .SelectMany(c => c.Orders)
            .Where(o => o.OrderDate.Year >= 1998);

            foreach (var order in recentOrders)
            {
                Console.WriteLine($"OrderID: {order.OrderID}, Date: {order.OrderDate}");
            }
            //LINQ - Quantifiers

            //1
            var dic = File.ReadAllLines(@"D:\ITI 2025\LinQ\Lab\dictionary_english.txt");
            var flag = dic.Any(w => w.Contains("ei"));
            if (flag)
            {
                Console.WriteLine("there are words that contain ei");
            }
            else
            {
                Console.WriteLine("no words contains ei");
            }
            //2
            Console.WriteLine("==============================================");

            var result24 = ListGenerators.ProductList
                        .GroupBy(p => p.Category)
                        .Where(g => g.Any(prod => prod.UnitsInStock == 0))
                        .Select(g =>
                        {
                            return new { category = g.Key, products = g.ToList() };
                        });

            foreach (var item in result24)
            {

                Console.WriteLine("out of stock:" + item.category);
                foreach (var prod in item.products)
                {
                    Console.WriteLine(prod);
                }
            }

            //3
            Console.WriteLine("==============================================");

            var result26 = ListGenerators.ProductList
                       .GroupBy(p => p.Category)
                       .Where(g => g.All(prod => prod.UnitsInStock > 0))
                       .Select(g =>
                       {
                           return new { category = g.Key, products = g.ToList() };
                       });

            foreach (var item in result26)
            {

                Console.WriteLine("in stock:" + item.category);
                foreach (var prod in item.products)
                {
                    Console.WriteLine(prod);
                }
            }
            //Grouping Operators
            //-1
            var numbers8 = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };

            var groups = numbers8.GroupBy(n => n % 5);
            foreach (var group in groups)
            {

                Console.WriteLine("Remainder : " + group.Key);
                Console.WriteLine(string.Join(',', group));
                Console.WriteLine("--------------");
            }

            Console.WriteLine("==============================================");
            //2
            var wordss = File.ReadAllLines(@"D:\ITI 2025\LinQ\Lab\dictionary_english.txt");
            var group1 = words
            .GroupBy(w => w[0])
            .OrderBy(g => g.Key);

            foreach (var group in group1)
            {
                Console.WriteLine($"Words starting with '{group.Key}':");
                Console.WriteLine(string.Join(", ", group));
                Console.WriteLine("==============================================");
            }

            Console.WriteLine("==============================================");
            //3
            string[] Arr8 = { "from   ", " salt", " earn ", "  last   ", " near ", " form  " };
            var group2 = Arr8
            .Select(w => w.Trim())
            .GroupBy(w => String.Concat(w.OrderBy(c => c)));
            foreach (var group in group2)
            {
                Console.WriteLine($"{string.Join(", ", group)}");
            }
        }
    }
}
