
namespace Pizza_Order_System
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.lb_tittle = new System.Windows.Forms.Label();
            this.gb_size = new System.Windows.Forms.GroupBox();
            this.rb_larg = new System.Windows.Forms.RadioButton();
            this.rb_meduim = new System.Windows.Forms.RadioButton();
            this.rb_small = new System.Windows.Forms.RadioButton();
            this.gb_crust = new System.Windows.Forms.GroupBox();
            this.rb_thin = new System.Windows.Forms.RadioButton();
            this.rb_thick = new System.Windows.Forms.RadioButton();
            this.gb_toppings = new System.Windows.Forms.GroupBox();
            this.chk_green_peppers = new System.Windows.Forms.CheckBox();
            this.chk_tomatoes = new System.Windows.Forms.CheckBox();
            this.chk_olives = new System.Windows.Forms.CheckBox();
            this.chk_mushroom = new System.Windows.Forms.CheckBox();
            this.chk_onion = new System.Windows.Forms.CheckBox();
            this.chk_extra_chees = new System.Windows.Forms.CheckBox();
            this.gb_where_to_eat = new System.Windows.Forms.GroupBox();
            this.rb_take_out = new System.Windows.Forms.RadioButton();
            this.rb_eat_in = new System.Windows.Forms.RadioButton();
            this.bt_order = new System.Windows.Forms.Button();
            this.bt_reset = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lb_size = new System.Windows.Forms.Label();
            this.lb_toppings = new System.Windows.Forms.Label();
            this.lb_crust_type = new System.Windows.Forms.Label();
            this.lb_where_to_eat = new System.Windows.Forms.Label();
            this.lb_total_price = new System.Windows.Forms.Label();
            this.gb_size.SuspendLayout();
            this.gb_crust.SuspendLayout();
            this.gb_toppings.SuspendLayout();
            this.gb_where_to_eat.SuspendLayout();
            this.SuspendLayout();
            // 
            // lb_tittle
            // 
            this.lb_tittle.AutoSize = true;
            this.lb_tittle.Font = new System.Drawing.Font("Castellar", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_tittle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lb_tittle.Location = new System.Drawing.Point(34, 9);
            this.lb_tittle.Name = "lb_tittle";
            this.lb_tittle.Size = new System.Drawing.Size(716, 77);
            this.lb_tittle.TabIndex = 0;
            this.lb_tittle.Text = "Make Your Pizza";
            // 
            // gb_size
            // 
            this.gb_size.Controls.Add(this.rb_larg);
            this.gb_size.Controls.Add(this.rb_meduim);
            this.gb_size.Controls.Add(this.rb_small);
            this.gb_size.Location = new System.Drawing.Point(33, 100);
            this.gb_size.Name = "gb_size";
            this.gb_size.Size = new System.Drawing.Size(200, 100);
            this.gb_size.TabIndex = 1;
            this.gb_size.TabStop = false;
            this.gb_size.Text = "Size";
            // 
            // rb_larg
            // 
            this.rb_larg.AutoSize = true;
            this.rb_larg.Location = new System.Drawing.Point(23, 65);
            this.rb_larg.Name = "rb_larg";
            this.rb_larg.Size = new System.Drawing.Size(46, 17);
            this.rb_larg.TabIndex = 3;
            this.rb_larg.TabStop = true;
            this.rb_larg.Tag = "3";
            this.rb_larg.Text = "Larg";
            this.rb_larg.UseVisualStyleBackColor = true;
            this.rb_larg.CheckedChanged += new System.EventHandler(this.rb_larg_CheckedChanged);
            // 
            // rb_meduim
            // 
            this.rb_meduim.AutoSize = true;
            this.rb_meduim.Location = new System.Drawing.Point(23, 42);
            this.rb_meduim.Name = "rb_meduim";
            this.rb_meduim.Size = new System.Drawing.Size(61, 17);
            this.rb_meduim.TabIndex = 2;
            this.rb_meduim.TabStop = true;
            this.rb_meduim.Tag = "2";
            this.rb_meduim.Text = "Meduim";
            this.rb_meduim.UseVisualStyleBackColor = true;
            this.rb_meduim.CheckedChanged += new System.EventHandler(this.rb_meduim_CheckedChanged);
            // 
            // rb_small
            // 
            this.rb_small.AutoSize = true;
            this.rb_small.Checked = true;
            this.rb_small.Location = new System.Drawing.Point(23, 20);
            this.rb_small.Name = "rb_small";
            this.rb_small.Size = new System.Drawing.Size(49, 17);
            this.rb_small.TabIndex = 1;
            this.rb_small.TabStop = true;
            this.rb_small.Tag = "1";
            this.rb_small.Text = "Small";
            this.rb_small.UseVisualStyleBackColor = true;
            this.rb_small.CheckedChanged += new System.EventHandler(this.rb_small_CheckedChanged);
            // 
            // gb_crust
            // 
            this.gb_crust.Controls.Add(this.rb_thin);
            this.gb_crust.Controls.Add(this.rb_thick);
            this.gb_crust.Location = new System.Drawing.Point(33, 244);
            this.gb_crust.Name = "gb_crust";
            this.gb_crust.Size = new System.Drawing.Size(200, 100);
            this.gb_crust.TabIndex = 2;
            this.gb_crust.TabStop = false;
            this.gb_crust.Text = "Crust";
            // 
            // rb_thin
            // 
            this.rb_thin.AutoSize = true;
            this.rb_thin.Checked = true;
            this.rb_thin.Location = new System.Drawing.Point(23, 54);
            this.rb_thin.Name = "rb_thin";
            this.rb_thin.Size = new System.Drawing.Size(45, 17);
            this.rb_thin.TabIndex = 5;
            this.rb_thin.TabStop = true;
            this.rb_thin.Tag = "1";
            this.rb_thin.Text = "Thin";
            this.rb_thin.UseVisualStyleBackColor = true;
            this.rb_thin.CheckedChanged += new System.EventHandler(this.rb_thin_CheckedChanged);
            // 
            // rb_thick
            // 
            this.rb_thick.AutoSize = true;
            this.rb_thick.Location = new System.Drawing.Point(23, 28);
            this.rb_thick.Name = "rb_thick";
            this.rb_thick.Size = new System.Drawing.Size(49, 17);
            this.rb_thick.TabIndex = 4;
            this.rb_thick.Tag = "2";
            this.rb_thick.Text = "Thick";
            this.rb_thick.UseVisualStyleBackColor = true;
            this.rb_thick.CheckedChanged += new System.EventHandler(this.rb_thick_CheckedChanged);
            // 
            // gb_toppings
            // 
            this.gb_toppings.Controls.Add(this.chk_green_peppers);
            this.gb_toppings.Controls.Add(this.chk_tomatoes);
            this.gb_toppings.Controls.Add(this.chk_olives);
            this.gb_toppings.Controls.Add(this.chk_mushroom);
            this.gb_toppings.Controls.Add(this.chk_onion);
            this.gb_toppings.Controls.Add(this.chk_extra_chees);
            this.gb_toppings.Location = new System.Drawing.Point(298, 100);
            this.gb_toppings.Name = "gb_toppings";
            this.gb_toppings.Size = new System.Drawing.Size(216, 100);
            this.gb_toppings.TabIndex = 3;
            this.gb_toppings.TabStop = false;
            this.gb_toppings.Text = "Toppings";
            // 
            // chk_green_peppers
            // 
            this.chk_green_peppers.AutoSize = true;
            this.chk_green_peppers.Location = new System.Drawing.Point(117, 65);
            this.chk_green_peppers.Name = "chk_green_peppers";
            this.chk_green_peppers.Size = new System.Drawing.Size(97, 17);
            this.chk_green_peppers.TabIndex = 5;
            this.chk_green_peppers.TabStop = false;
            this.chk_green_peppers.Tag = "1";
            this.chk_green_peppers.Text = "Green Peppers";
            this.chk_green_peppers.UseVisualStyleBackColor = true;
            this.chk_green_peppers.CheckedChanged += new System.EventHandler(this.chk_green_peppers_CheckedChanged);
            // 
            // chk_tomatoes
            // 
            this.chk_tomatoes.AutoSize = true;
            this.chk_tomatoes.Location = new System.Drawing.Point(18, 65);
            this.chk_tomatoes.Name = "chk_tomatoes";
            this.chk_tomatoes.Size = new System.Drawing.Size(73, 17);
            this.chk_tomatoes.TabIndex = 4;
            this.chk_tomatoes.TabStop = false;
            this.chk_tomatoes.Tag = "1";
            this.chk_tomatoes.Text = "Tomatoes";
            this.chk_tomatoes.UseVisualStyleBackColor = true;
            this.chk_tomatoes.CheckedChanged += new System.EventHandler(this.chk_tomatoes_CheckedChanged);
            // 
            // chk_olives
            // 
            this.chk_olives.AutoSize = true;
            this.chk_olives.Location = new System.Drawing.Point(117, 43);
            this.chk_olives.Name = "chk_olives";
            this.chk_olives.Size = new System.Drawing.Size(55, 17);
            this.chk_olives.TabIndex = 0;
            this.chk_olives.TabStop = false;
            this.chk_olives.Tag = "1";
            this.chk_olives.Text = "Olives";
            this.chk_olives.UseVisualStyleBackColor = true;
            this.chk_olives.CheckedChanged += new System.EventHandler(this.chk_olives_CheckedChanged);
            // 
            // chk_mushroom
            // 
            this.chk_mushroom.AutoSize = true;
            this.chk_mushroom.Location = new System.Drawing.Point(18, 43);
            this.chk_mushroom.Name = "chk_mushroom";
            this.chk_mushroom.Size = new System.Drawing.Size(75, 17);
            this.chk_mushroom.TabIndex = 2;
            this.chk_mushroom.TabStop = false;
            this.chk_mushroom.Tag = "1";
            this.chk_mushroom.Text = "Mushroom";
            this.chk_mushroom.UseVisualStyleBackColor = true;
            this.chk_mushroom.CheckedChanged += new System.EventHandler(this.chk_mushroom_CheckedChanged);
            // 
            // chk_onion
            // 
            this.chk_onion.AutoSize = true;
            this.chk_onion.Location = new System.Drawing.Point(117, 20);
            this.chk_onion.Name = "chk_onion";
            this.chk_onion.Size = new System.Drawing.Size(54, 17);
            this.chk_onion.TabIndex = 1;
            this.chk_onion.TabStop = false;
            this.chk_onion.Tag = "1";
            this.chk_onion.Text = "Onion";
            this.chk_onion.UseVisualStyleBackColor = true;
            this.chk_onion.CheckedChanged += new System.EventHandler(this.chk_onion_CheckedChanged);
            // 
            // chk_extra_chees
            // 
            this.chk_extra_chees.AutoSize = true;
            this.chk_extra_chees.Location = new System.Drawing.Point(18, 20);
            this.chk_extra_chees.Name = "chk_extra_chees";
            this.chk_extra_chees.Size = new System.Drawing.Size(85, 17);
            this.chk_extra_chees.TabIndex = 0;
            this.chk_extra_chees.Tag = "1";
            this.chk_extra_chees.Text = "Extra Chees";
            this.chk_extra_chees.UseVisualStyleBackColor = true;
            this.chk_extra_chees.CheckedChanged += new System.EventHandler(this.chk_extra_chees_CheckedChanged);
            // 
            // gb_where_to_eat
            // 
            this.gb_where_to_eat.Controls.Add(this.rb_take_out);
            this.gb_where_to_eat.Controls.Add(this.rb_eat_in);
            this.gb_where_to_eat.Location = new System.Drawing.Point(295, 272);
            this.gb_where_to_eat.Name = "gb_where_to_eat";
            this.gb_where_to_eat.Size = new System.Drawing.Size(216, 72);
            this.gb_where_to_eat.TabIndex = 4;
            this.gb_where_to_eat.TabStop = false;
            this.gb_where_to_eat.Text = "Where To Eat";
            // 
            // rb_take_out
            // 
            this.rb_take_out.AutoSize = true;
            this.rb_take_out.Location = new System.Drawing.Point(117, 28);
            this.rb_take_out.Name = "rb_take_out";
            this.rb_take_out.Size = new System.Drawing.Size(69, 17);
            this.rb_take_out.TabIndex = 1;
            this.rb_take_out.Tag = "1";
            this.rb_take_out.Text = "Take Out";
            this.rb_take_out.UseVisualStyleBackColor = true;
            this.rb_take_out.CheckedChanged += new System.EventHandler(this.rb_take_out_CheckedChanged);
            // 
            // rb_eat_in
            // 
            this.rb_eat_in.AutoSize = true;
            this.rb_eat_in.Checked = true;
            this.rb_eat_in.Location = new System.Drawing.Point(18, 28);
            this.rb_eat_in.Name = "rb_eat_in";
            this.rb_eat_in.Size = new System.Drawing.Size(54, 17);
            this.rb_eat_in.TabIndex = 0;
            this.rb_eat_in.TabStop = true;
            this.rb_eat_in.Text = "Eat In";
            this.rb_eat_in.UseVisualStyleBackColor = true;
            this.rb_eat_in.CheckedChanged += new System.EventHandler(this.rb_eat_in_CheckedChanged);
            // 
            // bt_order
            // 
            this.bt_order.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.bt_order.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_order.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_order.ForeColor = System.Drawing.Color.White;
            this.bt_order.Location = new System.Drawing.Point(33, 367);
            this.bt_order.Name = "bt_order";
            this.bt_order.Size = new System.Drawing.Size(200, 59);
            this.bt_order.TabIndex = 5;
            this.bt_order.Text = "Order";
            this.bt_order.UseVisualStyleBackColor = false;
            this.bt_order.Click += new System.EventHandler(this.bt_order_Click);
            // 
            // bt_reset
            // 
            this.bt_reset.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.bt_reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.bt_reset.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bt_reset.ForeColor = System.Drawing.Color.White;
            this.bt_reset.Location = new System.Drawing.Point(298, 367);
            this.bt_reset.Name = "bt_reset";
            this.bt_reset.Size = new System.Drawing.Size(214, 59);
            this.bt_reset.TabIndex = 6;
            this.bt_reset.Text = "Reset";
            this.bt_reset.UseVisualStyleBackColor = false;
            this.bt_reset.Click += new System.EventHandler(this.bt_reset_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(557, 100);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Order Summary";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(557, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 19);
            this.label2.TabIndex = 0;
            this.label2.Text = "Size :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(557, 135);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 19);
            this.label3.TabIndex = 0;
            this.label3.Text = "Toppings :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(557, 269);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(108, 19);
            this.label4.TabIndex = 0;
            this.label4.Text = "Crust Type :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(556, 311);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(131, 19);
            this.label5.TabIndex = 0;
            this.label5.Text = "Where To Eat :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(557, 385);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 19);
            this.label6.TabIndex = 0;
            this.label6.Text = "Total Price :";
            // 
            // lb_size
            // 
            this.lb_size.AutoSize = true;
            this.lb_size.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_size.Location = new System.Drawing.Point(618, 224);
            this.lb_size.Name = "lb_size";
            this.lb_size.Size = new System.Drawing.Size(0, 16);
            this.lb_size.TabIndex = 13;
            // 
            // lb_toppings
            // 
            this.lb_toppings.AutoSize = true;
            this.lb_toppings.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_toppings.Location = new System.Drawing.Point(557, 169);
            this.lb_toppings.Name = "lb_toppings";
            this.lb_toppings.Size = new System.Drawing.Size(0, 16);
            this.lb_toppings.TabIndex = 14;
            // 
            // lb_crust_type
            // 
            this.lb_crust_type.AutoSize = true;
            this.lb_crust_type.BackColor = System.Drawing.Color.Transparent;
            this.lb_crust_type.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_crust_type.Location = new System.Drawing.Point(672, 270);
            this.lb_crust_type.Name = "lb_crust_type";
            this.lb_crust_type.Size = new System.Drawing.Size(0, 16);
            this.lb_crust_type.TabIndex = 15;
            // 
            // lb_where_to_eat
            // 
            this.lb_where_to_eat.AutoSize = true;
            this.lb_where_to_eat.Font = new System.Drawing.Font("Tahoma", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_where_to_eat.Location = new System.Drawing.Point(698, 312);
            this.lb_where_to_eat.Name = "lb_where_to_eat";
            this.lb_where_to_eat.Size = new System.Drawing.Size(0, 16);
            this.lb_where_to_eat.TabIndex = 16;
            // 
            // lb_total_price
            // 
            this.lb_total_price.AutoSize = true;
            this.lb_total_price.Font = new System.Drawing.Font("Tahoma", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lb_total_price.Location = new System.Drawing.Point(666, 384);
            this.lb_total_price.Name = "lb_total_price";
            this.lb_total_price.Size = new System.Drawing.Size(0, 23);
            this.lb_total_price.TabIndex = 17;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lb_total_price);
            this.Controls.Add(this.lb_where_to_eat);
            this.Controls.Add(this.lb_crust_type);
            this.Controls.Add(this.lb_toppings);
            this.Controls.Add(this.lb_size);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.bt_reset);
            this.Controls.Add(this.bt_order);
            this.Controls.Add(this.gb_where_to_eat);
            this.Controls.Add(this.gb_toppings);
            this.Controls.Add(this.gb_crust);
            this.Controls.Add(this.gb_size);
            this.Controls.Add(this.lb_tittle);
            this.ForeColor = System.Drawing.Color.Black;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gb_size.ResumeLayout(false);
            this.gb_size.PerformLayout();
            this.gb_crust.ResumeLayout(false);
            this.gb_crust.PerformLayout();
            this.gb_toppings.ResumeLayout(false);
            this.gb_toppings.PerformLayout();
            this.gb_where_to_eat.ResumeLayout(false);
            this.gb_where_to_eat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label lb_tittle;
        private System.Windows.Forms.GroupBox gb_size;
        private System.Windows.Forms.GroupBox gb_crust;
        private System.Windows.Forms.GroupBox gb_toppings;
        private System.Windows.Forms.GroupBox gb_where_to_eat;
        private System.Windows.Forms.Button bt_order;
        private System.Windows.Forms.Button bt_reset;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lb_size;
        private System.Windows.Forms.Label lb_toppings;
        private System.Windows.Forms.Label lb_where_to_eat;
        private System.Windows.Forms.Label lb_total_price;
        private System.Windows.Forms.RadioButton rb_larg;
        private System.Windows.Forms.RadioButton rb_meduim;
        private System.Windows.Forms.RadioButton rb_small;
        private System.Windows.Forms.RadioButton rb_thin;
        private System.Windows.Forms.RadioButton rb_thick;
        private System.Windows.Forms.CheckBox chk_green_peppers;
        private System.Windows.Forms.CheckBox chk_tomatoes;
        private System.Windows.Forms.CheckBox chk_olives;
        private System.Windows.Forms.CheckBox chk_mushroom;
        private System.Windows.Forms.CheckBox chk_onion;
        private System.Windows.Forms.CheckBox chk_extra_chees;
        private System.Windows.Forms.RadioButton rb_take_out;
        private System.Windows.Forms.RadioButton rb_eat_in;
        private System.Windows.Forms.Label lb_crust_type;
    }
}

