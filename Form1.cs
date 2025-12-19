using System;
using System.Windows.Forms;
using LLMDesktopChatBot.Services;

namespace LLMDesktopChatBot
{
    public partial class Form1 : Form
    {
        private FakeAIService _fakeAIService;

        public Form1()
        {
            InitializeComponent();
            _fakeAIService = new FakeAIService();
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string userText = txtInput.Text.Trim();
            if (string.IsNullOrEmpty(userText))
                return;

            txtChat.AppendText("Sen: " + userText + Environment.NewLine);
            txtInput.Clear();
            lblStatus.Text = "Yazıyor...";

            string response = await _fakeAIService.SendMessageAsync(userText);

            txtChat.AppendText("Bot: " + response + Environment.NewLine);
            lblStatus.Text = "Hazır";
        }

        private void txtInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSend.PerformClick();
                e.SuppressKeyPress = true;
            }
        }
    }
}
