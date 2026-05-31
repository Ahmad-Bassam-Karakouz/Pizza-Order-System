using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pizza_Order_System
{
    public partial class Form1 : Form
    {


        public Form1()
        {
            InitializeComponent();
        }


        void Update_Size()
        {

            Update_Total_Price();

            if (rb_small.Checked)
            {
                lb_size.Text = "Small";
                return;
            }
            if(rb_meduim.Checked)
            {
                lb_size.Text = "Meduim";
                return;
            }
            if(rb_larg.Checked)
            {
                lb_size.Text = "Larg";
                return;
            }
        }

        float Get_Size_Price()
        {           

            if (rb_small.Checked) return Convert.ToSingle(rb_small.Tag);

            if (rb_meduim.Checked) return Convert.ToSingle(rb_meduim.Tag);

            if (rb_larg.Checked) return Convert.ToSingle(rb_larg.Tag);

            return 0;
        }

        void Update_Crust()
        {
            Update_Total_Price();

            if (rb_thick.Checked)
            {
                lb_crust_type.Text = "Thick";
                return;
            }

            if(rb_thin.Checked)
            {
                lb_crust_type.Text = "Thin";
                return;
            }

        }

        float Get_Crust_Price()
        {
            if (rb_thick.Checked) return Convert.ToSingle(rb_thick.Tag);

            if (rb_thin.Checked) return Convert.ToSingle(rb_thin.Tag);

            return 0;
        }

       void Update_Where_TO_Eat()
        {
            Update_Total_Price();

            if (rb_eat_in.Checked)
            {
                lb_where_to_eat.Text = "Eat In";
                return;
            }
            if(rb_take_out.Checked)
            {
                lb_where_to_eat.Text = "Take Out";
                return;
            }
        }

       float Get_Where_To_Eat_Price()
        {
            if (rb_eat_in.Checked) return Convert.ToSingle(rb_eat_in.Tag);

            if (rb_take_out.Checked) return Convert.ToSingle(rb_take_out.Tag);

            return 0;
        }

        void Update_Toppings()
        {

            Update_Total_Price();

            string toppings = "";

            if(chk_extra_chees.Checked)
            {
                toppings += "Extra Chees";
            }
            if(chk_green_peppers.Checked)
            {
                toppings += ", Green Peppers";
            }
            if(chk_olives.Checked)
            {
                toppings += ", Olives";
            }
            if(chk_mushroom.Checked)
            {
                toppings += ", Mushroom";
            }
            if(chk_onion.Checked)
            {
                toppings += ", Onion";
            }
            if(chk_tomatoes.Checked)
            {
                toppings += ", Tomatoes";
            }

            if(toppings.StartsWith(", "))
            {
                toppings = toppings.Substring(1, toppings.Length - 1).Trim();
            }

            if(toppings=="")
            {
                toppings = "No Toppings";
            }

            lb_toppings.Text = toppings;
            lb_toppings.MaximumSize = new Size(225, 0);
        }

        float Get_Toppings_Price()
        {
            float Price = 0;

            if (chk_extra_chees.Checked) Price += Convert.ToSingle(chk_extra_chees.Tag);

            if (chk_green_peppers.Checked) Price += Convert.ToSingle(chk_green_peppers.Tag);

            if (chk_mushroom.Checked) Price += Convert.ToSingle(chk_mushroom.Tag);

            if (chk_olives.Checked) Price += Convert.ToSingle(chk_olives.Tag);

            if (chk_onion.Checked) Price += Convert.ToSingle(chk_onion.Tag);

            if (chk_tomatoes.Checked) Price += Convert.ToSingle(chk_tomatoes.Tag);

            return Price;
        }

        void Update_Total_Price()
        {
            float Total_Price = Get_Size_Price() + Get_Crust_Price() + Get_Toppings_Price()+ Get_Where_To_Eat_Price();

            lb_total_price.Text = Convert.ToString(Total_Price)+" "+"$";
        }

        void Reset()
        {
             bt_order.Visible = true;
          


            chk_extra_chees.Checked = false;
            chk_green_peppers.Checked = false;
            chk_mushroom.Checked = false;
            chk_olives.Checked = false;
            chk_onion.Checked = false;
            chk_tomatoes.Checked = false;


            rb_small.Checked = true;
            rb_thin.Checked = true;
            rb_eat_in.Checked = true;



            gb_crust.Enabled = true;
            gb_size.Enabled = true;
            gb_toppings.Enabled = true;
            gb_where_to_eat.Enabled = true;
            bt_order.Enabled = true;


            lb_toppings.Enabled = true;
            lb_total_price.Enabled = true;
            lb_where_to_eat.Enabled = true;
            lb_size.Enabled = true;
            lb_crust_type.Enabled = true;


            Update_Crust();
            Update_Size();
            Update_Toppings();
            Update_Where_TO_Eat();

        }

        void Order()
        {
            if(MessageBox.Show("Are You sure", "Sure Order", MessageBoxButtons.OKCancel, MessageBoxIcon.Question)==DialogResult.OK)
            {
                MessageBox.Show("Order Completed Successfully","",MessageBoxButtons.OK);


                bt_order.Visible = false;

                gb_crust.Enabled = false;
                gb_size.Enabled = false;
                gb_toppings.Enabled = false;
                gb_where_to_eat.Enabled = false;

                lb_toppings.Enabled = false;
                lb_total_price.Enabled = false;
                lb_where_to_eat.Enabled = false;
                lb_size.Enabled = false;
                lb_crust_type.Enabled = false;                           

            }                            
        }

       //
       
        private void rb_small_CheckedChanged(object sender, EventArgs e)
        {
            Update_Size();
        }

        private void rb_meduim_CheckedChanged(object sender, EventArgs e)
        {
            Update_Size();
        }

        private void rb_larg_CheckedChanged(object sender, EventArgs e)
        {
            Update_Size();
        }

        private void rb_thick_CheckedChanged(object sender, EventArgs e)
        {
            Update_Crust();           
        }

        private void rb_thin_CheckedChanged(object sender, EventArgs e)
        {
            Update_Crust();
        }
        
        private void chk_extra_chees_CheckedChanged(object sender, EventArgs e)
        {
            Update_Toppings();
        }

        private void chk_onion_CheckedChanged(object sender, EventArgs e)
        {
            Update_Toppings();
        }

        private void chk_mushroom_CheckedChanged(object sender, EventArgs e)
        {
            Update_Toppings();
        }

        private void chk_olives_CheckedChanged(object sender, EventArgs e)
        {
            Update_Toppings();
        }

        private void chk_tomatoes_CheckedChanged(object sender, EventArgs e)
        {
            Update_Toppings();
        }

        private void chk_green_peppers_CheckedChanged(object sender, EventArgs e)
        {
            Update_Toppings();
        }

        private void rb_eat_in_CheckedChanged(object sender, EventArgs e)
        {
            Update_Where_TO_Eat();
        }

        private void rb_take_out_CheckedChanged(object sender, EventArgs e)
        {
            Update_Where_TO_Eat();
        }

        private void bt_order_Click(object sender, EventArgs e)
        {
            Order();
        }

        private void bt_reset_Click(object sender, EventArgs e)
        {
            Reset();
        }       
     
        private void Form1_Load(object sender, EventArgs e)
        {          
            Reset();
        }
                     
    }
}
