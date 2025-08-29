using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.AxHost;

namespace TrafficLight
{
    public partial class Form1 : Form
    {
        private TrafficLight_Manager trafficLight;
        public Form1()
        {
            InitializeComponent();

            trafficLight = new TrafficLight_Manager();
            trafficLight.OnStateChanged += UpdateUI; // Подписка на событие изменения состояния светофора
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            // Присваиваем тайминги работы светофора свойствам класса TrafficLight_Manager
            trafficLight.RedTime = (int.Parse(numRed.Text) - int.Parse(numYellow.Text)) * 1000;
            trafficLight.RedYellowTime = int.Parse(numYellow.Text) * 1000;
            trafficLight.GreenTime = int.Parse(numGreen.Text) * 1000;
            trafficLight.YellowTime = int.Parse(numYellow.Text) * 1000;

            trafficLight.Start();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            trafficLight.Stop();

            // Возвращаем светофор к начальному состоянию
            lblRed.BackColor = SystemColors.Control; lblYellow.BackColor = SystemColors.Control; lblGreen.BackColor = SystemColors.Control;
        }

        private void UpdateUI(LightState state) // Функция обрабатывает состояние светофора из TrafficLight_Manager
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => UpdateUI(state)));
                return;
            }
            // Меняем цвет лейблов в зависимости от полученного state
            lblRed.BackColor = (state == LightState.Red || state == LightState.RedYellow) ? Color.Red : SystemColors.Control;
            lblYellow.BackColor = (state == LightState.Yellow || state == LightState.RedYellow) ? Color.Yellow : SystemColors.Control;
            lblGreen.BackColor = (state == LightState.Green) ? Color.Green : SystemColors.Control;

        }
    }
}
