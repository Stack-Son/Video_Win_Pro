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
    public partial class Rentar : Form
    {
        // DB 연결 문자열
        string connStr = "Server=localhost;Database=sjk;Integrated Security=True;";

        public Rentar()
        {
            InitializeComponent();
        }

        // 고객 정보 GroupBox에 선택된 고객 데이터 채우기
        private void FillCustomerInfo(DataRow row)
        {
            textBox1.Text = row["customer_code"].ToString(); // 고객코드
            textBox6.Text = row["name"].ToString();          // 고객명
            textBox2.Text = row["ssn"].ToString();           // 주민번호
            textBox7.Text = row["grade"].ToString();         // 고객신분
            textBox3.Text = row["phone"].ToString();         // 전화번호
            textBox8.Text = row["mobile"].ToString();        // 휴대폰
            textBox4.Text = row["zipcode"].ToString();       // 우편번호
            textBox5.Text = row["address"].ToString();       // 주소
            tabControl1.SelectedIndex = 0;                   // 고객 입력 탭으로 전환

            // 해당 고객 대여 목록 불러오기
            LoadRentalList(row["customer_code"].ToString());
        }

        // 고객 대여 목록 불러오기 + 총 대여개수/대여료/연체료 계산
        private void LoadRentalList(string customerCode)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                // sp_Rental_SelectByCustomer 프로시저로 해당 고객 대여 목록 조회
                SqlCommand cmd = new SqlCommand("sp_Rental_SelectByCustomer", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@customer_code", customerCode);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = dt;

                // 총 대여 개수
                textBox14.Text = dt.Rows.Count + "개";

                // 총 대여료 합계
                int totalRentalFee = 0;
                int totalLateFee = 0;
                foreach (DataRow row in dt.Rows)
                {
                    totalRentalFee += Convert.ToInt32(row["rental_fee"]);
                    totalLateFee += Convert.ToInt32(row["late_fee"]);
                }
                textBox15.Text = totalRentalFee + "원";  // 총 대여료
                textBox16.Text = totalLateFee + "원";    // 총 연체료
            }
        }

        // 비디오 코드 입력 시 제목, 대여료, 연체료, 반납예정일 자동 계산
        private void CalcVideoFee()
        {
            if (string.IsNullOrWhiteSpace(textBox9.Text)) return;
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("먼저 고객을 검색하세요.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // sp_Rental_CalcFee로 신프로/구프로 판단 후 요금, 반납예정일 계산
                SqlCommand calcCmd = new SqlCommand("sp_Rental_CalcFee", conn);
                calcCmd.CommandType = CommandType.StoredProcedure;
                calcCmd.Parameters.AddWithValue("@video_code", textBox9.Text);
                calcCmd.Parameters.AddWithValue("@rental_date", dateTimePicker1.Value.Date);

                SqlDataAdapter da = new SqlDataAdapter(calcCmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // 비디오 없으면 메시지 후 종료
                if (dt.Rows.Count == 0 || dt.Rows[0]["rental_fee"] == DBNull.Value)
                {
                    MessageBox.Show("존재하지 않는 비디오 코드입니다.");
                    textBox9.Text = "";
                    return;
                }

                DataRow row = dt.Rows[0];
                textBox11.Text = row["rental_fee"].ToString();  // 대여료
                textBox12.Text = row["late_fee"].ToString();    // 연체료(하루단가)
                textBox13.Text = Convert.ToDateTime(row["due_date"]).ToString("yyyy-MM-dd"); // 반납예정일

                // 비디오 제목 가져오기
                SqlCommand videoCmd = new SqlCommand("sp_Video_SelectOne", conn);
                videoCmd.CommandType = CommandType.StoredProcedure;
                videoCmd.Parameters.AddWithValue("@video_code", textBox9.Text);

                SqlDataAdapter da2 = new SqlDataAdapter(videoCmd);
                DataTable dt2 = new DataTable();
                da2.Fill(dt2);

                if (dt2.Rows.Count > 0)
                    textBox10.Text = dt2.Rows[0]["title"].ToString(); // 비디오 제목
            }
        }

        // 등록 버튼 - 대여 등록
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("고객을 먼저 검색하세요.");
                return;
            }
            if (string.IsNullOrWhiteSpace(textBox9.Text))
            {
                MessageBox.Show("비디오 코드를 입력하세요.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // sp_Rental_Insert로 대여 등록
                SqlCommand cmd = new SqlCommand("sp_Rental_Insert", conn);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@customer_code", textBox1.Text);
                cmd.Parameters.AddWithValue("@video_code", textBox9.Text);
                cmd.Parameters.AddWithValue("@rental_date", dateTimePicker1.Value.Date);
                cmd.Parameters.AddWithValue("@due_date", DateTime.Parse(textBox13.Text));
                cmd.Parameters.AddWithValue("@rental_fee", int.Parse(textBox11.Text));
                cmd.Parameters.AddWithValue("@late_fee", int.Parse(textBox12.Text));

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("대여 등록되었습니다.");

            // 입력 필드 초기화
            textBox9.Text = "";
            textBox10.Text = "";
            textBox11.Text = "";
            textBox12.Text = "";
            textBox13.Text = "";

            // 대여 목록 갱신
            LoadRentalList(textBox1.Text);
        }

        // 삭제 버튼 - 대여 삭제
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;

            int rentalId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["rental_id"].Value);

            if (MessageBox.Show("선택한 대여를 삭제하시겠습니까?", "삭제 확인",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("sp_Rental_Return", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@rental_id", rentalId);
                    cmd.Parameters.AddWithValue("@return_date", DateTime.Now.Date);
                    cmd.Parameters.AddWithValue("@late_fee", 0);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("삭제되었습니다.");
                LoadRentalList(textBox1.Text);
            }
        }

        // 비디오 회수 버튼 - 반납 처리 + 연체료 계산
        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("반납할 대여를 선택하세요.");
                return;
            }

            // 이미 반납된 건인지 확인
            if (dataGridView1.CurrentRow.Cells["return_date"].Value != DBNull.Value &&
                dataGridView1.CurrentRow.Cells["return_date"].Value != null)
            {
                MessageBox.Show("이미 반납된 비디오입니다.");
                return;
            }

            int rentalId = Convert.ToInt32(dataGridView1.CurrentRow.Cells["rental_id"].Value);
            DateTime dueDate = Convert.ToDateTime(dataGridView1.CurrentRow.Cells["due_date"].Value);
            int rentalLateFee = Convert.ToInt32(dataGridView1.CurrentRow.Cells["late_fee"].Value);
            DateTime returnDate = DateTime.Now.Date;

            // 연체일수 계산
            int lateDays = (returnDate - dueDate).Days;
            int lateFee = lateDays > 0 ? lateDays * rentalLateFee : 0;

            if (lateFee > 0)
                MessageBox.Show($"연체 {lateDays}일 / 연체료 {lateFee}원");

            if (MessageBox.Show("반납 처리하시겠습니까?", "반납 확인",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    // sp_Rental_Return으로 반납일, 연체료 업데이트
                    SqlCommand cmd = new SqlCommand("sp_Rental_Return", conn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@rental_id", rentalId);
                    cmd.Parameters.AddWithValue("@return_date", returnDate);
                    cmd.Parameters.AddWithValue("@late_fee", lateFee);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("반납 처리되었습니다.");
                LoadRentalList(textBox1.Text);
            }
        }

        // 찾기 버튼 - 고객명/코드/전화/휴대폰으로 검색
        private void Select_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(CusName_txt.Text) &&
                string.IsNullOrWhiteSpace(CusCode_txt.Text) &&
                string.IsNullOrWhiteSpace(CusNum_txt.Text) &&
                string.IsNullOrWhiteSpace(TallNum_txt.Text))
            {
                MessageBox.Show("검색어를 입력하세요.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 전체 고객 목록 가져오기
                SqlCommand cmd = new SqlCommand("sp_Customer_SelectAll", conn);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // 입력된 값으로 필터 조건 생성
                string filter =
                    (CusName_txt.Text != "" ? $"name LIKE '%{CusName_txt.Text}%'" : "1=1") + " AND " +
                    (CusCode_txt.Text != "" ? $"customer_code LIKE '%{CusCode_txt.Text}%'" : "1=1") + " AND " +
                    (CusNum_txt.Text != "" ? $"phone LIKE '%{CusNum_txt.Text}%'" : "1=1") + " AND " +
                    (TallNum_txt.Text != "" ? $"mobile LIKE '%{TallNum_txt.Text}%'" : "1=1");

                DataRow[] rows = dt.Select(filter);

                if (rows.Length == 0)
                {
                    MessageBox.Show("검색 결과가 없습니다.");
                    return;
                }
                else if (rows.Length == 1)
                {
                    FillCustomerInfo(rows[0]);
                }
                else
                {
                    DataTable filtered = rows.CopyToDataTable();
                    dataGridView2.AutoGenerateColumns = true;
                    dataGridView2.DataSource = filtered;
                    tabControl1.SelectedIndex = 1;
                }
            }
        }

        // DataGridView 셀 컨텐츠 클릭 시 해당 행 고객 정보 표시
        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRow row = ((DataTable)dataGridView2.DataSource).Rows[e.RowIndex];
            FillCustomerInfo(row);
        }

        // DataGridView 셀 클릭 시 해당 행 고객 정보 표시 (어떤 칼럼 눌러도 동작)
        private void dataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataRow row = ((DataTable)dataGridView2.DataSource).Rows[e.RowIndex];
            FillCustomerInfo(row);
        }

        // 하단 대여 목록 클릭 (현재는 조회만)
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBox9_Leave(object sender, EventArgs e)
        {
            CalcVideoFee(); // 비디오 코드 입력 후 포커스 벗어나면 자동 계산
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            CalcVideoFee();
        }
    }
}