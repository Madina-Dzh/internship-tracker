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
    public partial class FormLookPractice : Form
    {
        Query controller;
        public FormLookPractice()
        {
            InitializeComponent();
            controller = new Query(AppSetting.ConnStr);
        }

        private void FormLookPractice_Load(object sender, EventArgs e)
        {
            dgvPractice.DataSource = controller.SelectPractice();
        }
    }
}
