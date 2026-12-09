namespace CycleCare;

public partial class CalendarForm : Form
{
    string filePath = Session.FilePath("period");     // Хадгалах файл. Нэг мөр = сарын тэмдэг эхэлсэн өдөр|хоногийн тоо
    public CalendarForm()
    {
        InitializeComponent();
        BoldSavedDates();                      // хадгалагдсан өдрүүдийг тод болгоно
        monthCalendar1.UpdateBoldedDates();
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    // Хадгалагдсан сарын тэмдгийн өдрүүдийг календарь дээр тод болгоно
    private void BoldSavedDates()
    {
        if (File.Exists(filePath) == false)
        {
            return;
        }

        string[] lines = File.ReadAllLines(filePath);
        foreach (string line in lines)
        {
            string[] parts = line.Split('|');
            DateTime start = DateTime.ParseExact(parts[0], "yyyy.MM.dd", null);
            int days = int.Parse(parts[1]);

            for (int d = 0; d < days; d++)
            {
                monthCalendar1.AddBoldedDate(start.AddDays(d));
            }
        }
    }

    // Сарын тэмдэг эхэлсэн өдрийг файлд хадгална (давхардуулахгүй)
    private void SavePeriod(DateTime start, int days)
    {
        string text = start.ToString("yyyy.MM.dd");

        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                if (line.StartsWith(text))
                {
                    return;   // аль хэдийн хадгалагдсан байна
                }
            }
        }

        File.AppendAllText(filePath, text + "|" + days + "\r\n");
    }

    private void btnCalc_Click(object sender, EventArgs e)
    {
        // 1. TextBox-оос тоог уншина (буруу бол MessageBox гаргаад зогсооно)
        int cycle;   // мөчлөгийн урт
        int days;    // сарын тэмдгийн хоног

        if (int.TryParse(txtCycle.Text, out cycle) == false || cycle < 20 || cycle > 45)
        {
            MessageBox.Show("Мөчлөгийн уртыг 20-45 хоногийн хооронд тоогоор оруулна уу.");
            return;
        }
        if (int.TryParse(txtDays.Text, out days) == false || days < 2 || days > 10)
        {
            MessageBox.Show("Сарын тэмдгийн хоногийг 2-10 хооронд тоогоор оруулна уу.");
            return;
        }

        // 2. Календарь дээр сонгосон өдрийг авна
        DateTime start = monthCalendar1.SelectionStart;

        if (start > DateTime.Today)
        {
            MessageBox.Show("Ирээдүйн өдрийг сонгож болохгүй. Сарын тэмдэг эхэлсэн өдрөө сонгоно уу.");
            return;
        }

        SavePeriod(start, days);                 // энэ өдрийг файлд хадгална

        // 3. Дараагийн 3 удаагийн сарын тэмдгийг тооцоолно
        monthCalendar1.RemoveAllBoldedDates();   // өмнөх тэмдэглэгээг арилгана
        BoldSavedDates();                        // хадгалагдсан өдрүүдийг буцааж тод болгоно
        string result = "Дараагийн сарын тэмдэг:" + "\r\n";

        for (int i = 1; i <= 3; i++)
        {
            DateTime nextStart = start.AddDays(cycle * i);
            DateTime nextEnd = nextStart.AddDays(days - 1);

            result += "   " + i + ". " + nextStart.ToString("yyyy.MM.dd") + "  -  " + nextEnd.ToString("MM.dd") + "\r\n";

            // Эдгээр өдрүүдийг календарь дээр тод (bold) болгоно
            for (int d = 0; d < days; d++)
            {
                monthCalendar1.AddBoldedDate(nextStart.AddDays(d));
            }
        }
        monthCalendar1.UpdateBoldedDates();

        // 4. Өндөгжилт ба үржил шимт өдрүүд
        DateTime next = start.AddDays(cycle);
        DateTime ovulation = next.AddDays(-14);          // өндөгжилт = дараагийн сарын тэмдгээс 14 хоногийн өмнө
        DateTime fertileStart = ovulation.AddDays(-5);
        DateTime fertileEnd = ovulation.AddDays(1);

        result += "\r\nӨндөгжилт: " + ovulation.ToString("yyyy.MM.dd");
        result += "\r\nҮржил шимт өдрүүд: " + fertileStart.ToString("MM.dd") + " - " + fertileEnd.ToString("MM.dd");

        lblResult.Text = result;

        // 5. Хэд хоногийн дараа вэ гэдгийг MessageBox-оор мэдэгдэнэ
        int left = (next - DateTime.Today).Days;
        if (left > 0)
        {
            MessageBox.Show("Дараагийн сарын тэмдэг " + left + " өдрийн дараа эхэлнэ.");
        }
        else
        {
            MessageBox.Show("Сарын тэмдэг эхлэх өдөр болсон эсвэл хэтэрсэн байна.");
        }
    }
}