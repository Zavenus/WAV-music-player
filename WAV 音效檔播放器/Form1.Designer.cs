namespace WAV_音效檔播放器
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtWavPath;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnLoop;
        private System.Windows.Forms.NumericUpDown numFreq;
        private System.Windows.Forms.NumericUpDown numDur;
        private System.Windows.Forms.Button btnBeepCustom;
        private System.Windows.Forms.Label lblFreq;
        private System.Windows.Forms.Label lblDur;
        private System.Windows.Forms.Button btnNoteC;
        private System.Windows.Forms.Button btnNoteD;
        private System.Windows.Forms.Button btnNoteE;
        private System.Windows.Forms.Button btnNoteF;
        private System.Windows.Forms.Button btnNoteG;
        private System.Windows.Forms.Button btnNoteA;
        private System.Windows.Forms.Button btnNoteB;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.txtWavPath = new System.Windows.Forms.TextBox();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnLoop = new System.Windows.Forms.Button();
            this.numFreq = new System.Windows.Forms.NumericUpDown();
            this.numDur = new System.Windows.Forms.NumericUpDown();
            this.btnBeepCustom = new System.Windows.Forms.Button();
            this.lblFreq = new System.Windows.Forms.Label();
            this.lblDur = new System.Windows.Forms.Label();
            this.btnNoteC = new System.Windows.Forms.Button();
            this.btnNoteD = new System.Windows.Forms.Button();
            this.btnNoteE = new System.Windows.Forms.Button();
            this.btnNoteF = new System.Windows.Forms.Button();
            this.btnNoteG = new System.Windows.Forms.Button();
            this.btnNoteA = new System.Windows.Forms.Button();
            this.btnNoteB = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numFreq)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDur)).BeginInit();
            this.SuspendLayout();
            // 
            // txtWavPath
            // 
            this.txtWavPath.Location = new System.Drawing.Point(12, 12);
            this.txtWavPath.Name = "txtWavPath";
            this.txtWavPath.Size = new System.Drawing.Size(560, 23);
            this.txtWavPath.TabIndex = 0;
            // 
            // btnLoad
            // 
            this.btnLoad.Location = new System.Drawing.Point(580, 11);
            this.btnLoad.Name = "btnLoad";
            this.btnLoad.Size = new System.Drawing.Size(75, 25);
            this.btnLoad.TabIndex = 1;
            this.btnLoad.Text = "載入 WAV";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.Location = new System.Drawing.Point(12, 45);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(75, 30);
            this.btnPlay.TabIndex = 2;
            this.btnPlay.Text = "播放";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnStop
            // 
            this.btnStop.Location = new System.Drawing.Point(100, 45);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(75, 30);
            this.btnStop.TabIndex = 3;
            this.btnStop.Text = "停止";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnLoop
            // 
            this.btnLoop.Location = new System.Drawing.Point(190, 45);
            this.btnLoop.Name = "btnLoop";
            this.btnLoop.Size = new System.Drawing.Size(90, 30);
            this.btnLoop.TabIndex = 4;
            this.btnLoop.Text = "循環播放";
            this.btnLoop.UseVisualStyleBackColor = true;
            this.btnLoop.Click += new System.EventHandler(this.btnLoop_Click);
            // 
            // lblFreq
            // 
            this.lblFreq.AutoSize = true;
            this.lblFreq.Location = new System.Drawing.Point(12, 95);
            this.lblFreq.Name = "lblFreq";
            this.lblFreq.Size = new System.Drawing.Size(70, 15);
            this.lblFreq.TabIndex = 5;
            this.lblFreq.Text = "頻率 (Hz)";
            // 
            // numFreq
            // 
            this.numFreq.Location = new System.Drawing.Point(90, 92);
            this.numFreq.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            this.numFreq.Minimum = new decimal(new int[] { 37, 0, 0, 0 });
            this.numFreq.Name = "numFreq";
            this.numFreq.Size = new System.Drawing.Size(120, 23);
            this.numFreq.TabIndex = 6;
            this.numFreq.Value = new decimal(new int[] { 440, 0, 0, 0 });
            // 
            // lblDur
            // 
            this.lblDur.AutoSize = true;
            this.lblDur.Location = new System.Drawing.Point(230, 95);
            this.lblDur.Name = "lblDur";
            this.lblDur.Size = new System.Drawing.Size(82, 15);
            this.lblDur.TabIndex = 7;
            this.lblDur.Text = "持續時間 (ms)";
            // 
            // numDur
            // 
            this.numDur.Location = new System.Drawing.Point(320, 92);
            this.numDur.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            this.numDur.Minimum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numDur.Name = "numDur";
            this.numDur.Size = new System.Drawing.Size(120, 23);
            this.numDur.TabIndex = 8;
            this.numDur.Value = new decimal(new int[] { 300, 0, 0, 0 });
            // 
            // btnBeepCustom
            // 
            this.btnBeepCustom.Location = new System.Drawing.Point(460, 88);
            this.btnBeepCustom.Name = "btnBeepCustom";
            this.btnBeepCustom.Size = new System.Drawing.Size(100, 28);
            this.btnBeepCustom.TabIndex = 9;
            this.btnBeepCustom.Text = "Beep";
            this.btnBeepCustom.UseVisualStyleBackColor = true;
            this.btnBeepCustom.Click += new System.EventHandler(this.btnBeepCustom_Click);
            // 
            // Note buttons (C D E F G A B)
            // Frequencies: C4=261, D4=294, E4=329, F4=349, G4=392, A4=440, B4=493
            // 
            this.btnNoteC.Location = new System.Drawing.Point(12, 140);
            this.btnNoteC.Name = "btnNoteC";
            this.btnNoteC.Size = new System.Drawing.Size(60, 40);
            this.btnNoteC.TabIndex = 10;
            this.btnNoteC.Text = "C";
            this.btnNoteC.UseVisualStyleBackColor = true;
            this.btnNoteC.Tag = "261";
            this.btnNoteC.Click += new System.EventHandler(this.btnNote_Click);
            // 
            this.btnNoteD.Location = new System.Drawing.Point(82, 140);
            this.btnNoteD.Name = "btnNoteD";
            this.btnNoteD.Size = new System.Drawing.Size(60, 40);
            this.btnNoteD.TabIndex = 11;
            this.btnNoteD.Text = "D";
            this.btnNoteD.UseVisualStyleBackColor = true;
            this.btnNoteD.Tag = "294";
            this.btnNoteD.Click += new System.EventHandler(this.btnNote_Click);
            // 
            this.btnNoteE.Location = new System.Drawing.Point(152, 140);
            this.btnNoteE.Name = "btnNoteE";
            this.btnNoteE.Size = new System.Drawing.Size(60, 40);
            this.btnNoteE.TabIndex = 12;
            this.btnNoteE.Text = "E";
            this.btnNoteE.UseVisualStyleBackColor = true;
            this.btnNoteE.Tag = "329";
            this.btnNoteE.Click += new System.EventHandler(this.btnNote_Click);
            // 
            this.btnNoteF.Location = new System.Drawing.Point(222, 140);
            this.btnNoteF.Name = "btnNoteF";
            this.btnNoteF.Size = new System.Drawing.Size(60, 40);
            this.btnNoteF.TabIndex = 13;
            this.btnNoteF.Text = "F";
            this.btnNoteF.UseVisualStyleBackColor = true;
            this.btnNoteF.Tag = "349";
            this.btnNoteF.Click += new System.EventHandler(this.btnNote_Click);
            // 
            this.btnNoteG.Location = new System.Drawing.Point(292, 140);
            this.btnNoteG.Name = "btnNoteG";
            this.btnNoteG.Size = new System.Drawing.Size(60, 40);
            this.btnNoteG.TabIndex = 14;
            this.btnNoteG.Text = "G";
            this.btnNoteG.UseVisualStyleBackColor = true;
            this.btnNoteG.Tag = "392";
            this.btnNoteG.Click += new System.EventHandler(this.btnNote_Click);
            // 
            this.btnNoteA.Location = new System.Drawing.Point(362, 140);
            this.btnNoteA.Name = "btnNoteA";
            this.btnNoteA.Size = new System.Drawing.Size(60, 40);
            this.btnNoteA.TabIndex = 15;
            this.btnNoteA.Text = "A";
            this.btnNoteA.UseVisualStyleBackColor = true;
            this.btnNoteA.Tag = "440";
            this.btnNoteA.Click += new System.EventHandler(this.btnNote_Click);
            // 
            this.btnNoteB.Location = new System.Drawing.Point(432, 140);
            this.btnNoteB.Name = "btnNoteB";
            this.btnNoteB.Size = new System.Drawing.Size(60, 40);
            this.btnNoteB.TabIndex = 16;
            this.btnNoteB.Text = "B";
            this.btnNoteB.UseVisualStyleBackColor = true;
            this.btnNoteB.Tag = "493";
            this.btnNoteB.Click += new System.EventHandler(this.btnNote_Click);
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnNoteB);
            this.Controls.Add(this.btnNoteA);
            this.Controls.Add(this.btnNoteG);
            this.Controls.Add(this.btnNoteF);
            this.Controls.Add(this.btnNoteE);
            this.Controls.Add(this.btnNoteD);
            this.Controls.Add(this.btnNoteC);
            this.Controls.Add(this.btnBeepCustom);
            this.Controls.Add(this.numDur);
            this.Controls.Add(this.lblDur);
            this.Controls.Add(this.numFreq);
            this.Controls.Add(this.lblFreq);
            this.Controls.Add(this.btnLoop);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnLoad);
            this.Controls.Add(this.txtWavPath);
            this.Name = "Form1";
            this.Text = "WAV 音效檔播放器 範例";
            ((System.ComponentModel.ISupportInitialize)(this.numFreq)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDur)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}

