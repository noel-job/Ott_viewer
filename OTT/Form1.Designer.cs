namespace OTT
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.flpRecommended = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRecommended = new System.Windows.Forms.Label();
            this.flpTrending = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTrending = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearch.Location = new System.Drawing.Point(245, 12);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(400, 29);
            this.txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.Location = new System.Drawing.Point(651, 5);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(75, 40);
            this.btnSearch.TabIndex = 0;
            this.btnSearch.Text = "🔍";
            this.btnSearch.UseVisualStyleBackColor = true;
            // 
            // flpRecommended
            // 
            this.flpRecommended.AutoScroll = true;
            this.flpRecommended.BackColor = System.Drawing.Color.Transparent;
            this.flpRecommended.Location = new System.Drawing.Point(72, 318);
            this.flpRecommended.Name = "flpRecommended";
            this.flpRecommended.Size = new System.Drawing.Size(800, 200);
            this.flpRecommended.TabIndex = 4;
            this.flpRecommended.Paint += new System.Windows.Forms.PaintEventHandler(this.flpRecommended_Paint);
            // 
            // lblRecommended
            // 
            this.lblRecommended.AutoSize = true;
            this.lblRecommended.BackColor = System.Drawing.Color.Transparent;
            this.lblRecommended.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecommended.Location = new System.Drawing.Point(380, 283);
            this.lblRecommended.Name = "lblRecommended";
            this.lblRecommended.Size = new System.Drawing.Size(187, 21);
            this.lblRecommended.TabIndex = 3;
            this.lblRecommended.Text = "RECOMMEND FOR YOU";
            this.lblRecommended.Click += new System.EventHandler(this.lblRecommended_Click);
            // 
            // flpTrending
            // 
            this.flpTrending.AutoScroll = true;
            this.flpTrending.BackColor = System.Drawing.Color.Transparent;
            this.flpTrending.Location = new System.Drawing.Point(72, 68);
            this.flpTrending.Name = "flpTrending";
            this.flpTrending.Size = new System.Drawing.Size(800, 200);
            this.flpTrending.TabIndex = 2;
            // 
            // lblTrending
            // 
            this.lblTrending.AutoSize = true;
            this.lblTrending.BackColor = System.Drawing.Color.Transparent;
            this.lblTrending.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTrending.Location = new System.Drawing.Point(422, 44);
            this.lblTrending.Name = "lblTrending";
            this.lblTrending.Size = new System.Drawing.Size(92, 21);
            this.lblTrending.TabIndex = 1;
            this.lblTrending.Text = "TRENDING";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(951, 546);
            this.Controls.Add(this.flpRecommended);
            this.Controls.Add(this.lblRecommended);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.flpTrending);
            this.Controls.Add(this.lblTrending);
            this.Controls.Add(this.txtSearch);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Label lblRecommended;
        private System.Windows.Forms.FlowLayoutPanel flpRecommended;
        private System.Windows.Forms.FlowLayoutPanel flpTrending;
        private System.Windows.Forms.Label lblTrending;
    }
}

