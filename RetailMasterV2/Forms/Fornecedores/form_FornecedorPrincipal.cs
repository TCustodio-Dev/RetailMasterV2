using DevExpress.Data.Linq;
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
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraGrid.Views.Grid.ViewInfo;
using RetailMasterV2.Models;

namespace RetailMasterV2.Forms.Fornecedores
{
    public partial class form_FornecedorPrincipal : DevExpress.XtraEditors.XtraForm
    {
        public form_FornecedorPrincipal()
        {
            InitializeComponent();
            CarregarTabelaFornecedores();

        }

        private void CarregarTabelaFornecedores()
        {
            LinqInstantFeedbackSource linqInstantFeedbackSource = new LinqInstantFeedbackSource();

            linqInstantFeedbackSource.KeyExpression = "for_id";
            linqInstantFeedbackSource.DefaultSorting = "for_nome ASC";

            linqInstantFeedbackSource.GetQueryable += LinqInstantFedbackSource_GetQueryable;
            linqInstantFeedbackSource.DismissQueryable += LinqInstantFedbackSource_DismissQueryable;

            gridFornecedores.DataSource = linqInstantFeedbackSource;

        }

        private void LinqInstantFedbackSource_DismissQueryable(object sender, DevExpress.Data.Linq.GetQueryableEventArgs e)
        {

        }
        private void LinqInstantFedbackSource_GetQueryable(object sender, GetQueryableEventArgs e)
        {
            Projetinho_docriaContext context = new Projetinho_docriaContext();

            var query =
               from fornecedor in context.tb_fornecedores
               orderby fornecedor.for_nome ascending
               select new

               {
                   fornecedor.for_id,
                   fornecedor.for_nome,
                   fornecedor.for_cnpj,
                   fornecedor.for_telefone,
                   fornecedor.for_email


               };

            e.QueryableSource = query;

        }

        private void form_FornecedorPrincipal_Load(object sender, EventArgs e)
        {

        }

        //Faz funcionar
        //validacoes
        //Embeleza

        private void btnDeletarfornecedor_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var linhaSelecionada =  viewFornecedores.GetFocusedRowCellValue("for_id");
            int idFornecedor = Convert.ToInt32(linhaSelecionada);

            using (Projetinho_docriaContext context = new Projetinho_docriaContext ())
            {
                tb_fornecedores fornecedor = context.tb_fornecedores.Find(idFornecedor);
                context.tb_fornecedores.Remove(fornecedor);
                context.SaveChanges();

                XtraMessageBox.Show("Fornecedor deletado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                gridFornecedores.RefreshDataSource();
            }
        }

        private void viewFornecedores_PopupMenuShowing(object sender, DevExpress.XtraGrid.Views.Grid.PopupMenuShowingEventArgs e)
        {
            if(e.HitInfo.HitTest == GridHitTest.RowCell)
            {
                e.Allow = false;
                popupFornecedores.ShowPopup(gridFornecedores.PointToScreen(e.Point));

            }

        }

        private void btnEditarFornecedorMenu_ItemClick(object sender, DevExpress.XtraBars.ItemClickEventArgs e)
        {
            var linhaSelecionada = viewFornecedores.GetFocusedRowCellValue("for_id");
            int idFornecedor = Convert.ToInt32(linhaSelecionada);

            form_FornecedorEditar formFornecedorEditar = new form_FornecedorEditar();
            formFornecedorEditar.FornecedorId = idFornecedor;
            formFornecedorEditar.ShowDialog();
            CarregarTabelaFornecedores();
        }
    }
}


