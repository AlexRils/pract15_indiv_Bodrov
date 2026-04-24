using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bodrov_pract15_sad3
{
    class Vectors
    {

        public double x1;

        public double y1;

        public double z1;

        public Vectors(double _x1, double _y1, double _z1)
        {
            x1 = _x1;
            y1 = _y1;
            z1 = _z1;
        }




        public static Vectors Plus(Vectors a,  Vectors b) 
        {
            return new Vectors(a.x1 + b.x1, a.y1 + b.y1, a.z1 + b.z1);

        }


        public static Vectors Minus(Vectors a, Vectors b)
        {
            return new Vectors(a.x1 - b.x1, a.y1 - b.y1, a.z1 - b.z1);


        }

        public static double Skalar(Vectors a, Vectors b)
        {
            return a.x1 * b.x1 + a.y1 * b.y1 + a.z1 * b.z1;

        }



        public double Dlinf()
        {
            return Math.Sqrt(x1 * x1 + y1 * y1 + z1 * z1);
        }


        public double CosUgl(Vectors b)
        {

            
            double skalar = x1 * b.x1 + y1 * b.y1 + z1 * b.z1;

            double one = Math.Sqrt(x1 * x1 + y1 * y1 + z1 * z1);
            double two = Math.Sqrt(b.x1 * x1 + b.y1 * y1 + b.z1 * z1);


            if (one != 0 && two !=0)
            {
            return skalar / (one * two);
            }
            else
            {
                
            return 0;
            }

          

        }


    }
}
