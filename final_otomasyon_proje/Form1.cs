using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SqlClient;
using System.Threading;

namespace final_otomasyon_proje
{
    public partial class Form1 : Form
    {
        private string connectionstring;
       
        public Form1()
        {
            InitializeComponent();
            connectionstring = ConfigurationManager.ConnectionStrings["hobi_sanat_merkezi"].ConnectionString;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button_connection_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionstring))
                {
                    connection.Open();
                    if (connection.State == ConnectionState.Open)
                        MessageBox.Show(" Bir saniye sonra yönlendirileceksiniz.", "Bağlantı AÇIK",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                }


                Thread.Sleep(1000);
                form_user_login form2 = new form_user_login();
                this.Hide();
                form2.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("hata=" + ex);


            }
        }
    }
}
