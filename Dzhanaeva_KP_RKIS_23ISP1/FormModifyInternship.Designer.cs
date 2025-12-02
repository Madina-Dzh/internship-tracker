
namespace Dzhanaeva_KP_RKIS_23ISP1
{
    partial class FormModifyInternship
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
            this.gbInternship = new System.Windows.Forms.GroupBox();
            this.labelId = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.cbReport = new System.Windows.Forms.ComboBox();
            this.cbAssesstment = new System.Windows.Forms.ComboBox();
            this.tbNotes = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cbOrganization = new System.Windows.Forms.ComboBox();
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.gbInternship.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbInternship
            // 
            this.gbInternship.Controls.Add(this.labelId);
            this.gbInternship.Controls.Add(this.label6);
            this.gbInternship.Controls.Add(this.cbReport);
            this.gbInternship.Controls.Add(this.cbAssesstment);
            this.gbInternship.Controls.Add(this.tbNotes);
            this.gbInternship.Controls.Add(this.label5);
            this.gbInternship.Controls.Add(this.label1);
            this.gbInternship.Controls.Add(this.btnCancel);
            this.gbInternship.Controls.Add(this.label2);
            this.gbInternship.Controls.Add(this.btnConfirm);
            this.gbInternship.Controls.Add(this.label3);
            this.gbInternship.Controls.Add(this.label4);
            this.gbInternship.Controls.Add(this.cbOrganization);
            this.gbInternship.Controls.Add(this.cbStatus);
            this.gbInternship.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.gbInternship.Location = new System.Drawing.Point(28, 38);
            this.gbInternship.Name = "gbInternship";
            this.gbInternship.Size = new System.Drawing.Size(744, 617);
            this.gbInternship.TabIndex = 15;
            this.gbInternship.TabStop = false;
            this.gbInternship.Text = "Изменить ведомость для студента";
            // 
            // labelId
            // 
            this.labelId.AutoSize = true;
            this.labelId.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.labelId.Location = new System.Drawing.Point(653, 58);
            this.labelId.Name = "labelId";
            this.labelId.Size = new System.Drawing.Size(75, 25);
            this.labelId.TabIndex = 19;
            this.labelId.Text = "Номер";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label6.Location = new System.Drawing.Point(23, 58);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 25);
            this.label6.TabIndex = 18;
            this.label6.Text = "Номер";
            // 
            // cbReport
            // 
            this.cbReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbReport.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbReport.FormattingEnabled = true;
            this.cbReport.Items.AddRange(new object[] {
            "",
            "Есть",
            "Нет"});
            this.cbReport.Location = new System.Drawing.Point(588, 147);
            this.cbReport.Name = "cbReport";
            this.cbReport.Size = new System.Drawing.Size(140, 33);
            this.cbReport.TabIndex = 17;
            // 
            // cbAssesstment
            // 
            this.cbAssesstment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAssesstment.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbAssesstment.FormattingEnabled = true;
            this.cbAssesstment.Items.AddRange(new object[] {
            "",
            "2",
            "3",
            "4",
            "5"});
            this.cbAssesstment.Location = new System.Drawing.Point(588, 194);
            this.cbAssesstment.Name = "cbAssesstment";
            this.cbAssesstment.Size = new System.Drawing.Size(140, 33);
            this.cbAssesstment.TabIndex = 16;
            // 
            // tbNotes
            // 
            this.tbNotes.Location = new System.Drawing.Point(271, 286);
            this.tbNotes.Multiline = true;
            this.tbNotes.Name = "tbNotes";
            this.tbNotes.Size = new System.Drawing.Size(457, 176);
            this.tbNotes.TabIndex = 15;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label5.Location = new System.Drawing.Point(23, 289);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(96, 25);
            this.label5.TabIndex = 14;
            this.label5.Text = "Заметки";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(20, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Организация";
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnCancel.Location = new System.Drawing.Point(384, 487);
            this.btnCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(225, 63);
            this.btnCancel.TabIndex = 13;
            this.btnCancel.Text = "Отменить";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(20, 150);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(163, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Наличие отчёта";
            // 
            // btnConfirm
            // 
            this.btnConfirm.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnConfirm.Location = new System.Drawing.Point(122, 487);
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(225, 63);
            this.btnConfirm.TabIndex = 12;
            this.btnConfirm.Text = "Подтвердить";
            this.btnConfirm.UseVisualStyleBackColor = true;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label3.Location = new System.Drawing.Point(20, 197);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Оценка";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label4.Location = new System.Drawing.Point(20, 245);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Статус";
            // 
            // cbOrganization
            // 
            this.cbOrganization.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOrganization.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbOrganization.FormattingEnabled = true;
            this.cbOrganization.Items.AddRange(new object[] {
            ""});
            this.cbOrganization.Location = new System.Drawing.Point(464, 96);
            this.cbOrganization.Name = "cbOrganization";
            this.cbOrganization.Size = new System.Drawing.Size(264, 33);
            this.cbOrganization.TabIndex = 4;
            // 
            // cbStatus
            // 
            this.cbStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Items.AddRange(new object[] {
            "",
            "Пройден",
            "В процессе",
            "Не пройден"});
            this.cbStatus.Location = new System.Drawing.Point(464, 238);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(264, 33);
            this.cbStatus.TabIndex = 5;
            // 
            // FormModifyInternship
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 667);
            this.Controls.Add(this.gbInternship);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FormModifyInternship";
            this.Text = "Изменение ведомости";
            this.gbInternship.ResumeLayout(false);
            this.gbInternship.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbInternship;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbOrganization;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbReport;
        private System.Windows.Forms.ComboBox cbAssesstment;
        private System.Windows.Forms.TextBox tbNotes;
        private System.Windows.Forms.Label labelId;
        private System.Windows.Forms.Label label6;
    }
}