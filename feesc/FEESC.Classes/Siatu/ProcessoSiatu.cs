

using System;
using System.Web;
using System.ComponentModel;
using NHibernate;

namespace FEESC.Classes.Siatu
{
    public class ProcessoSiatu
    {
        #region Interfaces

        private IIncluirProcesso IncluirProcesso;
        private IInativarProcesso InativarProcesoo;
        private IconsultaProcesso ConsultaProcesso;

        #endregion

        #region propriedades
                
        private int idProcesso;

        public int IdProcesso
        {
            get { return idProcesso; }
            set { idProcesso = value; }
        }
        private int numProcesso;

        public int NumProcesso
        {
            get { return numProcesso; }
            set { numProcesso = value; }
        }
        private int exercício;

        public int Exercício
        {
            get { return exercício; }
            set { exercício = value; }
        }
        private int idPessoa;

        public int IdPessoa
        {
            get { return idPessoa; }
            set { idPessoa = value; }
        }
        private int idImovel;

        public int IdImovel
        {
            get { return idImovel; }
            set { idImovel = value; }
        }
        private DateTime dataAbertura;

        public DateTime DataAbertura
        {
            get { return dataAbertura; }
            set { dataAbertura = value; }
        }
        private int chaveERPProtocolo;

        public int ChaveERPProtocolo
        {
            get { return chaveERPProtocolo; }
            set { chaveERPProtocolo = value; }
        }

        #endregion

        public void SetIncluirProc(IIncluirProcesso incluir)
        {
            this.IncluirProcesso = incluir;
        }

        public void SetInantivar(IInativarProcesso inativar)
        {
            this.InativarProcesoo = inativar;
        }

        public void SetConsultaProcesso(IconsultaProcesso consulta)
        {
            this.ConsultaProcesso = consulta;
        }

        public string IncluirProcessso()
        {
            //string pError;          
            //return IncluirProcesso.IncluirProcesso(" ", 0, 0, 0, " ", " ", " ", " ", false, 0, null, out pError);
            return IncluirProcesso.IncluirProcessos();
        }

        public string InativarProcesso()
        {
           return InativarProcesoo.InativarProcessos();
        }

        public string ConsultarProcesso()
        {
            return ConsultaProcesso.ConsultaProcesso();
        }               
    }
}
