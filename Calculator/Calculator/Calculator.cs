using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Calculator : Form
    {
        private static int MinusCount = 0;
        private static int PlusCount = 0;
        private static int DivideCount = 0;
        private static int MultiplicationCount = 0;
        private static int pointCount = 0;
        private char Operator {  get; set; }
        public Calculator()
        {
            InitializeComponent();
        }
        private double MinusOperation(string digit)
        {
            var sp = this.txtDisplay.Text.Split('-');
            double frst = Convert.ToDouble(sp[0]);
            double last = Convert.ToDouble(sp[1]);
            double res = frst - last;
            return res;
        }
        private double PluseOperation(string digit)
        {
            var sp = this.txtDisplay.Text.Split('+');
            double first= Convert.ToDouble(sp[0]);
            double second= Convert.ToDouble(sp[1]);
            return (first +second);
        }
        private double MultiplicationOperation(string digit)
        {
            var sp = this.txtDisplay.Text.Split('X');
            double first=Convert.ToDouble(sp[0]);
            double second=Convert.ToDouble(sp[1]);
            return (first * second);
        }
        private double DivideOperation(string digit)
        {
            var sp = this.txtDisplay.Text.Split('/');
            double first = Convert.ToDouble(sp[0]);
            double second = Convert.ToDouble(sp[1]);
            return (first / second);
        }
        private void btnZero_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "0";
        }

        private void btnOne_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "1";
        }

        private void btnTwo_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "2";
        }

        private void btnThree_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "3";
        }

        private void btnPoint_Click(object sender, EventArgs e)
        {
            if (pointCount < 2) 
            {
                this.txtDisplay.Text += ".";
            }
            else
            {
                return;
            }
            pointCount++;
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            this.Operator = '+';
            if (PlusCount < 1)
            {
                this.txtDisplay.Text += "+";
            }
            else
            {
               
                return;
               
            }
            PlusCount++;
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.Operator == '-')
                {
                    double res = this.MinusOperation(this.txtDisplay.Text);
                    this.txtDisplay.Clear();
                    this.txtDisplay.Text = res.ToString();
                    MinusCount = 0;
                }
                else if (this.Operator == '+')
                {
                    double res=this.PluseOperation(this.txtDisplay.Text);
                    this.txtDisplay.Clear();
                    this.txtDisplay.Text= res.ToString();
                    PlusCount = 0;
                }
                else if (this.Operator == '*')
                {
                    double res = this.MultiplicationOperation(this.txtDisplay.Text);
                    this.txtDisplay.Clear();
                    this.txtDisplay.Text=res.ToString();
                    MultiplicationCount = 0;
                }
                else if(this.Operator == '/')
                {
                    double res =this.DivideOperation(this.txtDisplay.Text);
                    this.txtDisplay.Clear();
                    this.txtDisplay.Text = res.ToString();
                    DivideCount = 0;
                }
                pointCount = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Syntax Error",ex.Message);
            }
        }

        private void btnMinus_Click(object sender, EventArgs e)
        {

            this.Operator = '-';
            if (MinusCount < 1)
            {
                this.txtDisplay.Text += "-";
            }
            else
            {
                return;
            }
            MinusCount++;
        }

        private void btnSix_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "6";
        }

        private void btnFive_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "5";
        }

        private void btnFour_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "4";
        }

        private void btnNine_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "9";
        }

        private void btnEight_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "8";
        }

        private void btnSeven_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Text += "7";
        }

        private void btnDivide_Click(object sender, EventArgs e)
        {
            this.Operator = '/';
            if(DivideCount < 1)
            {
                this.txtDisplay.Text += "/";
            }
            else
            {
                return;
            }
            DivideCount++;
        }

        private void btnMultiply_Click(object sender, EventArgs e)
        {
            this.Operator = '*';
            if (MultiplicationCount < 1)
            {
                this.txtDisplay.Text += "X";
            }
            else
            {
                return;
            }
            MultiplicationCount++;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtDisplay.Clear();
            MinusCount= 0;
            PlusCount= 0;
            DivideCount= 0;
            MultiplicationCount= 0;
            pointCount= 0;
        }

        private void btnOff_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        
        private  void btnRemove_Click(object sender, EventArgs e)
        {
            string temp=this.txtDisplay.Text;
            if(temp.Length >0)
            {
                int index = temp.Length - 1;
                this.txtDisplay.Text = temp.Remove(index, 1);
                
            }
        }
    }
}
