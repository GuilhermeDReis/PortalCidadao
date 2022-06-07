using FEESC.Framework;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public partial class UCPracaEmpEnderecoCorrespondencia : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void cbxBairroResideBnu_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            cbxBairroResideBnu.DataBind();

            if (cbxBairroResideBnu.Items.Count == 1)
                cbxBairroResideBnu.SelectedIndex = 0;
        }

        protected void odsBairro_Selecting(object sender, ObjectDataSourceSelectingEventArgs e)
        {
            if (cbxLogradouroResideBnu.Value != null)
                e.InputParameters["idLogradouro"] = Convert.ToInt32(cbxLogradouroResideBnu.Value);
        }

        public void CarregarEnderecoCorrespBoletimRascunho(BcBoletimInformacaoCDL boletim)
        {
            if (boletim.IdMunicipioCorrespondencia.HasValue)
            {
                var municipio = Singleton<MunicipioBLL>.Instance.SelectByKey(boletim.IdMunicipioCorrespondencia);
                cbxResideEmBnu.Checked = municipio.Codigo.Equals("4202404");
            }
        }

        public void RetornaInformacoes(BcBoletimInformacaoBLL.GravarBoletimParam boletim)
        {
            boletim.EnderecoCorrespondencia = new BcBoletimInformacaoBLL.EnderecoCorrespondenciaGravarBoletim();

            if (cbxUsarEnderecoFisico.Checked)
            {
                boletim.EnderecoCorrespondencia.Cep = boletim.Cep;
                boletim.EnderecoCorrespondencia.Complemento = boletim.Complemento;
                boletim.EnderecoCorrespondencia.IdBairro = boletim.IdBairro;
                boletim.EnderecoCorrespondencia.IdLogradouro = boletim.IdLogradouro;
                boletim.EnderecoCorrespondencia.Numero = boletim.Numero;
                boletim.EnderecoCorrespondencia.IdMunicipio = Singleton<MunicipioBLL>.Instance.RetornaMunicipioPorCodigo(4202404).Id;
                boletim.EnderecoCorrespondencia.IdEstado = Singleton<EstadoBLL>.Instance.RetornaEstadoPorSigla("SC").Id;
            }
            else
            {
                if (cbxResideEmBnu.Checked)
                {
                    boletim.EnderecoCorrespondencia.Cep = Regex.Replace(tbxCepResideBnu.Text, @"\D", "");
                    boletim.EnderecoCorrespondencia.Complemento = tbxCompLocalizResideBnu.Text;
                    boletim.EnderecoCorrespondencia.Numero = tbxNumeroEnderecoResideBnu.Text;
                    boletim.EnderecoCorrespondencia.IdBairro = (int?)cbxBairroResideBnu.Value;
                    boletim.EnderecoCorrespondencia.IdLogradouro = (int?)cbxLogradouroResideBnu.Value;
                    boletim.EnderecoCorrespondencia.IdMunicipio = Singleton<MunicipioBLL>.Instance.RetornaMunicipioPorCodigo(4202404).Id;
                    boletim.EnderecoCorrespondencia.IdEstado = Singleton<EstadoBLL>.Instance.RetornaEstadoPorSigla("SC").Id;
                }
                else
                {
                    boletim.EnderecoCorrespondencia.Cep = Regex.Replace(tbxCepNaoResideBnu.Text, @"\D", "");
                    boletim.EnderecoCorrespondencia.Complemento = tbxComplementoNaoResideBnu.Text;
                    boletim.EnderecoCorrespondencia.Numero = tbxNumEnderecoNaoResideBnu.Text;
                    boletim.EnderecoCorrespondencia.Bairro = tbxBairroNaoResideBnu.Text;
                    boletim.EnderecoCorrespondencia.Logradouro = tbxLogradouroNaoResideBnu.Text;
                    boletim.EnderecoCorrespondencia.IdMunicipio = (int?)cbxMunicipioNaoResideBnu.Value;
                    boletim.EnderecoCorrespondencia.IdEstado = (int?)cbxEstadoNaoResideBnu.Value;
                }
            }
        }
    }
}