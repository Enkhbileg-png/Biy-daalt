namespace CycleCare;

// 3-р форм: шинж тэмдэг сонгоод өвдөлт намдаах зөвлөгөө харах
public partial class SymptomsForm : Form
{
    public SymptomsForm()
    {
        InitializeComponent();
    }

    private void btnBack_Click(object sender, EventArgs e)
    {
        this.Close();
    }

    // "Зөвлөгөө харах" товч дарахад ажиллана
    private void btnShow_Click(object sender, EventArgs e)
    {
        string nl = "\r\n";    // шинэ мөр
        string text = "";      // энд зөвлөгөөгөө нэмж цуглуулна

        // CheckBox сонгосон бол (Checked == true) зөвлөгөөг нэмнэ
        if (chkStomach.Checked)
        {
            text += "💗 Хэвлийн өвдөлт:" + nl;
            text += "  • Хэвлийн доод хэсэгт халуун жин 15-20 минут тавих" + nl;
            text += "  • Хөнгөн алхах эсвэл сунгалтын дасгал хийх" + nl;
            text += "  • Халуун ногоон цай уух" + nl + nl;
        }
        if (chkBack.Checked)
        {
            text += "💗 Нуруу өвдөх:" + nl;
            text += "  • Халуун шүршүүрт орох" + nl;
            text += "  • Хажуугаар хэвтэж, хөлийн хооронд дэр хавчих" + nl;
            text += "  • Нурууг зөөлөн массаж хийх" + nl + nl;
        }
        if (chkHead.Checked)
        {
            text += "💗 Толгой өвдөх:" + nl;
            text += "  • Хангалттай ус уух" + nl;
            text += "  • Чимээгүй, харанхуй өрөөнд амрах" + nl;
            text += "  • Кофе хэтрүүлэхгүй, нойроо хангалттай авах" + nl + nl;
        }
        if (chkNausea.Checked)
        {
            text += "💗 Дотор муухайрах:" + nl;
            text += "  • Цагаан гаатай цай уух" + nl;
            text += "  • Бага багаар, тослог багатай хоол идэх" + nl;
            text += "  • Цэвэр агаарт гарах" + nl + nl;
        }
        if (chkMood.Checked)
        {
            text += "💗 Сэтгэл түгших, уур хүрэх:" + nl;
            text += "  • Удаан, гүнзгий амьсгалах" + nl;
            text += "  • Алхах эсвэл йог хийх" + nl;
            text += "  • Кофе, чихрийг багасгах" + nl + nl;
        }
        if (chkTired.Checked)
        {
            text += "💗 Ядрах:" + nl;
            text += "  • 7-9 цаг унтах" + nl;
            text += "  • Төмөр агуулсан хоол идэх (улаан мах, шош)" + nl;
            text += "  • Өдөртөө богино амралт авах" + nl + nl;
        }
        if (chkBreast.Checked)
        {
            text += "💗 Хөхөнд өвдөлт:" + nl;
            text += "  • Зөөлөн, тохирох цээжний даруулга өмсөх" + nl;
            text += "  • Давс, кофе багасгах" + nl;
            text += "  • Дулаан эсвэл хүйтэн жин хэрэглэх" + nl + nl;
        }
        if (chkBloat.Checked)
        {
            text += "💗 Хаван, дотор дүүрэх:" + nl;
            text += "  • Давс багатай хоол идэх" + nl;
            text += "  • Ус элбэг уух" + nl;
            text += "  • Хөнгөн алхалт хийх" + nl + nl;
        }

        // Юу ч сонгоогүй бол MessageBox, сонгосон бол TextBox-д харуулна
        if (text == "")
        {
            MessageBox.Show("Эхлээд шинж тэмдгээ сонгоно уу!");
        }
        else
        {
            txtTips.Text = text;
        }
    }
}
