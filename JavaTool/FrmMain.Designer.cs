namespace JavaTool
{
    partial class FrmMain
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lblJavaVersion = new System.Windows.Forms.Label();
            this.txtJavaHome = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSetJavaHome = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnSelectDirecotry = new System.Windows.Forms.Button();
            this.btnSetJavaHomeIn = new System.Windows.Forms.Button();
            this.cboJavaHomes = new System.Windows.Forms.ComboBox();
            this.btnJDKDirectorySearch = new System.Windows.Forms.Button();
            this.txtJDKDirectory = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.btnSelectMVNDirecotry = new System.Windows.Forms.Button();
            this.btnSetMavnHome = new System.Windows.Forms.Button();
            this.cboMVNHomes = new System.Windows.Forms.ComboBox();
            this.btnSearchMvnDirecotry = new System.Windows.Forms.Button();
            this.txtMavenDirectory = new System.Windows.Forms.TextBox();
            this.lblMavenVersion = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnUpdateMVNHome = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtMAVEN_HOME = new System.Windows.Forms.TextBox();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setRunJarOnSystemContextToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.setToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cancelToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 28);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(786, 389);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.groupBox2);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(778, 360);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Java";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblJavaVersion);
            this.groupBox2.Controls.Add(this.txtJavaHome);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.btnSetJavaHome);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(20, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(750, 128);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Quick Settings  (drag run jar)";
            // 
            // lblJavaVersion
            // 
            this.lblJavaVersion.AutoSize = true;
            this.lblJavaVersion.ForeColor = System.Drawing.Color.Red;
            this.lblJavaVersion.Location = new System.Drawing.Point(86, 96);
            this.lblJavaVersion.Name = "lblJavaVersion";
            this.lblJavaVersion.Size = new System.Drawing.Size(63, 15);
            this.lblJavaVersion.TabIndex = 4;
            this.lblJavaVersion.Text = "unknown";
            // 
            // txtJavaHome
            // 
            this.txtJavaHome.Location = new System.Drawing.Point(89, 54);
            this.txtJavaHome.Name = "txtJavaHome";
            this.txtJavaHome.Size = new System.Drawing.Size(561, 25);
            this.txtJavaHome.TabIndex = 1;
            this.txtJavaHome.TextChanged += new System.EventHandler(this.txtJavaHome_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(4, 57);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(79, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "JAVA_HOME";
            // 
            // btnSetJavaHome
            // 
            this.btnSetJavaHome.Location = new System.Drawing.Point(656, 54);
            this.btnSetJavaHome.Name = "btnSetJavaHome";
            this.btnSetJavaHome.Size = new System.Drawing.Size(87, 30);
            this.btnSetJavaHome.TabIndex = 2;
            this.btnSetJavaHome.Text = "Update";
            this.btnSetJavaHome.UseVisualStyleBackColor = true;
            this.btnSetJavaHome.Click += new System.EventHandler(this.btnSetJavaHome_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(17, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 15);
            this.label2.TabIndex = 3;
            this.label2.Text = "Version";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.btnSelectDirecotry);
            this.groupBox1.Controls.Add(this.btnSetJavaHomeIn);
            this.groupBox1.Controls.Add(this.cboJavaHomes);
            this.groupBox1.Controls.Add(this.btnJDKDirectorySearch);
            this.groupBox1.Controls.Add(this.txtJDKDirectory);
            this.groupBox1.Location = new System.Drawing.Point(20, 148);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(750, 193);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Jdk Search";
            // 
            // textBox1
            // 
            this.textBox1.ForeColor = System.Drawing.Color.Silver;
            this.textBox1.Location = new System.Drawing.Point(20, 149);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(542, 25);
            this.textBox1.TabIndex = 7;
            this.textBox1.Text = "如果不生效先在 Path 环境变量添加 %JAVA_HOME%\\bin";
            // 
            // btnSelectDirecotry
            // 
            this.btnSelectDirecotry.Location = new System.Drawing.Point(599, 29);
            this.btnSelectDirecotry.Name = "btnSelectDirecotry";
            this.btnSelectDirecotry.Size = new System.Drawing.Size(51, 26);
            this.btnSelectDirecotry.TabIndex = 6;
            this.btnSelectDirecotry.Text = "...";
            this.btnSelectDirecotry.UseVisualStyleBackColor = true;
            this.btnSelectDirecotry.Click += new System.EventHandler(this.btnSelectDirecotry_Click);
            // 
            // btnSetJavaHomeIn
            // 
            this.btnSetJavaHomeIn.Location = new System.Drawing.Point(587, 79);
            this.btnSetJavaHomeIn.Name = "btnSetJavaHomeIn";
            this.btnSetJavaHomeIn.Size = new System.Drawing.Size(156, 30);
            this.btnSetJavaHomeIn.TabIndex = 4;
            this.btnSetJavaHomeIn.Text = "Set JAVA_HOME";
            this.btnSetJavaHomeIn.UseVisualStyleBackColor = true;
            this.btnSetJavaHomeIn.Click += new System.EventHandler(this.btnSetJavaHomeIn_Click);
            // 
            // cboJavaHomes
            // 
            this.cboJavaHomes.FormattingEnabled = true;
            this.cboJavaHomes.Location = new System.Drawing.Point(18, 87);
            this.cboJavaHomes.Name = "cboJavaHomes";
            this.cboJavaHomes.Size = new System.Drawing.Size(544, 23);
            this.cboJavaHomes.TabIndex = 3;
            // 
            // btnJDKDirectorySearch
            // 
            this.btnJDKDirectorySearch.Location = new System.Drawing.Point(656, 25);
            this.btnJDKDirectorySearch.Name = "btnJDKDirectorySearch";
            this.btnJDKDirectorySearch.Size = new System.Drawing.Size(87, 30);
            this.btnJDKDirectorySearch.TabIndex = 2;
            this.btnJDKDirectorySearch.Text = "Search";
            this.btnJDKDirectorySearch.UseVisualStyleBackColor = true;
            this.btnJDKDirectorySearch.Click += new System.EventHandler(this.btnJDKDirectorySearch_Click);
            // 
            // txtJDKDirectory
            // 
            this.txtJDKDirectory.Location = new System.Drawing.Point(18, 32);
            this.txtJDKDirectory.Name = "txtJDKDirectory";
            this.txtJDKDirectory.Size = new System.Drawing.Size(564, 25);
            this.txtJDKDirectory.TabIndex = 1;
            this.txtJDKDirectory.Text = "C:\\Users\\Administrator\\.jdks";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.textBox2);
            this.tabPage2.Controls.Add(this.btnSelectMVNDirecotry);
            this.tabPage2.Controls.Add(this.btnSetMavnHome);
            this.tabPage2.Controls.Add(this.cboMVNHomes);
            this.tabPage2.Controls.Add(this.btnSearchMvnDirecotry);
            this.tabPage2.Controls.Add(this.txtMavenDirectory);
            this.tabPage2.Controls.Add(this.lblMavenVersion);
            this.tabPage2.Controls.Add(this.label5);
            this.tabPage2.Controls.Add(this.btnUpdateMVNHome);
            this.tabPage2.Controls.Add(this.label3);
            this.tabPage2.Controls.Add(this.txtMAVEN_HOME);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(778, 316);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "MVN";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // textBox2
            // 
            this.textBox2.ForeColor = System.Drawing.Color.Silver;
            this.textBox2.Location = new System.Drawing.Point(30, 299);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(542, 25);
            this.textBox2.TabIndex = 12;
            this.textBox2.Text = "如果不生效先在 Path 环境变量添加 %MAVEN_HOME%\\bin";
            // 
            // btnSelectMVNDirecotry
            // 
            this.btnSelectMVNDirecotry.Location = new System.Drawing.Point(621, 170);
            this.btnSelectMVNDirecotry.Name = "btnSelectMVNDirecotry";
            this.btnSelectMVNDirecotry.Size = new System.Drawing.Size(51, 30);
            this.btnSelectMVNDirecotry.TabIndex = 11;
            this.btnSelectMVNDirecotry.Text = "...";
            this.btnSelectMVNDirecotry.UseVisualStyleBackColor = true;
            this.btnSelectMVNDirecotry.Click += new System.EventHandler(this.btnSelectMVNDirecotry_Click);
            // 
            // btnSetMavnHome
            // 
            this.btnSetMavnHome.Location = new System.Drawing.Point(614, 228);
            this.btnSetMavnHome.Name = "btnSetMavnHome";
            this.btnSetMavnHome.Size = new System.Drawing.Size(156, 30);
            this.btnSetMavnHome.TabIndex = 10;
            this.btnSetMavnHome.Text = "Set MAVEN_HOME";
            this.btnSetMavnHome.UseVisualStyleBackColor = true;
            this.btnSetMavnHome.Click += new System.EventHandler(this.btnSetMavnHome_Click);
            // 
            // cboMVNHomes
            // 
            this.cboMVNHomes.FormattingEnabled = true;
            this.cboMVNHomes.Location = new System.Drawing.Point(30, 228);
            this.cboMVNHomes.Name = "cboMVNHomes";
            this.cboMVNHomes.Size = new System.Drawing.Size(567, 23);
            this.cboMVNHomes.TabIndex = 9;
            // 
            // btnSearchMvnDirecotry
            // 
            this.btnSearchMvnDirecotry.Location = new System.Drawing.Point(678, 170);
            this.btnSearchMvnDirecotry.Name = "btnSearchMvnDirecotry";
            this.btnSearchMvnDirecotry.Size = new System.Drawing.Size(87, 30);
            this.btnSearchMvnDirecotry.TabIndex = 8;
            this.btnSearchMvnDirecotry.Text = "Search";
            this.btnSearchMvnDirecotry.UseVisualStyleBackColor = true;
            this.btnSearchMvnDirecotry.Click += new System.EventHandler(this.btnSearchMvnDirecotry_Click);
            // 
            // txtMavenDirectory
            // 
            this.txtMavenDirectory.Location = new System.Drawing.Point(30, 173);
            this.txtMavenDirectory.Name = "txtMavenDirectory";
            this.txtMavenDirectory.Size = new System.Drawing.Size(586, 25);
            this.txtMavenDirectory.TabIndex = 7;
            this.txtMavenDirectory.Text = "C:\\Users\\Administrator\\.jdks";
            // 
            // lblMavenVersion
            // 
            this.lblMavenVersion.AutoSize = true;
            this.lblMavenVersion.ForeColor = System.Drawing.Color.Red;
            this.lblMavenVersion.Location = new System.Drawing.Point(127, 78);
            this.lblMavenVersion.Name = "lblMavenVersion";
            this.lblMavenVersion.Size = new System.Drawing.Size(63, 15);
            this.lblMavenVersion.TabIndex = 4;
            this.lblMavenVersion.Text = "unknown";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(58, 78);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(63, 15);
            this.label5.TabIndex = 5;
            this.label5.Text = "Version";
            // 
            // btnUpdateMVNHome
            // 
            this.btnUpdateMVNHome.Location = new System.Drawing.Point(690, 24);
            this.btnUpdateMVNHome.Name = "btnUpdateMVNHome";
            this.btnUpdateMVNHome.Size = new System.Drawing.Size(75, 30);
            this.btnUpdateMVNHome.TabIndex = 2;
            this.btnUpdateMVNHome.Text = "Update";
            this.btnUpdateMVNHome.UseVisualStyleBackColor = true;
            this.btnUpdateMVNHome.Click += new System.EventHandler(this.btnUpdateMVNHome_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(27, 32);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(87, 15);
            this.label3.TabIndex = 1;
            this.label3.Text = "MAVEN_HOME";
            // 
            // txtMAVEN_HOME
            // 
            this.txtMAVEN_HOME.Location = new System.Drawing.Point(130, 24);
            this.txtMAVEN_HOME.Name = "txtMAVEN_HOME";
            this.txtMAVEN_HOME.Size = new System.Drawing.Size(542, 25);
            this.txtMAVEN_HOME.TabIndex = 0;
            this.txtMAVEN_HOME.TextChanged += new System.EventHandler(this.txtMAVEN_HOME_TextChanged);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(786, 28);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            this.menuToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setRunJarOnSystemContextToolStripMenuItem});
            this.menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            this.menuToolStripMenuItem.Size = new System.Drawing.Size(65, 24);
            this.menuToolStripMenuItem.Text = "Menu";
            // 
            // setRunJarOnSystemContextToolStripMenuItem
            // 
            this.setRunJarOnSystemContextToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.setToolStripMenuItem,
            this.cancelToolStripMenuItem});
            this.setRunJarOnSystemContextToolStripMenuItem.Name = "setRunJarOnSystemContextToolStripMenuItem";
            this.setRunJarOnSystemContextToolStripMenuItem.Size = new System.Drawing.Size(272, 26);
            this.setRunJarOnSystemContextToolStripMenuItem.Text = "RunJarOnSystemContext";
            // 
            // setToolStripMenuItem
            // 
            this.setToolStripMenuItem.Name = "setToolStripMenuItem";
            this.setToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.setToolStripMenuItem.Text = "Set";
            this.setToolStripMenuItem.Click += new System.EventHandler(this.setToolStripMenuItem_Click);
            // 
            // cancelToolStripMenuItem
            // 
            this.cancelToolStripMenuItem.Name = "cancelToolStripMenuItem";
            this.cancelToolStripMenuItem.Size = new System.Drawing.Size(224, 26);
            this.cancelToolStripMenuItem.Text = "Cancel";
            this.cancelToolStripMenuItem.Click += new System.EventHandler(this.cancelToolStripMenuItem_Click);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(786, 417);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "  JavaTool  ##  ";
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtJavaHome;
        private System.Windows.Forms.Button btnSetJavaHome;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtJDKDirectory;
        private System.Windows.Forms.Button btnJDKDirectorySearch;
        private System.Windows.Forms.ComboBox cboJavaHomes;
        private System.Windows.Forms.Button btnSetJavaHomeIn;
        private System.Windows.Forms.Button btnSelectDirecotry;
        private System.Windows.Forms.TextBox txtMAVEN_HOME;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btnUpdateMVNHome;
        private System.Windows.Forms.Label lblMavenVersion;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblJavaVersion;
        private System.Windows.Forms.Button btnSelectMVNDirecotry;
        private System.Windows.Forms.Button btnSetMavnHome;
        private System.Windows.Forms.ComboBox cboMVNHomes;
        private System.Windows.Forms.Button btnSearchMvnDirecotry;
        private System.Windows.Forms.TextBox txtMavenDirectory;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem setRunJarOnSystemContextToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem setToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cancelToolStripMenuItem;
    }
}

