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
    public partial class Customr : Form
    {
        // DB 연결 문자열
        string connStr = "Server=localhost;Database=sjk;Integrated Security=True;";

        public Customr()
        {
            InitializeComponent();
            LoadCustomerList(); // 폼 열릴 때 고객 목록 자동 로드
        }

        // 전체 고객 목록 불러오기
        private void LoadCustomerList()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // sp_Customer_SelectAll 프로시저로 전체 고객 조회
                SqlCommand cmd = new SqlCommand("sp_Customer_SelectAll", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;

                textBox10.Text = dt.Rows.Count + "개"; // 현재 고객 수 표시
                                                      // 마지막 고객번호 + 1 자동 입력
                if (dt.Rows.Count > 0)
                {
                    int lastCode = dt.Rows.Cast<DataRow>()
                                    .Select(r => int.Parse(r["customer_code"].ToString()))
                                    .Max();
                    textBox1.Text = (lastCode + 1).ToString();
                }
                else
                {
                    textBox1.Text = "100"; // 첫 번째 고객이면 100부터 시작
                }
            }
        }

        // 입력 필드 초기화
        private void ClearFields()
        {
            textBox1.Text = "";  // 고객번호
            textBox2.Text = "";  // 고객명
            textBox7.Text = "";  // 주민등록번호
            textBox3.Text = "";  // 고객신분
            textBox8.Text = "";  // 성별
            textBox4.Text = "";  // 전화번호
            textBox9.Text = "";  // 휴대폰
            textBox5.Text = "";  // 우편번호
            textBox6.Text = "";  // 주소
        }

        // 추가 버튼 - 입력 필드 초기화 후 새 고객 입력 준비
        private void button1_Click(object sender, EventArgs e)
        {
            ClearFields();
            textBox1.Focus();
        }

        // 저장 버튼 - 고객번호 존재하면 UPDATE, 없으면 INSERT
        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("고객번호를 입력하세요.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("고객명을 입력하세요.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 이미 존재하는 고객코드인지 확인
                SqlCommand checkCmd = new SqlCommand("sp_Customer_SelectOne", conn);
                checkCmd.CommandType = CommandType.StoredProcedure;
                checkCmd.Parameters.AddWithValue("@customer_code", textBox1.Text);

                SqlDataAdapter da = new SqlDataAdapter(checkCmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                SqlCommand cmd;
                if (dt.Rows.Count > 0)
                    cmd = new SqlCommand("sp_Customer_Update", conn); // 기존 고객 수정
                else
                    cmd = new SqlCommand("sp_Customer_Insert", conn); // 신규 고객 추가

                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@customer_code", textBox1.Text); // 고객번호
                cmd.Parameters.AddWithValue("@name", textBox2.Text);          // 고객명
                cmd.Parameters.AddWithValue("@ssn", textBox7.Text);           // 주민등록번호
                cmd.Parameters.AddWithValue("@grade", textBox3.Text);         // 고객신분
                cmd.Parameters.AddWithValue("@gender", textBox8.Text);        // 성별
                cmd.Parameters.AddWithValue("@phone", textBox4.Text);         // 전화번호
                cmd.Parameters.AddWithValue("@mobile", textBox9.Text);        // 휴대폰
                cmd.Parameters.AddWithValue("@zipcode", textBox5.Text);       // 우편번호
                cmd.Parameters.AddWithValue("@address", textBox6.Text);       // 주소

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("저장되었습니다.");
            ClearFields();
            LoadCustomerList(); // 목록 갱신
        }

        // 삭제 버튼 - 선택된 고객 삭제
        private void button3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("삭제할 고객을 선택하세요.");
                return;
            }

            if (MessageBox.Show($"{textBox2.Text} 고객을 삭제하시겠습니까?", "삭제 확인",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // sp_Customer_Delete 프로시저로 고객 삭제
                    SqlCommand cmd = new SqlCommand("sp_Customer_Delete", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@customer_code", textBox1.Text);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("삭제되었습니다.");
                ClearFields();
                LoadCustomerList(); // 목록 갱신
            }
        }

        // 취소 버튼 - 입력 필드 초기화
        private void button4_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // 나가기 버튼 - 폼 닫기
        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // DataGridView 행 클릭 시 상단 필드에 해당 고객 정보 표시
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            textBox1.Text = dataGridView1.Rows[e.RowIndex].Cells["customer_code"].Value?.ToString(); // 고객번호
            textBox2.Text = dataGridView1.Rows[e.RowIndex].Cells["name"].Value?.ToString();          // 고객명
            textBox7.Text = dataGridView1.Rows[e.RowIndex].Cells["ssn"].Value?.ToString();           // 주민등록번호
            textBox3.Text = dataGridView1.Rows[e.RowIndex].Cells["grade"].Value?.ToString();         // 고객신분
            textBox8.Text = dataGridView1.Rows[e.RowIndex].Cells["gender"].Value?.ToString();        // 성별
            textBox4.Text = dataGridView1.Rows[e.RowIndex].Cells["phone"].Value?.ToString();         // 전화번호
            textBox9.Text = dataGridView1.Rows[e.RowIndex].Cells["mobile"].Value?.ToString();        // 휴대폰
            textBox5.Text = dataGridView1.Rows[e.RowIndex].Cells["zipcode"].Value?.ToString();       // 우편번호
            textBox6.Text = dataGridView1.Rows[e.RowIndex].Cells["address"].Value?.ToString();       // 주소
        }
    }
}