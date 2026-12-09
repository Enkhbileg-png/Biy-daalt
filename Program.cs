namespace CycleCare;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        LoginForm login = new LoginForm();
        if (login.ShowDialog() == DialogResult.OK)   // нэвтэрсэн бол
        {
            Application.Run(new MainForm());          // үндсэн цонх нээгдэнэ
        }
    }
}
