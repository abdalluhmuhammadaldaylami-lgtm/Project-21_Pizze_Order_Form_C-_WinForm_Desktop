using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Project_Pizza_C_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        float SelectedCrutPrice()
        {
            if (rbThinkCrust.Checked)
                return Convert.ToSingle(rbThinkCrust.Tag);
            else
                return Convert.ToSingle(rbThinCrust.Tag);
        }

        float CalculateToppingsPrice()
        {
            float TotalPrice = 0;
            if (chkExtraChees.Checked)
                TotalPrice +=Convert.ToSingle(chkExtraChees.Tag);

            if (chkGreenPeppers.Checked)
                TotalPrice += Convert.ToSingle(chkGreenPeppers.Tag);

            if (chkMushrooms.Checked)
                TotalPrice += Convert.ToSingle(chkMushrooms.Tag);

            if (chkOlivess.Checked)
                TotalPrice += Convert.ToSingle(chkOlivess.Tag);

            if (chkOnion.Checked)
                TotalPrice += Convert.ToSingle(chkOnion.Tag);

            if (chkTomaloes.Checked)
                TotalPrice += Convert.ToSingle(chkTomaloes.Tag);

            return TotalPrice;
        }

        float SelectedSizePrice()
        {
            if (rbSmall.Checked)
            
                return Convert.ToSingle(rbSmall.Tag);
            
            else if (rbMeduim.Checked)
            
                return Convert.ToSingle(rbMeduim.Tag);
            
            else
                return Convert.ToSingle(rbLarg.Tag);
            
        }

        float CalculateTotalPrice()
        {
            return CalculateToppingsPrice() + SelectedSizePrice() + SelectedCrutPrice();
        }

        void UpdateTotalPrice()
        {
            lbTotalPrice.Text="$"+CalculateTotalPrice().ToString(); 
        }

        void UpdateSize()
        {
            UpdateTotalPrice();
            if (rbSmall.Checked)
            {
                lbSiz.Text = rbSmall.Text;
                return;
            }

            if (rbMeduim.Checked)
            {
                lbSiz.Text = rbMeduim.Text;
                return;
            }

            if (rbLarg.Checked)
            {
                lbSiz.Text = rbLarg.Text;
                return;
            }
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarg_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        void UpdateToppingsSummary()
        {
            string SelectedTopping = "";

            UpdateTotalPrice();

            if (chkExtraChees.Checked)
            {
                SelectedTopping += "Extra Cheese, ";
            }
            if (chkMushrooms.Checked)
            {
                SelectedTopping += "Mushrooms,\n ";
            }
            if (chkTomaloes.Checked)
            {
                SelectedTopping += "Tomaloes, ";
            }
            if (chkOnion.Checked)
            {
                SelectedTopping += "Onion, ";
            }
            if (chkOlivess.Checked)
            {
                SelectedTopping += "Olivess,\n ";
            }
            if (chkGreenPeppers.Checked)
            {
                SelectedTopping += "Green Peppers, ";
            }
            if (SelectedTopping == "")
            {
                SelectedTopping = "No Thing";
            }
            lbToppingSummary.Text = SelectedTopping;

        }

        private void chkExtraChees_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
        }

        private void chkMushrooms_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
        }

        private void chkTomaloes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
        }

        private void chkOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
        }

        private void chkOlivess_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();

        }

        private void chkGreenPeppers_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppingsSummary();
        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if (rbThinkCrust.Checked)
            {
                lbcrusttoeat.Text = rbThinkCrust.Text;
                return;
            }
            if (rbThinCrust.Checked)
            {
                lbcrusttoeat.Text = rbThinCrust.Text;
                return;
            }

        }
        private void rbThinCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
       
        }

        private void rbThinkCrust_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        void UpdateWhereToEat()
        {
            UpdateTotalPrice();

            if (rbEatIn.Checked)
            {
                lbwheretoEat.Text=rbEatIn.Text;
                return;
            }
            if (rbTakeOut.Checked)
            {
                lbwheretoEat.Text = rbTakeOut.Text;
            }
        }
        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        private void rbTakeOut_CheckedChanged(object sender, EventArgs e)
        {
            UpdateWhereToEat();
        }

        void ResetForm()
        {
            gbSize.Enabled = true;
            gbCrustType.Enabled = true;
            gbTopings.Enabled = true;
            gbWhereToEat.Enabled = true;
            btnOrderPizza.Enabled = true;

            chkExtraChees.Checked = false;
            chkGreenPeppers.Checked = false;
            chkMushrooms.Checked = false;
            chkOlivess.Checked = false;
            chkOnion.Checked = false;
            chkTomaloes.Checked = false;

            rbMeduim.Checked = true;

            rbThinCrust.Checked = true;
            rbEatIn.Checked = true;
        }
        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnOrderPizza_Click(object sender, EventArgs e)
        {

            if (MessageBox.Show("Order Confirm", "Confirm", MessageBoxButtons.OKCancel
                , MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfuly!", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gbSize.Enabled = false;
                gbCrustType.Enabled = false;
                gbTopings.Enabled = false;
                gbWhereToEat.Enabled = false;
                btnOrderPizza.Enabled = false;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            UpdateSize();
            UpdateToppingsSummary();
            UpdateCrust();
            UpdateTotalPrice();
            UpdateWhereToEat();
        }

       
    }
}
