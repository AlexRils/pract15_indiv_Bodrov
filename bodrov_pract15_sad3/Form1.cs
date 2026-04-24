using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;

namespace bodrov_pract15_sad3
{
    public partial class Form1 : Form
    {

        ArrayList vectors = new ArrayList();

        private Vectors vectorone;

        private Vectors vectortwo;


        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //добавить два веткора
            try
            {
                if (Convert.ToDouble(textBox1.Text) != 0 && Convert.ToDouble(textBox2.Text) != 0 && Convert.ToDouble(textBox3.Text) != 0 &&
                    Convert.ToDouble(textBox4.Text) != 0 && Convert.ToDouble(textBox5.Text) != 0 && Convert.ToDouble(textBox6.Text) != 0 ) 
                    {
                  vectorone = new Vectors(Convert.ToDouble(textBox1.Text), Convert.ToDouble(textBox2.Text), Convert.ToDouble(textBox3.Text));

                    vectortwo = new Vectors(Convert.ToDouble(textBox4.Text), Convert.ToDouble(textBox5.Text), Convert.ToDouble(textBox6.Text));


                    vectors.Add(vectorone);

                vectors.Add(vectortwo);

                label10.Text = "вектора добавлены";

                    button1.Enabled = false;
                    button2.Enabled = true;
                    button3.Enabled = true;
                    button4.Enabled = true;
                    button5.Enabled = true;
                    button6.Enabled = true;

                    }
                    else
                    {
                    label10.Text = "нельзя вводить 0";
                    }
               
                  
            }
            catch
            {
                label10.Text = "Ошибка";
            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            //сложить два вектора

            Vectors res = Vectors.Plus(vectorone, vectortwo);

            label11.Text = "Полученый вектр - " + res.x1 + " ;" + res.y1 + " ;" + res.z1;



        }

        private void button3_Click(object sender, EventArgs e)
        {
            //кнопка вычитания

            Vectors res = Vectors.Minus(vectorone, vectortwo);

            label12.Text = "Полученый вектр - " + res.x1 + " ;" + res.y1 + " ;" + res.z1;



        }

        private void button4_Click(object sender, EventArgs e)
        {
            //вычисление скалярного проихведения

            double res = Vectors.Skalar(vectorone, vectortwo);

            label13.Text = "Полученый вектр - " + res;



        }

        private void button5_Click(object sender, EventArgs e)
        {
            //длина векторов

            double one = vectorone.Dlinf();
            double two = vectorone.Dlinf();

            label14.Text = "One - " + one.ToString("F2") + "\n two - " + two.ToString("F2");


        }

        private void button6_Click(object sender, EventArgs e)
        {
            //КОСИНУС МЕЖДУ УГЛАМИ

            
            double res = vectorone.CosUgl(vectortwo);

            label15.Text = "cos = " + res.ToString("F2");

        }

        private void button7_Click(object sender, EventArgs e)
        {
            label10.Text = "";
            label11.Text = "";
            label12.Text = "";
            label13.Text = "";
            label14.Text = "";
            label15.Text = "";
            button1.Enabled = true;
            button2.Enabled = false;
            button3.Enabled = false;
            button4.Enabled = false;
            button5.Enabled = false;
            button6.Enabled = false;    




        }
    }
}
