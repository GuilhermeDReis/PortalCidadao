using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using FEESC.Model;
using System.Data;
using FEESC.Model.CDL.Siatu;
using System.Collections.Generic;
using FEESC.Model.CDL.ITBI;


namespace FEESC.Report.ITBI
{
    public partial class BoletoITBITransmitente : DevExpress.XtraReports.UI.XtraReport
    {
        public BoletoITBITransmitente()
        {
            InitializeComponent();
        }

        public void CarregarDadosTrasmitente(IList<ITBITransmitenteCDL> listaTransmitente)
        {

            IList<DadosAdquirenteTransmitenteITBICDL> lista = new List<DadosAdquirenteTransmitenteITBICDL>();
            foreach (var item in listaTransmitente)
            {
                DadosAdquirenteTransmitenteITBICDL dados = new DadosAdquirenteTransmitenteITBICDL();

                ViPessoaTodasCDL pessoa = Singleton<ViPessoaTodasBLL>.Instance.SelectByKey(item.IdPessoa);
                dados.Cpf_cnpj = pessoa.CpfCnpjFormatado;
                dados.Nome = pessoa.Nome;
                dados.Percentual = item.PercentualProp;
                dados.Principal = item.Principal;

                lista.Add(dados);
            }
            bsTransmitente.DataSource = lista;
        }

    }


}
