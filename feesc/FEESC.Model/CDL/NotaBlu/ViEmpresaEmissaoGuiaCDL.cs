using System;
using System.Collections.Generic;
using System.Text;
using FEESC.Framework.CDL;

namespace FEESC.Model.CDL.NotaBlu
{
    [Serializable]
    public class ViEmpresaEmissaoGuiaCDL : GenericCDL
    {
        private string _cmc;
        private string _cnpj;
        private string _nome;
        private int _ano;
        private int _mes;
        private decimal _tota_issqn_gerado;
        private decimal _tota_issqn_recolhido;
        private decimal _tota_issqn_pendente;
        private decimal _receita_bruta_servico;
        private int _total_guia;
        private string _situacao;
        private int _cod_situacao;

        public int Cod_Situacao
        {
            get { return _cod_situacao; }
            set { _cod_situacao = value; }
        }

        public string Situacao
        {
            get { return _situacao; }
            set { _situacao = value; }
        }

        public string Cmc
        {
            get { return _cmc; }
            set { _cmc = value; }
        }

        public string CNPJ
        {
            get { return _cnpj; }
            set { _cnpj = value; }
        }

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }
        public int Ano
        {
            get { return _ano; }
            set { _ano = value; }
        }

        public int Mes
        {
            get { return _mes; }
            set { _mes = value; }
        }

        public decimal Total_Issqn_Gerado
        {
            get { return _tota_issqn_gerado; }
            set { _tota_issqn_gerado = value; }
        }

        public decimal Total_Issqn_Recolhido
        {
            get { return _tota_issqn_recolhido; }
            set { _tota_issqn_recolhido = value; }
        }

        public decimal Total_Issqn_Pendente
        {
            get { return _tota_issqn_pendente; }
            set { _tota_issqn_pendente = value; }
        }

        public decimal Receita_Bruta_Servico
        {
            get { return _receita_bruta_servico; }
            set { _receita_bruta_servico = value; }
        }

        public int Total_Guia
        {
            get { return _total_guia; }
            set { _total_guia = value; }
        }
    }
}
