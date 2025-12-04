using Newtonsoft.Json;
using System.Globalization;
using System.Net;

namespace MyEpicBTC_calc
{
    public partial class Form1 : Form
    {
        private Color BgColor;
        private Color FgColor;
        public Form1()
        {
            InitializeComponent();

            BgColor = button1.BackColor;
            FgColor = button1.ForeColor;
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (currencySelector.SelectedItem == null ||
                    (currencySelector.SelectedItem.ToString() != "USD" &&
                    currencySelector.SelectedItem.ToString() != "EUR"))
                {
                    MessageBox.Show("Error", "VALUUTA ON VALIMATA");
                    return; // Explicit leave for the if-else statemens function to finish if the check fails (suggested by IDE)
                            // (It seems that mostly anykind of function at the end should explicitly have return statement
                            // as we finish the task and no longer in need to run useless cycles of checks or continue with the function
                            // until "undefined" hits, Teacher should have mentioned that)
                }

                BitcoinRates newRate = BitcoinRates(); // Calling BitcoinRates once to fetch all and then eliminate DRY

                if (currencySelector.SelectedItem.ToString() == "USD")
                {
                    decimal result = decimal.Parse(bitcoinAmountInput.Text) * (decimal)(newRate.Data?.BTCUSD?.VALUE ?? 0);

                    string currencyFormat = result.ToString("C2", new CultureInfo("us-US")).Replace("$", "");
                    currencyFormat = "$ " + currencyFormat;

                    bitcoinResultLabel.Text = currencyFormat;
                    ToggleResultAppear();
                    CenterLabel();
                }
                else if (currencySelector.SelectedItem.ToString() == "EUR")
                {
                    decimal result = decimal.Parse(bitcoinAmountInput.Text) * (decimal)(newRate.Data?.BTCEUR?.VALUE ?? 0);
                    bitcoinResultLabel.Text = result.ToString("C2", new CultureInfo("et-EE"));
                    ToggleResultAppear();
                    CenterLabel();
                }
            }
            catch (Exception ex) // I hope this one do happen only if button sends "Exception" event signal
            {
                MessageBox.Show($"Tekkis viga, vea detailid: {ex.Message}", $"{ex}");
            }
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.FromArgb(128, 212, 170);
            button1.ForeColor = Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = BgColor;
            button1.ForeColor = FgColor;
        }
        private void CenterLabel()
        {
            int labelWidth = bitcoinResultLabel.Width;
            int formWidth = this.ClientSize.Width;

            // Calculate the new location to center the label + Adding up some position magic
            int x = ((formWidth - labelWidth) / 2) + 7;

            // Set the label's position to center it horizontally
            bitcoinResultLabel.Location = new Point((int)x, bitcoinResultLabel.Location.Y);
        }
        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        public static BitcoinRates BitcoinRates()
        {
            string URL = "https://data-api.coindesk.com/index/cc/v1/latest/tick?market=cadli&instruments=BTC-USD,BTC-EUR&apply_mapping=true&api_key=abf6d3bbaa6083fcfd718569e08c850894167e6e8c79ae2bfb286b20a8873d81";

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(URL);
            var webResponse = request.GetResponse();
            var webStream = webResponse.GetResponseStream();

            BitcoinRates newbitcoin;
            using (var responseReader = new StreamReader(webStream))
            {
                var data = responseReader.ReadToEnd();
                newbitcoin = JsonConvert.DeserializeObject<BitcoinRates>(data);
            }
            return newbitcoin;
        }

        private void ToggleResultAppear()
        // Literally in it's name toggles the result labels appearance
        {
            resultDisplayLabel.Visible = true;
            bitcoinResultLabel.Visible = true;
        }
    }
}
