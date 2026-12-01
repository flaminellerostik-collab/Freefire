using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private bool ValidateInput()
        {
            int a, b;

            if (!int.TryParse(textBox1.Text, out a) ||
                !int.TryParse(textBox2.Text, out b))
            {
                MessageBox.Show("Введите корректные числа!");
                return false;
            }

            return true;
        }

        private int Sum(int x, int y)
        {
            return x + y;
        }

        private double GetAverage(int x, int y)
        {
            return (x + y) / 2.0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);

            int sum = Sum(a, b);

            labelResult.Text = $"Сумма: {sum}";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            labelResult.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);

            double avg = GetAverage(a, b);

            labelResult.Text = $"Среднее значение: {avg}";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}