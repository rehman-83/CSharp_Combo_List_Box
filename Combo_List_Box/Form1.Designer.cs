
namespace Combo_List_Box
{
    partial class ComboBox
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.HobbiComboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.additems = new System.Windows.Forms.TextBox();
            this.addbutton = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.showitem = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // HobbiComboBox
            // 
            this.HobbiComboBox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.HobbiComboBox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.HobbiComboBox.BackColor = System.Drawing.Color.LightGray;
            this.HobbiComboBox.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.HobbiComboBox.ForeColor = System.Drawing.Color.Black;
            this.HobbiComboBox.FormattingEnabled = true;
            this.HobbiComboBox.Items.AddRange(new object[] {
            "WRITTING",
            "LISTENING",
            "READING",
            "SINGING",
            "SLEEPING",
            "RUNNING"});
            this.HobbiComboBox.Location = new System.Drawing.Point(210, 130);
            this.HobbiComboBox.Name = "HobbiComboBox";
            this.HobbiComboBox.Size = new System.Drawing.Size(434, 40);
            this.HobbiComboBox.TabIndex = 0;
            this.HobbiComboBox.SelectedIndexChanged += new System.EventHandler(this.HobbiComboBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(12, 130);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(134, 45);
            this.label1.TabIndex = 1;
            this.label1.Text = "Hobies:";
            // 
            // additems
            // 
            this.additems.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(192)))));
            this.additems.Location = new System.Drawing.Point(210, 44);
            this.additems.Multiline = true;
            this.additems.Name = "additems";
            this.additems.Size = new System.Drawing.Size(278, 43);
            this.additems.TabIndex = 2;
            // 
            // addbutton
            // 
            this.addbutton.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.addbutton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.addbutton.Location = new System.Drawing.Point(494, 42);
            this.addbutton.Name = "addbutton";
            this.addbutton.Size = new System.Drawing.Size(150, 45);
            this.addbutton.TabIndex = 3;
            this.addbutton.Text = "ADD";
            this.addbutton.UseVisualStyleBackColor = false;
            this.addbutton.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(12, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 45);
            this.label2.TabIndex = 4;
            this.label2.Text = "Add Items :";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button1.Location = new System.Drawing.Point(686, 42);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(217, 45);
            this.button1.TabIndex = 5;
            this.button1.Text = "Count Items";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Red;
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button2.Location = new System.Drawing.Point(686, 93);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(217, 49);
            this.button2.TabIndex = 6;
            this.button2.Text = "Remove Item";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.LightSalmon;
            this.button3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button3.Location = new System.Drawing.Point(686, 148);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(217, 49);
            this.button3.TabIndex = 7;
            this.button3.Text = "Clear all Item";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.LightSalmon;
            this.button4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.button4.Location = new System.Drawing.Point(686, 212);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(217, 49);
            this.button4.TabIndex = 8;
            this.button4.Text = "Sort Items";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // showitem
            // 
            this.showitem.AutoSize = true;
            this.showitem.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.showitem.Location = new System.Drawing.Point(12, 236);
            this.showitem.Name = "showitem";
            this.showitem.Size = new System.Drawing.Size(222, 45);
            this.showitem.TabIndex = 9;
            this.showitem.Text = "Selected Item";
            this.showitem.Visible = false;
            // 
            // ComboBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(940, 485);
            this.Controls.Add(this.showitem);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.addbutton);
            this.Controls.Add(this.additems);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.HobbiComboBox);
            this.MaximizeBox = false;
            this.Name = "ComboBox";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ComboBox";
            this.Load += new System.EventHandler(this.ComboBox_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox HobbiComboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox additems;
        private System.Windows.Forms.Button addbutton;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label showitem;
    }
}

