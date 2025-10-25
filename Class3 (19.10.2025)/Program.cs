using System.Globalization;

namespace Class3__19._10._2025_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product();
            //Console.WriteLine(product.name);
            Console.WriteLine(product.name.Contains("IpHoNe",StringComparison.OrdinalIgnoreCase));
            CultureInfo.CurrentCulture = new CultureInfo("az");
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            Console.WriteLine(product.qualification.ToUpper());
        }
    }
        
    class Product
    {
        public string name;
        public int price;
        public string qualification;
        public int count;

        public Product()
        {
            name = "Iphone";
            price = 1200;
            qualification = "High";
            count = 1;
        }
    }
}
