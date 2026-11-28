namespace Lb_15
{
    public partial class Form1 : Form
    {
        public int rowSelectedIndex = -1; // вибраний рядок таблиці

        public Form1()
        {
            InitializeComponent();
            UiTheme.Theme.Apply(this);
            Text = "Записи";
        }

        private bool HasSelectedRow =>
            rowSelectedIndex >= 0 && rowSelectedIndex < dataGridView1.Rows.Count
            && !dataGridView1.Rows[rowSelectedIndex].IsNewRow;

        private void FillRow(DataGridViewRow row)
        {
            row.Cells[0].Value = comboBox1.Text;
            row.Cells[1].Value = textBox1.Text;
            row.Cells[2].Value = textBox2.Text;
            row.Cells[3].Value = textBox3.Text; // раніше сюди теж писався textBox2
        }

        // Login
        private void button1_Click(object sender, EventArgs e)
        {
            using var login = new Form2();
            if (login.ShowDialog(this) == DialogResult.OK && login.LoggedInUser is { } user)
                Text = $"Записи — {user.Login} ({user.RoleName})";
        }

        // Add row
        private void button1_Click_1(object sender, EventArgs e)
        {
            int rowIndex = dataGridView1.Rows.Add();
            FillRow(dataGridView1.Rows[rowIndex]);
        }

        // Delete row
        private void button2_Click(object sender, EventArgs e)
        {
            if (!HasSelectedRow) return;
            dataGridView1.Rows.RemoveAt(rowSelectedIndex);
            rowSelectedIndex = -1;
        }

        // Edit row
        private void button3_Click(object sender, EventArgs e)
        {
            if (HasSelectedRow)
                FillRow(dataGridView1.Rows[rowSelectedIndex]);
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            rowSelectedIndex = e.RowIndex;

            var row = dataGridView1.Rows[rowSelectedIndex];
            if (row.Cells[0].Value != null) comboBox1.Text = row.Cells[0].Value.ToString();
            if (row.Cells[1].Value != null) textBox1.Text = row.Cells[1].Value.ToString();
            if (row.Cells[2].Value != null) textBox2.Text = row.Cells[2].Value.ToString();
            if (row.Cells[3].Value != null) textBox3.Text = row.Cells[3].Value.ToString();
        }

        private void OpenUserManagement()
        {
            using var userEdit = new Form3();
            userEdit.ShowDialog(this);
        }

        // Меню User
        private void userToolStripMenuItem_Click(object sender, EventArgs e) => OpenUserManagement();

        // Кнопка керування користувачами
        private void button4_Click(object sender, EventArgs e) => OpenUserManagement();
    }
}
