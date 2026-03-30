namespace zad6_1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTitle;
        private System.Windows.Forms.TextBox txtAuthor;
        private System.Windows.Forms.TextBox txtYear;
        private System.Windows.Forms.Button btnShow;
        private System.Windows.Forms.Label lblResult;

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
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTitle = new System.Windows.Forms.TextBox();
            this.txtAuthor = new System.Windows.Forms.TextBox();
            this.txtYear = new System.Windows.Forms.TextBox();
            this.btnShow = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(30, 30);
            this.label1.Text = "Название:";

            // txtTitle
            this.txtTitle.Location = new System.Drawing.Point(120, 30);
            this.txtTitle.Size = new System.Drawing.Size(200, 23);

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 70);
            this.label2.Text = "Автор:";

            // txtAuthor
            this.txtAuthor.Location = new System.Drawing.Point(120, 70);
            this.txtAuthor.Size = new System.Drawing.Size(200, 23);

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(30, 110);
            this.label3.Text = "Год:";

            // txtYear
            this.txtYear.Location = new System.Drawing.Point(120, 110);
            this.txtYear.Size = new System.Drawing.Size(200, 23);

            // btnShow
            this.btnShow.Location = new System.Drawing.Point(120, 150);
            this.btnShow.Size = new System.Drawing.Size(200, 30);
            this.btnShow.Text = "Показать";
            this.btnShow.Click += new System.EventHandler(this.btnShow_Click);

            // lblResult
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(30, 200);
            this.lblResult.Size = new System.Drawing.Size(0, 15);

            // Form1
            this.ClientSize = new System.Drawing.Size(400, 260);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtTitle);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtAuthor);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtYear);
            this.Controls.Add(this.btnShow);
            this.Controls.Add(this.lblResult);
            this.Text = "Книга";

            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
