using DevExpress.XtraEditors;
using RetailMaster.Forms;
using RetailMasterV2.Forms.Fornecedores;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DevExpress.XtraGrid.Views.Grid;
using System.Windows.Forms;

namespace RetailMasterV2.Forms
{
    public partial class form_RetailMaster : DevExpress.XtraEditors.XtraForm
    {
        public form_RetailMaster()
        {
            InitializeComponent();
        }

        private void barButtonItem1_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }

        private void btnAdicionarFornecedores_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            form_fornecedorAdicionar form_FornecedorAdicionar = new form_fornecedorAdicionar();
            form_FornecedorAdicionar.ShowDialog();
        }

        private void form_RetailMaster_Load(object sender, EventArgs e)
        {

        }

        private void btnFornecedorPrincipalMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            form_FornecedorPrincipal fornecedorPrincipalForm = new form_FornecedorPrincipal();
            fornecedorPrincipalForm.ShowDialog();
        }

        private void barButtonItem5_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {

        }
    }
}