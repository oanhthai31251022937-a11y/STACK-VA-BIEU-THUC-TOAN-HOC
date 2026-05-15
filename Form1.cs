using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace giaodien_nhom_5
{
    public partial class Form1 : Form
    { 
        public Form1()
        {
            InitializeComponent();
        }
        Stack<double> soStack = new Stack<double>();
        Stack<char> toantuStack = new Stack<char>();
        int dem = 1;
        private int ptutien(char pt)
        {
            if (pt == '+' || pt == '-')
                return 1;

            if (pt == '*' || pt == '/')
                return 2;

            return 0;
        }

        private double Calculate(double a, double b, char op)
        {
            switch (op)
            {
                case '+':
                    return a + b;

                case '-':
                    return a - b;

                case '*':
                    return a * b;

                case '/':
                    {
                        if (b == 0)
                        {
                            MessageBox.Show("Biểu thức không hợp lệ");
                            return 0;
                        }
                        else

                            return a / b;
                    }
                   

                default:
                    return 0;
            }
        }

        private double dgkq(string exp)
        {
            soStack.Clear();
            toantuStack.Clear();

            int i = 0;

            while (i < exp.Length)
            {
                if (exp[i] == ' ')
                {
                    i++;
                    continue;
                }
                else
                {
                    if (char.IsDigit(exp[i]))
                    {
                        string number = "";

                        while (i < exp.Length && (char.IsDigit(exp[i]) || exp[i] == '.'))
                        {
                           
                            number += exp[i];
                             i++;


                        }
                       soStack.Push(double.Parse(number));

                        continue;

                    }
                }

                if (exp[i] == '(') 
                {
                    toantuStack.Push(exp[i]);
                }

                else if (exp[i] == ')') 
                {
                    while (toantuStack.Peek() != '(')
                    {
                        double b = soStack.Pop();
                        double a = soStack.Pop();

                        char op = toantuStack.Pop();

                        soStack.Push(Calculate(a, b, op));
                    }

                    toantuStack.Pop();
                }

                else if ("+-*/".Contains(exp[i]))
                {
                    while (toantuStack.Count > 0 && ptutien(toantuStack.Peek()) >=ptutien(exp[i]))
                    {
                        double b = soStack.Pop();
                        double a = soStack.Pop();

                        char op = toantuStack.Pop();

                        soStack.Push(Calculate(a, b, op));
                    }

                    toantuStack.Push(exp[i]);
                }

                i++;
            }

            while (toantuStack.Count > 0)
            {
                double b = soStack.Pop();
                double a = soStack.Pop();

                char op = toantuStack.Pop();

                soStack.Push(Calculate(a, b, op) );
            }

            return soStack.Pop();
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "7";
            else
                txtBieuThuc.Text += btn7.Text;
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "8";
            else
                txtBieuThuc.Text += btn8.Text;
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "9";
            else
                txtBieuThuc.Text += btn9.Text;
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "4";
            else
                txtBieuThuc.Text += btn4.Text;
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "5";
            else
                txtBieuThuc.Text += btn5.Text;
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "6";
            else
                txtBieuThuc.Text += btn6.Text;
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "1";
            else
                txtBieuThuc.Text += btn1.Text;
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "2";
            else
                txtBieuThuc.Text += btn2.Text;
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "3";
            else
                txtBieuThuc.Text += btn3.Text;
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "0";
            else
                txtBieuThuc.Text += btn0.Text;
        }

        private void btntru_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "-";
            else
                txtBieuThuc.Text += btntru.Text;
        }

        private void btnnhan_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "*";
            else
                txtBieuThuc.Text += btnnhan.Text;
        }

        private void btnchia_Click(object sender, EventArgs e)
        {

            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "/";
            else
                txtBieuThuc.Text += btnchia.Text;
        }

        private void btnbang_Click(object sender, EventArgs e)
        {
            btnTinh.PerformClick();

        }

        private void btncong_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "+";
            else
                txtBieuThuc.Text += btncong.Text;
            
        }

        private void btnmongoac_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = "(";
            else
                txtBieuThuc.Text += btnmongoac.Text;
            
        }

        private void btndongngoac_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text == "0" && txtBieuThuc.Text != null)
                txtBieuThuc.Text = ")";
            else
                txtBieuThuc.Text += btndongngoac.Text;
        }

        private void btnc_Click(object sender, EventArgs e)
        {
            txtBieuThuc.Text = "";
           txtKetQua.Text = "";
        }

        private void btnthapphan_Click(object sender, EventArgs e)
        {
           
                txtBieuThuc.Text += ".";
            
        }

        private void btnon_Click(object sender, EventArgs e)
        {
            txtBieuThuc.Text = "0";
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvHistory.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12, FontStyle.Bold);

            dgvHistory.DefaultCellStyle.Font = new Font("Segoe UI", 11);

            dgvHistory.RowTemplate.Height = 35;

        }

        private void btnTinh_Click(object sender, EventArgs e)
        {
            try
            {
                string bt = txtBieuThuc.Text;
                var kq = new DataTable().Compute(bt, null).ToString();

                txtKetQua.Text = kq;
              
                double result = dgkq(bt);

                txtKetQua.Text =result.ToString("0.00");
                
                lsbsostack.Items.Clear();
                lsbphepStack.Items.Clear();
                lsbsostack.Items.Add(result.ToString("0.00"));

                foreach (char c in bt)
                  {
                    if (char.IsDigit(c))
                        lsbsostack.Items.Add(c.ToString());
                     else if ("+-*/()".Contains(c.ToString()))
                    lsbphepStack.Items.Add(c.ToString());
              }

                 dgvHistory.Rows.Add(dem++,bt,result,DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy"));
            }

            catch (Exception)
            {
                MessageBox.Show("Biểu thức không hợp lệ!","Thông báo");
            }
        }
        
        private void btnBack_Click_1(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text.Length > 0)
            {
                txtBieuThuc.Text =  txtBieuThuc.Text.Substring(0,txtBieuThuc.Text.Length - 1);
            }
        }

        private void btnxoa1_Click(object sender, EventArgs e)
        {
            if (txtBieuThuc.Text.Length > 0)
            {
                txtBieuThuc.Text = txtBieuThuc.Text.Substring(0, txtBieuThuc.Text.Length - 1);
            }
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            txtBieuThuc.Clear();

           txtKetQua.Clear();

            lsbsostack.Items.Clear();
            lsbphepStack.Items.Clear();
            dgvHistory.Rows.Clear();
        }
    }

}

