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
    public partial class FormAddInternship : Form
    {
        Query controller;
        public FormAddInternship()
        {
            InitializeComponent();
            controller = new Query(AppSetting.ConnStr);

            // Формирование списка Номеров практики
            var practice = controller.PracticeSubject();
            cbPractice.DisplayMember = "Предмет";
            cbPractice.ValueMember = "Практика";
            cbPractice.DataSource = practice;

            // Формирование списка Группы
            var group = controller.SelectGroup();
            cbGroup.DisplayMember = "Группа";
            cbGroup.ValueMember = "Группа";
            cbGroup.DataSource = group;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirm_Click_1(object sender, EventArgs e)
        {
            string practice = cbPractice.SelectedValue.ToString();
            string group = cbGroup.SelectedValue.ToString();
            controller.addInternship(practice, group);
            MessageBox.Show("Ведомость успешно добавлена! Обновите таблицу через кнопку'Показать все'");
            this.Close();
        }
    }
}
