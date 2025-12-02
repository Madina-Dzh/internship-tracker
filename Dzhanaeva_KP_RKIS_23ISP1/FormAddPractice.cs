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
    public partial class FormAddPractice : Form
    {
        Query controller;
        public FormAddPractice()
        {
            InitializeComponent();
            controller = new Query(AppSetting.ConnStr);

            // Формирование списка Предметов
            var subjects = controller.SelectSubject();
            cbSubject.DisplayMember = "code";
            cbSubject.ValueMember = "id";
            cbSubject.DataSource = subjects;

            // Формирование списка Преподавателей
            var teachers = controller.SelectTeach();
            cbTeacher.DisplayMember = "ФИО";
            cbTeacher.ValueMember = "Табельный_номер";
            cbTeacher.DataSource = teachers;
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            DateTime iDate = dtpStart.Value;
            DateTime eDate = dtpEnd.Value;
            string startDate = dtpStart.Value.ToString("yyyy-MM-dd");
            string endDate = dtpEnd.Value.ToString("yyyy-MM-dd");
            if (iDate < eDate)
            {
                string teacher = cbTeacher.SelectedValue.ToString();
                string subject = cbSubject.SelectedValue.ToString();
                controller.addPractice(teacher, subject, startDate, endDate);
                MessageBox.Show("Практика успешна добавлена!");
                this.Close();
            }
            else if (startDate == endDate)
            {
                MessageBox.Show("Дата начала и дата конца одинаковы");
                dtpStart.Value = DateTime.Now;
                dtpEnd.Value = DateTime.Now;
            }
            else
            {
                MessageBox.Show("Дата начала позднее, чем дата конца");
                dtpStart.Value = DateTime.Now;
                dtpEnd.Value = DateTime.Now;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
