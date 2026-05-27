namespace Question1_2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnGreeting;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnGreeting = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(50, 50);
            this.label1.Text = "Enter your name:";

            // txtName
            this.txtName.Location = new System.Drawing.Point(170, 50);
            this.txtName.Size = new System.Drawing.Size(150, 23);

            // btnGreeting
            this.btnGreeting.Location = new System.Drawing.Point(170, 100);
            this.btnGreeting.Size = new System.Drawing.Size(100, 30);
            this.btnGreeting.Text = "Greeting";
            this.btnGreeting.Click += new System.EventHandler(this.btnGreeting_Click);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 200);

            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.btnGreeting);

            this.Name = "Form1";
            this.Text = "Greeting App";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}