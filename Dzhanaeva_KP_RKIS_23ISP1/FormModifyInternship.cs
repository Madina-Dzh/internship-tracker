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
    public partial class FormModifyInternship : Form
    {
        Query controller;
        string idInternship;
        public FormModifyInternship(string id, string org, string rep, string assess, string status, string notes)
        {
            InitializeComponent();
            controller = new Query(AppSetting.ConnStr);
            idInternship = id;
            labelId.Text = id;

            // Имя студента в названии groupBox
            DataTable stock = controller.SelectTotal($" WHERE Номер = {id}");
            string student = stock.Rows[0]["Студент"].ToString();
            gbInternship.Text = $"Изменение ведомости для {student}";

            // Формирование списка Номеров практики
            var organization = controller.OrganizationWithContract();
            cbOrganization.DisplayMember = "title";
            cbOrganization.ValueMember = "Код";
            cbOrganization.DataSource = organization;

            if (org != "")
                cbOrganization.SelectedValue = org;
            switch (rep)
            {
                case "1": cbReport.SelectedItem = "Есть"; break;
                case "0": cbReport.SelectedItem = "Нет"; break;
                default: cbReport.SelectedItem = ""; break;
            }
            cbAssesstment.SelectedItem = assess;
            cbStatus.SelectedItem = status;
            tbNotes.Text = notes;
        }

        // подтвердить
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            string org = cbOrganization.SelectedValue.ToString();
            string assessment;
            string report;
            string status;
            string notes = tbNotes.Text;
            if (cbAssesstment.SelectedItem == null)
                assessment = "";
            else
                assessment = cbAssesstment.SelectedItem.ToString();
            if (cbReport.SelectedItem == null)
                report = "";
            else
                report = cbReport.SelectedItem.ToString();
            if (cbStatus.SelectedItem == null)
                status = "";
            else
                status = cbStatus.SelectedItem.ToString();
            if (cbStatus.SelectedItem.ToString() == "Пройден" && cbReport.SelectedItem.ToString() != "Есть")
                MessageBox.Show("Практика не может быть пройдена, если нет отчёта. Повторите попытку!");
            else if (cbStatus.SelectedItem.ToString() == "Пройден" && cbAssesstment.SelectedItem.ToString() == "")
                MessageBox.Show("Практика не может быть пройдена, если нет оценки. Повторите попытку!");
            else
            {
                controller.UpdateInternShip(idInternship, org, assessment, report, status, notes);
                MessageBox.Show("Ведомость успешно обновлена! Обновите таблицу через кнопку 'Показать все'");
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
