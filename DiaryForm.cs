namespace CycleCare;
public partial class DiaryForm : Form
{
    string filePath = Session.FilePath("diary");
    public DiaryForm()
    {
        InitializeComponent();
        lblDate.Text = "Өнөөдөр: " + DateTime.Today.ToString("yyyy.MM.dd");
        ShowHistory();   // нээгдэхэд өмнөх тэмдэглэлүүдийг харуулна
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        this.Close();
    }
    private void btnSave_Click(object sender, EventArgs e)
    {
        // 1. Тэмдэглэл хоосон эсэхийг шалгана
        if (txtNote.Text == "")
        {
            MessageBox.Show("Эхлээд тэмдэглэлээ бичнэ үү!");
            return;
        }

        // 2. Аль сэтгэл санаа сонгогдсоныг олно
        string mood = "";
        if (rdoHappy.Checked)
        {
            mood = "😊 Сайхан";
        }
        else if (rdoNormal.Checked)
        {
            mood = "😐 Хэвийн";
        }
        else if (rdoSad.Checked)
        {
            mood = "😢 Гунигтай";
        }
        else if (rdoAngry.Checked)
        {
            mood = "😠 Ууртай";
        }
        else if (rdoTired.Checked)
        {
            mood = "😴 Ядарсан";
        }

        // 3. Нэг тэмдэглэл = файлын нэг мөр:  огноо|сэтгэл санаа|бичвэр
        string note = txtNote.Text.Replace("\r\n", " ");   // мөр шилжилтийг хоосон зайгаар солино
        note = note.Replace("|", "/");                     // | тэмдэгт бидний тусгаарлагч тул солино
        string line = DateTime.Today.ToString("yyyy.MM.dd") + "|" + mood + "|" + note + "\r\n";

        // 4. Файлын төгсгөлд нэмж хадгална (файл байхгүй бол өөрөө үүснэ)
        File.AppendAllText(filePath, line);

        // 5. Бичих талбарыг цэвэрлээд, түүхийг шинэчилнэ
        txtNote.Text = "";
        ShowHistory();
        MessageBox.Show("Тэмдэглэл хадгалагдлаа! 🌸");
    }

    private void btnDeleteAll_Click(object sender, EventArgs e) // "Бүгдийг устгах" товч: файлыг бүхэлд нь устгана
    {
        if (File.Exists(filePath) == false)
        {
            MessageBox.Show("Устгах тэмдэглэл алга байна.");
            return;
        }

        // Yes / No гэсэн асуулт гаргаж, баталгаажуулна
        DialogResult answer = MessageBox.Show(
            "Бүх тэмдэглэлийг устгах уу? Буцаах боломжгүй!",
            "Баталгаажуулах",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (answer == DialogResult.Yes)
        {
            File.Delete(filePath);   // файлыг устгана
            ShowHistory();
            MessageBox.Show("Бүх тэмдэглэл устгагдлаа.");
        }
    }

    private void btnDeleteLast_Click(object sender, EventArgs e)     // "Сүүлийнхийг устгах" товч: хамгийн сүүлд бичсэн нэг тэмдэглэлийг устгана
    {
        if (File.Exists(filePath) == false)
        {
            MessageBox.Show("Устгах тэмдэглэл алга байна.");
            return;
        }

        string[] lines = File.ReadAllLines(filePath);
        if (lines.Length == 0)
        {
            MessageBox.Show("Устгах тэмдэглэл алга байна.");
            return;
        }

        DialogResult answer = MessageBox.Show(
            "Сүүлийн тэмдэглэлийг устгах уу?",
            "Баталгаажуулах",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
        {
            // Сүүлийн мөрөөс бусдыг шинэ массивт хуулна
            string[] newLines = new string[lines.Length - 1];
            for (int i = 0; i < newLines.Length; i++)
            {
                newLines[i] = lines[i];
            }

            File.WriteAllLines(filePath, newLines);   // файлыг шинэ мөрүүдээр дарж бичнэ
            ShowHistory();
        }
    }
    // Файлаас бүх тэмдэглэлийг уншиж баруун талын TextBox-д харуулна
    private void ShowHistory()
    {
        if (File.Exists(filePath) == false)
        {
            txtHistory.Text = "Одоохондоо тэмдэглэл алга.";
            return;
        }
        string[] lines = File.ReadAllLines(filePath);
        string result = "";

        // Сүүлийн мөрөөс эхлэн (хамгийн шинэ нь дээрээ) уншина
        for (int i = lines.Length - 1; i >= 0; i--)
        {
            string[] parts = lines[i].Split('|');   // | тэмдэгтээр 3 хэсэгт хуваана

            if (parts.Length == 3)
            {
                result += parts[0] + "   " + parts[1] + "\r\n";   // огноо + сэтгэл санаа
                result += parts[2] + "\r\n\r\n";                  // бичвэр
            }
        }

        if (result == "")
        {
            result = "Одоохондоо тэмдэглэл алга.";
        }
        txtHistory.Text = result;
    }
}
