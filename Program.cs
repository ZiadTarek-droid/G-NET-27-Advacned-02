namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
{
    new Product { Id=1, Name="Laptop", Category="Electronics", Price=1200, Stock=10 },
    new Product { Id=2, Name="Phone", Category="Electronics", Price=800, Stock=25 },
    new Product { Id=3, Name="T-Shirt", Category="Clothing", Price=30, Stock=100 },
    new Product { Id=4, Name="Jeans", Category="Clothing", Price=60, Stock=50 },
    new Product { Id=5, Name="Chocolate", Category="Food", Price=5, Stock=200 },
    new Product { Id=6, Name="Coffee Beans", Category="Food", Price=15, Stock=80 },
    new Product { Id=7, Name="C# Book", Category="Books", Price=45, Stock=30 },
    new Product { Id=8, Name="Novel", Category="Books", Price=20, Stock=60 },
    new Product { Id=9, Name="Headphones", Category="Electronics", Price=150, Stock=40 },
    new Product { Id=10, Name="Jacket", Category="Clothing", Price=120, Stock=15 }
};
            #region Q1
            static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
            {
                List<Product> result = new();

                foreach (var product in products)
                {
                    if (filter(product))
                    {
                        result.Add(product);
                    }
                }

                return result;
            }
            var electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            var under50 = SearchProducts(catalog, p => p.Price < 50);
            var inStock = SearchProducts(catalog, p => p.Stock > 0);
            var clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            #endregion

            #region Task03:1
            static void PrintReport(List<Product> products, Action<Product> action)
            {
                foreach (var product in products)
                {
                    action(product);
                }
            }
            Console.WriteLine("--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine("\n--- Detailed Report ---");
            PrintReport(catalog, p =>
                Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}")
            );
            #endregion

            #region Task03:2
            static List<T> TransformProducts<T>(List<Product> products, Func<Product, T> transform)
            {
                List<T> result = new();

                foreach (var product in products)
                {
                    result.Add(transform(product));
                }

                return result;
            }
            var summary = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");

            Console.WriteLine("\n--- Summary List ---");
            summary.ForEach(Console.WriteLine);

            var labels = TransformProducts(catalog, p =>
            $"{p.Name}: {(p.Price > 100 ? "Expensive!" : "Affordable")}"
);

            Console.WriteLine("\n--- Price Labels ---");
            labels.ForEach(Console.WriteLine); 
            #endregion


        }
    }
}
