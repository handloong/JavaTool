using EasyTest.Customs;
using JavaTool.Helper;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace JavaTool
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            LoadJavaEnv();

            LoadMvnEvn();

            AutoSearch();
            Version version = Assembly.GetExecutingAssembly().GetName().Version;
            this.Text = $"JavaTool,version:{version.ToString()}";
        }

        public const string JAVA_HOME = "JAVA_HOME";
        public const string MAVEN_HOME = "MAVEN_HOME";


        private void LoadMvnEvn()
        {
            string mavenHome = Environment.GetEnvironmentVariable(MAVEN_HOME, EnvironmentVariableTarget.Machine);
            txtMAVEN_HOME.Text = mavenHome;
        }

        private void AutoSearch()
        {
            txtJDKDirectory.Text = AppDomain.CurrentDomain.BaseDirectory;
            txtMavenDirectory.Text = AppDomain.CurrentDomain.BaseDirectory;
        }

        private void LoadJavaEnv()
        {
            string javaHome = Environment.GetEnvironmentVariable(JAVA_HOME, EnvironmentVariableTarget.Machine);
            txtJavaHome.Text = javaHome;
        }

        private void btnSetJavaHome_Click(object sender, EventArgs e)
        {
            SetJavaHome(txtJavaHome.Text);
        }

        private void SetJavaHome(string directory)
        {
            var javaExe = Path.Combine(directory, "Bin", "Java.exe");
            if (File.Exists(javaExe))
            {
                Environment.SetEnvironmentVariable(JAVA_HOME, directory, EnvironmentVariableTarget.Machine);
                MessageBoxEx.Info($"Update OK");
                LoadJavaEnv();
            }
            else
            {
                MessageBoxEx.Error($"路径错误,未找到:{javaExe}");
            }
        }

        private void txtJavaHome_TextChanged(object sender, EventArgs e)
        {
            var javaExe = Path.Combine(txtJavaHome.Text, "Bin", "Java.exe");
            if (File.Exists(javaExe))
            {
                lblJavaVersion.Text = FileVersionInfo.GetVersionInfo(javaExe).FileVersion;
                lblJavaVersion.ForeColor = Color.Green;
            }
            else
            {
                lblJavaVersion.Text = "unknown";
                lblJavaVersion.ForeColor = Color.Red;
            }
        }


        private void btnJDKDirectorySearch_Click(object sender, EventArgs e)
        {
            var searchDir = txtJDKDirectory.Text;
            cboJavaHomes.Items.Clear();

            if (Directory.Exists(searchDir))
            {
                // 搜索所有 java.exe（包括子目录）
                var javaFiles = Directory.GetFiles(searchDir, "java.exe", SearchOption.AllDirectories);

                foreach (var javaExePath in javaFiles)
                {
                    // 获取 java.exe 所在目录（通常是 bin 目录）
                    string binDir = Path.GetDirectoryName(javaExePath);

                    // 检查目录名是否为 "bin"（不区分大小写）
                    if (string.Equals(Path.GetFileName(binDir), "bin", StringComparison.OrdinalIgnoreCase))
                    {
                        // 获取 bin 的上层目录 → JAVA_HOME
                        string javaHome = Path.GetDirectoryName(binDir);

                        // 添加到 ComboBox（避免重复）
                        if (!cboJavaHomes.Items.Contains(javaHome) && !javaHome.Contains("jre"))
                        {
                            cboJavaHomes.Items.Add(javaHome);
                        }
                    }
                }
                MessageBoxEx.Info($"搜索完成,发现:{cboJavaHomes.Items.Count}个目录");
            }
            else
            {
                MessageBoxEx.Error($"路径错误,文件夹不存在:{searchDir}");
            }
        }

        private void btnSetJavaHomeIn_Click(object sender, EventArgs e)
        {
            var javaHome = cboJavaHomes.Text;
            if (Directory.Exists(javaHome))
            {
                SetJavaHome(javaHome);
            }
        }

        private void btnSelectDirecotry_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择 JDK 根目录";
                if (Directory.Exists(txtJavaHome.Text))
                {
                    string jdkHome = Path.GetDirectoryName(txtJavaHome.Text);
                    dialog.SelectedPath = jdkHome;
                }


                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtJDKDirectory.Text = dialog.SelectedPath;
                    btnJDKDirectorySearch_Click(null, null);
                }
            }
        }

        private void btnUpdateMVNHome_Click(object sender, EventArgs e)
        {
            SetMvnHome(txtMAVEN_HOME.Text);
        }

        private void SetMvnHome(string directory)
        {
            var mvnCmd = Path.Combine(directory, "Bin", "mvn.cmd");
            if (File.Exists(mvnCmd))
            {
                Environment.SetEnvironmentVariable(MAVEN_HOME, directory, EnvironmentVariableTarget.Machine);

                MessageBoxEx.Info($"Update OK");
                LoadMvnEvn();
            }
            else
            {
                MessageBoxEx.Error($"路径错误,未找到:{mvnCmd}");
            }
        }

        private void txtMAVEN_HOME_TextChanged(object sender, EventArgs e)
        {
            var mavenHome = txtMAVEN_HOME.Text;
            var mvnCmd = Path.Combine(mavenHome, "Bin", "mvn.cmd");
            if (File.Exists(mvnCmd))
            {
                string libPath = Path.Combine(mavenHome, "lib");
                string coreJar = Directory.GetFiles(libPath, "maven-core-*.jar").FirstOrDefault();

                if (string.IsNullOrEmpty(coreJar))
                {
                    lblMavenVersion.Text = "unknown";
                    lblMavenVersion.ForeColor = Color.Red;
                }
                else
                {
                    var mvnVersion = new FileInfo(coreJar).Name.Replace("maven-core-", "").Replace(".jar", "");
                    lblMavenVersion.Text = mvnVersion;
                    lblMavenVersion.ForeColor = Color.Green;
                }
            }
            else
            {
                lblMavenVersion.Text = "unknown";
                lblMavenVersion.ForeColor = Color.Red;
            }
        }

        private void btnSelectMVNDirecotry_Click(object sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择 MVN 根目录";
                if (Directory.Exists(txtMavenDirectory.Text))
                {
                    string mvnHome = Path.GetDirectoryName(txtMAVEN_HOME.Text);
                    dialog.SelectedPath = mvnHome;
                }


                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    txtMavenDirectory.Text = dialog.SelectedPath;
                    btnSearchMvnDirecotry_Click(null, null);
                }
            }
        }


        private void btnSearchMvnDirecotry_Click(object sender, EventArgs e)
        {
            var searchDir = txtMavenDirectory.Text;
            cboMVNHomes.Items.Clear();

            if (Directory.Exists(searchDir))
            {
                // 搜索所有 java.exe（包括子目录）
                var javaFiles = Directory.GetFiles(searchDir, "mvn.cmd", SearchOption.AllDirectories);

                foreach (var javaExePath in javaFiles)
                {
                    // 获取 java.exe 所在目录（通常是 bin 目录）
                    string binDir = Path.GetDirectoryName(javaExePath);

                    // 检查目录名是否为 "bin"（不区分大小写）
                    if (string.Equals(Path.GetFileName(binDir), "bin", StringComparison.OrdinalIgnoreCase))
                    {
                        // 获取 bin 的上层目录 → JAVA_HOME
                        string mvnHome = Path.GetDirectoryName(binDir);

                        // 添加到 ComboBox（避免重复）
                        if (!cboMVNHomes.Items.Contains(mvnHome))
                        {
                            cboMVNHomes.Items.Add(mvnHome);
                        }
                    }
                }
                MessageBoxEx.Info($"搜索完成,发现:{cboMVNHomes.Items.Count}个目录");
            }
            else
            {
                MessageBoxEx.Error($"路径错误,文件夹不存在:{searchDir}");
            }
        }

        private void btnSetMavnHome_Click(object sender, EventArgs e)
        {
            var mvnHome = cboMVNHomes.Text;
            if (Directory.Exists(mvnHome))
            {
                SetMvnHome(mvnHome);
            }
        }

        private void setToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegistryHelper.CreateUserContextMenu("JavaTool_RunJar", Application.ExecutablePath, Application.ExecutablePath);
            MessageBox.Show("CreateUserContextMenu JavaTool_RunJar OK");
        }

        private void cancelToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RegistryHelper.DeleteUserContextMenu("JavaTool_RunJar");
            MessageBox.Show("DeleteUserContextMenu JavaTool_RunJar OK");
        }
    }
}
