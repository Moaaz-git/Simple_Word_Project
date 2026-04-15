namespace SimpleWordApp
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
            this.label1 = new System.Windows.Forms.Label();
            this.tBOX_MainPage = new System.Windows.Forms.TextBox();
            this.btn_RTL = new System.Windows.Forms.Button();
            this.btn_LTR = new System.Windows.Forms.Button();
            this.btn_Bold = new System.Windows.Forms.Button();
            this.btn_Center = new System.Windows.Forms.Button();
            this.btn_Italic = new System.Windows.Forms.Button();
            this.btn_Underline = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.label1.Font = new System.Drawing.Font("MV Boli", 25.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(526, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(346, 55);
            this.label1.TabIndex = 0;
            this.label1.Text = "SIMPLE WORD";
            // 
            // tBOX_MainPage
            // 
            this.tBOX_MainPage.Font = new System.Drawing.Font("Tahoma", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tBOX_MainPage.Location = new System.Drawing.Point(125, 167);
            this.tBOX_MainPage.Multiline = true;
            this.tBOX_MainPage.Name = "tBOX_MainPage";
            this.tBOX_MainPage.Size = new System.Drawing.Size(1183, 532);
            this.tBOX_MainPage.TabIndex = 1;
            // 
            // btn_RTL
            // 
            this.btn_RTL.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_RTL.Location = new System.Drawing.Point(125, 116);
            this.btn_RTL.Name = "btn_RTL";
            this.btn_RTL.Size = new System.Drawing.Size(104, 37);
            this.btn_RTL.TabIndex = 2;
            this.btn_RTL.Text = "RTL";
            this.btn_RTL.UseVisualStyleBackColor = true;
            this.btn_RTL.Click += new System.EventHandler(this.btn_RTL_Click);
            // 
            // btn_LTR
            // 
            this.btn_LTR.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LTR.Location = new System.Drawing.Point(245, 116);
            this.btn_LTR.Name = "btn_LTR";
            this.btn_LTR.Size = new System.Drawing.Size(104, 37);
            this.btn_LTR.TabIndex = 3;
            this.btn_LTR.Text = "LTR";
            this.btn_LTR.UseVisualStyleBackColor = true;
            this.btn_LTR.Click += new System.EventHandler(this.btn_LTR_Click);
            // 
            // btn_Bold
            // 
            this.btn_Bold.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Bold.Location = new System.Drawing.Point(584, 116);
            this.btn_Bold.Name = "btn_Bold";
            this.btn_Bold.Size = new System.Drawing.Size(104, 37);
            this.btn_Bold.TabIndex = 4;
            this.btn_Bold.Text = "BOLD";
            this.btn_Bold.UseVisualStyleBackColor = true;
            this.btn_Bold.Click += new System.EventHandler(this.btn_Bold_Click);
            // 
            // btn_Center
            // 
            this.btn_Center.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Center.Location = new System.Drawing.Point(364, 116);
            this.btn_Center.Name = "btn_Center";
            this.btn_Center.Size = new System.Drawing.Size(122, 37);
            this.btn_Center.TabIndex = 5;
            this.btn_Center.Text = "CENTER";
            this.btn_Center.UseVisualStyleBackColor = true;
            this.btn_Center.Click += new System.EventHandler(this.btn_Center_Click);
            // 
            // btn_Italic
            // 
            this.btn_Italic.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Italic.Location = new System.Drawing.Point(706, 116);
            this.btn_Italic.Name = "btn_Italic";
            this.btn_Italic.Size = new System.Drawing.Size(117, 37);
            this.btn_Italic.TabIndex = 6;
            this.btn_Italic.Text = "ITALIC";
            this.btn_Italic.UseVisualStyleBackColor = true;
            this.btn_Italic.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_Underline
            // 
            this.btn_Underline.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Underline.Location = new System.Drawing.Point(842, 116);
            this.btn_Underline.Name = "btn_Underline";
            this.btn_Underline.Size = new System.Drawing.Size(176, 37);
            this.btn_Underline.TabIndex = 7;
            this.btn_Underline.Text = "UNDERLINE";
            this.btn_Underline.UseVisualStyleBackColor = true;
            this.btn_Underline.Click += new System.EventHandler(this.btn_Underline_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.button1.Font = new System.Drawing.Font("Tahoma", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(625, 714);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(157, 49);
            this.button1.TabIndex = 8;
            this.button1.Text = "Save";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ClientSize = new System.Drawing.Size(1438, 766);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btn_Underline);
            this.Controls.Add(this.btn_Italic);
            this.Controls.Add(this.btn_Center);
            this.Controls.Add(this.btn_Bold);
            this.Controls.Add(this.btn_LTR);
            this.Controls.Add(this.btn_RTL);
            this.Controls.Add(this.tBOX_MainPage);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tBOX_MainPage;
        private System.Windows.Forms.Button btn_RTL;
        private System.Windows.Forms.Button btn_LTR;
        private System.Windows.Forms.Button btn_Bold;
        private System.Windows.Forms.Button btn_Center;
        private System.Windows.Forms.Button btn_Italic;
        private System.Windows.Forms.Button btn_Underline;
        private System.Windows.Forms.Button button1;
    }
}

