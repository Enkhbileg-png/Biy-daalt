namespace CycleCare;
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }
    private void btnCalendar_Click(object sender, EventArgs e)
    {
        CalendarForm f = new CalendarForm();
        this.Hide();       // үндсэн формоо түр нууна
        f.ShowDialog();    // 2-р формыг нээнэ
        this.Show();       // 2-р форм хаагдахад үндсэн форм буцаж гарна
    }
    private void btnSymptoms_Click(object sender, EventArgs e)
    {
        SymptomsForm f = new SymptomsForm();
        this.Hide();
        f.ShowDialog();
        this.Show();
    }
    private void btnDiary_Click(object sender, EventArgs e)
    {
        DiaryForm f = new DiaryForm();
        this.Hide();
        f.ShowDialog();
        this.Show();
    }

    private void btnExit_Click(object sender, EventArgs e)
    {
        this.Close();
    }
}
