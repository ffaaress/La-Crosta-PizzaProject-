using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PizzaProject
{
    public partial class frmOrder : Form
    {
        public frmOrder()
        {
            InitializeComponent();
        }

        private void frmOrder_Load(object sender, EventArgs e)
        {
            rbMeduim.Checked = true;
            rbThin.Checked = true;
            rbEatIn.Checked = true;
            UpdateTotalPrice();

        }

        float CalculateSizePrice()
        {
            if (rbSmall.Checked)
                return Convert.ToSingle(rbSmall.Tag);

            if (rbMeduim.Checked) 
                return Convert.ToSingle(rbMeduim.Tag);

                return Convert.ToSingle(rbLarge.Tag);
        }

        float CalculateCrustPrice()
        {
            if (rbThin.Checked)
                return Convert.ToSingle(rbThin.Tag);

            return Convert.ToSingle(rbThick.Tag);

        }

        float CalculateToppingsPrice()
        {
            float ToppingsPrice = 0;
            if (chkbCheese.Checked) 
                ToppingsPrice += Convert.ToSingle(chkbCheese.Tag);

            if (chkbGreenPappers.Checked)
                ToppingsPrice += Convert.ToSingle(chkbGreenPappers.Tag);

            if (chkbMushrooms.Checked)
                ToppingsPrice += Convert.ToSingle(chkbMushrooms.Tag);
            
            if (chkbOlives.Checked)
                ToppingsPrice += Convert.ToSingle(chkbOlives.Tag);
            
            if (chkbOnion.Checked)
                ToppingsPrice += Convert.ToSingle(chkbOnion.Tag);
            
            if (chkbTomatoes.Checked)
                ToppingsPrice += Convert.ToSingle(chkbTomatoes.Tag);

            return ToppingsPrice;
        }

        float CalculateTotalPrice()
        {
            return CalculateSizePrice() + CalculateCrustPrice() + CalculateToppingsPrice();
        }

        void UpdateTotalPrice()
        {

            lblTotalPrice.Text = "$" + CalculateTotalPrice().ToString();
        }

        void UpdateSize()
        {
            UpdateTotalPrice();

            if (rbSmall.Checked)
            {
                lblSize.Text = "Small";
                return;
            }

            if (rbMeduim.Checked)
            {
                lblSize.Text = "Meduim";
                return;
            }

            if (rbLarge.Checked)
            {
                lblSize.Text = "Large";
                return;
            }

        }

        void UpdateCrust()
        {
            UpdateTotalPrice();

            if(rbThin.Checked)
            {
                lblCrustType.Text = "Thin Crust";
                return;
            }

            if (rbThick.Checked)
            {
                lblCrustType.Text = "Thick Crust";
                return;
            }
        }

        void UpdateToppings()
        {
            UpdateTotalPrice();

            string Toppings = "";
            if (chkbCheese.Checked)
                Toppings += "Extra Cheese";

            if (chkbMushrooms.Checked)
                Toppings += ", Mushrooms";

            if (chkbTomatoes.Checked)
                Toppings += ", Tomatoes";

            if (chkbOnion.Checked)
                Toppings += ", Onion";

            if (chkbOlives.Checked)
                Toppings += ", Olives";

            if (chkbGreenPappers.Checked)
                Toppings += ", Green Pappers";

           
            if (Toppings.StartsWith(","))
            {
                Toppings = Toppings.Substring(1).Trim();
            }

            
            if (Toppings == "")
                Toppings = "No Toppings";
            
            lblToppings.Text = Toppings;

        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            UpdateSize();
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            UpdateCrust();
        }

        private void chkbCheese_CheckedChanged(object sender, EventArgs e)
        {

            UpdateToppings();
        }

        private void chkbMushroom_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkbOnion_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkbOlives_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void chkbGreenPapper_CheckedChanged(object sender, EventArgs e)
        {
            UpdateToppings();
        }

        private void rbEatIn_CheckedChanged(object sender, EventArgs e)
        {
            lblWhereToEat.Text = "Eat In";
        }

        private void rbEatOut_CheckedChanged(object sender, EventArgs e)
        {
            lblWhereToEat.Text = "Take Out";
        }

        private void bOrderPizza_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Confirm Order", "Confirm", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                MessageBox.Show("Order Placed Successfully", "Success",MessageBoxButtons.OK,MessageBoxIcon.Information);

                btnOrderPizza.Enabled = false;
                gbCrustType.Enabled = false;
                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
            }
        }

        void ResetForm()
        {
            gbCrustType.Enabled = true;
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;

            btnOrderPizza.Enabled = true;

            chkbCheese.Checked = false;
            chkbGreenPappers.Checked = false;
            chkbMushrooms.Checked = false;
            chkbOlives.Checked = false;
            chkbOnion.Checked = false;
            chkbTomatoes.Checked = false;

            rbMeduim.Checked = true;
            rbThin.Checked = true;
            rbEatIn.Checked = true;


            UpdateTotalPrice();
        }

        private void bResetForm_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

    }
}
