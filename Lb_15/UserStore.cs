namespace Lb_15
{
    /// <summary>Обліковий запис: логін, пароль і рівень доступу (5 — адміністратор, 4 — користувач).</summary>
    public record User(string Login, string Password, int Access)
    {
        public const int AdminAccess = 5;
        public const int UserAccess = 4;

        public string RoleName => Access switch
        {
            AdminAccess => "адміністратор",
            UserAccess => "користувач",
            _ => $"доступ {Access}",
        };
    }

    /// <summary>
    /// Читання та запис User.TXT. Формат: рядок "/" і за ним три рядки —
    /// логін, пароль, рівень доступу.
    /// </summary>
    public static class UserStore
    {
        public const string FileName = "User.TXT";
        private const string Separator = "/";

        public static string FilePath => Path.Combine(AppContext.BaseDirectory, FileName);

        /// <summary>
        /// Завантажує всіх користувачів. Пошкоджені записи пропускаються.
        /// Раніше після кожного запису пропускався наступний "/", тож
        /// завантажувався лише кожен другий користувач.
        /// </summary>
        public static List<User> Load()
        {
            var users = new List<User>();
            if (!File.Exists(FilePath)) return users;

            string[] lines = File.ReadAllLines(FilePath);
            for (int i = 0; i + 3 < lines.Length; i++)
            {
                if (lines[i].Trim() != Separator) continue;

                if (int.TryParse(lines[i + 3].Trim(), out int access))
                    users.Add(new User(lines[i + 1].Trim(), lines[i + 2].Trim(), access));
                i += 3;
            }
            return users;
        }

        public static void Save(IEnumerable<User> users)
        {
            var lines = new List<string>();
            foreach (var user in users)
            {
                lines.Add(Separator);
                lines.Add(user.Login);
                lines.Add(user.Password);
                lines.Add(user.Access.ToString());
            }
            File.WriteAllLines(FilePath, lines);
        }
    }
}
