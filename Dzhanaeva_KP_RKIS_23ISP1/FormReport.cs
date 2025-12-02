using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;
using System.IO;
using Dzhanaeva_KP_RKIS_23ISP1.Controller;

namespace Dzhanaeva_KP_RKIS_23ISP1
{
    public partial class FormReport : Form
    {
        Report controller;
        public FormReport()
        {
            InitializeComponent();
            controller = new Report(AppSetting.ConnStr);

            dgvPartner.DataSource = controller.Partner();
            dgvWithoutContract.DataSource = controller.WithoutContract();
            dgvResponsible.DataSource = controller.ResponsibleTeachers();
            dgvFailed.DataSource = controller.FailedPractices();
            dgvPerformance.DataSource = controller.GroupPerformance();

            // Диаграмма для партнёров
            DataTable dtPartner = controller.Partner();
            chartPartner.Series.Clear();
            chartPartner.Titles.Add("Распределение студентов по организациям");
            chartPartner.Series.Add("Организация");
            chartPartner.Series["Организация"].XValueMember = "Организация";
            chartPartner.Series["Организация"].YValueMembers = "Количество_студентов";
            chartPartner.Series["Организация"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            chartPartner.Series["Организация"].IsValueShownAsLabel = true;
            chartPartner.DataSource = dtPartner;
            chartPartner.DataBind();

            // Диаграмма для ответственных
            DataTable dtResponsible = controller.ResponsibleTeachers();
            chartResponsible.Series.Clear();
            chartResponsible.Titles.Add("Ответственные за прохождения производственной практики");
            chartResponsible.Series.Add("Преподаватель");
            chartResponsible.Series["Преподаватель"].XValueMember = "Фамилия";
            chartResponsible.Series["Преподаватель"].YValueMembers = "Количество_практик";
            chartResponsible.Series["Преподаватель"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            chartResponsible.Series["Преподаватель"].IsValueShownAsLabel = true;
            chartResponsible.DataSource = dtResponsible;
            chartResponsible.DataBind();

            // Диаграмма для успеваемости группы
            chart1.Series.Clear();
            chart1.Series.Add("Успеваемость");
            chart1.Series["Успеваемость"].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;
            chart1.Series["Успеваемость"].IsValueShownAsLabel = true;

            // Очистка точек в серии
            chart1.Series["Успеваемость"].Points.Clear();

            // Заполнение точек вручную с объединённым X-значением
            foreach (DataGridViewRow row in dgvPerformance.Rows)
            {
                if (row.IsNewRow) continue; // пропускаем пустую строку

                string group = row.Cells["Группа"].Value?.ToString() ?? "";
                string practice = row.Cells["Практика"].Value?.ToString() ?? "";
                string xVal = group + " - " + practice;

                double yVal = 0;
                double.TryParse(row.Cells["Средняя_успеваемость"].Value?.ToString(), out yVal);

                chart1.Series["Успеваемость"].Points.AddXY(xVal, yVal);
            }
        }
    }
}
