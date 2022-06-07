using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Visa;
using FEESC.Model.BLL.Visa;
using FEESC.Framework;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Report.Visa.AutorizacaoVacinacao
{
    public partial class AutorizacaoVacinacao : DevExpress.XtraReports.UI.XtraReport
    {
        private VsAutorizacaoVacinacaoCDL _autorizacao;

        public VsAutorizacaoVacinacaoCDL Autorizacao
        {
            get { return _autorizacao; }
            set { _autorizacao = value; }
        }

        public AutorizacaoVacinacao()
        {
            InitializeComponent();
        }

        public void gerarRelatorio()
        {
            this.bindingSource.DataSource = Autorizacao;

            lblTitulo.Text =
                String.Format(lblTitulo.Text, Autorizacao.Processo.Numero, Autorizacao.Processo.Exercicio);

            if (!Autorizacao.RequerenteOutraCidade)
            {
                List<ResponsavelTecnicoCDL> ListaTecnicos = new List<ResponsavelTecnicoCDL>();
                IList<AlvaraSanitarioCDL> iListaAlvaras =
                    Singleton<AlvaraSanitarioBLL>.Instance.retornaAlvarasInclusaoBaixaRT(
                        Autorizacao.Pessoa.Id
                    );

                AlvaraSanitarioCDL UltimoAlvara = Singleton<AlvaraSanitarioBLL>.Instance.GetUltimoAlvaraPessoaVisaComDataValidade(Autorizacao.Pessoa.Id);
                foreach (var t in UltimoAlvara.Tecnicos)
                {
                    if (!ListaTecnicos.Exists(x => x.Id == t.Id))
                        ListaTecnicos.Add(t);
                }

                if (iListaAlvaras != null)
                {
                    List<AlvaraSanitarioCDL> listaAlvaras = new List<AlvaraSanitarioCDL>();
                    listaAlvaras.InsertRange(0, iListaAlvaras);

                    foreach (var a in listaAlvaras)
                    {
                        if (a.TipoProcesso.Id == 10)//inclusão RT
                        {
                            foreach (var t in a.Tecnicos)
                                if (!ListaTecnicos.Exists(x => x.Id == t.Id))
                                    ListaTecnicos.Add(t);
                        }
                        else if (a.TipoProcesso.Id == 42) //baixa RT
                        {
                            foreach (var t in a.TecnicosBaixados)
                                if (ListaTecnicos.Exists(x => x.Id == t.Id))
                                    ListaTecnicos.Remove(t);
                        }
                    }
                }

                if (ListaTecnicos.Count > 0)
                {
                    StringBuilder sbTecnicos = new StringBuilder();
                    foreach (var t in ListaTecnicos)
                    {
                        sbTecnicos.Append(t.Pessoa.Nome);
                        sbTecnicos.Append("(");
                        sbTecnicos.Append(t.ConselhoTecnico.Sigla + " " + t.NroConselho);
                        sbTecnicos.AppendLine(")");

                        lblResponsavelTecnico.Text = sbTecnicos.ToString();
                    }
                }
                else
                {
                    lblResponsavelTecnico.Text = "Nenhum responsável técnico nos alvarás.";
                }
            }
            else
            {
                lblResponsavelTecnico.Text = Autorizacao.RelacaoResponsaveisAlvara;
            }

            //datas da vacinação
            IList<DateTime> list = Singleton<VsAutorizacaoVacinacaoDataBLL>.Instance.retornaDatasVacinacaoAutorizacao(Autorizacao.Id);

            StringBuilder datas = new StringBuilder();
            foreach (var data in list)
                datas.AppendLine(string.Format("{0:dd/MM/yyyy}", data));

            lblDataVacinacao.Text = datas.ToString();
        }
    }
}
