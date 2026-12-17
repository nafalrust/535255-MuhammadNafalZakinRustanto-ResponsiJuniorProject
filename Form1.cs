using Npgsql;
using System.Data;

namespace ResponsiJunpro
{
    public partial class Form1 : Form
    {
        private NpgsqlConnection conn;
        string connstring = "Host=localhost;Port=5432;Username=postgres;Password=informatika;Database=DevProject";
        public DataTable dt;
        public static NpgsqlCommand cmd;
        private string sql = null;
        private DataRowView r;


        public Form1()
        {
            InitializeComponent();
            conn = new NpgsqlConnection(connstring);
        }

        private void Form1_Load()
        {
            conn = new NpgsqlConnection(connstring);
            btnLoad_Click();
        }


        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                sql = 'select * from func_insert(:nama_dev, :nama_pro, :status, :fitur, :bug)';
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("nama_dev", devName.Text);
                cmd.Parameters.AddWithValue("nama_pro", ddProject.Text);
                cmd.Parameters.AddWithValue("status", ddContract.Text);
                cmd.Parameters.AddWithValue("fitur", int.Parse(finishFeature.Text));
                cmd.Parameters.AddWithValue("bug", int.Parse(foundBug.Text));

                if (int(cmd.ExecuteScalar()) == 1)
                {
                    conn.Close();
                    Form1_Load();
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (r == null)
            {
                MessageBox.Show("Pilih baris data yang akan diubah");
            }
            try
            {
                conn.Open();
                sql = 'select * from func_update(:nama_dev, :nama_pro, :status, :fitur, :bug)';
                cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("nama_dev", devName.Text);
                cmd.Parameters.AddWithValue("nama_pro", ddProject.Text);
                cmd.Parameters.AddWithValue("status", ddContract.Text);
                cmd.Parameters.AddWithValue("fitur", int.Parse(finishFeature.Text));
                cmd.Parameters.AddWithValue("bug", int.Parse(foundBug.Text));

                if (int(cmd.ExecuteScalar()) == 1)
                {
                    conn.Close();
                    Form1_Load();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (r == null)
            {
                MessageBox.Show("Pilih baris data yang akan dihapus");
            }
            try
            {
                if(MessageBox.Show("Yakin hapus?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    conn.Open();
                    sql = 'select * from func_delete(:nama_dev, :nama_pro, :status, :fitur, :bug)';
                    cmd = new NpgsqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("nama_dev", devName.Text);
                    cmd.Parameters.AddWithValue("nama_pro", ddProject.Text);
                    cmd.Parameters.AddWithValue("status", ddContract.Text);
                    cmd.Parameters.AddWithValue("fitur", int.Parse(finishFeature.Text));
                    cmd.Parameters.AddWithValue("bug", int.Parse(foundBug.Text));

                    if (int(cmd.ExecuteScalar()) == 1)
                    {
                        conn.Close();
                        Form1_Load();
                    }
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void btnLoad_Click()
        {
            try
            {
                conn.Open();
                DGV.DataSource = null;
                sql = 'select d.nama_dev, p.nama_proyek, d.status, d.fitur, d.bug from developer d left join proyek p on d.id_proyek = p.id_project';
                cmd = new NpgsqlCommand(sql, conn);
                dt = new DataTable();
                NpgsqlDataReader reader = cmd.ExecuteReader();
                dt.Load(reader);
                DGV.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
