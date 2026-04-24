using System;
using System.Collections;

namespace bodrov_pract15_sad2
{
    class Program
    {
        static void Main(string[] args)
        {

            try
            {

                Console.WriteLine("Первое комплексное число");
                Console.WriteLine("Действительная часть - ");
                double a = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Мнимая часть - ");
                double b = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Второе комплексное число");
                Console.WriteLine("Действительная часть - ");
                double c = Convert.ToDouble(Console.ReadLine());

                Console.WriteLine("Мнимая часть - ");
                double d = Convert.ToDouble(Console.ReadLine());

                Kompleks kompleks = new Kompleks(a, b, c, d);


                Console.WriteLine("Добро пожаловать в программу 'комплексные числа' ");

                while (true)
                {
                    Console.WriteLine("1  Сложение");
                    Console.WriteLine("2  Вычитание");
                    Console.WriteLine("3  Умножение");
                    Console.WriteLine("4  вывод резульбатов");
                    Console.WriteLine("5  выйти из программы");
                    int vib = Convert.ToInt32(Console.ReadLine());


                    if (vib == 1)
                    {
                        kompleks.Plus();
                    }
                    else
                    {
                        if (vib == 2)
                        {
                            kompleks.Minus();
                        }
                        else
                        {
                            if (vib == 3)
                            {
                                kompleks.Ymn();
                            }
                            else
                            {
                                if (vib == 4)
                                {
                                    kompleks.info();
                                }
                                else
                                {
                                    if (vib == 5)
                                    {
                                        break;
                                    }
                                    else
                                    {
                                        Console.WriteLine("неверный ввод данных");
                                    }
                                }
                            }
                        }
                    }


                }


            }
            catch
            {
                Console.WriteLine("неверный ввод данных");
            }
        }
    }
}
