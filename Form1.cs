using System.Diagnostics.Eventing.Reader;
using System.Net;
using Newtonsoft.Json;

namespace MyEpicBTCCalc
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        public static BitcoinRates BitcoinRates()
        {
            string URL = "https://data-api.coindesk.com/index/cc/v1/latest/tick?market=cadli&instruments=BTC-USD,BTC-EUR&apply_mapping=true&api_key=83502a8ceabc36da030c6f9c1a5c0de5fca5e29bc597ea49e4e4b67edb76c11f";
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if
                    (currencySelector.SelectedItem.ToString() != "USD" &&
                    currencySelector.SelectedItem.ToString() != "EUR" ||
                    currencySelector.SelectedItem == null)

                {
                    MessageBox.Show("Error", "VALUUTA ON VALIMATA");
                }
                else if (currencySelector.SelectedItem.ToString() == "USD")
                {
                    BitcoinRates newRate = BitcoinRates();
                    float result = (float)(float.Parse(bitcoinAmountInput.Text) * newRate.Data.BTCUSD.VALUE);
                    BTCResultLable.Text = result.ToString();
                }
                else if (currencySelector.SelectedItem.ToString() == "EUR")
                {
                    BitcoinRates newRate = BitcoinRates();
                    float result = (float)(float.Parse(bitcoinAmountInput.Text) * newRate.Data.BTCUSD.VALUE);
                    BTCResultLable.Text = result.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Tekkis viga, vea detailid: {ex.Message}", $"{ex}");
            }
        }
    }
}
