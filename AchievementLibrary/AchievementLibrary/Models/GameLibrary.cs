using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace AchievementLibrary.Models
{
    public class GameLibrary
    {
        private List<Game> games;
        private const string GAMES_FILE = "games.json";
        private const string PROGRESS_FILE = "progress.json";
        private const string ICONS_FOLDER = "icons";

        public GameLibrary()
        {
            games = new List<Game>();
            EnsureFoldersExist();
            LoadGamesFromJson();
            LoadProgress();
        }

        public List<Game> GetAllGames() => games;

        private void EnsureFoldersExist()
        {
            if (!Directory.Exists(ICONS_FOLDER))
            {
                Directory.CreateDirectory(ICONS_FOLDER);
            }
        }

        private void LoadGamesFromJson()
        {
            if (!File.Exists(GAMES_FILE))
            {
                CreateEmptyTemplate();
                return;
            }

            try
            {
                string json = File.ReadAllText(GAMES_FILE);
                var gameDtos = JsonConvert.DeserializeObject<List<GameDto>>(json);

                if (gameDtos == null)
                {
                    MessageBox.Show($"Файл {GAMES_FILE} пуст или содержит неверный формат.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                games.Clear(); // Очищаем — только JSON!

                foreach (var dto in gameDtos)
                {
                    var game = new Game(dto.Title, dto.IconPath);
                    if (dto.Achievements != null)
                    {
                        foreach (var achDto in dto.Achievements)
                        {
                            game.AddAchievement(new Achievement(
                                achDto.Title,
                                achDto.Description,
                                achDto.Guide,
                                achDto.IsSecret));
                        }
                    }
                    games.Add(game);
                }

               
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки из {GAMES_FILE}:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CreateEmptyTemplate()
        {
            var template = new List<GameDto>
            {
                new GameDto
                {
                    Title = "Пример игры",
                    IconPath = "icons/default.png",
                    Achievements = new List<AchievementDto>
                    {
                        new AchievementDto
                        {
                            Title = "Пример достижения",
                            Description = "Описание примера",
                            Guide = "Гайд по примеру...",
                            IsSecret = false
                        }
                    }
                }
            };

            string json = JsonConvert.SerializeObject(template, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText(GAMES_FILE, json);
            MessageBox.Show($"Создан шаблон {GAMES_FILE}. Отредактируйте его и перезапустите приложение.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public void SaveProgress()
        {
            try
            {
                var progressData = new List<ProgressItem>();

                foreach (var game in games)
                {
                    foreach (var achievement in game.Achievements)
                    {
                        progressData.Add(new ProgressItem
                        {
                            GameTitle = game.Title,
                            AchievementTitle = achievement.Title,
                            IsCompleted = achievement.IsCompleted
                        });
                    }
                }

                string json = JsonConvert.SerializeObject(progressData, Newtonsoft.Json.Formatting.Indented);
                File.WriteAllText(PROGRESS_FILE, json);
            }
            catch { }
        }

        public void LoadProgress()
        {
            if (!File.Exists(PROGRESS_FILE)) return;

            try
            {
                string json = File.ReadAllText(PROGRESS_FILE);
                var progressData = JsonConvert.DeserializeObject<List<ProgressItem>>(json);

                if (progressData == null) return;

                foreach (var item in progressData)
                {
                    var game = games.Find(g => g.Title == item.GameTitle);
                    if (game != null)
                    {
                        var achievement = game.Achievements.Find(a => a.Title == item.AchievementTitle);
                        if (achievement != null)
                        {
                            achievement.IsCompleted = item.IsCompleted;
                        }
                    }
                }
            }
            catch { }
        }
    }

    public class GameDto
    {
        public string Title { get; set; }
        public string IconPath { get; set; }
        public List<AchievementDto> Achievements { get; set; }
    }

    public class AchievementDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Guide { get; set; }
        public bool IsSecret { get; set; }
    }

    public class ProgressItem
    {
        public string GameTitle { get; set; }
        public string AchievementTitle { get; set; }
        public bool IsCompleted { get; set; }
    }
}