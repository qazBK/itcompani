using itcompani.Models;

namespace itcompani
{
    public partial class FormLogin : Form
    {
        public User CurentUser;

        public bool IsGauste = false;

        public FormLogin()
        {
            InitializeComponent();
        }

        private void BtLog_Click(object sender, EventArgs e)
        {
            if (String.IsNullOrEmpty(TbLogin.Text) || String.IsNullOrEmpty(TbPasvord.Text))
            {
                MessageBox.Show("Введите логи и пароль", "Ощибка", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }
            using (var db = new ItDbContext())
            {
                var user = db.Users.Where(w => w.Email == TbLogin.Text && w.Passvord == TbPasvord.Text).FirstOrDefault();

                if (user != null)
                {
                    CurentUser = user;

                    IsGauste = false;

                    this.DialogResult = DialogResult.OK;
                    this.Close();

                }
                else
                {
                    MessageBox.Show("Пользователь ненайден", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                }
            }
        }

        private void BtGuest_Click(object sender, EventArgs e)
        {
            CurentUser = null;
            IsGauste = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
