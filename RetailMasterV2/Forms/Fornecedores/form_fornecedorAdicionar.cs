using DevExpress.Utils.Internal;
using DevExpress.XtraEditors;
using RetailMasterV2.Contex;
using RetailMasterV2.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailMaster.Forms
{
    public partial class form_fornecedorAdicionar : DevExpress.XtraEditors.XtraForm
    {

        public form_fornecedorAdicionar()
        {
            InitializeComponent();
            
        }

        private void labelControl2_Click(object sender, EventArgs e)
        {

        }

        private void AdicionarFornecedor_Click(object sender, EventArgs e)
        {
            Projetinho_docriaContext context = new Projetinho_docriaContext();
            tb_fornecedores novoFornecedor = new tb_fornecedores();

            novoFornecedor.for_nome = txtNome.Text;
            novoFornecedor.for_cnpj = txtCNPJ.Text;
            novoFornecedor.for_telefone = txtTelefone.Text;
            novoFornecedor.for_email = txtEmail.Text;

            context.tb_fornecedores.Add(novoFornecedor);
            context.SaveChanges();

            XtraMessageBox.Show("Fornecedor adicionado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);




        }


        private void Email_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void Nome_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void CNPJ_EditValueChanged(object sender, EventArgs e)
        {

        }

        private void form_fornecedorAdicionar_Load(object sender, EventArgs e)
        {

        }
    }
}
