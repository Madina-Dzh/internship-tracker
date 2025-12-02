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
    public partial class FormMain : Form
    {
        Query controller;
        public FormMain()
        {
            InitializeComponent();
            controller = new Query(AppSetting.ConnStr);

            // Формирование списка Предметов
            var subjects = controller.SelectSubject();
            comboBoxSubject.DisplayMember = "code";
            comboBoxSubject.ValueMember = "id";
            comboBoxSubject.DataSource = subjects;

            // Формирование списка преподавателей
            var teachers = controller.SelectTeach();
            comboBoxTeacher.DisplayMember = "ФИО";
            comboBoxTeacher.ValueMember = "Табельный_номер";
            comboBoxTeacher.DataSource = teachers;
            
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;

            dgvInternship.DataSource = controller.SelectTotal();
            dgvInternship.Columns["Практика"].Visible = false;
            dgvInternship.Columns["ОргКод"].Visible = false;
            dgvInternship.Columns["Отчёт"].Visible = false;

            // Формирование дерева Студенты
            TreeNode NodeStud1 = new TreeNode("23ИСП-1");
            DataTable topicsStud1 = controller.Students("WHERE Shifr_gr = '23ИСП-1'");
            foreach (DataRow row in topicsStud1.Rows)
            {
                NodeStud1.Nodes.Add(new TreeNode(row[0].ToString()));
            }
            treeViewStudent.Nodes.Add(NodeStud1);

            TreeNode NodeStud2 = new TreeNode("23ИСП-2");
            DataTable topicsStud2 = controller.Students("WHERE Shifr_gr = '23ИСП-2'");
            foreach (DataRow row in topicsStud2.Rows)
            {
                NodeStud2.Nodes.Add(new TreeNode(row[0].ToString()));
            }
            treeViewStudent.Nodes.Add(NodeStud2);

            //treeViewStudent.ExpandAll();

            // Формирование дерева Организации (с которыми составлены договора!)
            UpdateTreeOrganizations();

            // Расчёт количества записей
            DataTable CountAfterFilt = controller.SelectTotal();
            int countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel1.Text = $"Количество записей = { countStock.ToString()}";
        }

        // Метод обновления дерева Организаций
        public void UpdateTreeOrganizations()
        {
            treeViewOrganization.Nodes.Clear();
            TreeNode NodeOrg = new TreeNode("Организации");
            DataTable topicsOrg = controller.OrganizationWithContract();
            foreach (DataRow row in topicsOrg.Rows)
            {
                NodeOrg.Nodes.Add(new TreeNode(row[1].ToString()));
            }
            treeViewOrganization.Nodes.Add(NodeOrg);
            treeViewOrganization.ExpandAll();
        }

        // Справочники - специальность
        private void специальностьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSprav formSprav = new FormSprav(0);
            formSprav.Show();
        }

        // Справочники - организация
        private void организацияToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSprav formSprav = new FormSprav(3);
            formSprav.Show();
        }

        // Справочники - модуль
        private void модульToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSprav formSprav = new FormSprav(2);
            formSprav.Show();
        }

        // Справочники - преподаватель
        private void преподавательToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormSprav formSprav = new FormSprav(1);
            formSprav.Show();
        }

        // Поиск с помощью дерева по студентам
        private void treeViewStudent_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string studName = treeViewStudent.SelectedNode.Text;
            string condition = " WHERE S.FIO = '" + treeViewStudent.SelectedNode.Text + "'";
            if (studName == "23ИСП-1")
            {
                condition = " WHERE S.Shifr_gr = '23ИСП-1'";
                dgvInternship.DataSource = controller.SelectTotal(condition);
            }
            else if (studName == "23ИСП-2")
            {
                condition = " WHERE S.Shifr_gr = '23ИСП-2'";
                dgvInternship.DataSource = controller.SelectTotal(condition);
            }
            else
            {
                dgvInternship.DataSource = controller.SelectTotal(condition);
            }
            dgvInternship.Columns["Практика"].Visible = false;

            // Расчёт количества записей
            DataTable CountAfterFilt = controller.SelectTotal(condition);
            int countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel1.Text = $"Количество записей = { countStock.ToString()}";
        }

        // Поиск с помощью дерева по организациям
        private void treeViewOrganization_AfterSelect(object sender, TreeViewEventArgs e)
        {
            string studOrg = treeViewOrganization.SelectedNode.Text;
            string condition = " WHERE O.title = '" + treeViewOrganization.SelectedNode.Text + "'";
            if (studOrg == "Организации")
            {
                dgvInternship.DataSource = controller.SelectTotal();

                // Расчёт количества записей
                DataTable CountAfterFilt = controller.SelectTotal();
                int countStock = CountAfterFilt.Rows.Count;
                toolStripStatusLabel1.Text = $"Количество записей = { countStock.ToString()}";
            }
            else
            {
                dgvInternship.DataSource = controller.SelectTotal(condition);

                // Расчёт количества записей
                DataTable CountAfterFilt = controller.SelectTotal(condition);
                int countStock = CountAfterFilt.Rows.Count;
                toolStripStatusLabel1.Text = $"Количество записей = { countStock.ToString()}";
            }
            dgvInternship.Columns["Практика"].Visible = false;

        }

        // Многокритериальный поиск
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (checkBoxTeach.Checked == true || checkBoxSub.Checked == true || checkBoxSDate.Checked == true)
            {
                string condition = "";
                string selectSub = comboBoxSubject.SelectedValue.ToString();
                string selectTeacher = comboBoxTeacher.SelectedValue.ToString();
                string startDate = dtmStart.Value.ToString("yyyy-MM-dd");
                string endDate = dtmEnd.Value.ToString("yyyy-MM-dd");
                if (checkBoxSub.Checked)
                {
                    if (condition != "")
                    {
                        condition += " AND ";
                    }
                    condition += $" U.id = {selectSub}";
                }
                if (checkBoxTeach.Checked)
                {
                    if (condition != "")
                    {
                        condition += " AND ";
                    }
                    condition += $" T.Tab_nom = {selectTeacher}";
                }
                if (checkBoxSDate.Checked)
                {
                    if (condition != "")
                    {
                        condition += " AND ";
                    }
                    condition += $" (P.start_date BETWEEN '{startDate}' AND '{endDate}') ";
                }
                condition = " WHERE " + condition;
                dgvInternship.DataSource = controller.SelectTotal(condition);

                // Расчёт количества записей
                DataTable CountAfterFilt = controller.SelectTotal(condition);
                int countStock = CountAfterFilt.Rows.Count;
                toolStripStatusLabel1.Text = $"Количество записей = { countStock.ToString()}";
                dgvInternship.Columns["Практика"].Visible = false;
            }

        }

        // Показать все записи
        private void btnShowAll_Click(object sender, EventArgs e)
        {
            dgvInternship.DataSource = controller.SelectTotal();
            checkBoxTeach.Checked = false;
            checkBoxSub.Checked = false;
            checkBoxSDate.Checked = false;

            // Расчёт количества записей
            DataTable CountAfterFilt = controller.SelectTotal();           
            int countStock = CountAfterFilt.Rows.Count;
            toolStripStatusLabel1.Text = $"Количество записей = { countStock.ToString()}";

            dgvInternship.Columns["Практика"].Visible = false;
        }

        // Просмотр практики (Меню - Практики - Просмотр)
        private void просмотрToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormLookPractice formLookPractice = new FormLookPractice();
            formLookPractice.Show();
        }

        // Перекидывает на форму для создания практики (Меню - Практики - Создать)
        private void создатьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddPractice formAddPractice = new FormAddPractice();
            formAddPractice.Show();
        }

        // Создать ведомость
        private void ведомостьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddInternship formAddInternship = new FormAddInternship();
            formAddInternship.Show();
        }

        // Изменить ведомость для студента
        private void изменитьToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInternship.SelectedRows.Count > 0)
            {
                string id = dgvInternship.CurrentRow.Cells["Номер"].Value.ToString();
                string org = dgvInternship.CurrentRow.Cells["ОргКод"].Value.ToString();
                string rep = dgvInternship.CurrentRow.Cells["Отчёт"].Value.ToString();
                string assess = dgvInternship.CurrentRow.Cells["Оценка"].Value.ToString();
                string status = dgvInternship.CurrentRow.Cells["Статус"].Value.ToString();
                string notes = dgvInternship.CurrentRow.Cells["Статус"].Value.ToString();
                FormModifyInternship formModifyInternship = new FormModifyInternship(id, org, rep, assess, status, notes);
                formModifyInternship.Show();
            }
        }

        // Переход в отчёты (Меню - Отчёты)
        private void отчётыToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormReport formReport = new FormReport();
            formReport.Show();
        }

        // Выход
        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnUpdateOrg_Click(object sender, EventArgs e)
        {
            UpdateTreeOrganizations();
        }
    }
}
