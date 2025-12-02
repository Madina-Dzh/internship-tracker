
namespace Dzhanaeva_KP_RKIS_23ISP1
{
    partial class FormReport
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.chartPartner = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvPartner = new System.Windows.Forms.DataGridView();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.dgvWithoutContract = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.chartResponsible = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvResponsible = new System.Windows.Forms.DataGridView();
            this.tabPage4 = new System.Windows.Forms.TabPage();
            this.dgvFailed = new System.Windows.Forms.DataGridView();
            this.tabPage5 = new System.Windows.Forms.TabPage();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvPerformance = new System.Windows.Forms.DataGridView();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPartner)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartner)).BeginInit();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWithoutContract)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartResponsible)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResponsible)).BeginInit();
            this.tabPage4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFailed)).BeginInit();
            this.tabPage5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPerformance)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage4);
            this.tabControl1.Controls.Add(this.tabPage5);
            this.tabControl1.Location = new System.Drawing.Point(12, 12);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1225, 444);
            this.tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.chartPartner);
            this.tabPage1.Controls.Add(this.dgvPartner);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1217, 415);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Организации-партнёры";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // chartPartner
            // 
            chartArea1.Name = "ChartArea1";
            this.chartPartner.ChartAreas.Add(chartArea1);
            this.chartPartner.Dock = System.Windows.Forms.DockStyle.Right;
            legend1.Name = "Legend1";
            this.chartPartner.Legends.Add(legend1);
            this.chartPartner.Location = new System.Drawing.Point(617, 3);
            this.chartPartner.Name = "chartPartner";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartPartner.Series.Add(series1);
            this.chartPartner.Size = new System.Drawing.Size(597, 409);
            this.chartPartner.TabIndex = 2;
            this.chartPartner.Text = "chartPartner";
            // 
            // dgvPartner
            // 
            this.dgvPartner.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvPartner.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPartner.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvPartner.Location = new System.Drawing.Point(3, 3);
            this.dgvPartner.Name = "dgvPartner";
            this.dgvPartner.RowHeadersWidth = 51;
            this.dgvPartner.RowTemplate.Height = 24;
            this.dgvPartner.Size = new System.Drawing.Size(608, 409);
            this.dgvPartner.TabIndex = 0;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.dgvWithoutContract);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1217, 415);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Организации без договоров";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // dgvWithoutContract
            // 
            this.dgvWithoutContract.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvWithoutContract.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvWithoutContract.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvWithoutContract.Location = new System.Drawing.Point(3, 3);
            this.dgvWithoutContract.Name = "dgvWithoutContract";
            this.dgvWithoutContract.RowHeadersWidth = 51;
            this.dgvWithoutContract.RowTemplate.Height = 24;
            this.dgvWithoutContract.Size = new System.Drawing.Size(1208, 409);
            this.dgvWithoutContract.TabIndex = 1;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.chartResponsible);
            this.tabPage3.Controls.Add(this.dgvResponsible);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1217, 415);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Ответственные от факультета";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // chartResponsible
            // 
            chartArea2.Name = "ChartArea1";
            this.chartResponsible.ChartAreas.Add(chartArea2);
            this.chartResponsible.Dock = System.Windows.Forms.DockStyle.Right;
            legend2.Name = "Legend1";
            this.chartResponsible.Legends.Add(legend2);
            this.chartResponsible.Location = new System.Drawing.Point(614, 0);
            this.chartResponsible.Name = "chartResponsible";
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartResponsible.Series.Add(series2);
            this.chartResponsible.Size = new System.Drawing.Size(603, 415);
            this.chartResponsible.TabIndex = 2;
            this.chartResponsible.Text = "chart2";
            // 
            // dgvResponsible
            // 
            this.dgvResponsible.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvResponsible.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            this.dgvResponsible.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResponsible.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvResponsible.Location = new System.Drawing.Point(0, 0);
            this.dgvResponsible.Name = "dgvResponsible";
            this.dgvResponsible.RowHeadersWidth = 51;
            this.dgvResponsible.RowTemplate.Height = 24;
            this.dgvResponsible.Size = new System.Drawing.Size(608, 415);
            this.dgvResponsible.TabIndex = 1;
            // 
            // tabPage4
            // 
            this.tabPage4.Controls.Add(this.dgvFailed);
            this.tabPage4.Location = new System.Drawing.Point(4, 25);
            this.tabPage4.Name = "tabPage4";
            this.tabPage4.Size = new System.Drawing.Size(1217, 415);
            this.tabPage4.TabIndex = 3;
            this.tabPage4.Text = "Проваленные практики";
            this.tabPage4.UseVisualStyleBackColor = true;
            // 
            // dgvFailed
            // 
            this.dgvFailed.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvFailed.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFailed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvFailed.Location = new System.Drawing.Point(0, 0);
            this.dgvFailed.Name = "dgvFailed";
            this.dgvFailed.RowHeadersWidth = 51;
            this.dgvFailed.RowTemplate.Height = 24;
            this.dgvFailed.Size = new System.Drawing.Size(1217, 415);
            this.dgvFailed.TabIndex = 1;
            // 
            // tabPage5
            // 
            this.tabPage5.Controls.Add(this.chart1);
            this.tabPage5.Controls.Add(this.dgvPerformance);
            this.tabPage5.Location = new System.Drawing.Point(4, 25);
            this.tabPage5.Name = "tabPage5";
            this.tabPage5.Size = new System.Drawing.Size(1217, 415);
            this.tabPage5.TabIndex = 4;
            this.tabPage5.Text = "Успеваемость группы";
            this.tabPage5.UseVisualStyleBackColor = true;
            // 
            // chart1
            // 
            chartArea3.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea3);
            this.chart1.Dock = System.Windows.Forms.DockStyle.Right;
            legend3.Name = "Legend1";
            this.chart1.Legends.Add(legend3);
            this.chart1.Location = new System.Drawing.Point(500, 0);
            this.chart1.Name = "chart1";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chart1.Series.Add(series3);
            this.chart1.Size = new System.Drawing.Size(717, 415);
            this.chart1.TabIndex = 3;
            this.chart1.Text = "chart2";
            // 
            // dgvPerformance
            // 
            this.dgvPerformance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.dgvPerformance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPerformance.Dock = System.Windows.Forms.DockStyle.Left;
            this.dgvPerformance.Location = new System.Drawing.Point(0, 0);
            this.dgvPerformance.Name = "dgvPerformance";
            this.dgvPerformance.RowHeadersWidth = 51;
            this.dgvPerformance.RowTemplate.Height = 24;
            this.dgvPerformance.Size = new System.Drawing.Size(494, 415);
            this.dgvPerformance.TabIndex = 1;
            // 
            // FormReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1249, 468);
            this.Controls.Add(this.tabControl1);
            this.Name = "FormReport";
            this.Text = "Отчёты";
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartPartner)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPartner)).EndInit();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWithoutContract)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartResponsible)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResponsible)).EndInit();
            this.tabPage4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvFailed)).EndInit();
            this.tabPage5.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPerformance)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.DataGridView dgvPartner;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TabPage tabPage4;
        private System.Windows.Forms.TabPage tabPage5;
        private System.Windows.Forms.DataGridView dgvWithoutContract;
        private System.Windows.Forms.DataGridView dgvResponsible;
        private System.Windows.Forms.DataGridView dgvFailed;
        private System.Windows.Forms.DataGridView dgvPerformance;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPartner;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResponsible;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
    }
}