namespace ConsoleApp5
{
    internal class Program
    {
        #region Question 3
        //static void PrintWelcomeMessage()
        //{
        //Console.WriteLine("Welcome to the Library!");
        //}
        #endregion

        #region Question 4 Method

        //static void PrintBookTitle(string title)
        //{
        //Console.WriteLine("Book title: " + title);
        //}

        #endregion

        #region Question 5 

        //static void AddBonusPages(int pages)
        //{
        //pages = pages + 50;
        //}
        #endregion

        #region Question 6 

        //static void ApplyDiscount(double[] prices)
        //{
        //prices[0] = prices[0] - 5;
        //}

        #endregion

        #region Question 7 

        //static void AddBonusPagesByRef(ref int pages)
        //{
        //pages = pages + 50;
        //}

        #endregion

        #region Question 8 

        //static void ReplaceArray(ref double[] prices)
        //{
        //prices = new double[] { 10.0, 12.5, 15.0 };
        //}
        #endregion

        #region Question 9 

        //static bool TryGetPrice(string title, out double price)
        //{
        //if (title == "Clean Code")
        //{
        //price = 25.5;
        //return true;
        //}
        //else
        //{
        //price = 0;
        //return false;
        //}
        //}
        #endregion

        #region Question 10

        //static void PrintBookInfo(string title, int pages = 300)
        //{
        //Console.WriteLine("Book title: " + title);
        //Console.WriteLine("Pages: " + pages);
        //}
        #endregion

        #region Question 12 

        //static void PrintAllTitles(params string[] titles)
        //{
            //for (int i = 0; i < titles.Length; i++)
            //{
                //Console.WriteLine(titles[i]);
            //}
        //}

        #endregion
        static void Main(string[] args)
        {

            #region Question 1
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion

            #region Question 2
            //int[,] shelfCopies =
            //{
            //{ 3, 5 },
            //{ 1, 4 }
            //};
            //Console.WriteLine(shelfCopies[1, 0]);
            #endregion

            #region Question 3

            //PrintWelcomeMessage();

            #endregion

            #region Question 4

            //PrintBookTitle("Clean Code");

            #endregion

            #region Question 5

            //int pages = 400;

            //AddBonusPages(pages);

            //Console.WriteLine(pages);

            // Because pages is passed by value.

            #endregion

            #region Question 6

            //double[] prices2 = { 25.5, 40.0 };

            //ApplyDiscount(prices2);

            //Console.WriteLine(prices2[0]);

            // Because the array is a reference type.

            #endregion

            #region Question 7

            //int pages2 = 400;

            //AddBonusPagesByRef(ref pages2);

            //Console.WriteLine(pages2);

            // Because ref changes the original variable.

            #endregion

            #region Question 8

            //double[] prices3 = { 25.5, 40.0 };

            //ReplaceArray(ref prices3);

            //Console.WriteLine(prices3.Length);

            #endregion


            #region Question 9

            //double price;

            //bool found = TryGetPrice("Clean Code", out price);

            //if (found == true)
            //{
            //Console.WriteLine(price);
            //}

            #endregion

            #region Question 10

            //PrintBookInfo("Clean Code");

            //PrintBookInfo("Clean Code", 400);

            #endregion

            #region Question 11

            //PrintBookInfo(pages: 500, title: "Clean Code");

            #endregion

            #region Question 12

            //PrintAllTitles("Clean Code", "C# Basics", "Java Basics");

            #endregion
        }
    }
}
