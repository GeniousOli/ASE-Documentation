csharp WinFormsApp1\Form1.Designer.cs
namespace WinFormsApp1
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
            singleline = new TextBox();
            button1 = new Button();
            pictureBoxCanvas = new PictureBox();
            rtbProgram = new RichTextBox();
            ((System.ComponentModel.ISupportInitialize)pictureBoxCanvas).BeginInit();
            SuspendLayout();
            // 
            // singleline
            // 
            singleline.Location = new Point(11, 463);
            singleline.Name = "singleline";
            singleline.Size = new Size(534, 27);
            singleline.TabIndex = 1;
            singleline.KeyDown += singleline_KeyDown;
            // 
            // button1
            // 
            button1.Location = new Point(11, 496);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 2;
            button1.Text = "Run";
            button1.UseVisualStyleBackColor = true;
            // Attach click handler to run the multiline program
            button1.Click += button1_Click;
            // 
            // pictureBoxCanvas
            // 
            pictureBoxCanvas.BackColor = SystemColors.ControlDark;
            pictureBoxCanvas.Location = new Point(560, 12);
            pictureBoxCanvas.Name = "pictureBoxCanvas";
            pictureBoxCanvas.Size = new Size(662, 513);
            pictureBoxCanvas.TabIndex = 3;
            pictureBoxCanvas.TabStop = false;
            // 
            // rtbProgram
            // 
            rtbProgram.Location = new Point(11, 12);
            rtbProgram.Name = "rtbProgram";
            rtbProgram.Size = new Size(534, 434);
            rtbProgram.TabIndex = 4;
            rtbProgram.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1236, 540);
            Controls.Add(rtbProgram);
            Controls.Add(pictureBoxCanvas);
            Controls.Add(button1);
            Controls.Add(singleline);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBoxCanvas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Panel panel3;
        private Button button2;
        private Button button1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private Label label1;
        private TextBox singleline;
        private Label label2;
        private PictureBox pictureBoxCanvas;
        private RichTextBox rtbProgram;
    }
}