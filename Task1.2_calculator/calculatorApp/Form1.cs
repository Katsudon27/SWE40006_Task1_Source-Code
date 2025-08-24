using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculatorApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //Event handler method executed when addBtn is clicked
        private void addBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            int input2 = int.Parse(inputBox2.Text);
            operatorSign.Text = "+";
            result.Text = (input1 + input2).ToString();
        }

        //Event handler method executed when subtractBtn is clicked
        private void subtractBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            int input2 = int.Parse(inputBox2.Text);
            operatorSign.Text = "-";
            result.Text = (input1 - input2).ToString();
        }

        //Event handler method executed when multiplyBtn is clicked
        private void multiplyBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            int input2 = int.Parse(inputBox2.Text);
            operatorSign.Text = "x";
            result.Text = (input1 * input2).ToString();
        }

        //Event handler method executed when divideBtn is clicked
        private void divideBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            int input2 = int.Parse(inputBox2.Text);
            operatorSign.Text = "/";

            //Guard clause to prevent division by zero
            if (input2 == 0)
                result.Text = "Error: Divide by zero";
            else
                result.Text = ((double)input1 / input2).ToString("0.##");
        }
    }
}
