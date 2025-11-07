namespace make_my_own_contril_test1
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
            this.button1 = new System.Windows.Forms.Button();
            this.ctrlsimplecalc2 = new make_my_own_contril_test1.ctrlsimplecalc();
            this.ctrlsimplecalc1 = new make_my_own_contril_test1.ctrlsimplecalc();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(692, 104);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(135, 34);
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ctrlsimplecalc2
            // 
            this.ctrlsimplecalc2.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlsimplecalc2.Location = new System.Drawing.Point(13, 210);
            this.ctrlsimplecalc2.Margin = new System.Windows.Forms.Padding(4);
            this.ctrlsimplecalc2.Name = "ctrlsimplecalc2";
            this.ctrlsimplecalc2.Size = new System.Drawing.Size(328, 214);
            this.ctrlsimplecalc2.TabIndex = 4;
            // 
            // ctrlsimplecalc1
            // 
            this.ctrlsimplecalc1.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlsimplecalc1.Location = new System.Drawing.Point(2, -28);
            this.ctrlsimplecalc1.Margin = new System.Windows.Forms.Padding(4);
            this.ctrlsimplecalc1.Name = "ctrlsimplecalc1";
            this.ctrlsimplecalc1.Size = new System.Drawing.Size(375, 249);
            this.ctrlsimplecalc1.TabIndex = 0;
            this.ctrlsimplecalc1.Load += new System.EventHandler(this.ctrlsimplecalc1_Load);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1011, 551);
            this.Controls.Add(this.ctrlsimplecalc2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.ctrlsimplecalc1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private ctrlsimplecalc ctrlsimplecalc1;
        private System.Windows.Forms.Button button1;
        private ctrlsimplecalc ctrlsimplecalc2;
    }
}

