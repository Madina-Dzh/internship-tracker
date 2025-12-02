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
    public partial class FormAddContract : Form
    {
        Query controller;
        int mode = 0;
        string orgKod = "";
        String contractCode = "";
        public FormAddContract(int formode, string org="", string start="", string end="", string contract="") // 1, org, startd, endd, contract
        {
            InitializeComponent();
            controller = new Query(AppSetting.ConnStr);
            mode = formode;
            if (mode == 1)
            {
                if (DateTime.TryParse(start, out var dt)) dtpStart.Value = dt;
                if (DateTime.TryParse(end, out dt)) dtpEnd.Value = dt;
                cbOrg.SelectedValue = org;
                orgKod = org;
                contractCode = contract;
            }
        }

        // Загрузка формы
        private void FormAddContract_Load(object sender, EventArgs e)
        {
            // Формирование списка Предметов
            string condition = "";
            if (mode == 0)
                condition = " WHERE C.organization_code IS NULL";
            var org = controller.SelectOrg(condition);
            cbOrg.DisplayMember = "Название";
            cbOrg.ValueMember = "Номер";
            cbOrg.DataSource = org;

            if (mode == 1)
                cbOrg.SelectedValue = orgKod;
        }

        // Отмена
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Подтвердить
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string org = cbOrg.SelectedValue.ToString();
            string startDate = dtpStart.Value.ToString("yyyy-MM-dd");
            string endDate = dtpEnd.Value.ToString("yyyy-MM-dd");

            if (dtpStart.Value < dtpEnd.Value)
            {
                controller.ModifyContract(mode, org, startDate, endDate, contractCode);
                MessageBox.Show("Контракт успешно добавлен!");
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
    }
}
