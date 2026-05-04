using System;
using System.ComponentModel;
using System.Drawing;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WAV_音效檔播放器
{
    public partial class Form1 : Form
    {
        private SoundPlayer player;

        [DllImport("kernel32.dll")]
        private static extern bool Beep(int dwFreq, int dwDuration);

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Wave Files|*.wav|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtWavPath.Text = ofd.FileName;
                    try
                    {
                        player?.Stop();
                        player = new SoundPlayer(ofd.FileName);
                        player.LoadAsync();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("載入 WAV 檔案失敗：" + ex.Message, "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (player == null)
            {
                if (string.IsNullOrWhiteSpace(txtWavPath.Text))
                {
                    MessageBox.Show("請先載入 WAV 檔案。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                player = new SoundPlayer(txtWavPath.Text);
            }
            try { player.Play(); }
            catch (Exception ex) { MessageBox.Show("播放失敗：" + ex.Message); }
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            try { player?.Stop(); }
            catch (Exception ex) { MessageBox.Show("停止失敗：" + ex.Message); }
        }

        private void btnLoop_Click(object sender, EventArgs e)
        {
            if (player == null)
            {
                if (string.IsNullOrWhiteSpace(txtWavPath.Text))
                {
                    MessageBox.Show("請先載入 WAV 檔案。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                player = new SoundPlayer(txtWavPath.Text);
            }
            try { player.PlayLooping(); }
            catch (Exception ex) { MessageBox.Show("循環播放失敗：" + ex.Message); }
        }

        private void btnBeepCustom_Click(object sender, EventArgs e)
        {
            int freq = (int)numFreq.Value;
            int dur = (int)numDur.Value;
            try { Beep(freq, dur); }
            catch (Exception ex) { MessageBox.Show("Beep 失敗：" + ex.Message); }
        }

        // Simple piano buttons
        private void btnNote_Click(object sender, EventArgs e)
        {
            if (sender is Button b && b.Tag is string tag)
            {
                if (int.TryParse(tag, out int freq))
                {
                    Beep(freq, 250);
                }
            }
        }
    }
}
