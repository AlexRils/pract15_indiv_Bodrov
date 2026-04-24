using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace bodrov_pract15_sad2
{
    class Kompleks
    {


        private double a;

        private double b;

        private double c;

        private double d;

        public ArrayList list = new ArrayList();


        public Kompleks(double _a, double _b, double _c, double _d)
        {
            a = _a;
            b = _b;
            c = _c;
            d = _d;
        }



        public void Plus()
        {
            double deistv = a + c;

            double mnim = b + d;

            list.Add(deistv);
            list.Add(mnim);

            Console.WriteLine("ответ" + deistv + "+" + mnim + "i");
        }

        public void Minus()
        {
            double deistv = a - c;
            double mnim = b - d;

            list.Add(deistv);
            list.Add(mnim);

            Console.WriteLine("ответ" + deistv + "+" + mnim + "i");
        }


        public void Ymn()
        {
            double deistv = a * c - b * d;

            double mnim = a * d + b * c;

            list.Add(deistv);
            list.Add(mnim);

            Console.WriteLine("ответ" + deistv + "+" + mnim + "i");
        }


        public void info()
        {

            var a = list
                .Cast<double>()
                .Select((value, index) => new { value, index })
                .GroupBy(x => x.index / 2)
                .Select(g => g.Select(x => x.value).ToArray());


            foreach (var b in a)
            {
                Console.WriteLine(b[0] + "+" + b[1] + "i");
            }


        }
    }
}
