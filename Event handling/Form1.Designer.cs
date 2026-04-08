namespace Event_handling
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            timer1 = new System.Windows.Forms.Timer(components);
            txtLog = new RichTextBox();
            countCoint = new RichTextBox();
            happyTxt = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-7, 1);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(758, 447);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Paint += pbMain_Paint;
            pictureBox1.MouseClick += pictureBox1_MouseClick;
            // 
            // timer1
            // 
            timer1.Enabled = true;
            timer1.Interval = 30;
            timer1.Tick += timer1_Tick;
            // 
            // txtLog
            // 
            txtLog.Location = new Point(757, 5);
            txtLog.Name = "txtLog";
            txtLog.Size = new Size(201, 435);
            txtLog.TabIndex = 1;
            txtLog.Text = "";
            // 
            // countCoint
            // 
            countCoint.BackColor = Color.FromArgb(192, 192, 255);
            countCoint.Location = new Point(628, 12);
            countCoint.Name = "countCoint";
            countCoint.Size = new Size(114, 26);
            countCoint.TabIndex = 2;
            countCoint.Text = "";
            // 
            // happyTxt
            // 
            happyTxt.BackColor = Color.FromArgb(192, 192, 255);
            happyTxt.Location = new Point(48, 137);
            happyTxt.Name = "happyTxt";
            happyTxt.Size = new Size(660, 167);
            happyTxt.TabIndex = 3;
            happyTxt.Text = "ВОТ ЭТО ДА!";
            happyTxt.Visible = false;
            happyTxt.WordWrap = false;
            happyTxt.ZoomFactor = 7F;
            happyTxt.TextChanged += happyTxt_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 450);
            Controls.Add(happyTxt);
            Controls.Add(countCoint);
            Controls.Add(txtLog);
            Controls.Add(pictureBox1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private System.Windows.Forms.Timer timer1;
        private RichTextBox txtLog;
        private RichTextBox countCoint;
        private RichTextBox happyTxt;
    }
}
