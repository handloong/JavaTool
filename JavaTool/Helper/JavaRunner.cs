using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JavaTool.Helper
{
    internal class JavaRunner
    {
        /// <summary>
        /// 使用 java -jar 命令运行指定的 JAR 文件。
        /// </summary>
        /// <param name="jarPath">JAR 文件的路径</param>
        /// <returns>进程是否成功启动（不保证 JAR 文件内部执行成功）</returns>
        /// <exception cref="ArgumentException">当 jarPath 为空或文件不存在时抛出</exception>
        /// <exception cref="InvalidOperationException">当 java 命令不可用时抛出</exception>
        public static bool RunJar(string jarPath)
        {
            // 参数验证
            if (string.IsNullOrWhiteSpace(jarPath))
                throw new ArgumentException("JAR 文件路径不能为空", nameof(jarPath));

            if (!File.Exists(jarPath))
                throw new ArgumentException($"指定的 JAR 文件不存在: {jarPath}", nameof(jarPath));

            try
            {
                // 创建进程启动信息
                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = "java",                    // 要启动的程序 (java 命令)
                    Arguments = $"-jar \"{jarPath}\"",   // 传递给 java 命令的参数
                    UseShellExecute = false,             // 必须为 false 才能重定向输入输出
                    RedirectStandardOutput = true,       // 重定向标准输出，以便在 C# 中读取
                    RedirectStandardError = true,        // 重定向错误输出，以便在 C# 中读取
                    CreateNoWindow = false,              // 可设为 true 以不创建可见窗口 (适用于后台服务)
                                                         // 如果需要与 JAR 交互，可以设置 RedirectStandardInput = true
                };

                // 启动进程
                using (Process process = Process.Start(startInfo))
                {
                    if (process == null)
                    {
                        Console.WriteLine("无法启动 Java 进程。请确保 Java 已安装且 'java' 命令在系统 PATH 中。");
                        return false;
                    }

                    // 可选：读取 JAR 程序的输出和错误流
                    // 这里使用 BeginOutputReadLine 和 BeginErrorReadLine 来异步读取，避免进程阻塞
                    process.OutputDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            Console.WriteLine($"JAR 输出: {e.Data}");
                            // 在这里处理标准输出，例如写入日志文件或更新 UI
                        }
                    };
                    process.ErrorDataReceived += (sender, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                        {
                            Console.WriteLine($"JAR 错误: {e.Data}");
                            // 在这里处理错误输出
                        }
                    };

                    // 开始异步读取
                    process.BeginOutputReadLine();
                    process.BeginErrorReadLine();

                    // 等待 JAR 程序执行完成
                    process.WaitForExit();

                    // 检查退出代码
                    int exitCode = process.ExitCode;
                    if (exitCode == 0)
                    {
                        Console.WriteLine($"JAR 文件 '{jarPath}' 执行成功。");
                        return true;
                    }
                    else
                    {
                        Console.WriteLine($"JAR 文件 '{jarPath}' 执行失败，退出代码: {exitCode}");
                        return false;
                    }
                }
            }
            catch (Exception ex) when (ex is FileNotFoundException || ex is InvalidOperationException)
            {
                // FileNotFoundException: 找不到 'java' 可执行文件
                // InvalidOperationException: 可能是权限问题或其他进程启动问题
                Console.WriteLine($"启动 JAR 文件时发生错误: {ex.Message}");
                if (ex is FileNotFoundException)
                {
                    Console.WriteLine("请确保 Java Development Kit (JDK) 或 Java Runtime Environment (JRE) 已正确安装，并且 'java' 命令已添加到系统的 PATH 环境变量中。");
                }
                return false;
            }
            catch (Exception ex)
            {
                // 捕获其他可能的异常
                Console.WriteLine($"发生未预期的错误: {ex.Message}");
                return false;
            }
        }
    }
}