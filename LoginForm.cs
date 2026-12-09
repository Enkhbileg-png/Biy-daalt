using System.Data;
using Microsoft.Data.SqlClient;
namespace CycleCare;
public partial class LoginForm : Form
{
    SqlConnection con;
    SqlDataAdapter sda;
    DataTable dt;
    SqlCommand cmd;
    string QueryStr;

    public LoginForm()
    {
        InitializeComponent();
        con = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=CycleCareDB;Integrated Security=True;TrustServerCertificate=True");
    }
    private void btnLogin_Click(object sender, EventArgs e)
    {
        if (txtUser.Text == "" || txtPass.Text == "")
        {
            MessageBox.Show("Нэр болон нууц үгээ бөглөнө үү!");
            return;
        }

        QueryStr = "select * from Users where Username='" + txtUser.Text + "' and Password='" + txtPass.Text + "'";
        dt = new DataTable();
        sda = new SqlDataAdapter(QueryStr, con);
        sda.Fill(dt);

        if (dt.Rows.Count > 0)         // Мөр олдсон бол нэр, нууц үг зөв
        {
            Session.UserName = txtUser.Text.Trim();   // хэн нэвтэрснийг санана
            this.DialogResult = DialogResult.OK;      // цонх хаагдаж, үндсэн цонх нээгдэнэ
        }
        else
        {
            MessageBox.Show("Нэр эсвэл нууц үг буруу байна!");
        }
    }

    private void btnRegister_Click(object sender, EventArgs e)
    {
        if (txtUser.Text == "" || txtPass.Text == "")
        {
            MessageBox.Show("Нэр болон нууц үгээ бөглөнө үү!");
            return;
        }

        // 1. Ийм нэртэй хүн байгаа эсэхийг шалгана
        QueryStr = "select * from Users where Username='" + txtUser.Text + "'";
        dt = new DataTable();
        sda = new SqlDataAdapter(QueryStr, con);
        sda.Fill(dt);

        if (dt.Rows.Count > 0)
        {
            MessageBox.Show("Энэ нэр бүртгэлтэй байна!");
            return;
        }

        // 2. Байхгүй бол шинээр нэмнэ
        QueryStr = "insert into Users (Username, Password) values ('" + txtUser.Text + "', '" + txtPass.Text + "')";
        cmd = new SqlCommand(QueryStr, con);
        con.Open();
        cmd.ExecuteNonQuery();
        con.Close();

        MessageBox.Show("Амжилттай бүртгэгдлээ! Одоо нэвтэрнэ үү.");
    }
}