using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Basic_Calculator
{
    public partial class Calculator : Form
    {
        public Calculator()
        {
            InitializeComponent();
            
        }
        double num1 = 0;
        string op = "";

        private void btn7_Click(object sender, EventArgs e)
        {
            int num = 7;
            txtDisplay.Text += num;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            int num = 8;
            txtDisplay.Text += num;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            int num = 9;
            txtDisplay.Text += num;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            int num = 4;
            txtDisplay.Text += num;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            int num = 5;
            txtDisplay.Text += num;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            int num = 6;
            txtDisplay.Text += num;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            int num = 1;
            txtDisplay.Text += num;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            int num = 2;
            txtDisplay.Text += num;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            int num = 3;
            txtDisplay.Text += num;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            int num = 0;
            txtDisplay.Text += num;
        }

        private void btn00_Click(object sender, EventArgs e)
        {
            string num = "00";
            txtDisplay.Text += num;
        }

        private void btnDot_Click(object sender, EventArgs e)
        {
            string dot = ".";
            txtDisplay.Text += dot;
        }

        private void btnSum_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtDisplay.Text);
            op = "+";
            txtDisplay.Clear();
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
          
                double num2 = Convert.ToDouble(txtDisplay.Text);
                double result = 0;

                if (op == "+")
                {
                    result = num1 + num2;
                }

                else if(op == "-")
                {
                    result = num1 - num2;
                }

                else if(op == "*")
                {
                    result = num1 * num2;
                }
                else if( op == "/")
                {
                    result = num1 / num2;
                }

                else if(op == "%")
                {
                //result = num1 % num2;
                result =( num1 * num2) / 100;
                }

                    txtDisplay.Text = result.ToString();
            }
        

        private void btnAC_Click(object sender, EventArgs e)
        {
            txtDisplay.Clear();
        }

        private void btnSub_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtDisplay.Text);
            op = "-";
            txtDisplay.Clear();
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtDisplay.Text);
            op = "*";
            txtDisplay.Clear();
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtDisplay.Text);
            op = "/";
            txtDisplay.Clear();
        }

        private void btnMod_Click(object sender, EventArgs e)
        {
            num1 = Convert.ToDouble(txtDisplay.Text);
            op = "%";
            txtDisplay.Clear();
        }
    }
}
