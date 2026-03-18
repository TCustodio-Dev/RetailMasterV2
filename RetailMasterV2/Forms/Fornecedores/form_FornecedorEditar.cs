using DevExpress.XtraEditors;
using RetailMasterV2.Contex;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RetailMasterV2.Forms.Fornecedores
{
    public partial class form_FornecedorEditar : DevExpress.XtraEditors.XtraForm
    {
        Projetinho_docriaContext context = new Projetinho_docriaContext();

        private int _fornecedorId;

        public int FornecedorId
        {
            get 
            {
                
                return _fornecedorId;
            } 


            set 
            {

                _fornecedorId = value; 
                var fornecedor = context.tb_fornecedores.Find(_fornecedorId);
                txtNome.Text = fornecedor.for_nome;
                txtCNPJ.Text = fornecedor.for_cnpj;
                txtTelefone.Text = fornecedor.for_telefone;
                txtEmail.Text = fornecedor.for_email;
            }
        }
        public form_FornecedorEditar()
        {
            InitializeComponent();
        }

        private void form_FornecedorEditar_Load(object sender, EventArgs e)
        {

        }

        private void form_FornecedorEditar_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Escape)
            {
                this.Close();
            }

        }

        private void btnAtualizarFornecedor_Click(object sender, EventArgs e)
        {
            var fornecedor = context.tb_fornecedores.Find(_fornecedorId);
            fornecedor.for_nome = txtNome.Text;
            fornecedor.for_cnpj = txtCNPJ.Text;
            fornecedor.for_telefone = txtTelefone.Text;
            fornecedor.for_email = txtEmail.Text;

            context.tb_fornecedores.Update(fornecedor);
            context.SaveChanges();

            XtraMessageBox.Show("Fornecedor atualizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}