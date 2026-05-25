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
            rbMeduim.Checked = true;
            rbThin.Checked = true;
            rbEatIn.Checked = true;
            lblToppings.Text = "NO Toppings";
            lblTotalPrice.Text =  $"${(Convert.ToInt32(rbMeduim.Tag) + Convert.ToInt32(rbThin.Tag))}";
        }

        private void checkToppingsPrices(ref int totalPrice)
        {
            if (chkbCheese.Checked) totalPrice += Convert.ToInt32(chkbCheese.Tag);
            if (chkbGreenPapper.Checked) totalPrice += Convert.ToInt32(chkbGreenPapper.Tag);
            if (chkbMushroom.Checked) totalPrice += Convert.ToInt32(chkbMushroom.Tag);
            if (chkbOilves.Checked) totalPrice += Convert.ToInt32(chkbOilves.Tag);
            if (chkbOnion.Checked) totalPrice += Convert.ToInt32(chkbOnion.Tag);
            if (chkbTomatoes.Checked) totalPrice += Convert.ToInt32(chkbTomatoes.Tag);
        }

        private void checkToppingsText(ref string toppings)
        {
            if (chkbCheese.Checked) toppings += "[Extra Chese] ";
            if (chkbGreenPapper.Checked) toppings += "[Green Papper] ";
            if (chkbMushroom.Checked) toppings += "[Mushroom] ";
            if (chkbOilves.Checked) toppings += "[Olives] ";
            if (chkbOnion.Checked) toppings += "[Onion] ";
            if (chkbTomatoes.Checked) toppings += "[Tomatos] ";
        }

        private void rbSmall_CheckedChanged(object sender, EventArgs e)
        {
            lblSize.Text = "Small";
            int totalPrice = Convert.ToInt32(rbSmall.Tag);
            if (rbThick.Checked)
            {
                totalPrice += Convert.ToInt32(rbThick.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            else
            {
                totalPrice += Convert.ToInt32(rbThin.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void rbMeduim_CheckedChanged(object sender, EventArgs e)
        {
            lblSize.Text = "Medium";
            int totalPrice = Convert.ToInt32(rbMeduim.Tag);
            if (rbThick.Checked)
            {
                totalPrice += Convert.ToInt32(rbThick.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            else
            {
                totalPrice += Convert.ToInt32(rbThin.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void rbLarge_CheckedChanged(object sender, EventArgs e)
        {
            lblSize.Text = "Large";

            int totalPrice = Convert.ToInt32(rbLarge.Tag);
            if (rbThick.Checked)
            {
                totalPrice += Convert.ToInt32(rbThick.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            else 
            {
                totalPrice += Convert.ToInt32(rbThin.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void rbThin_CheckedChanged(object sender, EventArgs e)
        {
            lblCrust.Text = "Thin Crust";

            int totalPrice = Convert.ToInt32(rbThin.Tag);
            if (rbSmall.Checked)
            {
                totalPrice += Convert.ToInt32(rbSmall.Tag);
                checkToppingsPrices(ref totalPrice);

            } else if (rbMeduim.Checked)
            {
                totalPrice += Convert.ToInt32(rbMeduim.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            else
            {
                totalPrice += Convert.ToInt32(rbLarge.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void rbThick_CheckedChanged(object sender, EventArgs e)
        {
            lblCrust.Text = "Thick Crust";
            int totalPrice = Convert.ToInt32(rbThick.Tag);
            if (rbSmall.Checked)
            {
                totalPrice += Convert.ToInt32(rbSmall.Tag);
                checkToppingsPrices(ref totalPrice);

            }
            else if (rbMeduim.Checked)
            {
                totalPrice += Convert.ToInt32(rbMeduim.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            else
            {
                totalPrice += Convert.ToInt32(rbLarge.Tag);
                checkToppingsPrices(ref totalPrice);
            }
            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void chkbCheese_CheckedChanged(object sender, EventArgs e)
        {
            
            string toppings = "";
            checkToppingsText(ref toppings);
            lblToppings.Text = toppings;
            int totalPrice = Convert.ToInt32(lblTotalPrice.Tag);
            if (chkbCheese.Checked) totalPrice += Convert.ToInt32(chkbCheese.Tag);
            else totalPrice -= Convert.ToInt32(chkbCheese.Tag);

            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void chkbMushroom_CheckedChanged(object sender, EventArgs e)
        {
            string toppings = "";
            checkToppingsText(ref toppings);
            lblToppings.Text = toppings;
            int totalPrice = Convert.ToInt32(lblTotalPrice.Tag);
            if (chkbMushroom.Checked) totalPrice += Convert.ToInt32(chkbMushroom.Tag);
            else totalPrice -= Convert.ToInt32(chkbMushroom.Tag);

            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void chkbTomatoes_CheckedChanged(object sender, EventArgs e)
        {
            string toppings = "";
            checkToppingsText(ref toppings);
            lblToppings.Text = toppings;
            int totalPrice = Convert.ToInt32(lblTotalPrice.Tag);
            if (chkbTomatoes.Checked) totalPrice += Convert.ToInt32(chkbTomatoes.Tag);
            else totalPrice -= Convert.ToInt32(chkbTomatoes.Tag);

            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void chkbOnion_CheckedChanged(object sender, EventArgs e)
        {
            string toppings = "";
            checkToppingsText(ref toppings);
            lblToppings.Text = toppings;
            int totalPrice = Convert.ToInt32(lblTotalPrice.Tag);
            if (chkbOnion.Checked) totalPrice += Convert.ToInt32(chkbOnion.Tag);
            else totalPrice -= Convert.ToInt32(chkbOnion.Tag);

            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void chkbOlives_CheckedChanged(object sender, EventArgs e)
        {
            string toppings = "";
            checkToppingsText(ref toppings);
            lblToppings.Text = toppings;
            int totalPrice = Convert.ToInt32(lblTotalPrice.Tag);
            if (chkbOilves.Checked) totalPrice += Convert.ToInt32(chkbOilves.Tag);
            else totalPrice -= Convert.ToInt32(chkbOilves.Tag);

            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
        }

        private void chkbGreenPapper_CheckedChanged(object sender, EventArgs e)
        {
            string toppings = "";
            checkToppingsText(ref toppings);
            lblToppings.Text = toppings;
            int totalPrice = Convert.ToInt32(lblTotalPrice.Tag);
            if (chkbGreenPapper.Checked) totalPrice += Convert.ToInt32(chkbGreenPapper.Tag);
            else totalPrice -= Convert.ToInt32(chkbGreenPapper.Tag);

            lblTotalPrice.Text = $"${totalPrice}";
            lblTotalPrice.Tag = totalPrice;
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

                gbCrustType.Enabled = false;
                gbSize.Enabled = false;
                gbToppings.Enabled = false;
                gbWhereToEat.Enabled = false;
            }
        }

        private void bResetForm_Click(object sender, EventArgs e)
        {

            gbCrustType.Enabled = true;
            gbSize.Enabled = true;
            gbToppings.Enabled = true;
            gbWhereToEat.Enabled = true;
            rbMeduim.Checked = true;

            chkbCheese.Checked = false;
            chkbGreenPapper.Checked = false;
            chkbMushroom.Checked = false;
            chkbOilves.Checked = false;
            chkbOnion.Checked = false;
            chkbTomatoes.Checked = false;

            rbThin.Checked = true;
            rbEatIn.Checked = true;
            lblToppings.Text = "NO Toppings";
            lblTotalPrice.Text = $"${(Convert.ToInt32(rbMeduim.Tag) + Convert.ToInt32(rbThin.Tag))}";

        }
    }
}
