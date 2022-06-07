using FEESC.Framework;
using FEESC.Model.BLL.Cartografia.Consultas;
using FEESC.Model.BLL.PracaEmpreendedor;
using FEESC.Model.BLL.Siatu;
using FEESC.Model.CDL.PracaEmpreendedor;
using FEESC.Model.CDL.Siatu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FEESC.Web.App.Pages.PracaEmpreendedor.UserControls
{
    public partial class LiberarNovaConsulta : System.Web.UI.UserControl
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            
        }

        protected void callbackPanelNumConsulta_Callback(object sender, DevExpress.Web.CallbackEventArgsBase e)
        {
            if (tbxNumConsulta.Text.Equals(""))
            {
                imgStatusConsulta.EmptyImage.IconID = "actions_remove_16x16";
                lblStatusConsulta.Text = "Nenhuma consulta verificada";
                callbackPanelNumConsulta.JSProperties.Add("cpStatusConsulta", -1);
            }
            else
            {
                var consultaExiste = Singleton<CaConsultaBLL>.Instance.VerificaSeConsultaExiste(tbxNumConsulta.Text);

                if (consultaExiste)
                {
                    if (Singleton<CaConsultaBLL>.Instance.VerificaSeConsultaPodeSerLiberadaBicim(tbxNumConsulta.Text))
                    {
                        callbackPanelNumConsulta.JSProperties.Add("cpStatusConsulta", 2);
                        imgStatusConsulta.EmptyImage.IconID = "actions_apply_16x16";
                        lblStatusConsulta.Text = "Consulta encontrada";
                    }
                    else
                    {
                        callbackPanelNumConsulta.JSProperties.Add("cpStatusConsulta", 1);
                        lblStatusConsulta.Text = "Esta consulta não está com a situação Adequada/Aguardando Pagamento";
                        imgStatusConsulta.EmptyImage.IconID = "actions_cancel_16x16";
                    }
                }
                else
                {
                    callbackPanelNumConsulta.JSProperties.Add("cpStatusConsulta", 0);
                    lblStatusConsulta.Text = "Consulta não encontrada";
                    imgStatusConsulta.EmptyImage.IconID = "actions_cancel_16x16";
                }
            }
        }

        protected void callbackLiberarConsulta_Callback(object source, DevExpress.Web.CallbackEventArgs e)
        {
            var numConsulta = tbxNumConsulta.Text;

            var consultaEstaAdequada = Singleton<CaConsultaBLL>.Instance.VerificaSeConsultaEstaAdequadaParaBicim(numConsulta);

            if (consultaEstaAdequada.Value || Singleton<BcConsultaLiberadaBLL>.Instance.VerificaSeConsultaJaFoiLiberada(numConsulta))
            {
                e.Result = "Esta consulta já está adequada ou liberada para o BICIM";
                DeletarArquivo(Convert.ToInt32(e.Parameter));
                return;
            }
            else
            {
                if (Singleton<CaConsultaBLL>.Instance.VerificaSeConsultaPodeSerLiberadaBicim(numConsulta))
                {
                    var trans = Singleton<CaConsultaBLL>.Instance.CurrentSession.BeginTransaction();

                    try
                    {
                        var consultaLiberada = new BcConsultaLiberadaCDL();
                        consultaLiberada.Consulta = Singleton<CaConsultaBLL>.Instance.RetornaConsultaPorNumero(numConsulta);
                        consultaLiberada.DataLiberacao = DateTime.Now;
                        consultaLiberada.IdArquivo = Convert.ToInt32(e.Parameter);
                        consultaLiberada.Motivo = memoMotivoLiberacao.Text;

                        var pessoaLogada = Singleton<PessoaLogada>.Instance.GetPessoaLogada();

                        if (pessoaLogada != null)
                            consultaLiberada.IdPessoaCadastro = pessoaLogada.Id;
                        else if (Session["Contador"] != null)
                            consultaLiberada.IdPessoaCadastro = (Session["Contador"] as ViPessoaTodasCDL).Id;

                        Singleton<BcConsultaLiberadaBLL>.Instance.Insert(consultaLiberada);

                        trans.Commit();

                        e.Result = "A consulta foi liberada com sucesso e já pode ser utilizada no BICIM";
                    }
                    catch (Exception ex)
                    {
                        trans.Rollback();

                        DeletarArquivo(Convert.ToInt32(e.Parameter));

                        var mensagem = "Erro ao tentar liberar uma consulta: " + numConsulta;

                        var token = Global.Log(mensagem, ex);

                        e.Result = "Ops! Algo inesperado aconteceu, tente novamente ou informe a praça do cidadão. Código: " + token.Token;
                    }
                }
                else
                {
                    e.Result = "Esta consulta não pode ser liberada para o BICIM, pois não está Adequada/Aguardando pagamento";
                }
            }
        }

        private void DeletarArquivo(int idArquivo)
        {
            var transDeletarArquivo = Singleton<ArquivoBLL>.Instance.CurrentSession.BeginTransaction();

            try
            {
                Singleton<ArquivoBLL>.Instance.Delete(idArquivo);
                transDeletarArquivo.Commit();
            }
            catch (Exception ex)
            {
                transDeletarArquivo.Rollback();
            }
        }

        protected void uploadControlAnexo_FileUploadComplete(object sender, DevExpress.Web.FileUploadCompleteEventArgs e)
        {
            if (e.IsValid)
            {
                var trans = Singleton<ArquivoBLL>.Instance.CurrentSession.BeginTransaction();

                try
                {
                    var arquivo = new ArquivoCDL();
                    arquivo.Arquivo = e.UploadedFile.FileBytes;
                    arquivo.DataInclusao = DateTime.Now;
                    arquivo.Descricao = e.UploadedFile.FileName;
                    var infs = e.UploadedFile.FileName.Split('.');
                    arquivo.Formato = infs[infs.Length - 1].ToUpper();

                    Singleton<ArquivoBLL>.Instance.Insert(arquivo);

                    trans.Commit();

                    e.CallbackData = arquivo.Id.ToString();
                }
                catch (Exception ex)
                {
                    trans.Rollback();

                    var mensagem = "Erro ao tentar anexar arquivo para liberar uma consulta, tamanho do arquivo: " + e.UploadedFile.ContentLength;

                    var token = Global.Log(mensagem, ex);

                    e.CallbackData = "Ops! Algo inesperado aconteceu, tente novamente ou informe a praça do cidadão. Código: " + token.Token;
                }
            }
        }
    }
}