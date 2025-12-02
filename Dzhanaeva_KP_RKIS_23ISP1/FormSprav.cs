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
    public partial class FormSprav : Form
    {
        Query controller; // Создан класс
        string[] specTitles = { "Шифр", "Название", "Сокращение", "Срок_обучения" };
        string[] orgTitles = { "Название", "Адрес", "Контактное_лицо", "Телефон" };
        string[] moduleTitles = { "Название", "Код"};
        string[] teacherTitles = { "ФИО", "Должность", "Телефон" };
        public FormSprav(int index)
        {
            InitializeComponent();
            controller = new Query(AppSetting.ConnStr);
            tabctrlMain.SelectedIndex = index;
        }

        private void FormSprav_Load(object sender, EventArgs e)
        {
            dgvSpeciality.DataSource = controller.SelectSpec();
            dgvOrganization.DataSource = controller.SelectOrg();
            dgvTeacher.DataSource = controller.SelectTeach();
            dgvModule.DataSource = controller.SelectModule();
            dgvOrganization.Columns["Контракт"].Visible = false;

            DataTable CountAfterFilt = controller.SelectSpec();
            int countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel1.Text = $"Количество записей = { countStock}";

            CountAfterFilt = controller.SelectOrg();
            countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel2.Text = $"Количество записей = { countStock}";


            CountAfterFilt = controller.SelectTeach();
            countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel3.Text = $"Количество записей = { countStock}";


            CountAfterFilt = controller.SelectModule();
            countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel4.Text = $"Количество записей = { countStock}";
        }

        // Фильтрация по первым буквам Специальности
        private void txtBoxSearch_TextChanged(object sender, EventArgs e)
        {
            int selectedTitles = comboBoxSearchSpec.SelectedIndex;
            string wordStart = txtBoxSearchSpec.Text;
            string condition = " WHERE " + specTitles[selectedTitles] + " LIKE '" + wordStart + "%'";
            dgvSpeciality.DataSource = controller.SelectSpec(condition);
            DataTable CountAfterFilt = controller.SelectSpec(condition);
            int countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel1.Text = $"Количество записей = { countStock.ToString()}";

        }

        // Фильтрация по первым буквам Организации
        private void txtBoxSearchOrg_TextChanged(object sender, EventArgs e)
        {
            dgvOrganization.Columns["Контракт"].Visible = false;
            int selectedTitles = comboBoxSearchOrg.SelectedIndex;
            string wordStart = txtBoxSearchOrg.Text;
            string condition = " WHERE " + orgTitles[selectedTitles] + " LIKE '" + wordStart + "%'";
            dgvOrganization.DataSource = controller.SelectOrg(condition);
            DataTable CountAfterFilt = controller.SelectOrg(condition);
            int countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel2.Text = $"Количество записей = { countStock.ToString()}";
        }

        // Организация - Правка - Добавить
        private void addOrgMenuTool_Click(object sender, EventArgs e)
        {
            AddModifyOrg addModify = new AddModifyOrg(0);
            addModify.Show();
            this.Close();
        }

        // Организация - Правка - Изменить
        private void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            string id = dgvOrganization.CurrentRow.Cells["Номер"].Value.ToString();
            string title = dgvOrganization.CurrentRow.Cells["Название"].Value.ToString();
            string address = dgvOrganization.CurrentRow.Cells["Адрес"].Value.ToString();
            string contactPerson = dgvOrganization.CurrentRow.Cells["Контактное_лицо"].Value.ToString();
            string phone = dgvOrganization.CurrentRow.Cells["Телефон"].Value.ToString();
            AddModifyOrg addModify = new AddModifyOrg(1, id, title, address, contactPerson, phone);
            addModify.Show();
            this.Close();
        }

        // Организация - Правка - Удалить
        private void DeltoolStrOrgMenuToolipMenuItem4_Click(object sender, EventArgs e)
        {
            string id = dgvOrganization.CurrentRow.Cells["Номер"].Value.ToString();
            string title = dgvOrganization.CurrentRow.Cells["Название"].Value.ToString();

            // Проверка
            DataTable checkCountContract = controller.SelectContract(id);
            DataTable checkCountInternship = controller.SelectInternship(id);
            if (checkCountContract.Rows.Count > 0)
                MessageBox.Show("Нельзя удалить Организацию, которая учавствовала в договоре");
            else if (checkCountInternship.Rows.Count > 0)
                MessageBox.Show("Нельзя удалить Организацию, которая учавствовала в прохождении практики");
            else
            {
                // Подтверждение
                DialogResult resultDialog = MessageBox.Show($"Удалить организацию: {title}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultDialog == DialogResult.Yes)
                {
                    controller.ModifyOrganization(2, id, "", "", "", "");
                    dgvOrganization.DataSource = controller.SelectOrg();
                    MessageBox.Show("Организация успешно удалена!");
                }
            }
        }

        // Фильтрация по первым буквам Преподаватели
        private void txtBoxSearchTeach_TextChanged(object sender, EventArgs e)
        {
            int selectedTitles = comboBoxSearchTeacher.SelectedIndex;
            string wordStart = txtBoxSearchTeach.Text;
            string condition = " WHERE " + teacherTitles[selectedTitles] + " LIKE '" + wordStart + "%'";
            dgvTeacher.DataSource = controller.SelectTeach(condition);
            DataTable CountAfterFilt = controller.SelectTeach(condition);
            int countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel3.Text = $"Количество записей = { countStock.ToString()}";
        }

        // Фильтрация по первым буквам Модули
        private void txtBoxSearchModule_TextChanged(object sender, EventArgs e)
        {
            int selectedTitles = comboBoxSearchModule.SelectedIndex;
            string wordStart = txtBoxSearchModule.Text;
            string condition = " WHERE " + moduleTitles[selectedTitles] + " LIKE '" + wordStart + "%'";
            dgvModule.DataSource = controller.SelectModule(condition);
            DataTable CountAfterFilt = controller.SelectModule(condition);
            int countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel4.Text = $"Количество записей = { countStock.ToString()}";
        }

        // Добавить контракт
        private void btnAddContract_Click(object sender, EventArgs e)
        {
            FormAddContract formAddContract = new FormAddContract(0);
            formAddContract.Show();
        }

        // Обновление таблицы Организация
        private void btnUndateTable_Click(object sender, EventArgs e)
        {
            dgvOrganization.DataSource = controller.SelectOrg();
            dgvOrganization.Columns["Контракт"].Visible = false;
        }

        private void btnUndateContract_Click(object sender, EventArgs e)
        {
            string contract = dgvOrganization.CurrentRow.Cells["Контракт"].Value.ToString();
            string startd = dgvOrganization.CurrentRow.Cells["Дата_начала"].Value.ToString();
            string endd = dgvOrganization.CurrentRow.Cells["Дата_конца"].Value.ToString();
            if (startd != "")
            {
                string org = dgvOrganization.CurrentRow.Cells["Номер"].Value.ToString();
                FormAddContract formAddContract = new FormAddContract(1, org, startd, endd, contract);
                formAddContract.Show();
            }
            else
            {
                MessageBox.Show("Нельзя изменить несуществующий контракт");
            }
        }
    }
}
