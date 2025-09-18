namespace AchievementLibrary.Models
{
    public class Achievement
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Guide { get; set; }
        public bool IsSecret { get; set; }
        public bool IsCompleted { get; set; } = false;

        public Achievement(string title, string description, string guide, bool isSecret = false)
        {
            Title = title;
            Description = description;
            Guide = guide;
            IsSecret = isSecret;
        }

        public override string ToString()
        {
            string secretTag = IsSecret ? " (Секретное)" : "";
            string completedTag = IsCompleted ? " ✓" : "";
            return $"{Title}{secretTag}{completedTag}";
        }
    }
}