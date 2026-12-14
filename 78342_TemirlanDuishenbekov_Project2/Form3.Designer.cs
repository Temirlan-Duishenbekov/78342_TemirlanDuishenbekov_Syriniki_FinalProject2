namespace _78342_TemirlanDuishenbekov_Project2
{
    partial class Form3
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
            this.F3_combobox = new System.Windows.Forms.ComboBox();
            this.Show = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.Show_information = new System.Windows.Forms.Button();
            this.Main_Menu = new System.Windows.Forms.Button();
            this.Show_Product = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // F3_combobox
            // 
            this.F3_combobox.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.F3_combobox.FormattingEnabled = true;
            this.F3_combobox.Location = new System.Drawing.Point(71, 52);
            this.F3_combobox.Name = "F3_combobox";
            this.F3_combobox.Size = new System.Drawing.Size(121, 54);
            this.F3_combobox.TabIndex = 0;
            // 
            // Show
            // 
            this.Show.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Show.Location = new System.Drawing.Point(198, 52);
            this.Show.Name = "Show";
            this.Show.Size = new System.Drawing.Size(138, 54);
            this.Show.TabIndex = 1;
            this.Show.Text = "Show";
            this.Show.UseVisualStyleBackColor = true;
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new System.Drawing.Point(71, 159);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(265, 244);
            this.listBox1.TabIndex = 2;
            // 
            // Show_information
            // 
            this.Show_information.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Show_information.Location = new System.Drawing.Point(71, 427);
            this.Show_information.Name = "Show_information";
            this.Show_information.Size = new System.Drawing.Size(265, 66);
            this.Show_information.TabIndex = 3;
            this.Show_information.Text = "Show information";
            this.Show_information.UseVisualStyleBackColor = true;
            // 
            // Main_Menu
            // 
            this.Main_Menu.BackColor = System.Drawing.Color.IndianRed;
            this.Main_Menu.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Main_Menu.Location = new System.Drawing.Point(702, 53);
            this.Main_Menu.Name = "Main_Menu";
            this.Main_Menu.Size = new System.Drawing.Size(187, 66);
            this.Main_Menu.TabIndex = 4;
            this.Main_Menu.Text = "Main Menu";
            this.Main_Menu.UseVisualStyleBackColor = false;
            // 
            // Show_Product
            // 
            this.Show_Product.AutoSize = true;
            this.Show_Product.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Show_Product.Location = new System.Drawing.Point(389, 25);
            this.Show_Product.Name = "Show_Product";
            this.Show_Product.Size = new System.Drawing.Size(229, 37);
            this.Show_Product.TabIndex = 5;
            this.Show_Product.Text = "Show Product";
            this.Show_Product.Click += new System.EventHandler(this.Show_Product_Click);
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.GreenYellow;
            this.ClientSize = new System.Drawing.Size(928, 576);
            this.Controls.Add(this.Show_Product);
            this.Controls.Add(this.Main_Menu);
            this.Controls.Add(this.Show_information);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.Show);
            this.Controls.Add(this.F3_combobox);
            this.Name = "Form3";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox F3_combobox;
        private System.Windows.Forms.Button Show;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Button Show_information;
        private System.Windows.Forms.Button Main_Menu;
        private System.Windows.Forms.Label Show_Product;
    }
}