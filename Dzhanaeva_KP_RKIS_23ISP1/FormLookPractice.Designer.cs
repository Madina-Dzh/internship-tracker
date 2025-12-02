
namespace Dzhanaeva_KP_RKIS_23ISP1
{
    partial class FormLookPractice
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
            this.dgvPractice = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPractice)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPractice
            // 
            this.dgvPractice.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvPractice.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPractice.Location = new System.Drawing.Point(12, 12);
            this.dgvPractice.Name = "dgvPractice";
            this.dgvPractice.ReadOnly = true;
            this.dgvPractice.RowHeadersWidth = 51;
            this.dgvPractice.RowTemplate.Height = 24;
            this.dgvPractice.Size = new System.Drawing.Size(1240, 426);
            this.dgvPractice.TabIndex = 0;
            // 
            // FormLookPractice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1270, 450);
            this.Controls.Add(this.dgvPractice);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormLookPractice";
            this.Text = "Просмотр практик";
            this.Load += new System.EventHandler(this.FormLookPractice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPractice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPractice;
    }
}