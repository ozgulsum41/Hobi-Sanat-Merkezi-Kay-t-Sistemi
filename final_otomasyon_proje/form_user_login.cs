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
using final_otomasyon_proje.hobi_sanat_merkeziDataSetTableAdapters;
using System.Drawing.Text;
using System.Net.NetworkInformation;

namespace final_otomasyon_proje
{
    public partial class form_user_login : Form
    {
        private string connectionString;
        public form_user_login()
        {
            InitializeComponent();
            connectionString = ConfigurationManager.ConnectionStrings["hobi_sanat_merkezi"].ConnectionString;
        }
        private void ComboLoadData()
        {
            try
            {

            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata=" + ex);

                throw;
            }
            


                
            
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            string c_İsim = text_isim.Text.ToString();
            string c_Soyisim = text_syisim.Text.ToString();
            int c_Yas = int.Parse (text_yas.Text.ToString());
            string c_Cinsiyet_türü = combo_cinsiyet.SelectedValue.ToString();
            int c_Cinsiyet_id = combo_cinsiyet.SelectedIndex +1;
            string c_Telefon = maskedText_tel.Text.ToString();
            c_Telefon = c_Telefon.Replace("(","").Replace(")", "").Replace("_", "");
            c_Telefon = "0" + c_Telefon;
            string c_hobi = combo_hobi.SelectedValue.ToString();
            int c_hobi_id = combo_hobi.SelectedIndex +1;
            string c_eğitmen = combo_egitmen.SelectedValue.ToString();
            int c_eğitmen_id = combo_egitmen.SelectedIndex + 1;
            
            
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_table_musteri_insert_into", connection))

                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@musteri_ad", c_İsim);
                        cmd.Parameters.AddWithValue("@musteri_soyad", c_Soyisim);
                        cmd.Parameters.AddWithValue("@musteri_yas", c_Yas);
                        cmd.Parameters.Add("@kayit_tarihi", SqlDbType.Date).Value = DateTime.Today;
                        cmd.Parameters.AddWithValue("@cinsiyet_id", c_Cinsiyet_id);
                        cmd.Parameters.AddWithValue("@musteri_tel", c_Telefon);
                        cmd.Parameters.AddWithValue("@eğitmen_id", c_eğitmen_id);
                        cmd.Parameters.AddWithValue("@hobi_id", c_hobi_id);
                        
                        connection.Open();
                        
                        int sonuc=cmd.ExecuteNonQuery();
                        if (sonuc > 0)
                            MessageBox.Show("Kayıt başarıyla eklendi");
                        else
                            MessageBox.Show("Ekleme yapılamadı");
                        


                    }

                }

            }
            catch (Exception ex)

            {
                MessageBox.Show("Kaydınız eklenemedi!" + ex.Message);                
            }



        }

        private void form_user_login_Load(object sender, EventArgs e)
        {
            ComboLoadData();
            {
                combo_cinsiyet.SelectedIndex = -1;
                combo_egitmen.SelectedIndex = -1;
                combo_hobi.SelectedIndex = -1;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString)) 
                {
                    string query1 = "select cinsiyet_türü from table_cinsiyet";
                    SqlDataAdapter da1 = new SqlDataAdapter(query1, connectionString);
                    DataTable dt1 = new DataTable();
                    da1.Fill(dt1);

                    combo_cinsiyet.DataSource = dt1;
                    combo_cinsiyet.DisplayMember = "cinsiyet_türü";
                    combo_cinsiyet.ValueMember = "cinsiyet_türü";

                }
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query2 = "select hobi_türü from table_hobi";
                    SqlDataAdapter da2 = new SqlDataAdapter(query2, connectionString);
                    DataTable dt2 = new DataTable();
                    da2.Fill(dt2);

                    combo_hobi.DataSource = dt2;
                    combo_hobi.DisplayMember = "hobi_türü";
                    combo_hobi.ValueMember = "hobi_türü";

                }
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    string query3 = "select eğitmen_ad_soyad from table_eğitmen ";
                    SqlDataAdapter da3 = new SqlDataAdapter(query3, connectionString);
                    DataTable dt3 = new DataTable();
                    da3.Fill(dt3);

                    combo_egitmen.DataSource = dt3;
                    combo_egitmen.DisplayMember = "eğitmen_ad_soyad";
                    combo_egitmen.ValueMember = "eğitmen_ad_soyad";

                }
                
            }
            catch (Exception)
            {

                throw;
            }
                
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("spp_table_musteri_select",connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        DataTable dt = new DataTable();
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        connection.Open();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                    }

                }

            }
            catch (Exception ex)
            {

                MessageBox.Show("Hata=" + ex.Message);
            }
        }

        private void button_starting_upate_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow SelectedRow = dataGridView1.SelectedRows[0];
                int c_id = int.Parse(SelectedRow.Cells[0].Value.ToString());
                string c_isim = SelectedRow.Cells[1].Value.ToString();
                string c_soyisim= SelectedRow.Cells[2].Value.ToString();
                string c_yaş= SelectedRow.Cells[3].Value.ToString();
                string c_tel= SelectedRow.Cells[4].Value.ToString();
                string c_hobi= SelectedRow.Cells[6].Value.ToString();
                string c_eğitmen= SelectedRow.Cells[7].Value.ToString();
                string c_cinsiyet=SelectedRow.Cells[5].Value.ToString();
                string c_tarih=     SelectedRow.Cells[8].Value.ToString();
                if (c_tel.StartsWith("0"))
                    {
                    c_tel = c_tel.Remove(0, 1);
                    c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("_", "").Replace(" ", " ");
                }
                try
                {
                    text_isim.Text = c_isim;
                    text_syisim.Text = c_soyisim;
                    text_yas.Text = c_yaş;
                    combo_cinsiyet.SelectedIndex = combo_cinsiyet.FindStringExact(c_cinsiyet);
                    combo_egitmen.SelectedIndex = combo_egitmen.FindStringExact(c_eğitmen);
                    combo_hobi.SelectedIndex = combo_hobi.FindStringExact(c_hobi);
                    maskedText_tel.Text = c_tel;



                }
                catch (Exception ex)
                {

                    MessageBox.Show("Aktarma işlemi esnasında bir hata oluştu:" + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Güncellemek için kayıt seçiniz");
            }
        }

        private void button_upate_Click(object sender, EventArgs e)
        {
            int selected_id = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);

            string c_isim = text_isim.Text;
            string c_soyisim = text_syisim.Text;
            int c_yaş = int.Parse(text_yas.Text);

            string SelectedValue_cinsiyet = combo_cinsiyet.SelectedItem.ToString();
            int SelectedIndex_cinsiyet = combo_cinsiyet.SelectedIndex + 1;

            string SelectedValue_hobi = combo_hobi.SelectedItem.ToString();
            int SelectedIndex_hobi = combo_hobi.SelectedIndex + 1;

            string SelectedValue_eğitmen = combo_egitmen.SelectedItem.ToString();
            int SelecteIndex_eğitmen = combo_egitmen.SelectedIndex + 1;

            DateTime c_kayit_tarihi = dateTime_tarih.Value;
            

            string c_tel = maskedText_tel.Text;
            c_tel = c_tel.Replace("(", "").Replace(")", "").Replace("_", "").Replace(" ", " ");
            if (!c_tel.StartsWith("0"))
            { 
            c_tel = "0" + c_tel;
                    }
            try
            {
                using (SqlConnection connection= new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand("sp_table_musteri_update",connection))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.AddWithValue("@musteri_id", selected_id);
                        cmd.Parameters.AddWithValue("@musteri_ad", c_isim);
                        cmd.Parameters.AddWithValue("@musteri_soyad", c_soyisim);
                        cmd.Parameters.AddWithValue("@musteri_yas", c_yaş);
                        cmd.Parameters.AddWithValue("@musteri_tel", c_tel);
                        cmd.Parameters.AddWithValue("@cinsiyet_id", SelectedIndex_cinsiyet);
                        cmd.Parameters.AddWithValue("@hobi_id", SelectedIndex_hobi);
                        cmd.Parameters.AddWithValue("@eğitmen_id", SelecteIndex_eğitmen);
                        cmd.Parameters.AddWithValue("kayit_tarihi", c_kayit_tarihi);
                        connection.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Kayıt başarıyla güncellendi!", "Başarılı",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        text_isim.Clear();
                        text_syisim.Clear();
                        text_yas.Clear();
                        combo_cinsiyet.SelectedIndex = -1;
                        combo_egitmen.SelectedIndex=-1;
                        combo_hobi.SelectedIndex = -1;
                        maskedText_tel.Clear();
                        

                    }
                }

            }
            catch (Exception ex)
            {

                MessageBox.Show("Güncelleme esnasında bir hata oluştu:" + ex.Message);
            }
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {

                int SelectedRowId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                MessageBox.Show("Bu kayıt silinsin mi?");
                try
                {
                    using (SqlConnection connection = new SqlConnection(connectionString))
                    {
                        using (SqlCommand cmd = new SqlCommand("sp_table_musteri_delete", connection))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@musteri_id", SelectedRowId);
                            connection.Open();
                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Seçtiğiniz kayıt silindi!");
                        }
                    }


                }
                catch (Exception ex)
                {

                    MessageBox.Show("Silme işlemi esnasında bir sorun oluştu:" + ex.Message);

                }
            }
            else
            {
                MessageBox.Show("Lütfen silinecek bir kayıt seçin: ");
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
