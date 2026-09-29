namespace OnlineCourseSystem.Forms
{
    partial class frmStudentPortal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlNav = new System.Windows.Forms.Panel();
            this.btnMyTab = new System.Windows.Forms.Button();
            this.btnBrowseTab = new System.Windows.Forms.Button();
            this.pnlBrowse = new System.Windows.Forms.Panel();
            this.dgvCourses = new System.Windows.Forms.DataGridView();
            this.pnlBrowseTop = new System.Windows.Forms.Panel();
            this.btnPurchase = new System.Windows.Forms.Button();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.btnShowAll = new System.Windows.Forms.Button();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.pnlMy = new System.Windows.Forms.Panel();
            this.dgvLessons = new System.Windows.Forms.DataGridView();
            this.lblLessons = new System.Windows.Forms.Label();
            this.dgvMyCourses = new System.Windows.Forms.DataGridView();
            this.lblMyTitle = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.pnlNav.SuspendLayout();
            this.pnlBrowse.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).BeginInit();
            this.pnlBrowseTop.SuspendLayout();
            this.pnlMy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLessons)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyCourses)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlHeader.Controls.Add(this.btnLogout);
            this.pnlHeader.Controls.Add(this.lblWelcome);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1000, 64);
            this.pnlHeader.TabIndex = 3;
            // 
            // btnLogout
            // 
            this.btnLogout.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(890, 15);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(90, 34);
            this.btnLogout.TabIndex = 2;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.lblWelcome.Location = new System.Drawing.Point(23, 40);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(120, 15);
            this.lblWelcome.TabIndex = 1;
            this.lblWelcome.Text = "Logged in as ...";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(20, 8);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(150, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Student Portal";
            // 
            // pnlNav
            // 
            this.pnlNav.BackColor = System.Drawing.Color.White;
            this.pnlNav.Controls.Add(this.btnMyTab);
            this.pnlNav.Controls.Add(this.btnBrowseTab);
            this.pnlNav.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlNav.Location = new System.Drawing.Point(0, 64);
            this.pnlNav.Name = "pnlNav";
            this.pnlNav.Size = new System.Drawing.Size(1000, 56);
            this.pnlNav.TabIndex = 2;
            // 
            // btnMyTab
            // 
            this.btnMyTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(232)))), ((int)(((byte)(240)))));
            this.btnMyTab.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMyTab.FlatAppearance.BorderSize = 0;
            this.btnMyTab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMyTab.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMyTab.Location = new System.Drawing.Point(196, 10);
            this.btnMyTab.Name = "btnMyTab";
            this.btnMyTab.Size = new System.Drawing.Size(160, 36);
            this.btnMyTab.TabIndex = 1;
            this.btnMyTab.Text = "My Courses";
            this.btnMyTab.UseVisualStyleBackColor = false;
            this.btnMyTab.Click += new System.EventHandler(this.btnMyTab_Click);
            // 
            // btnBrowseTab
            // 
            this.btnBrowseTab.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnBrowseTab.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBrowseTab.FlatAppearance.BorderSize = 0;
            this.btnBrowseTab.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseTab.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowseTab.ForeColor = System.Drawing.Color.White;
            this.btnBrowseTab.Location = new System.Drawing.Point(20, 10);
            this.btnBrowseTab.Name = "btnBrowseTab";
            this.btnBrowseTab.Size = new System.Drawing.Size(160, 36);
            this.btnBrowseTab.TabIndex = 0;
            this.btnBrowseTab.Text = "Browse Courses";
            this.btnBrowseTab.UseVisualStyleBackColor = false;
            this.btnBrowseTab.Click += new System.EventHandler(this.btnBrowseTab_Click);
            // 
            // pnlBrowse
            // 
            this.pnlBrowse.Controls.Add(this.dgvCourses);
            this.pnlBrowse.Controls.Add(this.pnlBrowseTop);
            this.pnlBrowse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBrowse.Location = new System.Drawing.Point(0, 120);
            this.pnlBrowse.Name = "pnlBrowse";
            this.pnlBrowse.Padding = new System.Windows.Forms.Padding(20);
            this.pnlBrowse.Size = new System.Drawing.Size(1000, 580);
            this.pnlBrowse.TabIndex = 1;
            // 
            // dgvCourses
            // 
            this.dgvCourses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCourses.Location = new System.Drawing.Point(20, 76);
            this.dgvCourses.Name = "dgvCourses";
            this.dgvCourses.Size = new System.Drawing.Size(960, 484);
            this.dgvCourses.TabIndex = 1;
            this.dgvCourses.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCourses_CellDoubleClick);
            // 
            // pnlBrowseTop
            // 
            this.pnlBrowseTop.Controls.Add(this.btnPurchase);
            this.pnlBrowseTop.Controls.Add(this.btnViewDetails);
            this.pnlBrowseTop.Controls.Add(this.btnShowAll);
            this.pnlBrowseTop.Controls.Add(this.btnSearch);
            this.pnlBrowseTop.Controls.Add(this.txtSearch);
            this.pnlBrowseTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlBrowseTop.Location = new System.Drawing.Point(20, 20);
            this.pnlBrowseTop.Name = "pnlBrowseTop";
            this.pnlBrowseTop.Size = new System.Drawing.Size(960, 56);
            this.pnlBrowseTop.TabIndex = 0;
            // 
            // btnPurchase
            // 
            this.btnPurchase.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnPurchase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(163)))), ((int)(((byte)(74)))));
            this.btnPurchase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnPurchase.FlatAppearance.BorderSize = 0;
            this.btnPurchase.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurchase.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPurchase.ForeColor = System.Drawing.Color.White;
            this.btnPurchase.Location = new System.Drawing.Point(810, 8);
            this.btnPurchase.Name = "btnPurchase";
            this.btnPurchase.Size = new System.Drawing.Size(150, 40);
            this.btnPurchase.TabIndex = 4;
            this.btnPurchase.Text = "Purchase";
            this.btnPurchase.UseVisualStyleBackColor = false;
            this.btnPurchase.Click += new System.EventHandler(this.btnPurchase_Click);
            //
            // btnViewDetails
            //
            this.btnViewDetails.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(58)))), ((int)(((byte)(237)))));
            this.btnViewDetails.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewDetails.FlatAppearance.BorderSize = 0;
            this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(645, 8);
            this.btnViewDetails.Name = "btnViewDetails";
            this.btnViewDetails.Size = new System.Drawing.Size(150, 40);
            this.btnViewDetails.TabIndex = 3;
            this.btnViewDetails.Text = "View Details";
            this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);
            // 
            // btnShowAll
            // 
            this.btnShowAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.btnShowAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnShowAll.FlatAppearance.BorderSize = 0;
            this.btnShowAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowAll.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnShowAll.ForeColor = System.Drawing.Color.White;
            this.btnShowAll.Location = new System.Drawing.Point(468, 8);
            this.btnShowAll.Name = "btnShowAll";
            this.btnShowAll.Size = new System.Drawing.Size(110, 40);
            this.btnShowAll.TabIndex = 2;
            this.btnShowAll.Text = "Show all";
            this.btnShowAll.UseVisualStyleBackColor = false;
            this.btnShowAll.Click += new System.EventHandler(this.btnShowAll_Click);
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(350, 8);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 40);
            this.btnSearch.TabIndex = 1;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(0, 13);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(340, 25);
            this.txtSearch.TabIndex = 0;
            // 
            // pnlMy
            // 
            this.pnlMy.Controls.Add(this.dgvLessons);
            this.pnlMy.Controls.Add(this.lblLessons);
            this.pnlMy.Controls.Add(this.dgvMyCourses);
            this.pnlMy.Controls.Add(this.lblMyTitle);
            this.pnlMy.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMy.Location = new System.Drawing.Point(0, 120);
            this.pnlMy.Name = "pnlMy";
            this.pnlMy.Padding = new System.Windows.Forms.Padding(20);
            this.pnlMy.Size = new System.Drawing.Size(1000, 580);
            this.pnlMy.TabIndex = 0;
            this.pnlMy.Visible = false;
            // 
            // dgvLessons
            // 
            this.dgvLessons.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvLessons.Location = new System.Drawing.Point(20, 340);
            this.dgvLessons.Name = "dgvLessons";
            this.dgvLessons.Size = new System.Drawing.Size(960, 220);
            this.dgvLessons.TabIndex = 3;
            // 
            // lblLessons
            // 
            this.lblLessons.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblLessons.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLessons.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblLessons.Location = new System.Drawing.Point(20, 300);
            this.lblLessons.Name = "lblLessons";
            this.lblLessons.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.lblLessons.Size = new System.Drawing.Size(960, 40);
            this.lblLessons.TabIndex = 2;
            this.lblLessons.Text = "Lessons";
            // 
            // dgvMyCourses
            // 
            this.dgvMyCourses.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvMyCourses.Location = new System.Drawing.Point(20, 60);
            this.dgvMyCourses.Name = "dgvMyCourses";
            this.dgvMyCourses.Size = new System.Drawing.Size(960, 240);
            this.dgvMyCourses.TabIndex = 1;
            this.dgvMyCourses.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvMyCourses_CellClick);
            // 
            // lblMyTitle
            // 
            this.lblMyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMyTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.lblMyTitle.Location = new System.Drawing.Point(20, 20);
            this.lblMyTitle.Name = "lblMyTitle";
            this.lblMyTitle.Size = new System.Drawing.Size(960, 40);
            this.lblMyTitle.TabIndex = 0;
            this.lblMyTitle.Text = "My enrolled courses";
            // 
            // frmStudentPortal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1000, 700);
            this.Controls.Add(this.pnlBrowse);
            this.Controls.Add(this.pnlMy);
            this.Controls.Add(this.pnlNav);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(950, 600);
            this.Name = "frmStudentPortal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Portal";
            this.Load += new System.EventHandler(this.frmStudentPortal_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlNav.ResumeLayout(false);
            this.pnlBrowse.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCourses)).EndInit();
            this.pnlBrowseTop.ResumeLayout(false);
            this.pnlBrowseTop.PerformLayout();
            this.pnlMy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvLessons)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMyCourses)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel pnlNav;
        private System.Windows.Forms.Button btnBrowseTab;
        private System.Windows.Forms.Button btnMyTab;
        private System.Windows.Forms.Panel pnlBrowse;
        private System.Windows.Forms.Panel pnlBrowseTop;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowAll;
        private System.Windows.Forms.Button btnPurchase;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.DataGridView dgvCourses;
        private System.Windows.Forms.Panel pnlMy;
        private System.Windows.Forms.Label lblMyTitle;
        private System.Windows.Forms.DataGridView dgvMyCourses;
        private System.Windows.Forms.Label lblLessons;
        private System.Windows.Forms.DataGridView dgvLessons;
    }
}
