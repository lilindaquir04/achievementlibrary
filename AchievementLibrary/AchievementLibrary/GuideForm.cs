using System;
using System.Windows.Forms;
using AchievementLibrary.Models;

namespace AchievementLibrary
{
    public partial class GuideForm : Form
    {
        public GuideForm(Achievement achievement)
        {
            InitializeComponent();
            lblTitle.Text = achievement.Title;
            lblDescription.Text = achievement.Description;
            rtbGuide.Text = achievement.Guide;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
