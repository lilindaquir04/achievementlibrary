namespace AchievementLibrary
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            this.lvGames = new System.Windows.Forms.ListView();
            this.imageListGames = new System.Windows.Forms.ImageList(this.components);
            this.clbAchievements = new System.Windows.Forms.CheckedListBox();
            this.btnShowGuide = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnClearSearch = new System.Windows.Forms.Button();
            this.btnResetProgress = new System.Windows.Forms.Button();
            this.lblStats = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.imageListGames.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            this.imageListGames.ImageSize = new System.Drawing.Size(32, 32);
            this.imageListGames.TransparentColor = System.Drawing.Color.Transparent;

            this.lvGames.LargeImageList = this.imageListGames;
            this.lvGames.Location = new System.Drawing.Point(12, 35);
            this.lvGames.Name = "lvGames";
            this.lvGames.Size = new System.Drawing.Size(200, 394);
            this.lvGames.SmallImageList = this.imageListGames;
            this.lvGames.TabIndex = 0;
            this.lvGames.UseCompatibleStateImageBehavior = false;
            this.lvGames.View = System.Windows.Forms.View.SmallIcon;
            this.lvGames.SelectedIndexChanged += new System.EventHandler(this.lvGames_SelectedIndexChanged);

            this.clbAchievements.FormattingEnabled = true;
            this.clbAchievements.Location = new System.Drawing.Point(218, 35);
            this.clbAchievements.Name = "clbAchievements";
            this.clbAchievements.Size = new System.Drawing.Size(250, 394);
            this.clbAchievements.TabIndex = 1;
            this.clbAchievements.ItemCheck += new System.Windows.Forms.ItemCheckEventHandler(this.clbAchievements_ItemCheck);

            this.btnShowGuide.Location = new System.Drawing.Point(218, 435);
            this.btnShowGuide.Name = "btnShowGuide";
            this.btnShowGuide.Size = new System.Drawing.Size(250, 30);
            this.btnShowGuide.TabIndex = 2;
            this.btnShowGuide.Text = "Показать гайд";
            this.btnShowGuide.UseVisualStyleBackColor = true;
            this.btnShowGuide.Click += new System.EventHandler(this.btnShowGuide_Click);

            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Игры:";

            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(218, 19);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(82, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Достижения:";

            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(218, 470);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Поиск по достижениям:";

            this.txtSearch.Location = new System.Drawing.Point(218, 486);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(250, 20);
            this.txtSearch.TabIndex = 6;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);

            this.btnClearSearch.Location = new System.Drawing.Point(393, 512);
            this.btnClearSearch.Name = "btnClearSearch";
            this.btnClearSearch.Size = new System.Drawing.Size(75, 23);
            this.btnClearSearch.TabIndex = 7;
            this.btnClearSearch.Text = "Сбросить";
            this.btnClearSearch.UseVisualStyleBackColor = true;
            this.btnClearSearch.Click += new System.EventHandler(this.btnClearSearch_Click);

            this.btnResetProgress.Location = new System.Drawing.Point(12, 435);
            this.btnResetProgress.Name = "btnResetProgress";
            this.btnResetProgress.Size = new System.Drawing.Size(200, 30);
            this.btnResetProgress.TabIndex = 8;
            this.btnResetProgress.Text = "Сбросить прогресс";
            this.btnResetProgress.UseVisualStyleBackColor = true;
            this.btnResetProgress.Click += new System.EventHandler(this.btnResetProgress_Click);

            this.lblStats.AutoSize = true;
            this.lblStats.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.lblStats.Location = new System.Drawing.Point(218, 538);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(107, 13);
            this.lblStats.TabIndex = 9;
            this.lblStats.Text = "Получено: 0 из 0";

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 565);
            this.Controls.Add(this.lblStats);
            this.Controls.Add(this.btnResetProgress);
            this.Controls.Add(this.btnClearSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnShowGuide);
            this.Controls.Add(this.clbAchievements);
            this.Controls.Add(this.lvGames);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Библиотека Достижений";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ListView lvGames;
        private System.Windows.Forms.ImageList imageListGames;
        private System.Windows.Forms.CheckedListBox clbAchievements;
        private System.Windows.Forms.Button btnShowGuide;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnClearSearch;
        private System.Windows.Forms.Button btnResetProgress;
        private System.Windows.Forms.Label lblStats;
    }
}
