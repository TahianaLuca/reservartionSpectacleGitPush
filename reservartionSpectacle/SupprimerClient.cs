using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace reservartionSpectacle
{
    public partial class SupprimerClient : Form
    {
        public SupprimerClient()
        {
            InitializeComponent();
            label2.Text = modifierPopup.var1;
            progressBar1.Visible = false;
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Visible = true;
            progressBar1.Value = 0;

            // simulation d une progression lente
            for (int i = 0; i <= 100; i += 10)
            {
                label3.Text = "Loading...";

                progressBar1.Value = i;
                await Task.Delay(100); //Pause pour simuler le temp d atente
            }


            modelClient client = new modelClient();
            client.DeleteClient(modifierPopup.var1);
            this.Close();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void SupprimerClient_Load(object sender, EventArgs e)
        {

        }
    }
}
