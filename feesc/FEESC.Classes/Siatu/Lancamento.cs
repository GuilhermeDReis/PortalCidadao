using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Classes.Siatu
{
    public class Lancamento
    {
        #region declaração de interfaces

        private IGeraLancamento gerarLancamento;
        private IConsultaLancamento cLancamento;
        private IGeraMulta geraMulta;
        private IConsultaMulta cMulta;
        private ICancelaMulta cancelamulta;

        public void SetCancelaMulta(ICancelaMulta cancelaMulta) 
        {
            this.cancelamulta = cancelaMulta;
        }

        public void SetConsultaMultaProcon(IConsultaMulta consultamulta)
        {
            this.cMulta = consultamulta;
        }

        public void SetGeraMulta(IGeraMulta _multa)
        {
            this.geraMulta = _multa;
        }

        public void SetGeralancamento(IGeraLancamento geraLancamento)
        {
            this.gerarLancamento = geraLancamento;
        }

        public void SetConsultaLancamento(IConsultaLancamento consultaLancamento)
        {
            this.cLancamento = consultaLancamento;
        }

        public string CancelaMulta() 
        {
            return cancelamulta.CancelaMulta();
        }

        public string GeraMulta()
        {
            return geraMulta.GeraMulta();
        }

        public string ConsultaMulta()
        {
            return cMulta.ConsultaMulta();
        }

        public string GeraLancamento()
        {
            return gerarLancamento.GeraLancamento();
        }

        public string ConsultaLancamento()
        {
            return cLancamento.ConsultarLancamento();
        }
        #endregion

        #region campos

        private double vlr_lancamento;

        public double Vlr_lancamento
        {
            get { return vlr_lancamento; }
            set { vlr_lancamento = value; }
        }
        private int idLancamento;

        public int IdLancamento
        {
            get { return idLancamento; }
            set { idLancamento = value; }
        }
        private int exercicio;

        public int Exercicio
        {
            get { return exercicio; }
            set { exercicio = value; }
        }
        #endregion

    }
}
