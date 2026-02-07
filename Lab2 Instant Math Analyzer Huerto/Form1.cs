using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace InstantMathAnalyzer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            labelResult.Text = "";
            textBox1.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void buttonCalculate_Click(object sender, EventArgs e)
        {
            double num1, num2, num3, num4, num5;

            double.TryParse(textBox1.Text, out num1);
            double.TryParse(textBox2.Text, out num2);
            double.TryParse(textBox3.Text, out num3);
            double.TryParse(textBox4.Text, out num4);
            double.TryParse(textBox5.Text, out num5);

            string abs =
                Math.Abs(num1) + ", " +
                Math.Abs(num2) + ", " +
                Math.Abs(num3) + ", " +
                Math.Abs(num4) + ", " +
                Math.Abs(num5);

            string sqrt =
                Math.Round(Math.Sqrt(num1), 2) + ", " +
                Math.Round(Math.Sqrt(num2), 2) + ", " +
                Math.Round(Math.Sqrt(num3), 2) + ", " +
                Math.Round(Math.Sqrt(num4), 2) + ", " +
                Math.Round(Math.Sqrt(num5), 2);

            string floor =
                Math.Floor(num1) + ", " +
                Math.Floor(num2) + ", " +
                Math.Floor(num3) + ", " +
                Math.Floor(num4) + ", " +
                Math.Floor(num5);

            double max =
                Math.Max(Math.Max(Math.Max(Math.Max(num1,
                num2), num3), num4), num5);

            double min =
                Math.Min(Math.Min(Math.Min(Math.Min(num1,
                num2), num3), num4), num5);

            labelResult.Text =
                "Absolute Values: " + abs + "\n" +
                "Square Roots: " + sqrt + "\n" +
                "Floor Values: " + floor + "\n" +
                "Maximum Value: " + max + "\n" +
                "Minimum Value: " + min;
        }

        private void buttonClear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();

        }
    }
}