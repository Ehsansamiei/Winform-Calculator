using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Calculator.NewFolder1;

namespace Calculator {
    public partial class Form1 : Form {
        int answer = 0;
        int oprator = 0;
        public Form1() {
            InitializeComponent();
        }
        private void Plus_Click(object sender, EventArgs e) {
            answer = int.Parse(txtAnswer.Text);
            txtAnswer.Text = "";
            oprator = 1;
        }
        private void Mines_Click(object sender, EventArgs e) {
            answer = int.Parse(txtAnswer.Text);
            txtAnswer.Text = "";
            oprator = 2;
        }
        private void Times_Click(object sender, EventArgs e) {
            answer = int.Parse(txtAnswer.Text);
            txtAnswer.Text = "";
            oprator = 3;
        }
        private void Division_Click(object sender, EventArgs e) {
            answer = int.Parse(txtAnswer.Text);
            txtAnswer.Text = "";
            oprator = 4;
        }

        private void Equal_Click(object sender, EventArgs e) {
            int ans = 0;
            if (oprator == 1) {
                ans = int.Parse(txtAnswer.Text) + answer;
                txtAnswer.Text = ans.ToString();

            }
            if (oprator == 2) {
                ans = answer - int.Parse(txtAnswer.Text);
                txtAnswer.Text = ans.ToString();

            }
            if (oprator == 3) {
                ans = int.Parse(txtAnswer.Text) * answer;
                txtAnswer.Text = ans.ToString();
            }
            if (oprator == 4) {
                ans = answer / int.Parse(txtAnswer.Text);
                txtAnswer.Text = ans.ToString();
            }
        }


        private void btnClear_Click(object sender, EventArgs e) {
            txtAnswer.Text = "";
            answer = 0;
            oprator = 0;
        }

        private void btnRemove_Click(object sender, EventArgs e) {
            if (txtAnswer.Text != "") {
                txtAnswer.Text = txtAnswer.Text.Substring(0, txtAnswer.Text.Length - 1);
            }
        }

        private void Zero_Click(object sender, EventArgs e) {
            txtAnswer.Text += "0";
        }
        private void btnOne_Click(object sender, EventArgs e) {
            txtAnswer.Text += "1";
        }

        private void btnTwo_Click(object sender, EventArgs e) {
            txtAnswer.Text += "2";
        }

        private void btnThree_Click(object sender, EventArgs e) {
            txtAnswer.Text += "3";
        }

        private void btnFour_Click(object sender, EventArgs e) {
            txtAnswer.Text += "4";
        }

        private void btnFive_Click(object sender, EventArgs e) {
            txtAnswer.Text += "5";
        }

        private void btnSix_Click(object sender, EventArgs e) {
            txtAnswer.Text += "6";
        }

        private void btnSeven_Click(object sender, EventArgs e) {
            txtAnswer.Text += "7";
        }

        private void btnEight_Click(object sender, EventArgs e) {
            txtAnswer.Text += "8";
        }

        private void btnNine_Click(object sender, EventArgs e) {
            txtAnswer.Text += "9";
        }

        private void PlusOrNegative_Click(object sender, EventArgs e) {
            txtAnswer.Text += "-";
        }

        private void Form1_Load(object sender, EventArgs e) {

        }
    }
}
