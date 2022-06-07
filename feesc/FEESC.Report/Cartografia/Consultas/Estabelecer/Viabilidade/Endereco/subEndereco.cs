using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using DevExpress.XtraReports.UI;
using FEESC.Model.CDL.Cartografia.Consultas;
using FEESC.Model.CDL.Siatu;
using FEESC.Framework;
using FEESC.Model.BLL.Siatu;
using System.Text;

namespace FEESC.Report.Cartografia.Consultas.Estabelecer.Viabilidade.Endereco
{
    public partial class subEndereco : DevExpress.XtraReports.UI.XtraReport
    {
        CaConsultaCDL _consultaViabilidade = null;

        public CaConsultaCDL ConsultaViabilidade
        {
            get { return _consultaViabilidade; }
            set { _consultaViabilidade = value; }
        }

        public subEndereco()
        {
            InitializeComponent();
        }

        public void CarregarDadosConsultaOficial()
        {
            lblBairro.Text = _consultaViabilidade.Sefaz.Bairro;
            lblLogradouro.Text = _consultaViabilidade.Sefaz.Logradouro;
            lblMunicipio.Text = _consultaViabilidade.Sefaz.Municipio;
        }

        public void CarregarDadosConsultaInformativa()
        {
            ViImovelCDL imovelLote = Singleton<ViImovelBLL>.Instance.RetornaImovelCorrespondenteAoLote(ConsultaViabilidade.Localizacao.Lote);
            if (imovelLote != null)
            {
                if (imovelLote.IdBairro > 0)
                    lblBairro.Text = imovelLote.BairroImovel;
                if (imovelLote.IdLogradouro > 0)
                    lblLogradouro.Text = imovelLote.LogradouroImovel;
                lblMunicipio.Text = "Blumenau";
                lbIELote.Text = imovelLote.InscricaoCadastral;

                try
                {
                    StringBuilder sb = new StringBuilder();
                    if (ConsultaViabilidade.Localizacao.Lote.LogradouroTestada1 != null)

                        sb.AppendLine("Testada principal: " + ConsultaViabilidade.Localizacao.Lote.LogradouroTestada1.Descricao);

                    if (ConsultaViabilidade.Localizacao.Lote.LogradouroTestada2 != null)
                        sb.AppendLine("Testada 2: " + ConsultaViabilidade.Localizacao.Lote.LogradouroTestada2.Descricao);

                    if (ConsultaViabilidade.Localizacao.Lote.LogradouroTestada3 != null)

                        sb.AppendLine("Testada 3: " + ConsultaViabilidade.Localizacao.Lote.LogradouroTestada3.Descricao);

                    if (ConsultaViabilidade.Localizacao.Lote.LogradouroTestada4 != null)

                        sb.AppendLine("Testada 4: " + ConsultaViabilidade.Localizacao.Lote.LogradouroTestada4.Descricao);

                    lbTestadas.Text = sb.ToString();
                }
                catch (Exception ex) { } //Não travar o relatório caso alfm
            }



        }
    }
}
