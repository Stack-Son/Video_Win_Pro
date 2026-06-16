namespace VidoProgram
{
    partial class Form1
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.파일ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.종료ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.비디오대여반납ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.비디오관리ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.고객관리ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.정보조회ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.비디오조회ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.비디오정보ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.환경설정ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.도움말ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.Rental_btn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.Video_btn = new System.Windows.Forms.ToolStripButton();
            this.cust_btn = new System.Windows.Forms.ToolStripButton();
            this.select_btn = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.setting_btn = new System.Windows.Forms.ToolStripButton();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.파일ToolStripMenuItem,
            this.비디오대여반납ToolStripMenuItem,
            this.비디오관리ToolStripMenuItem,
            this.고객관리ToolStripMenuItem,
            this.정보조회ToolStripMenuItem,
            this.환경설정ToolStripMenuItem,
            this.도움말ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1025, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 파일ToolStripMenuItem
            // 
            this.파일ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.종료ToolStripMenuItem});
            this.파일ToolStripMenuItem.Name = "파일ToolStripMenuItem";
            this.파일ToolStripMenuItem.Size = new System.Drawing.Size(53, 24);
            this.파일ToolStripMenuItem.Text = "파일";
            // 
            // 종료ToolStripMenuItem
            // 
            this.종료ToolStripMenuItem.Name = "종료ToolStripMenuItem";
            this.종료ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.종료ToolStripMenuItem.Text = "종료";
            // 
            // 비디오대여반납ToolStripMenuItem
            // 
            this.비디오대여반납ToolStripMenuItem.Name = "비디오대여반납ToolStripMenuItem";
            this.비디오대여반납ToolStripMenuItem.Size = new System.Drawing.Size(139, 24);
            this.비디오대여반납ToolStripMenuItem.Text = "비디오 대여/반납";
            // 
            // 비디오관리ToolStripMenuItem
            // 
            this.비디오관리ToolStripMenuItem.Name = "비디오관리ToolStripMenuItem";
            this.비디오관리ToolStripMenuItem.Size = new System.Drawing.Size(103, 24);
            this.비디오관리ToolStripMenuItem.Text = "비디오 관리";
            // 
            // 고객관리ToolStripMenuItem
            // 
            this.고객관리ToolStripMenuItem.Name = "고객관리ToolStripMenuItem";
            this.고객관리ToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.고객관리ToolStripMenuItem.Text = "고객 관리";
            // 
            // 정보조회ToolStripMenuItem
            // 
            this.정보조회ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.비디오조회ToolStripMenuItem,
            this.비디오정보ToolStripMenuItem});
            this.정보조회ToolStripMenuItem.Name = "정보조회ToolStripMenuItem";
            this.정보조회ToolStripMenuItem.Size = new System.Drawing.Size(88, 24);
            this.정보조회ToolStripMenuItem.Text = "정보 조회";
            // 
            // 비디오조회ToolStripMenuItem
            // 
            this.비디오조회ToolStripMenuItem.Name = "비디오조회ToolStripMenuItem";
            this.비디오조회ToolStripMenuItem.Size = new System.Drawing.Size(167, 26);
            this.비디오조회ToolStripMenuItem.Text = "비디오조회";
            // 
            // 비디오정보ToolStripMenuItem
            // 
            this.비디오정보ToolStripMenuItem.Name = "비디오정보ToolStripMenuItem";
            this.비디오정보ToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.비디오정보ToolStripMenuItem.Text = "비디오정보";
            this.비디오정보ToolStripMenuItem.Click += new System.EventHandler(this.비디오정보ToolStripMenuItem_Click);
            // 
            // 환경설정ToolStripMenuItem
            // 
            this.환경설정ToolStripMenuItem.Name = "환경설정ToolStripMenuItem";
            this.환경설정ToolStripMenuItem.Size = new System.Drawing.Size(83, 24);
            this.환경설정ToolStripMenuItem.Text = "환경설정";
            // 
            // 도움말ToolStripMenuItem
            // 
            this.도움말ToolStripMenuItem.Name = "도움말ToolStripMenuItem";
            this.도움말ToolStripMenuItem.Size = new System.Drawing.Size(68, 24);
            this.도움말ToolStripMenuItem.Text = "도움말";
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(60, 60);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Rental_btn,
            this.toolStripSeparator1,
            this.Video_btn,
            this.cust_btn,
            this.select_btn,
            this.toolStripSeparator2,
            this.setting_btn});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(1025, 87);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // Rental_btn
            // 
            this.Rental_btn.Image = ((System.Drawing.Image)(resources.GetObject("Rental_btn.Image")));
            this.Rental_btn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Rental_btn.Name = "Rental_btn";
            this.Rental_btn.Size = new System.Drawing.Size(79, 84);
            this.Rental_btn.Text = "대여/반납";
            this.Rental_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.Rental_btn.Click += new System.EventHandler(this.Rental_btn_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(6, 87);
            // 
            // Video_btn
            // 
            this.Video_btn.Image = ((System.Drawing.Image)(resources.GetObject("Video_btn.Image")));
            this.Video_btn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.Video_btn.Name = "Video_btn";
            this.Video_btn.Size = new System.Drawing.Size(88, 84);
            this.Video_btn.Text = "비디오관리";
            this.Video_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.Video_btn.Click += new System.EventHandler(this.Video_btn_Click);
            // 
            // cust_btn
            // 
            this.cust_btn.Image = ((System.Drawing.Image)(resources.GetObject("cust_btn.Image")));
            this.cust_btn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.cust_btn.Name = "cust_btn";
            this.cust_btn.Size = new System.Drawing.Size(73, 84);
            this.cust_btn.Text = "고객관리";
            this.cust_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.cust_btn.Click += new System.EventHandler(this.cust_btn_Click);
            // 
            // select_btn
            // 
            this.select_btn.Image = ((System.Drawing.Image)(resources.GetObject("select_btn.Image")));
            this.select_btn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.select_btn.Name = "select_btn";
            this.select_btn.Size = new System.Drawing.Size(73, 84);
            this.select_btn.Text = "정보조회";
            this.select_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.select_btn.Click += new System.EventHandler(this.select_btn_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 87);
            // 
            // setting_btn
            // 
            this.setting_btn.Image = ((System.Drawing.Image)(resources.GetObject("setting_btn.Image")));
            this.setting_btn.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.setting_btn.Name = "setting_btn";
            this.setting_btn.Size = new System.Drawing.Size(73, 84);
            this.setting_btn.Text = "환경설정";
            this.setting_btn.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageAboveText;
            this.setting_btn.Click += new System.EventHandler(this.setting_btn_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1025, 620);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 파일ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 비디오대여반납ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 비디오관리ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 고객관리ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 정보조회ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 환경설정ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 도움말ToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton Rental_btn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripButton Video_btn;
        private System.Windows.Forms.ToolStripButton cust_btn;
        private System.Windows.Forms.ToolStripButton select_btn;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton setting_btn;
        private System.Windows.Forms.ToolStripMenuItem 종료ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 비디오조회ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 비디오정보ToolStripMenuItem;
    }
}

