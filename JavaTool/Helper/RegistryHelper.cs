using Microsoft.Win32;
using System.Collections.Generic;
using System.Linq;

namespace JavaTool.Helper
{

    public class RegistryHelperV2
    {
        private static RegistryKey RegistryUserSoftwareClassesAllShell
        {
            get
            {
                return Registry.CurrentUser
                    .OpenSubKey("Software", true)
                    .OpenSubKey("Classes", true)
                    .OpenSubKey("*", true)
                    .OpenSubKey("shell", true);
            }
        }

        /// <summary>
        /// 创建带子菜单的右键菜单（当前用户）
        /// </summary>
        /// <param name="mainMenuName">主菜单注册表键名（如 "MyApp"）</param>
        /// <param name="mainMenuDisplayName">主菜单显示名称（如 "我的工具"）</param>
        /// <param name="subMenus">子菜单列表：键=显示名，值=程序路径</param>
        public static void CreateContextMenuWithSubMenus(string mainMenuName, string mainMenuDisplayName, Dictionary<string, string> subMenus)
        {
            using (var mainKey = RegistryUserSoftwareClassesAllShell.CreateSubKey(mainMenuName))
            {
                // ✅ 只设置 MUIVerb，不要设置默认值！
                mainKey.SetValue("MUIVerb", mainMenuDisplayName);

                // ✅ 确保没有 command 键（否则不会显示子菜单）
                // （CreateSubKey 不会自动创建 command，所以安全）

                using (var shellKey = mainKey.CreateSubKey("shell"))
                {
                    int index = 0;
                    foreach (var subMenu in subMenus)
                    {
                        string displayName = subMenu.Key;
                        string programPath = subMenu.Value;

                        // ✅ 子菜单注册表键名：用无空格、唯一标识（避免特殊字符）
                        string subKeyName = $"SubItem_{index++}";

                        using (var subKey = shellKey.CreateSubKey(subKeyName))
                        {
                            // 设置子菜单显示名称（用默认值）
                            subKey.SetValue(displayName, displayName);

                            using (var commandKey = subKey.CreateSubKey("command"))
                            {
                                commandKey.SetValue("", $"\"{programPath}\" \"%1\"");
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 删除整个主菜单（包括所有子菜单）
        /// </summary>
        public static void DeleteContextMenu(string mainMenuName)
        {
            if (RegistryUserSoftwareClassesAllShell.GetSubKeyNames().Contains(mainMenuName))
            {
                RegistryUserSoftwareClassesAllShell.DeleteSubKeyTree(mainMenuName);
            }
        }
    }


    ///https://www.cnblogs.com/hxsfx/p/16795662.html

    /// <summary>
    /// 注册表帮助类
    /// 版本：v1
    /// 日期：2022年10月15日
    /// 作者：hxsfx
    /// </summary>
    public class RegistryHelper
    {
        /// <summary>
        /// 计算机\HKEY_CURRENT_USER\Software\Classes\*\shell
        /// </summary>
        private static RegistryKey RegistryUserSoftwareClassesAllShell
        {
            get
            {
                return Registry.CurrentUser
                    .OpenSubKey("Software", true)
                    .OpenSubKey("Classes", true)
                    .OpenSubKey("*", true)
                    .OpenSubKey("shell", true);
            }
        }

        /// <summary>
        /// 生成右键菜单按钮（当前用户），支持二级菜单和图标
        /// </summary>
        /// <param name="keyName">右键菜单名，支持 "一级名\\二级名"</param>
        /// <param name="programPath">点击按钮后打开的程序路径</param>
        /// <param name="iconPath">菜单图标路径，可为空</param>
        public static void CreateUserContextMenu(string keyName, string programPath, string iconPath = null)
        {
            // 支持二级菜单
            var shellKey = RegistryUserSoftwareClassesAllShell;
            var contextMenuRegistryKey = shellKey.CreateSubKey(keyName);

            // 设置菜单文本
            contextMenuRegistryKey.SetValue("", keyName.Split('\\').Last());

            // 设置图标
            if (!string.IsNullOrEmpty(iconPath))
            {
                contextMenuRegistryKey.SetValue("Icon", iconPath);
            }

            // 创建命令
            var command = contextMenuRegistryKey.CreateSubKey("command");
            command.SetValue("", $"\"{programPath}\" \"%1\"");
        }

        /// <summary>
        /// 删除右键菜单按钮（当前用户），支持二级菜单
        /// </summary>
        /// <param name="keyName">右键菜单名，支持 "一级名\\二级名"</param>
        public static void DeleteUserContextMenu(string keyName)
        {
            var shellKey = RegistryUserSoftwareClassesAllShell;
            if (shellKey.GetSubKeyNames().Contains(keyName.Split('\\')[0]))
            {
                shellKey.DeleteSubKeyTree(keyName);
            }
        }
    }


    

}
