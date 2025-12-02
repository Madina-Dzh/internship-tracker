using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data.SQLite;
using System.IO;
using Dzhanaeva_KP_RKIS_23ISP1.Controller;


namespace Dzhanaeva_KP_RKIS_23ISP1
{
    public partial class AddModifyOrg : Form
    {
        Query controller;
        int mode = 0;
        public AddModifyOrg(int forMode, string idOrg="", string titleOrg="", string adrOrg="", string contactOrg="", string phoneOrg="")
        {
            InitializeComponent();
            controller = new Query(AppSetting.ConnStr);
            if (forMode == 0)
            {
                lblOrgID.Text = "";
                txtBoxOrgAddress.Text = "";
                txtBoxOrgPerson.Text = "";
                txtBoxOrgPhone.Text = "";
                txtBoxOrgTitle.Text = "";
                groupBoxMoifyOrg.Text = "Добавление новой организации";
                this.Text = "Добавление организации";
                mode = 0;
            }
            if (forMode == 1)
            {
                lblOrgID.Text = idOrg;
                txtBoxOrgAddress.Text = adrOrg;
                txtBoxOrgPerson.Text = contactOrg;
                txtBoxOrgPhone.Text = phoneOrg;
                txtBoxOrgTitle.Text = titleOrg;
                groupBoxMoifyOrg.Text = "Редактирование организации";
                this.Text = "Редактирование организации";
                mode = 1;
            }
        }

        // Подтвердить
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            string id = lblOrgID.Text;
            string address = txtBoxOrgAddress.Text;
            string contactPerson = txtBoxOrgPerson.Text;
            string phone = txtBoxOrgPhone.Text;
            string title = txtBoxOrgTitle.Text;

            if (address == "" || contactPerson == "" || phone == "" || title == "") // Если хотя бы одно поле пустое
            {
                MessageBox.Show("Не все поля заполнены!");
            }
            else if (phone.Length < 15) // Если номер не дописан
            {
                MessageBox.Show("Номер не дописан!");
            }
            else // Если всё хорошо
            {
                controller.ModifyOrganization(mode, id, title, address, contactPerson, phone);
                FormSprav formSprav = new FormSprav(3);
                formSprav.Show();
                this.Close();
            }
        }

        // Отмена
        private void btnCancel_Click(object sender, EventArgs e)
        {
            FormSprav formSprav = new FormSprav(3);
            formSprav.Show();
            this.Close();
        }

        private void txtBoxOrgPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Получаем текущую позицию курсора
            int position = txtBoxOrgPhone.SelectionStart;

            // Пропускаем обработку клавиш Enter и Backspace
            if ((int)e.KeyChar == 13 || (int)e.KeyChar == 8)
                return;

            string currentText = txtBoxOrgPhone.Text.Substring(0, position);

            // Ограничиваем ввод в зависимости от позиции
            switch (position)
            {
                case 0:
                    // Первый символ должен быть +
                    if (e.KeyChar != '+')
                        e.Handled = true;
                    break;

                case 1:
                    // Второй символ должен быть цифрой 7
                    if (e.KeyChar != '7')
                        e.Handled = true;
                    break;

                case 2:
                    // Третий символ должен быть пробелом
                    if (e.KeyChar != ' ')
                        e.Handled = true;
                    break;

                case 3:
                case 4:
                case 5:
                    // Позиции 3-5 принимают только цифры (код региона)
                    if (!char.IsDigit(e.KeyChar))
                        e.Handled = true;
                    break;

                case 6:
                    // Шестой символ снова пробел
                    if (e.KeyChar != ' ')
                        e.Handled = true;
                    break;

                case 7:
                case 8:
                case 9:
                    // Позиции 7-9 также только цифры (номер абонента)
                    if (!char.IsDigit(e.KeyChar))
                        e.Handled = true;
                    break;

                case 10:
                    // Десятая позиция опять пробел
                    if (e.KeyChar != ' ')
                        e.Handled = true;
                    break;

                case 11:
                case 12:
                    // Позиции 11-12 — ещё одна пара цифр
                    if (!char.IsDigit(e.KeyChar))
                        e.Handled = true;
                    break;

                case 13:
                    // Одиннадцатый пробел
                    if (e.KeyChar != ' ')
                        e.Handled = true;
                    break;

                case 14:
                case 15:
                    // Последняя пара цифр
                    if (!char.IsDigit(e.KeyChar))
                        e.Handled = true;
                    break;

                default:
                    // Во всех остальных случаях ввод недопустим
                    e.Handled = true;
                    break;
            }
        }
    }
}

/* +  Редактирование
 * 2. Удаление
 * - Открывать нужную вкладку при выборе справочника
 * +  Кнопка отмена
 * 5. Отобразить все справочники
 * 6. Добавить фильтры по первым буквам справочникам
 */
