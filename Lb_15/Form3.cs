namespace Lb_15
{
    /// <summary>Керування користувачами: перегляд і редагування User.TXT.</summary>
    public partial class Form3 : Form
    {
        public int rowSelectedIndex = -1;

        public Form3()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            Text = "Users";
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            try
            {
                // Раніше рядки таблиці не створювалися і завантаження падало з
                // ArgumentOutOfRangeException.
                foreach (var user in UserStore.Load())
                    dataGridView1.Rows.Add(user.Login, user.Password, user.Access.ToString());
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Не вдалося прочитати {UserStore.FileName}:\n{ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool HasSelectedRow =>
            rowSelectedIndex >= 0 && rowSelectedIndex < dataGridView1.Rows.Count
            && !dataGridView1.Rows[rowSelectedIndex].IsNewRow;

        /// <summary>Перевіряє поля вводу; рівень доступу має бути числом.</summary>
        private bool TryReadInput(out string[] values)
        {
            values = new[] { textBox1.Text.Trim(), textBox2.Text.Trim(), textBox3.Text.Trim() };
            if (values[0].Length == 0 || values[1].Length == 0 || !int.TryParse(values[2], out _))
            {
                MessageBox.Show(this, "Вкажіть логін, пароль і числовий рівень доступу (5 — адміністратор, 4 — користувач).",
                    "Users", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // Add — додає новий рядок (раніше перезаписував вибраний, а доступ брав з поля пароля).
        private void button1_Click(object sender, EventArgs e)
        {
            if (!TryReadInput(out var values)) return;
            rowSelectedIndex = dataGridView1.Rows.Add(values);
        }

        // Delete — видаляє вибраний рядок (раніше завжди останній).
        private void button2_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRow) return;
            dataGridView1.Rows.RemoveAt(rowSelectedIndex);
            rowSelectedIndex = -1;
        }

        // Edit
        private void button3_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRow || !TryReadInput(out var values)) return;
            var row = dataGridView1.Rows[rowSelectedIndex];
            for (int i = 0; i < values.Length; i++)
                row.Cells[i].Value = values[i];
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // клік по заголовку
            rowSelectedIndex = e.RowIndex;

            var row = dataGridView1.Rows[rowSelectedIndex];
            textBox1.Text = row.Cells[0].Value?.ToString() ?? "";
            textBox2.Text = row.Cells[1].Value?.ToString() ?? "";
            textBox3.Text = row.Cells[2].Value?.ToString() ?? "";
        }

        // Ok — зберігає список у User.TXT (раніше кнопка нічого не робила).
        private void button4_Click(object sender, EventArgs e)
        {
            var users = new List<User>();
            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.IsNewRow) continue;
                var login = row.Cells[0].Value?.ToString()?.Trim() ?? "";
                var password = row.Cells[1].Value?.ToString()?.Trim() ?? "";
                if (login.Length == 0 || !int.TryParse(row.Cells[2].Value?.ToString(), out int access)) continue;
                users.Add(new User(login, password, access));
            }

            try
            {
                UserStore.Save(users);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                MessageBox.Show(this, $"Не вдалося зберегти {UserStore.FileName}:\n{ex.Message}", "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DialogResult = DialogResult.None;
            }
        }
    }
}
