using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VidoProgram
{
    public partial class Video : Form
    {
        string connStr = "Server=localhost;Database=sjk;Integrated Security=True;";

        public Video()
        {
            InitializeComponent();
            LoadVideoList();
        }

        private void LoadVideoList()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("sp_Video_SelectAll", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = false;
                dataGridView1.DataSource = dt;
                textBox7.Text = dt.Rows.Count + "개";
            }
        }

        private void ClearFields()
        {
            vido_code_text.Text = "";
            genre_text.Text = "";
            title_text.Text = "";
            actor_text.Text = "";
            supervision_text.Text = "";
            produce_text.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }

        private void insert_btn_Click(object sender, EventArgs e)
        {
            ClearFields();
            vido_code_text.Focus();
        }

        private void comm_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(vido_code_text.Text))
            {
                MessageBox.Show("비디오 코드를 입력하세요.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                SqlCommand checkCmd = new SqlCommand("sp_Video_SelectOne", conn);
                checkCmd.CommandType = CommandType.StoredProcedure;
                checkCmd.Parameters.AddWithValue("@video_code", vido_code_text.Text);

                SqlDataAdapter da = new SqlDataAdapter(checkCmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                SqlCommand cmd;
                if (dt.Rows.Count > 0)
                    cmd = new SqlCommand("sp_Video_Update", conn);
                else
                    cmd = new SqlCommand("sp_Video_Insert", conn);

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@video_code", vido_code_text.Text);
                cmd.Parameters.AddWithValue("@genre", genre_text.Text);
                cmd.Parameters.AddWithValue("@title", title_text.Text);
                cmd.Parameters.AddWithValue("@actor", actor_text.Text);
                cmd.Parameters.AddWithValue("@director", supervision_text.Text);
                cmd.Parameters.AddWithValue("@producer", produce_text.Text);
                cmd.Parameters.AddWithValue("@release_date", dateTimePicker1.Value.Date);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("저장되었습니다.");
            ClearFields();
            LoadVideoList();
        }

        private void delecte_btn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            string code = dataGridView1.CurrentRow.Cells["Video_code_col"].Value.ToString();

            if (MessageBox.Show($"{code} 를 삭제하시겠습니까?", "삭제 확인",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_Video_Delete", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@video_code", code);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("삭제되었습니다.");
                ClearFields();
                LoadVideoList();
            }
        }

        private void rollback_btn_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void out_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            vido_code_text.Text = dataGridView1.Rows[e.RowIndex].Cells["Video_code_col"].Value?.ToString();
            genre_text.Text = dataGridView1.Rows[e.RowIndex].Cells["Genre_col"].Value?.ToString();
            title_text.Text = dataGridView1.Rows[e.RowIndex].Cells["Title_col"].Value?.ToString();
            actor_text.Text = dataGridView1.Rows[e.RowIndex].Cells["Actors_col"].Value?.ToString();
            supervision_text.Text = dataGridView1.Rows[e.RowIndex].Cells["Director_col"].Value?.ToString();
            produce_text.Text = dataGridView1.Rows[e.RowIndex].Cells["Production_col"].Value?.ToString();

            if (dataGridView1.Rows[e.RowIndex].Cells["Release_Date_col"].Value != null)
                dateTimePicker1.Value = Convert.ToDateTime(dataGridView1.Rows[e.RowIndex].Cells["Release_Date_col"].Value);
        }

        private void vido_code_text_TextChanged(object sender, EventArgs e) { }
        private void genre_text_TextChanged(object sender, EventArgs e) { }
        private void title_text_TextChanged(object sender, EventArgs e) { }
        private void actor_text_TextChanged(object sender, EventArgs e) { }
        private void produce_text_TextChanged(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void supervision_text_TextChanged(object sender, EventArgs e) { }
        private void textBox7_TextChanged(object sender, EventArgs e) { }
    }
}