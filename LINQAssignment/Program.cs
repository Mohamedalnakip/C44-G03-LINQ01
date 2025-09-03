using LINQAssignment.Data;

namespace LinQAssignment;

class Program
{
    static void Main(string[] args)
    {
        #region Transformation Operators

        #region Q1

        /*
         1. Return a sequence of just the names of a list of products.
         */

        // var res = ListGenerator.ProductList?.Select(n => n.ProductName?.Length>0);
        //
        // foreach (var product in res)
        // {
        //     Console.WriteLine(product);
        // }

        #endregion

        #region Q2
        
        /*
         2. Produce a sequence of the uppercase and lowercase versions of each word in the original array
           (Anonymous Types).
         */
        
        // String [] words = {"aPPLE", "BlUeBeRrY", "cHeRry"};
        //
        // var res = words.Select(w => new { upper = w.ToUpper(), lower = w.ToLower() });
        //
        // foreach (var product in res)
        // {
        //     Console.WriteLine(product);
        // }





        #endregion

        #region Q3
        /*
         3. Returns all pairs of numbers from both arrays such that the number from numbersA is less
           than the number from numbersB.
         */

        // int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
        // int[] numbersB = { 1, 3, 5, 7, 8 };
        //
        // var pairs = numbersA
        //     .SelectMany(a => numbersB, (a, b) => new { A = a, B = b })
        //     .Where(pair => pair.A < pair.B);
        //
        // foreach (var pair in pairs)
        // {
        //     Console.WriteLine($"{pair.A} is less than  {pair.B}");
        // }
        #endregion

        #region Q4
        
        /*
         4. Select all orders where the order total is less than 500.00.
         */

        // var res = ListGenerator.CustomerList?.SelectMany(o=>o.Orders).Where(o=>o.Total<500);
        //
        // foreach (var order in res)
        // {
        //  Console.WriteLine(order);
        // }

        #endregion

        #region Q5
        
        /*
         5.Determine if the value of int in an array match their position in the array.
         */

        // int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
        // var result = Arr.Select((value, index) => new
        // {
        //     Value = value,
        //     IsMatch = (value == index)
        // });
        //
        // foreach (var item in result)
        // {
        //     Console.WriteLine($"{item.Value}: {item.IsMatch}");
        // }

        #endregion
        
        #endregion

        #region  Restriction Operators

        #region Q1

         /*
         1. Find all products that are out of stock.
         */
        
         // var outOfStock = ListGenerator.ProductList?.Where(p => p.UnitsInStock == 0);
         //
         // foreach (var product in outOfStock)
         // {
         //  Console.WriteLine(product);
         // }

         #endregion

        #region Q2

         /*
          2. Find all products that are in stock and cost more than 3.00 per unit.
          */
         
         // var expensiveInStock = ListGenerator.ProductList?.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);
         //
         // foreach (var product in expensiveInStock)
         // {
         //  Console.WriteLine(product);
         // }
         #endregion

        #region Q3

         /*
          3.Returns Numbers whose Position is Match their value int[] Arr = {3,4,2,0,1,5,6};
          */
         
         // int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };
         //
         // var matched = Arr.Select((val, index) => new { val, index })
         //  .Where(x => x.val == x.index);
         //
         // foreach (var item in matched)
         // {
         //  Console.WriteLine($"{item.val} at index {item.index}");
         // }

         #endregion

        #region Q4

         /*
          4.Produce a sequence containing some properties of Products, including UnitPrice which is
            renamed to Price in the result
          */
         
         // var productInfo = ListGenerator.ProductList?.Select(p => new
         // {
         //  p.ProductName,
         //  p.Category,
         //  Price = p.UnitPrice
         // });

         #endregion

        #region Q5

         /*
          5.Select all orders where the order was made in 1998 or later.
          */
         
         // var res = ListGenerator.CustomerList.SelectMany(o => o.Orders).Where(o=>o.OrderDate>=new DateTime(1998,01,1));
         //
         // foreach (var order in res)
         // {
         //  Console.WriteLine(order);
         // }

         #endregion
         
        #endregion

        #region Ordering Operators
        
        #region Q1

        /*
         1. Sort a list of products by name
         */
        
        // var sortedByName = ListGenerator.ProductList?.OrderBy(p => p.ProductName);
        //
        // foreach (var item in sortedByName)
        // {
        //  Console.WriteLine(item);
        // }

        #endregion

        #region Q2

        /*
         2. Sort a list of products by units in stock from highest to lowest.
         */

        // var sortedByStock = ListGenerator.ProductList?.OrderByDescending(p => p.UnitsInStock);
        //
        // foreach (var item in sortedByStock)
        // {
        //  Console.WriteLine(item);
        // }
        
        #endregion

        #region Q3

        /*
         3. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
         */
        
        // string[] Arr = { "zero", "one", "two", "three", "four", 
        //  "five", "six", "seven", "eight", "nine" };
        //
        // var sortedDigits = Arr.OrderBy(w => w.Length).ThenBy(w => w);
        //  
        // foreach (var item in sortedDigits)
        // {
        //  Console.WriteLine(item);
        // }

        #endregion

        #region Q4

        /*
         4. Sort a list of products, first by category, and then by unit price, from highest to lowest.
         */
        
        // var sortedByCategoryAndPrice = ListGenerator.ProductList
        //  .OrderBy(p => p.Category)
        //  .ThenByDescending(p => p.UnitPrice);
        //
        // foreach (var item in sortedByCategoryAndPrice)
        // {
        //  Console.WriteLine(item);
        // }

        #endregion

        #region Q5

       /*
        5. Sort first by-word length and then by a case-insensitive descending sort of the words in an
          array.
        */
       
         // String [] Arr = {"aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"};
         //
         // var sortedWords = Arr.OrderBy(w => w.Length)
         //  .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase);
         //
         // foreach (string sortedWord in sortedWords)
         // {
         //  Console.WriteLine(sortedWord);
         // }

        #endregion

        #region Q6

        /*
         6. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in
           the original array.
         */
        
        // string [] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
        //
        //
        // var digitsWithI = Arr.Where(w => w.Length > 1 && w[1] == 'i')
        //  .Reverse();
        //
        // foreach (var se in digitsWithI)
        // {
        //  Console.WriteLine(se);
        // }
        

        #endregion

        
        #endregion
    }
}