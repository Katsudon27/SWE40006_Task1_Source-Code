using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using calculatorCore;
using calculatorAdvanced;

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
            result.Text = coreMath.Add(input1, input2).ToString();
        }

        //Event handler method executed when subtractBtn is clicked
        private void subtractBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            int input2 = int.Parse(inputBox2.Text);
            operatorSign.Text = "-";
            result.Text = coreMath.Subtract(input1, input2).ToString();
        }

        //Event handler method executed when multiplyBtn is clicked
        private void multiplyBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            int input2 = int.Parse(inputBox2.Text);
            operatorSign.Text = "x";
            result.Text = coreMath.Multiply(input1, input2).ToString();
        }

        //Event handler method executed when divideBtn is clicked
        private void divideBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            int input2 = int.Parse(inputBox2.Text);
            operatorSign.Text = "/";
            double divideResult = coreMath.Divide(input1, input2);

            //Guard clause to prevent division by zero
            if (divideResult == double.NaN)
                result.Text = "Error: Input cannot be zero.";
            else
                result.Text = divideResult.ToString("0.##");
        }

        //Event handler method executed when powerBtn is clicked
        private void powerBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            int input2 = int.Parse(inputBox2.Text);
            operatorSign.Text = "^";
            result.Text = advancedMath.Power(input1, input2).ToString();
        }

        //Event handler method executed when sqrRtBtn is clicked
        private void sqrRtBtn_Click(object sender, EventArgs e)
        {
            int input1 = int.Parse(inputBox1.Text);
            operatorSign.Text = "√";
            double sqrRtResult = advancedMath.SquareRoot(input1);

            //Guard clause to prevent runtime error
            if (sqrRtResult == double.NaN)
                result.Text = "Error: Input cannot be negative.";
            else
                result.Text = sqrRtResult.ToString("0.##");
        }
    }
}
