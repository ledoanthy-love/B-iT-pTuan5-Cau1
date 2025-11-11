using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BàiTậpTuan5
{
    public partial class Form2 : Form
    {
        // Fade animation state
        private int currentAlpha = 0;
        private Color targetTempColor = Color.Black;
        private Color targetWindColor = Color.Black;
        private Color targetUpdatedColor = Color.Black;

        // các tọa độ mặc định của các thành phố
        private readonly (double lat, double lon) HCM = (10.8231, 106.6297);
        private readonly (double lat, double lon) HANOI = (21.0278, 105.8342);
        private readonly (double lat, double lon) DANANG = (16.0544, 108.2022);

        public Form2()
        {
            InitializeComponent();
            cboCity.SelectedIndex = 0;  // chọn HCM mặc định
            btnRefresh.Click += async (s, e) => await BtnRefresh_Click(s, e);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void cboCity_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = cboCity.SelectedItem.ToString();
            if (selected == "TP Hồ Chí Minh")
            {
                txtLat.Text = HCM.lat.ToString();
                txtLon.Text = HCM.lon.ToString();
                txtLat.Enabled = txtLon.Enabled = false;
            }
            else if (selected == "Hà Nội")
            {
                txtLat.Text = HANOI.lat.ToString();
                txtLon.Text = HANOI.lon.ToString();
                txtLat.Enabled = txtLon.Enabled = false;
            }
            else if (selected == "Đà Nẵng")
            {
                txtLat.Text = DANANG.lat.ToString();
                txtLon.Text = DANANG.lon.ToString();
                txtLat.Enabled = txtLon.Enabled = false;
            }
            else // Khác
            {
                txtLat.Text = "";
                txtLon.Text = "";
                txtLat.Enabled = txtLon.Enabled = true;
            }
        }

        private async Task BtnRefresh_Click(object sender, EventArgs e)
        {
            double lat = 0;
            double lon = 0;

            // Lấy toạ độ dựa vào combobox
            switch (cboCity.SelectedItem?.ToString())
            {
                case "TP Hồ Chí Minh":
                    lat = 10.8231;
                    lon = 106.6297;
                    break;
                case "Hà Nội":
                    lat = 21.0278;
                    lon = 105.8342;
                    break;
                case "Đà Nẵng":
                    lat = 16.0544;
                    lon = 108.2022;
                    break;
                case "Khác":
                    if (double.TryParse(txtLat.Text, out double inputLat))
                        lat = inputLat;
                    if (double.TryParse(txtLon.Text, out double inputLon))
                        lon = inputLon;
                    break;
                default:
                    MessageBox.Show("Vui lòng chọn tỉnh thành!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }

            // Gọi API Open-Meteo
            var weather = await GetWeatherAsync(lat, lon);
            if (weather != null && weather.CurrentWeather != null)
            {
                var cw = weather.CurrentWeather;
                //test giả lập thời tiết nóng
                //cw.Temperature = 36;
                lblTempValue.Text = $"{cw.Temperature:0.#} °C";
                lblWindValue.Text = $"{cw.Windspeed:0.#} m/s";
                lblUpdatedValue.Text = DateTime.Now.ToString("HH:mm:ss dd/MM/yyyy");

                bool isHot = cw.Temperature > 35;
                bool isWindy = cw.Windspeed > 8.0;

                int code = cw.WeatherCode;
                string icon = "⛅";

                if (code == 0) icon = "☀️";
                else if (code >= 1 && code <= 3) icon = "🌤️";
                else if ((code >= 51 && code <= 67) || (code >= 80 && code <= 82)) icon = "🌧️";
                else if (code >= 95) icon = "⛈️";
                else if (isWindy) icon = "💨";

                lblIcon.Text = icon;
                targetTempColor = isHot ? Color.Red : Color.Black;
                currentAlpha = 0;
                fadeTimer.Start();
            }

        }
        private void fadeTimer_Tick(object sender, EventArgs e)
        {
            currentAlpha += 15; // increase alpha
            if (currentAlpha > 255) currentAlpha = 255;

            SetLabelAlpha(lblTempValue, currentAlpha, targetTempColor);
            SetLabelAlpha(lblWindValue, currentAlpha, targetWindColor);
            SetLabelAlpha(lblUpdatedValue, currentAlpha, targetUpdatedColor);
            SetLabelAlpha(lblIcon, currentAlpha, Color.Black);

            if (currentAlpha >= 255)
            {
                fadeTimer.Stop();
            }
        }
        private void SetLabelAlpha(Label label, int alpha, Color baseColor = default)
        {
            if (baseColor == default) baseColor = label.ForeColor;
            Color c = Color.FromArgb(alpha, baseColor.R, baseColor.G, baseColor.B);
            label.ForeColor = c;
        }

        private async Task<OpenMeteoResponse> GetWeatherAsync(double lat, double lon)
        {
            using (var http = new HttpClient())
            {
                string url = $"https://api.open-meteo.com/v1/forecast?latitude={lat}&longitude={lon}&current_weather=true";
                var resp = await http.GetAsync(url);
                if (!resp.IsSuccessStatusCode) return null;

                string json = await resp.Content.ReadAsStringAsync();
                var obj = JsonConvert.DeserializeObject<OpenMeteoResponse>(json);
                return obj;
            }
        }

        // ---- Model mới tương thích Open-Meteo ----
        public class OpenMeteoResponse
        {
            [JsonProperty("current_weather")]
            public CurrentWeather CurrentWeather { get; set; }
        }

        public class CurrentWeather
        {
            [JsonProperty("temperature")]
            public double Temperature { get; set; }

            [JsonProperty("windspeed")]
            public double Windspeed { get; set; }

            [JsonProperty("weathercode")]
            public int WeatherCode { get; set; }

            [JsonProperty("time")]
            public string Time { get; set; }
        }


    }
}
