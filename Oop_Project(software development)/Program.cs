using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Oop_Project_software_development_
{

    public class Clothing
    {
        public string color;
        public string size;
        public string style;
        public double price;

        public void change_price(double price)
        {
            this.price = price;
            Console.WriteLine(this.price);
        }

        public void calculate_discount(double discount)
        {
            Console.WriteLine(price * (1 - discount));
        }

    }


    public class Shirt : Clothing
    {
        public string long_or_short;

        public void double_price()
        {
            this.price = 2 * this.price;
            Console.WriteLine(this.price);
        }

    }


    public class Pants : Clothing
    {
        public int waist_size;
        public int length;
    }


    public class Blouse : Clothing
    {
        public string country_of_origin;

        public void triple_price()
        {
            this.price = 3 * this.price;
            Console.WriteLine(this.price);
        }

    }


    class Program
    {
        static void Main(string[] args)
        {
            Shirt shirt = new Shirt();
            shirt.color = "red";
            shirt.size = "S";
            shirt.style = "long-sleeve";
            shirt.price = 100;
            shirt.long_or_short = "long";

            shirt.change_price(120);
            shirt.calculate_discount(0.10);
            shirt.double_price();


            Pants pants = new Pants();
            pants.color = "black";
            pants.size = "S";
            pants.style = "jeans";
            pants.price = 150;
            pants.length = 27;
            pants.waist_size = 8;

            pants.change_price(160);
            pants.calculate_discount(0.12);


            Blouse blouse = new Blouse();
            blouse.color = "white";
            blouse.size = "L";
            blouse.style = "sheer blouse";
            blouse.price = 200;
            blouse.country_of_origin = "Egypt";

            blouse.change_price(220);
            blouse.calculate_discount(0.15);
            blouse.triple_price();


            Console.ReadLine();
        }
    }
}
