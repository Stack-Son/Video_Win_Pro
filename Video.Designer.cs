namespace VidoProgram
{
    partial class Video
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.release_date_text = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.supervision_text = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.produce_text = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.actor_text = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.title_text = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.genre_text = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.vido_code_text = new System.Windows.Forms.TextBox();
            this.insert_btn = new System.Windows.Forms.Button();
            this.comm_btn = new System.Windows.Forms.Button();
            this.delecte_btn = new System.Windows.Forms.Button();
            this.rollback_btn = new System.Windows.Forms.Button();
            this.out_btn = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Video_code_col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Genre_col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Title_col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Actors_col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Director_col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Production_col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Release_Date_col = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.release_date_text);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.supervision_text);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.produce_text);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.actor_text);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.title_text);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.genre_text);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.vido_code_text);
            this.groupBox1.Location = new System.Drawing.Point(9, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(775, 171);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "비디오정보";
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dateTimePicker1.Location = new System.Drawing.Point(577, 130);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(170, 25);
            this.dateTimePicker1.TabIndex = 1;
            this.dateTimePicker1.ValueChanged += new System.EventHandler(this.dateTimePicker1_ValueChanged);
            // 
            // release_date_text
            // 
            this.release_date_text.AutoSize = true;
            this.release_date_text.Location = new System.Drawing.Point(510, 136);
            this.release_date_text.Name = "release_date_text";
            this.release_date_text.Size = new System.Drawing.Size(67, 15);
            this.release_date_text.TabIndex = 13;
            this.release_date_text.Text = "출시일 : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(527, 101);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "감독 : ";
            // 
            // supervision_text
            // 
            this.supervision_text.Location = new System.Drawing.Point(577, 95);
            this.supervision_text.Name = "supervision_text";
            this.supervision_text.Size = new System.Drawing.Size(170, 25);
            this.supervision_text.TabIndex = 10;
            this.supervision_text.TextChanged += new System.EventHandler(this.supervision_text_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 136);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(107, 15);
            this.label5.TabIndex = 9;
            this.label5.Text = "제작 및 배급 : ";
            // 
            // produce_text
            // 
            this.produce_text.Location = new System.Drawing.Point(120, 130);
            this.produce_text.Name = "produce_text";
            this.produce_text.Size = new System.Drawing.Size(170, 25);
            this.produce_text.TabIndex = 8;
            this.produce_text.TextChanged += new System.EventHandler(this.produce_text_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(35, 98);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 15);
            this.label4.TabIndex = 7;
            this.label4.Text = "주연 배우 : ";
            // 
            // actor_text
            // 
            this.actor_text.Location = new System.Drawing.Point(120, 92);
            this.actor_text.Name = "actor_text";
            this.actor_text.Size = new System.Drawing.Size(170, 25);
            this.actor_text.TabIndex = 6;
            this.actor_text.TextChanged += new System.EventHandler(this.actor_text_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(71, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 15);
            this.label3.TabIndex = 5;
            this.label3.Text = "제목 : ";
            // 
            // title_text
            // 
            this.title_text.Location = new System.Drawing.Point(120, 59);
            this.title_text.Name = "title_text";
            this.title_text.Size = new System.Drawing.Size(627, 25);
            this.title_text.TabIndex = 4;
            this.title_text.TextChanged += new System.EventHandler(this.title_text_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(527, 29);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "장르 : ";
            // 
            // genre_text
            // 
            this.genre_text.Location = new System.Drawing.Point(577, 23);
            this.genre_text.Name = "genre_text";
            this.genre_text.Size = new System.Drawing.Size(170, 25);
            this.genre_text.TabIndex = 2;
            this.genre_text.TextChanged += new System.EventHandler(this.genre_text_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "비디오 코드 : ";
            // 
            // vido_code_text
            // 
            this.vido_code_text.Location = new System.Drawing.Point(120, 23);
            this.vido_code_text.Name = "vido_code_text";
            this.vido_code_text.Size = new System.Drawing.Size(170, 25);
            this.vido_code_text.TabIndex = 0;
            this.vido_code_text.TextChanged += new System.EventHandler(this.vido_code_text_TextChanged);
            // 
            // insert_btn
            // 
            this.insert_btn.Location = new System.Drawing.Point(9, 187);
            this.insert_btn.Name = "insert_btn";
            this.insert_btn.Size = new System.Drawing.Size(75, 23);
            this.insert_btn.TabIndex = 1;
            this.insert_btn.Text = "추가";
            this.insert_btn.UseVisualStyleBackColor = true;
            this.insert_btn.Click += new System.EventHandler(this.insert_btn_Click);
            // 
            // comm_btn
            // 
            this.comm_btn.Location = new System.Drawing.Point(90, 187);
            this.comm_btn.Name = "comm_btn";
            this.comm_btn.Size = new System.Drawing.Size(75, 23);
            this.comm_btn.TabIndex = 2;
            this.comm_btn.Text = "저장";
            this.comm_btn.UseVisualStyleBackColor = true;
            this.comm_btn.Click += new System.EventHandler(this.comm_btn_Click);
            // 
            // delecte_btn
            // 
            this.delecte_btn.Location = new System.Drawing.Point(171, 187);
            this.delecte_btn.Name = "delecte_btn";
            this.delecte_btn.Size = new System.Drawing.Size(75, 23);
            this.delecte_btn.TabIndex = 3;
            this.delecte_btn.Text = "삭제";
            this.delecte_btn.UseVisualStyleBackColor = true;
            this.delecte_btn.Click += new System.EventHandler(this.delecte_btn_Click);
            // 
            // rollback_btn
            // 
            this.rollback_btn.Location = new System.Drawing.Point(252, 187);
            this.rollback_btn.Name = "rollback_btn";
            this.rollback_btn.Size = new System.Drawing.Size(75, 23);
            this.rollback_btn.TabIndex = 4;
            this.rollback_btn.Text = "취소";
            this.rollback_btn.UseVisualStyleBackColor = true;
            this.rollback_btn.Click += new System.EventHandler(this.rollback_btn_Click);
            // 
            // out_btn
            // 
            this.out_btn.Location = new System.Drawing.Point(709, 187);
            this.out_btn.Name = "out_btn";
            this.out_btn.Size = new System.Drawing.Size(75, 23);
            this.out_btn.TabIndex = 5;
            this.out_btn.Text = "나가기";
            this.out_btn.UseVisualStyleBackColor = true;
            this.out_btn.Click += new System.EventHandler(this.out_btn_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(12, 228);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(122, 15);
            this.label8.TabIndex = 6;
            this.label8.Text = "전체 비디오 수 : ";
            // 
            // textBox7
            // 
            this.textBox7.BackColor = System.Drawing.SystemColors.ControlText;
            this.textBox7.ForeColor = System.Drawing.Color.White;
            this.textBox7.Location = new System.Drawing.Point(130, 223);
            this.textBox7.Name = "textBox7";
            this.textBox7.ReadOnly = true;
            this.textBox7.Size = new System.Drawing.Size(67, 25);
            this.textBox7.TabIndex = 14;
            this.textBox7.TextChanged += new System.EventHandler(this.textBox7_TextChanged);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Video_code_col,
            this.Genre_col,
            this.Title_col,
            this.Actors_col,
            this.Director_col,
            this.Production_col,
            this.Release_Date_col});
            this.dataGridView1.Location = new System.Drawing.Point(16, 255);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 27;
            this.dataGridView1.Size = new System.Drawing.Size(767, 222);
            this.dataGridView1.TabIndex = 15;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Video_code_col
            // 
            this.Video_code_col.DataPropertyName = "video_code";
            this.Video_code_col.HeaderText = "코드";
            this.Video_code_col.MinimumWidth = 6;
            this.Video_code_col.Name = "Video_code_col";
            this.Video_code_col.Width = 80;
            // 
            // Genre_col
            // 
            this.Genre_col.DataPropertyName = "genre";
            this.Genre_col.HeaderText = "장르";
            this.Genre_col.MinimumWidth = 6;
            this.Genre_col.Name = "Genre_col";
            this.Genre_col.Width = 80;
            // 
            // Title_col
            // 
            this.Title_col.DataPropertyName = "title";
            this.Title_col.HeaderText = "제목";
            this.Title_col.MinimumWidth = 6;
            this.Title_col.Name = "Title_col";
            this.Title_col.Width = 80;
            // 
            // Actors_col
            // 
            this.Actors_col.DataPropertyName = "actor";
            this.Actors_col.HeaderText = "주연 배우";
            this.Actors_col.MinimumWidth = 6;
            this.Actors_col.Name = "Actors_col";
            // 
            // Director_col
            // 
            this.Director_col.DataPropertyName = "director";
            this.Director_col.HeaderText = "감독";
            this.Director_col.MinimumWidth = 6;
            this.Director_col.Name = "Director_col";
            this.Director_col.Width = 80;
            // 
            // Production_col
            // 
            this.Production_col.DataPropertyName = "producer";
            this.Production_col.HeaderText = "제작 및 배급";
            this.Production_col.MinimumWidth = 6;
            this.Production_col.Name = "Production_col";
            this.Production_col.Width = 120;
            // 
            // Release_Date_col
            // 
            this.Release_Date_col.DataPropertyName = "release_date";
            this.Release_Date_col.HeaderText = "출시일";
            this.Release_Date_col.MinimumWidth = 6;
            this.Release_Date_col.Name = "Release_Date_col";
            // 
            // Video
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 490);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.textBox7);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.out_btn);
            this.Controls.Add(this.rollback_btn);
            this.Controls.Add(this.delecte_btn);
            this.Controls.Add(this.comm_btn);
            this.Controls.Add(this.insert_btn);
            this.Controls.Add(this.groupBox1);
            this.Name = "Video";
            this.Text = "Video";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox vido_code_text;
        private System.Windows.Forms.Label release_date_text;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox supervision_text;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox produce_text;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox actor_text;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox title_text;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox genre_text;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Button insert_btn;
        private System.Windows.Forms.Button comm_btn;
        private System.Windows.Forms.Button delecte_btn;
        private System.Windows.Forms.Button rollback_btn;
        private System.Windows.Forms.Button out_btn;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Video_code_col;
        private System.Windows.Forms.DataGridViewTextBoxColumn Genre_col;
        private System.Windows.Forms.DataGridViewTextBoxColumn Title_col;
        private System.Windows.Forms.DataGridViewTextBoxColumn Actors_col;
        private System.Windows.Forms.DataGridViewTextBoxColumn Director_col;
        private System.Windows.Forms.DataGridViewTextBoxColumn Production_col;
        private System.Windows.Forms.DataGridViewTextBoxColumn Release_Date_col;
    }
}