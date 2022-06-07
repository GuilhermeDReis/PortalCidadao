using FEESC.Framework;
using FEESC.Model.BLL.Fluxo;
using FEESC.Model.BLL.Visa;
using FEESC.Model.CDL.Fluxo;
using FEESC.Model.CDL.Visa;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.FAEMA.RecursosNaturais
{
    public partial class RecAreaDegradada : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            IList<DocumentoCDL> listaDocumentos = new List<DocumentoCDL>();

            DocumentoCDL documento;
            SwFiscTipoProcessoCDL tipoProcesso;
            SwFiscDocTipoProcessoCDL docTipoProcesso;

            //Averbação de Reserva Legal ou /Compensação Ambiental
            tipoProcesso = Singleton<SwFiscTipoProcessoBLL>.Instance.SelectByKey(543);

            ITransaction trans = Singleton<DocumentoBLL>.Instance.CurrentSession.BeginTransaction();
            try
            {
                //documento 1
                documento = new DocumentoCDL();
                documento.Descricao = "Requerimento para aprovação de plano ou projeto de Recuperação de Área Degradada";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 2
                documento = new DocumentoCDL();
                documento.Descricao = "Cópia do CPF e RG do proprietário e do seu procurador, quando houver. Caso o proprietário do imóvel seja pessoa jurídica, cópia da última alteração do Contrato Social e CNPJ";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 3
                documento = new DocumentoCDL();
                documento.Descricao = "Procuração, quando o interessado for representado por terceiros, ou Termo de Inventariante, quando se tratar de representação de espólio";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 4
                documento = new DocumentoCDL();
                documento.Descricao = "Certidão de Inteiro Teor atualizada (no máximo 120 dias), da Matrícula do Imóvel, fornecida pelo Cartório de Registro de Imóveis.";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 5
                documento = new DocumentoCDL();
                documento.Descricao = "Plano ou projeto de Recuperação e Área Degradada elaborado por profissional(ais) habilitado(s), conforme Termo de Referência.";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 6
                documento = new DocumentoCDL();
                documento.Descricao = "Plano ou projeto de recomposição topográfica elaborado por profissional habilitado, conforme Termo de Referência, no caso de conformação do relevo.";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 7
                documento = new DocumentoCDL();
                documento.Descricao = "Planta planialtimétrica da área do plano ou projeto, somente no caso de conformação do relevo.";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 8
                documento = new DocumentoCDL();
                documento.Descricao = "Anotação de Responsabilidade Técnica (ART), do profissional habilitado para a elaboração e execução do plano ou projeto de Recuperação de Área Degradada, devendo utilizar as atribuições Recuperação de Área Degradada  ou Recuperação Vegetal , conforme o caso, bem como códigos complementares conforme a natureza da recuperação a ser executada.";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);

                //documento 9
                documento = new DocumentoCDL();
                documento.Descricao = "Arquivo digital das plantas, no formato dwg ou shape. Os arquivos podem ser enviados para o seguinte e-mail grn@faema.sc.gov.br, ou entregue via pendrive.";
                documento.TamanhoMaximoUpload = 100;
                documento.Fisico = false;
                documento.Aplicacao = 2;
                Singleton<DocumentoBLL>.Instance.Insert(documento);
                listaDocumentos.Add(documento);


                foreach (var doc in listaDocumentos)
                {
                    docTipoProcesso = new SwFiscDocTipoProcessoCDL();
                    docTipoProcesso.Documento = doc;
                    docTipoProcesso.TipoProcesso = tipoProcesso;

                    Singleton<SwFiscDocTipoProcessoBLL>.Instance.Insert(docTipoProcesso);

                }
                trans.Commit();
            }

            catch
            {
                trans.Rollback();
                throw;
            }

            Response.Redirect("SelecaoTipoProcesso.aspx");
        }
    }
}