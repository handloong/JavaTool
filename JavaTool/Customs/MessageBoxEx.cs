using System;
using System.Drawing;
using System.Windows.Forms;

namespace EasyTest.Customs
{
    public class MessageBoxEx
    {
        public static DialogResult Info(string text)
        {
            return Info(text, "提示");
        }
        public static DialogResult Info(string text, string caption)
        {
            return Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public static DialogResult Warning(string text)
        {
            return Warning(text, "警告");
        }
        public static DialogResult Warning(string text, string caption)
        {
            return Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        public static DialogResult Error(string text)
        {
            return Error(text, "错误");
        }
        public static DialogResult Error(string text, string caption)
        {
            return Show(text, caption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
        {
            Form messageBoxForm = new Form();
            messageBoxForm.Text = caption;
            messageBoxForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            messageBoxForm.StartPosition = FormStartPosition.CenterScreen;
            messageBoxForm.MinimizeBox = false;
            messageBoxForm.MaximizeBox = false;
            messageBoxForm.ShowInTaskbar = false;
            Label messageLabel = new Label
            {
                //Font = new Font("Arial", 12f, FontStyle.Regular),
                Font = new Font("微软雅黑", 12f, FontStyle.Regular),
                Text = text,
                AutoSize = true,
                Location = new Point(10, 15)
            };
            int padding = 40;
            int buttonHeight = 80;
            messageBoxForm.Controls.Add(messageLabel);
            messageBoxForm.Size = new Size(Math.Max(300, messageLabel.Width + padding), messageLabel.Height + buttonHeight + padding);
            switch (icon)
            {
                case MessageBoxIcon.Hand:
                    messageBoxForm.Icon = SystemIcons.Error;
                    break;
                case MessageBoxIcon.Asterisk:
                    messageBoxForm.Icon = SystemIcons.Information;
                    break;
                case MessageBoxIcon.Exclamation:
                    messageBoxForm.Icon = SystemIcons.Warning;
                    break;
            }
            Button okButton = new Button() { };
            okButton.Size = new Size(okButton.Size.Width + 5, okButton.Size.Height + 5);
            Button cancelButton = new Button();
            cancelButton.Size = new Size(cancelButton.Size.Width + 5, cancelButton.Size.Height + 5);

            if (buttons == MessageBoxButtons.OK || buttons == MessageBoxButtons.OKCancel)
            {
                okButton.Text = "OK";
                okButton.Location = new Point(messageBoxForm.ClientSize.Width - 80 - padding, messageBoxForm.ClientSize.Height - 40);
                okButton.DialogResult = DialogResult.OK;
                messageBoxForm.Controls.Add(okButton);
            }
            if (buttons == MessageBoxButtons.OKCancel)
            {
                cancelButton.Text = "Cancel";
                cancelButton.Location = new Point(messageBoxForm.ClientSize.Width - 160 - padding, messageBoxForm.ClientSize.Height - 40);
                cancelButton.DialogResult = DialogResult.Cancel;
                messageBoxForm.Controls.Add(cancelButton);
            }
            messageBoxForm.AcceptButton = okButton;
            messageBoxForm.CancelButton = cancelButton;
            return messageBoxForm.ShowDialog();
        }
    }
}
