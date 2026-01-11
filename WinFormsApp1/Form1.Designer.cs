namespace WinFormsApp1
{
   public partial class Form1 : Form 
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
            singleline = new TextBox();
            button1 = new Button();
            pictureBoxCanvas = new PictureBox();
            rtbProgram = new RichTextBox();
            debug = new TextBox();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            loadToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCanvas).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // singleline
            // 
            singleline.Location = new Point(10, 358);
            singleline.Margin = new Padding(3, 2, 3, 2);
            singleline.Name = "singleline";
            singleline.Size = new Size(468, 23);
            singleline.TabIndex = 1;
            singleline.KeyDown += singleline_KeyDown;
            // 
            // button1
            // 
            button1.Location = new Point(10, 383);
            button1.Margin = new Padding(3, 2, 3, 2);
            button1.Name = "button1";
            button1.Size = new Size(82, 22);
            button1.TabIndex = 2;
            button1.Text = "Run";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // pictureBoxCanvas
            // 
            pictureBoxCanvas.BackColor = SystemColors.ControlDark;
            pictureBoxCanvas.Location = new Point(492, 23);
            pictureBoxCanvas.Margin = new Padding(3, 2, 3, 2);
            pictureBoxCanvas.Name = "pictureBoxCanvas";
            pictureBoxCanvas.Size = new Size(579, 326);
            pictureBoxCanvas.TabIndex = 3;
            pictureBoxCanvas.TabStop = false;
            // 
            // rtbProgram
            // 
            rtbProgram.Location = new Point(10, 23);
            rtbProgram.Margin = new Padding(3, 2, 3, 2);
            rtbProgram.Name = "rtbProgram";
            rtbProgram.Size = new Size(468, 326);
            rtbProgram.TabIndex = 4;
            rtbProgram.Text = "";
            // 
            // debug
            // 
            debug.Location = new Point(492, 358);
            debug.Margin = new Padding(3, 2, 3, 2);
            debug.Multiline = true;
            debug.Name = "debug";
            debug.Size = new Size(582, 66);
            debug.TabIndex = 5;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(1088, 24);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { loadToolStripMenuItem, saveToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(35, 20);
            fileToolStripMenuItem.Text = "file";
            // 
            // loadToolStripMenuItem
            // 
            loadToolStripMenuItem.Name = "loadToolStripMenuItem";
            loadToolStripMenuItem.Size = new Size(97, 22);
            loadToolStripMenuItem.Text = "load";
            // 
            // saveToolStripMenuItem
            // 
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.Size = new Size(97, 22);
            saveToolStripMenuItem.Text = "save";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1088, 432);
            Controls.Add(debug);
            Controls.Add(rtbProgram);
            Controls.Add(pictureBoxCanvas);
            Controls.Add(button1);
            Controls.Add(singleline);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBoxCanvas).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private TextBox singleline;
        private PictureBox pictureBoxCanvas;
        private RichTextBox rtbProgram;
        private TextBox debug;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem loadToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;

        // Add this method to your Form1 partial class (in Form1.cs or here if needed)
        private void singleline_KeyDown(object sender, KeyEventArgs e)
        {
            // You can leave this empty or add your logic here
        }
    }
}
