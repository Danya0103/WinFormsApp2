namespace WinFormsApp2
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
            picPoster = new PictureBox();
            txtSearch = new TextBox();
            btnSearch = new Button();
            lbName = new Label();
            lbYear = new Label();
            lbGenre = new Label();
            lbDirector = new Label();
            txtPlot = new TextBox();
            lbRating = new Label();
            panel1 = new Panel();
            ((System.ComponentModel.ISupportInitialize)picPoster).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // picPoster
            // 
            picPoster.Location = new Point(12, 63);
            picPoster.Name = "picPoster";
            picPoster.Size = new Size(171, 227);
            picPoster.SizeMode = PictureBoxSizeMode.Zoom;
            picPoster.TabIndex = 0;
            picPoster.TabStop = false;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(12, 14);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(658, 27);
            txtSearch.TabIndex = 1;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(694, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(94, 29);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Пошук";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(3, 10);
            lbName.Name = "lbName";
            lbName.Size = new Size(54, 20);
            lbName.TabIndex = 3;
            lbName.Text = "Назва:";
            // 
            // lbYear
            // 
            lbYear.AutoSize = true;
            lbYear.Location = new Point(3, 65);
            lbYear.Name = "lbYear";
            lbYear.Size = new Size(83, 20);
            lbYear.TabIndex = 4;
            lbYear.Text = "Рік виходу:";
            // 
            // lbGenre
            // 
            lbGenre.AutoSize = true;
            lbGenre.Location = new Point(3, 116);
            lbGenre.Name = "lbGenre";
            lbGenre.Size = new Size(51, 20);
            lbGenre.TabIndex = 5;
            lbGenre.Text = "Жанр:";
            // 
            // lbDirector
            // 
            lbDirector.AutoSize = true;
            lbDirector.Location = new Point(3, 172);
            lbDirector.Name = "lbDirector";
            lbDirector.Size = new Size(72, 20);
            lbDirector.TabIndex = 6;
            lbDirector.Text = "Режисер:";
            // 
            // txtPlot
            // 
            txtPlot.Location = new Point(3, 272);
            txtPlot.Multiline = true;
            txtPlot.Name = "txtPlot";
            txtPlot.ReadOnly = true;
            txtPlot.Size = new Size(502, 100);
            txtPlot.TabIndex = 7;
            // 
            // lbRating
            // 
            lbRating.AutoSize = true;
            lbRating.Location = new Point(3, 228);
            lbRating.Name = "lbRating";
            lbRating.Size = new Size(67, 20);
            lbRating.TabIndex = 8;
            lbRating.Text = "Рейтинг:";
            // 
            // panel1
            // 
            panel1.Controls.Add(lbGenre);
            panel1.Controls.Add(txtPlot);
            panel1.Controls.Add(lbRating);
            panel1.Controls.Add(lbDirector);
            panel1.Controls.Add(lbName);
            panel1.Controls.Add(lbYear);
            panel1.Location = new Point(280, 63);
            panel1.Name = "panel1";
            panel1.Size = new Size(508, 375);
            panel1.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(panel1);
            Controls.Add(btnSearch);
            Controls.Add(txtSearch);
            Controls.Add(picPoster);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)picPoster).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPoster;
        private TextBox txtSearch;
        private Button btnSearch;
        private Label lbName;
        private Label lbYear;
        private Label lbGenre;
        private Label lbDirector;
        private TextBox txtPlot;
        private Label lbRating;
        private Panel panel1;
    }
}
