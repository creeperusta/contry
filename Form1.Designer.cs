namespace contry
{
    partial class country
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Gamemenu = new System.Windows.Forms.GroupBox();
            this.Answerbox = new System.Windows.Forms.GroupBox();
            this.start = new System.Windows.Forms.Button();
            this.letter = new System.Windows.Forms.Button();
            this.quest = new System.Windows.Forms.Button();
            this.lettertxt = new System.Windows.Forms.TextBox();
            this.questtxt = new System.Windows.Forms.TextBox();
            this.Answerbox.SuspendLayout();
            this.SuspendLayout();
            // 
            // Gamemenu
            // 
            this.Gamemenu.Location = new System.Drawing.Point(125, 49);
            this.Gamemenu.Name = "Gamemenu";
            this.Gamemenu.Size = new System.Drawing.Size(542, 163);
            this.Gamemenu.TabIndex = 0;
            this.Gamemenu.TabStop = false;
            this.Gamemenu.Text = "Game men";
            // 
            // Answerbox
            // 
            this.Answerbox.Controls.Add(this.questtxt);
            this.Answerbox.Controls.Add(this.lettertxt);
            this.Answerbox.Controls.Add(this.quest);
            this.Answerbox.Controls.Add(this.letter);
            this.Answerbox.Location = new System.Drawing.Point(125, 218);
            this.Answerbox.Name = "Answerbox";
            this.Answerbox.Size = new System.Drawing.Size(542, 163);
            this.Answerbox.TabIndex = 1;
            this.Answerbox.TabStop = false;
            this.Answerbox.Text = "answer menu";
            // 
            // start
            // 
            this.start.Location = new System.Drawing.Point(125, 20);
            this.start.Name = "start";
            this.start.Size = new System.Drawing.Size(542, 23);
            this.start.TabIndex = 2;
            this.start.Text = "Start";
            this.start.UseVisualStyleBackColor = true;
            this.start.Click += new System.EventHandler(this.start_Click);
            // 
            // letter
            // 
            this.letter.Location = new System.Drawing.Point(127, 49);
            this.letter.Name = "letter";
            this.letter.Size = new System.Drawing.Size(75, 23);
            this.letter.TabIndex = 0;
            this.letter.Text = "letter";
            this.letter.UseVisualStyleBackColor = true;
            this.letter.Click += new System.EventHandler(this.letter_Click);
            // 
            // quest
            // 
            this.quest.Location = new System.Drawing.Point(407, 52);
            this.quest.Name = "quest";
            this.quest.Size = new System.Drawing.Size(86, 23);
            this.quest.TabIndex = 1;
            this.quest.Text = "quest";
            this.quest.UseVisualStyleBackColor = true;
            // 
            // lettertxt
            // 
            this.lettertxt.Location = new System.Drawing.Point(21, 52);
            this.lettertxt.Name = "lettertxt";
            this.lettertxt.Size = new System.Drawing.Size(100, 20);
            this.lettertxt.TabIndex = 2;
            // 
            // questtxt
            // 
            this.questtxt.Location = new System.Drawing.Point(239, 52);
            this.questtxt.Name = "questtxt";
            this.questtxt.Size = new System.Drawing.Size(162, 20);
            this.questtxt.TabIndex = 3;
            // 
            // country
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Chocolate;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.start);
            this.Controls.Add(this.Answerbox);
            this.Controls.Add(this.Gamemenu);
            this.Name = "country";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.country_Load);
            this.Answerbox.ResumeLayout(false);
            this.Answerbox.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Gamemenu;
        private System.Windows.Forms.GroupBox Answerbox;
        private System.Windows.Forms.Button quest;
        private System.Windows.Forms.Button letter;
        private System.Windows.Forms.Button start;
        private System.Windows.Forms.TextBox questtxt;
        private System.Windows.Forms.TextBox lettertxt;
    }
}

