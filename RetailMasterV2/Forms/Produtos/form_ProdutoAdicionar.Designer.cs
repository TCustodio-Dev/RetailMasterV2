namespace RetailMasterV2.Forms.Produtos
{
    partial class form_ProdutoAdicionar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNomeProduto = new DevExpress.XtraEditors.TextEdit();
            this.labelControl1 = new DevExpress.XtraEditors.LabelControl();
            this.txtCategoriaProduto = new DevExpress.XtraEditors.TextEdit();
            this.txtCodigoBarrasProduto = new DevExpress.XtraEditors.TextEdit();
            this.txtPrecoVenda = new DevExpress.XtraEditors.TextEdit();
            this.txtFornecedorIdProduto = new DevExpress.XtraEditors.TextEdit();
            this.labelControl2 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl3 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl4 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl5 = new DevExpress.XtraEditors.LabelControl();
            this.labelControl6 = new DevExpress.XtraEditors.LabelControl();
            this.spinQuantidadeProduto = new DevExpress.XtraEditors.SpinEdit();
            this.btnAdicionarProduto = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)(this.txtNomeProduto.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCategoriaProduto.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodigoBarrasProduto.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrecoVenda.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFornecedorIdProduto.Properties)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinQuantidadeProduto.Properties)).BeginInit();
            this.SuspendLayout();
            // 
            // txtNomeProduto
            // 
            this.txtNomeProduto.Location = new System.Drawing.Point(38, 62);
            this.txtNomeProduto.Name = "txtNomeProduto";
            this.txtNomeProduto.Size = new System.Drawing.Size(100, 20);
            this.txtNomeProduto.TabIndex = 0;
            // 
            // labelControl1
            // 
            this.labelControl1.Location = new System.Drawing.Point(38, 43);
            this.labelControl1.Name = "labelControl1";
            this.labelControl1.Size = new System.Drawing.Size(31, 13);
            this.labelControl1.TabIndex = 1;
            this.labelControl1.Text = "Nome:";
            this.labelControl1.Click += new System.EventHandler(this.labelControl1_Click);
            // 
            // txtCategoriaProduto
            // 
            this.txtCategoriaProduto.Location = new System.Drawing.Point(38, 109);
            this.txtCategoriaProduto.Name = "txtCategoriaProduto";
            this.txtCategoriaProduto.Size = new System.Drawing.Size(100, 20);
            this.txtCategoriaProduto.TabIndex = 0;
            // 
            // txtCodigoBarrasProduto
            // 
            this.txtCodigoBarrasProduto.Location = new System.Drawing.Point(204, 62);
            this.txtCodigoBarrasProduto.Name = "txtCodigoBarrasProduto";
            this.txtCodigoBarrasProduto.Size = new System.Drawing.Size(122, 20);
            this.txtCodigoBarrasProduto.TabIndex = 0;
            // 
            // txtPrecoVenda
            // 
            this.txtPrecoVenda.Location = new System.Drawing.Point(204, 109);
            this.txtPrecoVenda.Name = "txtPrecoVenda";
            this.txtPrecoVenda.Size = new System.Drawing.Size(122, 20);
            this.txtPrecoVenda.TabIndex = 0;
            // 
            // txtFornecedorIdProduto
            // 
            this.txtFornecedorIdProduto.Location = new System.Drawing.Point(204, 165);
            this.txtFornecedorIdProduto.Name = "txtFornecedorIdProduto";
            this.txtFornecedorIdProduto.Size = new System.Drawing.Size(122, 20);
            this.txtFornecedorIdProduto.TabIndex = 0;
            // 
            // labelControl2
            // 
            this.labelControl2.Location = new System.Drawing.Point(38, 90);
            this.labelControl2.Name = "labelControl2";
            this.labelControl2.Size = new System.Drawing.Size(51, 13);
            this.labelControl2.TabIndex = 1;
            this.labelControl2.Text = "Categoria:";
            this.labelControl2.Click += new System.EventHandler(this.labelControl1_Click);
            // 
            // labelControl3
            // 
            this.labelControl3.Location = new System.Drawing.Point(38, 146);
            this.labelControl3.Name = "labelControl3";
            this.labelControl3.Size = new System.Drawing.Size(60, 13);
            this.labelControl3.TabIndex = 1;
            this.labelControl3.Text = "Quantidade:";
            this.labelControl3.Click += new System.EventHandler(this.labelControl1_Click);
            // 
            // labelControl4
            // 
            this.labelControl4.Location = new System.Drawing.Point(204, 43);
            this.labelControl4.Name = "labelControl4";
            this.labelControl4.Size = new System.Drawing.Size(71, 13);
            this.labelControl4.TabIndex = 1;
            this.labelControl4.Text = "Codigo Barras:";
            this.labelControl4.Click += new System.EventHandler(this.labelControl1_Click);
            // 
            // labelControl5
            // 
            this.labelControl5.Location = new System.Drawing.Point(204, 90);
            this.labelControl5.Name = "labelControl5";
            this.labelControl5.Size = new System.Drawing.Size(64, 13);
            this.labelControl5.TabIndex = 1;
            this.labelControl5.Text = "Preço venda:";
            this.labelControl5.Click += new System.EventHandler(this.labelControl1_Click);
            // 
            // labelControl6
            // 
            this.labelControl6.Location = new System.Drawing.Point(204, 146);
            this.labelControl6.Name = "labelControl6";
            this.labelControl6.Size = new System.Drawing.Size(73, 13);
            this.labelControl6.TabIndex = 1;
            this.labelControl6.Text = "Fornecedor ID:";
            this.labelControl6.Click += new System.EventHandler(this.labelControl1_Click);
            // 
            // spinQuantidadeProduto
            // 
            this.spinQuantidadeProduto.EditValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.spinQuantidadeProduto.Location = new System.Drawing.Point(38, 165);
            this.spinQuantidadeProduto.Name = "spinQuantidadeProduto";
            this.spinQuantidadeProduto.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            this.spinQuantidadeProduto.Properties.MaxValue = new decimal(new int[] {
            999,
            0,
            0,
            0});
            this.spinQuantidadeProduto.Properties.MinValue = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.spinQuantidadeProduto.Size = new System.Drawing.Size(100, 20);
            this.spinQuantidadeProduto.TabIndex = 2;
            // 
            // btnAdicionarProduto
            // 
            this.btnAdicionarProduto.Location = new System.Drawing.Point(115, 194);
            this.btnAdicionarProduto.Name = "btnAdicionarProduto";
            this.btnAdicionarProduto.Size = new System.Drawing.Size(129, 37);
            this.btnAdicionarProduto.TabIndex = 4;
            this.btnAdicionarProduto.Text = "Adicionar Produto";
            this.btnAdicionarProduto.Click += new System.EventHandler(this.btnAdicionarProduto_Click);
            // 
            // form_ProdutoAdicionar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(369, 255);
            this.Controls.Add(this.btnAdicionarProduto);
            this.Controls.Add(this.spinQuantidadeProduto);
            this.Controls.Add(this.labelControl6);
            this.Controls.Add(this.labelControl3);
            this.Controls.Add(this.labelControl2);
            this.Controls.Add(this.labelControl4);
            this.Controls.Add(this.labelControl5);
            this.Controls.Add(this.labelControl1);
            this.Controls.Add(this.txtFornecedorIdProduto);
            this.Controls.Add(this.txtPrecoVenda);
            this.Controls.Add(this.txtCodigoBarrasProduto);
            this.Controls.Add(this.txtCategoriaProduto);
            this.Controls.Add(this.txtNomeProduto);
            this.Name = "form_ProdutoAdicionar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Adicionar produto";
            ((System.ComponentModel.ISupportInitialize)(this.txtNomeProduto.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCategoriaProduto.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtCodigoBarrasProduto.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtPrecoVenda.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.txtFornecedorIdProduto.Properties)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.spinQuantidadeProduto.Properties)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DevExpress.XtraEditors.TextEdit txtNomeProduto;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit txtCategoriaProduto;
        private DevExpress.XtraEditors.TextEdit txtCodigoBarrasProduto;
        private DevExpress.XtraEditors.TextEdit txtPrecoVenda;
        private DevExpress.XtraEditors.TextEdit txtFornecedorIdProduto;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.SpinEdit spinQuantidadeProduto;
        private DevExpress.XtraEditors.SimpleButton btnAdicionarProduto;
    }
}