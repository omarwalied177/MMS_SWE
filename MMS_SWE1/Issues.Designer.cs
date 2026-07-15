
namespace MMS_SWE1
{
    partial class Issues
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.artcount = new System.Windows.Forms.Label();
            this.ArticlesL = new System.Windows.Forms.Label();
            this.status = new System.Windows.Forms.Label();
            this.StatusL = new System.Windows.Forms.Label();
            this.edition = new System.Windows.Forms.Label();
            this.EditionL = new System.Windows.Forms.Label();
            this.title = new System.Windows.Forms.Label();
            this.titleL = new System.Windows.Forms.Label();
            this.getIssue_btn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(56, 64);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(931, 22);
            this.textBox1.TabIndex = 15;
            // 
            // artcount
            // 
            this.artcount.AutoSize = true;
            this.artcount.Location = new System.Drawing.Point(1069, 176);
            this.artcount.Name = "artcount";
            this.artcount.Size = new System.Drawing.Size(44, 17);
            this.artcount.TabIndex = 30;
            this.artcount.Text = "NULL";
            this.artcount.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // ArticlesL
            // 
            this.ArticlesL.AutoSize = true;
            this.ArticlesL.Location = new System.Drawing.Point(1069, 144);
            this.ArticlesL.Name = "ArticlesL";
            this.ArticlesL.Size = new System.Drawing.Size(95, 17);
            this.ArticlesL.TabIndex = 29;
            this.ArticlesL.Text = "Articles Count";
            // 
            // status
            // 
            this.status.AutoSize = true;
            this.status.Location = new System.Drawing.Point(717, 176);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(44, 17);
            this.status.TabIndex = 28;
            this.status.Text = "NULL";
            // 
            // StatusL
            // 
            this.StatusL.AutoSize = true;
            this.StatusL.Location = new System.Drawing.Point(717, 144);
            this.StatusL.Name = "StatusL";
            this.StatusL.Size = new System.Drawing.Size(48, 17);
            this.StatusL.TabIndex = 27;
            this.StatusL.Text = "Status";
            // 
            // edition
            // 
            this.edition.AutoSize = true;
            this.edition.Location = new System.Drawing.Point(365, 176);
            this.edition.Name = "edition";
            this.edition.Size = new System.Drawing.Size(44, 17);
            this.edition.TabIndex = 26;
            this.edition.Text = "NULL";
            // 
            // EditionL
            // 
            this.EditionL.AutoSize = true;
            this.EditionL.Location = new System.Drawing.Point(365, 144);
            this.EditionL.Name = "EditionL";
            this.EditionL.Size = new System.Drawing.Size(77, 17);
            this.EditionL.TabIndex = 25;
            this.EditionL.Text = "Edition No.";
            // 
            // title
            // 
            this.title.AutoSize = true;
            this.title.Location = new System.Drawing.Point(53, 176);
            this.title.Name = "title";
            this.title.Size = new System.Drawing.Size(44, 17);
            this.title.TabIndex = 24;
            this.title.Text = "NULL";
            // 
            // titleL
            // 
            this.titleL.AutoSize = true;
            this.titleL.Location = new System.Drawing.Point(53, 144);
            this.titleL.Name = "titleL";
            this.titleL.Size = new System.Drawing.Size(72, 17);
            this.titleL.TabIndex = 23;
            this.titleL.Text = "Issue Title";
            // 
            // getIssue_btn
            // 
            this.getIssue_btn.Location = new System.Drawing.Point(1024, 52);
            this.getIssue_btn.Name = "getIssue_btn";
            this.getIssue_btn.Size = new System.Drawing.Size(203, 46);
            this.getIssue_btn.TabIndex = 31;
            this.getIssue_btn.Text = "Get Issue Details";
            this.getIssue_btn.UseVisualStyleBackColor = true;
            this.getIssue_btn.Click += new System.EventHandler(this.getIssue_btn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(53, 44);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(88, 17);
            this.label2.TabIndex = 32;
            this.label2.Text = "Issue Details";
            // 
            // Issues
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1325, 430);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.getIssue_btn);
            this.Controls.Add(this.artcount);
            this.Controls.Add(this.ArticlesL);
            this.Controls.Add(this.status);
            this.Controls.Add(this.StatusL);
            this.Controls.Add(this.edition);
            this.Controls.Add(this.EditionL);
            this.Controls.Add(this.title);
            this.Controls.Add(this.titleL);
            this.Controls.Add(this.textBox1);
            this.Name = "Issues";
            this.Text = "Issues";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label artcount;
        private System.Windows.Forms.Label ArticlesL;
        private System.Windows.Forms.Label status;
        private System.Windows.Forms.Label StatusL;
        private System.Windows.Forms.Label edition;
        private System.Windows.Forms.Label EditionL;
        private System.Windows.Forms.Label title;
        private System.Windows.Forms.Label titleL;
        private System.Windows.Forms.Button getIssue_btn;
        private System.Windows.Forms.Label label2;
    }
}