using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports;
using FEESC.Model.CDL.Faema;
using FEESC.Model.BLL.Faema;
using FEESC.Framework;
using FEESC.Model.CDL.Siatu;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.Cartografia.Consultas;
using System.Collections.Generic;
using NHibernate;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework.BLL;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Framework.CDL;
using System.Text;
using FEESC.Model.BLL.Cartografia.Secretaria;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Alvara
{
    public partial class AlvaraLocalizacao : DevExpress.XtraReports.UI.XtraReport
    {
        #region Propriedades
        private GnProcessoCDL _processo;
        public GnProcessoCDL Processo
        {
            get { return _processo; }
            set { _processo = value; }
        }

        private ViPessoaTodasCDL _pessoaLogada;
        public ViPessoaTodasCDL PessoaLogada
        {
            get { return _pessoaLogada; }
            set { _pessoaLogada = value; }
        }

        private CaConsultaCDL _consulta;
        public CaConsultaCDL Consulta
        {
            get { return _consulta; }
            set { _consulta = value; }
        }
        #endregion

        private ViPessoaPfPjSiatuCDL _pessoaRequerente;

        public ViPessoaPfPjSiatuCDL IdRequerente
        {
            get { return _pessoaRequerente; }
            set { _pessoaRequerente = value; }
        }

        private ViPessoaPfPjSiatuCDL _pessoaEstabelecida;
        public ViPessoaPfPjSiatuCDL PessoaEstabelecida
        {
            get { return _pessoaEstabelecida; }
            set { _pessoaEstabelecida = value; }
        }

        string conteudoBaseHash = "";

        public AlvaraLocalizacao()
        {
            InitializeComponent();
        }

        #region Pessoa Estabelecida

        private void lblConcedidoA_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_consulta != null)
                lblConcedidoA.Text = PessoaEstabelecida.Nome;
        }

        private void lblEnderecoAlvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lblEnderecoAlvara.Text = montaEnderecoPessoaEstabelecida();
        }

        private string montaEnderecoPessoaEstabelecida()
        {
            if (_consulta != null)
                return "Bairro " + _consulta.Sefaz.Bairro + " - Logradouro: " + _consulta.Sefaz.Logradouro + " - Número: " + _consulta.Sefaz.Numero;
            return string.Empty;
        }

        private void lblIC_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            lblIC.Text = _consulta.Localizacao.InscricaoCadastral;
        }

        private void lblNumeroCadastro_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            //_consulta.Localizacao.ImoveisUnidade[0].ImovelUnidade.Imovel.NumeroCadastro
        }

        private void lblAtividadePrincipal_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_consulta != null)
                foreach (var cnae in _consulta.Sefaz.CnaeSelecionados)
                {
                    if (cnae.Primario)
                    {
                        lblAtividadePrincipal.Text = cnae.Cnae.Descricao;
                        break;
                    }
                }
        }

        private void lblDescricaoCNAE_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_consulta != null)
            {
                StringBuilder sb = new StringBuilder();
                foreach (var cnae in _consulta.Sefaz.CnaeSelecionados)
                {
                    if (!cnae.Primario)
                    {
                        sb.AppendLine(cnae.Cnae.Codigo + " - " + cnae.Cnae.Descricao);
                        break;
                    }
                }
                lblDescricaoCNAE.Text = sb.ToString();
            }
        }

        private void lblCadastroAlvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (PessoaEstabelecida != null)
                lblCadastroAlvara.Text = PessoaEstabelecida.Cmc + "/" + PessoaEstabelecida.CpfCnpj;
        }

        #endregion

        #region Dados do Requerente

        private void lblNomeContribuinte_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_pessoaRequerente != null)
            {
                lblNomeContribuinte.Text = _pessoaRequerente.Nome;
                conteudoBaseHash = _pessoaRequerente.Nome;
            }
        }

        private void lblCMCCNPJcontribuinte_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_pessoaRequerente != null)
                lblCMCCNPJcontribuinte.Text = _pessoaRequerente.Cmc + "/" + _pessoaRequerente.CpfCnpj.Trim();
        }

        private void lblNumeroProcesso_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_processo.IdProcessoSiatu != null)
            {
                ProcessoCDL proc = Singleton<ProcessoBLL>.Instance.SelectProcessoByIdProcesso(_processo.IdProcessoSiatu);
                lblNumeroProcesso.Text = proc.ToString() + " - " + _processo.TipoProcesso.AssuntoErp.Assunto;
            }
        }

        private void lblEnderecoLinha1_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {
            if (_pessoaRequerente != null)
            {
                EnderecoCDL endereco = Singleton<EnderecoBLL>.Instance.SelectByKey(_pessoaRequerente.IdEnderecoFisico);
                if (endereco != null)
                    lblEnderecoLinha1.Text = "Bairro " + endereco.DescBairro + " - Logradouro: " + endereco.DescLogradouro + " - Número " + endereco.Numero;
            }

        }

        #endregion

        /*
        private void Detail_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {                        
            GnLicencaImovelCDL licencaImovel = Singleton<GnLicencaImovelBLL>.Instance.SelectByIdProcesso(_processo.Id);
            if (licencaImovel == null)
            {
                Singleton<GnLicencaImovelBLL>.Instance.gravarAlvaraLocalizInstFunc(_processo, conteudoBaseHash, 0);
                licencaImovel = Singleton<GnLicencaImovelBLL>.Instance.SelectByIdProcesso(_processo.Id);
                if (_processo.IdProcessoObrasPosturas == 0)
                {
                    //abre um processo de fiscalização                
                    //processo.IdProcessoObrasPosturas = Singleton<GnProcessoBLL>.Instance.CriaProcessoFiscalizacaoPosturas(processo);
                    //Singleton<GnProcessoBLL>.Instance.Update(processo);
                }
            }            
        }
         * */

        private void Alvara_BeforePrint(object sender, System.Drawing.Printing.PrintEventArgs e)
        {

        }








    }
}
