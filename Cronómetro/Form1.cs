using System.Diagnostics; 
namespace Cronómetro
{
    public partial class Form1 : Form
    {
        int segundos = 0;
        int minutos = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }

        private void btnInicio_Click(object sender, EventArgs e)
        {
            Cronometro.Start();
            Cronometro.Enabled = true; 


        }

        private void btnDetener_Click(object sender, EventArgs e)
        {
            Cronometro.Stop(); 

        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            minutos = 0;
            segundos = 0;
            lblCronometro.Text = "00:00"; 
        }

        private void lblCronometro_Click(object sender, EventArgs e)
        {

        }


        private void Cronometro_Tick(object sender, EventArgs e)
        {
            segundos++;
            if (segundos == 0)
            {
                minutos++;
                segundos = 0;
            }
            lblCronometro.Text = $"{minutos:00}:{segundos:00}";

        }
    }
}
