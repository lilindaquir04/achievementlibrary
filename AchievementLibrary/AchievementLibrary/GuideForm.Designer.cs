namespace AchievementLibrary
{
    partial class GuideForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.rtbGuide = new System.Windows.Forms.RichTextBox();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(12, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(98, 24);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Заголовок";

            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Italic);
            this.lblDescription.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            this.lblDescription.Location = new System.Drawing.Point(15, 45);
            this.lblDescription.MaximumSize = new System.Drawing.Size(450, 0);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(82, 17);
            this.lblDescription.TabIndex = 3;
            this.lblDescription.Text = "Описание...";

            this.rtbGuide.Location = new System.Drawing.Point(15, 80);
            this.rtbGuide.Name = "rtbGuide";
            this.rtbGuide.ReadOnly = true;
            this.rtbGuide.ScrollBars = System.Windows.Forms.RichTextBoxScrollBars.Vertical;
            this.rtbGuide.Size = new System.Drawing.Size(450, 260);
            this.rtbGuide.TabIndex = 1;
            this.rtbGuide.Text = "";

            this.btnClose.Location = new System.Drawing.Point(390, 350);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 30);
            this.btnClose.TabIndex = 2;
            this.btnClose.Text = "Закрыть";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 390);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.rtbGuide);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GuideForm";
            this.Text = "Гайд по достижению";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.RichTextBox rtbGuide;
        private System.Windows.Forms.Button btnClose;
    }
}