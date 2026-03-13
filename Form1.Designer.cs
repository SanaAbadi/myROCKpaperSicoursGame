namespace myROCKpaperSicoursGame
{
    partial class Form1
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
            this.introLabel = new System.Windows.Forms.Label();
            this.sicours = new System.Windows.Forms.PictureBox();
            this.paper = new System.Windows.Forms.PictureBox();
            this.paperPanel = new System.Windows.Forms.Panel();
            this.rock = new System.Windows.Forms.PictureBox();
            this.rockPanel = new System.Windows.Forms.Panel();
            this.sicoursPanel = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.sicours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.paper)).BeginInit();
            this.paperPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rock)).BeginInit();
            this.rockPanel.SuspendLayout();
            this.sicoursPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // introLabel
            // 
            this.introLabel.AllowDrop = true;
            this.introLabel.AutoSize = true;
            this.introLabel.Font = new System.Drawing.Font("MingLiU_HKSCS-ExtB", 20.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.introLabel.Location = new System.Drawing.Point(93, 59);
            this.introLabel.Name = "introLabel";
            this.introLabel.Size = new System.Drawing.Size(597, 27);
            this.introLabel.TabIndex = 3;
            this.introLabel.Text = "Welcome to the game , Choose your play ";
            // 
            // sicours
            // 
            this.sicours.Image = global::myROCKpaperSicoursGame.Properties.Resources.sicours;
            this.sicours.Location = new System.Drawing.Point(34, -15);
            this.sicours.Name = "sicours";
            this.sicours.Size = new System.Drawing.Size(141, 280);
            this.sicours.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.sicours.TabIndex = 2;
            this.sicours.TabStop = false;
            this.sicours.Click += new System.EventHandler(this.sicours_Click);
            // 
            // paper
            // 
            this.paper.Image = global::myROCKpaperSicoursGame.Properties.Resources.paper;
            this.paper.Location = new System.Drawing.Point(3, 0);
            this.paper.Name = "paper";
            this.paper.Size = new System.Drawing.Size(190, 280);
            this.paper.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.paper.TabIndex = 1;
            this.paper.TabStop = false;
            this.paper.Click += new System.EventHandler(this.paper_click);
            // 
            // paperPanel
            // 
            this.paperPanel.Controls.Add(this.paper);
            this.paperPanel.Location = new System.Drawing.Point(68, 122);
            this.paperPanel.Name = "paperPanel";
            this.paperPanel.Size = new System.Drawing.Size(175, 288);
            this.paperPanel.TabIndex = 4;
            // 
            // rock
            // 
            this.rock.Image = global::myROCKpaperSicoursGame.Properties.Resources.rock;
            this.rock.Location = new System.Drawing.Point(3, 3);
            this.rock.Name = "rock";
            this.rock.Size = new System.Drawing.Size(166, 280);
            this.rock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.rock.TabIndex = 1;
            this.rock.TabStop = false;
            this.rock.Click += new System.EventHandler(this.rock_Click);
            // 
            // rockPanel
            // 
            this.rockPanel.Controls.Add(this.rock);
            this.rockPanel.Location = new System.Drawing.Point(296, 132);
            this.rockPanel.Name = "rockPanel";
            this.rockPanel.Size = new System.Drawing.Size(176, 260);
            this.rockPanel.TabIndex = 5;
            // 
            // sicoursPanel
            // 
            this.sicoursPanel.Controls.Add(this.sicours);
            this.sicoursPanel.Location = new System.Drawing.Point(560, 122);
            this.sicoursPanel.Name = "sicoursPanel";
            this.sicoursPanel.Size = new System.Drawing.Size(200, 270);
            this.sicoursPanel.TabIndex = 6;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.sicoursPanel);
            this.Controls.Add(this.rockPanel);
            this.Controls.Add(this.paperPanel);
            this.Controls.Add(this.introLabel);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.sicours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.paper)).EndInit();
            this.paperPanel.ResumeLayout(false);
            this.paperPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.rock)).EndInit();
            this.rockPanel.ResumeLayout(false);
            this.rockPanel.PerformLayout();
            this.sicoursPanel.ResumeLayout(false);
            this.sicoursPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox paper;
        private System.Windows.Forms.PictureBox sicours;
        private System.Windows.Forms.Label introLabel;
        private System.Windows.Forms.Panel paperPanel;
        private System.Windows.Forms.PictureBox rock;
        private System.Windows.Forms.Panel rockPanel;
        private System.Windows.Forms.Panel sicoursPanel;
    }
}

