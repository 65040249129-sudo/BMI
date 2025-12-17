namespace BMI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                double weight = Convert.ToDouble(txtWeight.Text);
                double height_cm = Convert.ToDouble(txtHeight.Text);

                if (weight <= 0 || height_cm <= 0)
                {
                    txtResult.Text = "กรุณาใส่ค่าที่มากกว่า 0";
                    return;
                }

                // คำนวณ BMI
                double height_m = height_cm / 100.0;
                double bmi = weight / (height_m * height_m);

                // แสดงค่า BMI
                txtBMI.Text = bmi.ToString("F2");

                // แสดงผลตามระดับ
                if (bmi >= 30.0)
                {
                    txtResult.Text = "อ้วนมาก (≥30)\r\n" +
                        "อันตราย เสี่ยงโรคร้ายแรง ควรปรับอาหาร ออกกำลังกาย และพบแพทย์";
                }
                else if (bmi >= 25.0)
                {
                    txtResult.Text = "อ้วน (25-29.9)\r\n" +
                        "เสี่ยงเบาหวาน ความดันสูง ควรปรับอาหารและออกกำลังกาย";
                }
                else if (bmi >= 18.5)
                {
                    txtResult.Text = "น้ำหนักปกติ (18.5-24)\r\n" +
                        "สุขภาพดี ห่างไกลโรค ควรรักษาระดับนี้ไว้ ตรวจสุขภาพทุกปี";
                }
                else
                {
                    txtResult.Text = "ผอมเกินไป (<18.5)\r\n" +
                        "อาจขาดสารอาหาร ร่างกายอ่อนเพลียง่าย ควรกินให้เพียงพอและออกกำลังกาย";
                }
            }
            catch (Exception)
            {
                txtResult.Text = "กรุณาใส่ตัวเลขที่ถูกต้อง";
            }
        }
    }
}
