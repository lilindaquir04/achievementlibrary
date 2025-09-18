using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AchievementLibrary.Models;

namespace AchievementLibrary
{
    public partial class Form1 : Form
    {
        private GameLibrary gameLibrary;
        private Game selectedGame;
        private string currentSearchTerm = "";
        private bool isUpdating = false;

        public Form1()
        {
            InitializeComponent();
            gameLibrary = new GameLibrary();
            LoadGamesToListBox();
        }

        private void LoadGamesToListBox()
        {
            lvGames.Items.Clear();
            LoadGameIcons();

            foreach (var game in gameLibrary.GetAllGames())
            {
                var item = new ListViewItem(game.Title, game.Title);
                lvGames.Items.Add(item);
            }
        }

        private void LoadGameIcons()
        {
            imageListGames.Images.Clear();

            foreach (var game in gameLibrary.GetAllGames())
            {
                try
                {
                    if (File.Exists(game.IconPath))
                    {
                        var img = Image.FromFile(game.IconPath);
                        imageListGames.Images.Add(game.Title, img);
                    }
                    else
                    {
                        var img = CreateDefaultIcon(game.Title);
                        imageListGames.Images.Add(game.Title, img);
                    }
                }
                catch
                {
                    var img = CreateDefaultIcon(game.Title);
                    imageListGames.Images.Add(game.Title, img);
                }
            }
        }

        private Image CreateDefaultIcon(string text)
        {
            var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(64, 64, 64));
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                using (var font = new Font("Arial", 12, FontStyle.Bold))
                using (var brush = new SolidBrush(Color.White))
                {
                    g.DrawString(text.Substring(0, 1), font, brush, 6, 4);
                }
            }
            return bmp;
        }

        private void lvGames_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvGames.SelectedItems.Count > 0)
            {
                var selectedTitle = lvGames.SelectedItems[0].Text;
                selectedGame = gameLibrary.GetAllGames().Find(g => g.Title == selectedTitle);
                FilterAchievements();
            }
        }

        private void FilterAchievements()
        {
            if (selectedGame == null)
            {
                clbAchievements.Items.Clear();
                lblStats.Text = "";
                return;
            }

            isUpdating = true;

            clbAchievements.Items.Clear();

            var filteredAchievements = GetFilteredAchievements();

            foreach (var achievement in filteredAchievements)
            {
                clbAchievements.Items.Add(achievement.ToString());
                int index = clbAchievements.Items.Count - 1;
                clbAchievements.SetItemChecked(index, achievement.IsCompleted);
            }

            int completed = filteredAchievements.Count(a => a.IsCompleted);
            lblStats.Text = $"Получено: {completed} из {filteredAchievements.Count}";

            isUpdating = false;
        }

        private List<Achievement> GetFilteredAchievements()
        {
            if (selectedGame == null) return new List<Achievement>();

            return string.IsNullOrWhiteSpace(currentSearchTerm)
                ? selectedGame.Achievements.ToList()
                : selectedGame.Achievements.Where(a =>
                    a.Title.ToLower().Contains(currentSearchTerm) ||
                    a.Description.ToLower().Contains(currentSearchTerm) ||
                    a.Guide.ToLower().Contains(currentSearchTerm)).ToList();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            currentSearchTerm = txtSearch.Text.Trim().ToLower();
            FilterAchievements();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
        }

        private void clbAchievements_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (isUpdating) return;

            var filtered = GetFilteredAchievements();
            if (e.Index >= 0 && e.Index < filtered.Count)
            {
                var achievement = filtered[e.Index];
                achievement.IsCompleted = (e.NewValue == CheckState.Checked);
                FilterAchievements();
                gameLibrary.SaveProgress();
            }
        }

        private void btnShowGuide_Click(object sender, EventArgs e)
        {
            if (clbAchievements.SelectedIndex >= 0)
            {
                var filtered = GetFilteredAchievements();
                if (clbAchievements.SelectedIndex < filtered.Count)
                {
                    var achievement = filtered[clbAchievements.SelectedIndex];
                    var guideForm = new GuideForm(achievement);
                    guideForm.ShowDialog();
                }
            }
            else
            {
                MessageBox.Show("Сначала выберите достижение!", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnResetProgress_Click(object sender, EventArgs e)
        {
            if (selectedGame != null)
            {
                foreach (var achievement in selectedGame.Achievements)
                {
                    achievement.IsCompleted = false;
                }
                FilterAchievements();
                gameLibrary.SaveProgress();
                MessageBox.Show("Прогресс по игре сброшен!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}