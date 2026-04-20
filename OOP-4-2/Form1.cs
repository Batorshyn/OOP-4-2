using FinanceLibrary;

namespace OOP_4_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void buttonCalculate_Click_1(object sender, EventArgs e)
        {
            try
            {
                
                int denomination = int.Parse(textBoxDenomination.Text);
                int quantity = int.Parse(textBoxQuantity.Text);
                decimal euroRate = decimal.Parse(textBoxEuroRate.Text);

                
                Banknote baseObject = new Banknote(denomination, quantity);
                decimal totalBase = baseObject.CalculateTotal();

                
                EuroConverter derivedObject = new EuroConverter(denomination, quantity, euroRate);
                decimal totalEuro = derivedObject.GetTotalInEuro();

                
                string result = "--- Гривні ---\r\n";
                result += $"Введено номінал: {baseObject.Denomination}\r\n";
                result += $"Введено кількість: {baseObject.Quantity}\r\n";
                result += $"Загальна сума (базова): {totalBase}\r\n\r\n";

                result += "--- Конвертація в євро ---\r\n";
                result += $"Поточний курс Євро: {derivedObject.EuroRate}\r\n";
                result += $"Загальна сума в Євро: {totalEuro:F2}\r\n"; 

                
                textBoxOutput.Text = result;
            }
            catch (FormatException)
            {
                MessageBox.Show("Будь ласка, введіть коректні числові значення.", "Помилка введення", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
