using System.Collections.Generic;
using System.Drawing;

namespace AchievementLibrary.Models
{
    public class Game
    {
        public string Title { get; set; }
        public List<Achievement> Achievements { get; set; }
        public string IconPath { get; set; }

        public Game(string title, string iconPath = null)
        {
            Title = title;
            Achievements = new List<Achievement>();
            IconPath = iconPath ?? "icons/default.png";
        }

        public void AddAchievement(Achievement achievement)
        {
            Achievements.Add(achievement);
        }

        public override string ToString()
        {
            return Title;
        }
    }
}