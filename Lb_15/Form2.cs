namespace Lb_15
{
    /// <summary>Вхід у систему за списком користувачів з User.TXT.</summary>
    public partial class Form2 : Form
    {
        private List<User> users = new();

        /// <summary>Рівень доступу користувача, що увійшов (-1 — вхід не виконано).</summary>
        public int userRoleId = -1;

        /// <summary>Користувач, що увійшов, або null.</summary>
        public User? LoggedInUser { get; private set; }

        public Form2()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            AcceptButton = button1;
            CancelButton = button2;
            Password.UseSystemPasswordChar = true;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            try
            {
                users = UserStore.Load();
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Не вдалося прочитати {UserStore.FileName}:\n{ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (users.Count == 0)
                MessageBox.Show(this, $"Список користувачів порожній: файл {UserStore.FileName} не знайдено поруч із програмою.",
                    "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Раніше "Wrong login or password" показувалося для кожного
            // невідповідного користувача, а форма завжди закривалася як OK.
            var user = users.FirstOrDefault(u => u.Login == Login.Text && u.Password == Password.Text);
            if (user == null)
            {
                MessageBox.Show(this, "Wrong login or password", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DialogResult = DialogResult.None; // лишаємо вікно відкритим для повторної спроби
                Password.SelectAll();
                Password.Focus();
                return;
            }

            LoggedInUser = user;
            userRoleId = user.Access;
        }
    }
}
