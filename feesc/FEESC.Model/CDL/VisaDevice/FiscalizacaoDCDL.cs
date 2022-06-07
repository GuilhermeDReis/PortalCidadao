using System;
using System.Collections.Generic;
using System.Text;

namespace FEESC.Model.CDL.VisaDevice
{
    public class FiscalizacaoDCDL
    {
        // Dados Fiscalizacao
        private int _id;
        private DateTime _dataCriacao;
        private int _status;
        private int _idAlvaraSanitario;
        private int _idLicencaTransporte;
        private int _controle;

        // Dados Processo
        private string _processo;
        private string _sinteseProcesso;
        private string _descricaoGrupo;
        private string _nomeAssunto;

        // Dados Pessoa
        private string _cpfCnpj;
        private string _nome;
        private string _nomeFantasia;
        private string _cmc;
        private string _atividade;

        // Dados Imovel
        private int _numeroCadastroImovel;
        private String _inscricaoCadastralImovel;

        // Dados Unidade de Avaliação
        private int _numeroUnidadeAvaliacao;
        private double _areaRealUnidadeAvaliacao;

        // Dados Veiculo (Licença Transporte)
        private string _placa;
        private string _modelo;
        private string _renavam;
        private string _nomeProprietario;

        // Endereço da Unidade de Avaliação / Endereço de demanda de denuncia/reclamação
        private string _enderecoDemanda;

        // Dados do Requerente de denuncia/reclamação
        private string _nomeReq;
        private string _enderecoReq;
        private string _telefoneReq;


        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public virtual System.DateTime DataCriacao
        {
            get { return this._dataCriacao; }
            set { this._dataCriacao = value; }
        }

        public int Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public int IdAlvaraSanitario
        {
            get { return _idAlvaraSanitario; }
            set { _idAlvaraSanitario = value; }
        }

        public int IdLicencaTransporte
        {
            get { return _idLicencaTransporte; }
            set { _idLicencaTransporte = value; }
        }

        public int Controle
        {
            get { return _controle; }
            set { _controle = value; }
        }

        public virtual string Processo
        {
            get { return this._processo; }
            set { this._processo = value; }
        }
        
        public string SinteseProcesso
        {
            get { return _sinteseProcesso; }
            set { _sinteseProcesso = value; }
        }

        public string DescricaoGrupo
        {
            get { return _descricaoGrupo; }
            set { _descricaoGrupo = value; }
        }

        public string NomeAssunto
        {
            get { return _nomeAssunto; }
            set { _nomeAssunto = value; }
        }

        public string CpfCnpj
        {
            get { return _cpfCnpj; }
            set { _cpfCnpj = value; }
        }

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        public string NomeFantasia
        {
            get { return _nomeFantasia; }
            set { _nomeFantasia = value; }
        }

        public string Cmc
        {
            get { return _cmc; }
            set { _cmc = value; }
        }

        public string Atividade
        {
            get { return _atividade; }
            set { _atividade = value; }
        }

        public int NumeroCadastroImovel
        {
            get { return _numeroCadastroImovel; }
            set { _numeroCadastroImovel = value; }
        }

        public String InscricaoCadastralImovel
        {
            get { return _inscricaoCadastralImovel; }
            set { _inscricaoCadastralImovel = value; }
        }

        public int NumeroUnidadeAvaliacao
        {
            get { return _numeroUnidadeAvaliacao; }
            set { _numeroUnidadeAvaliacao = value; }
        }

        public double AreaRealUnidadeAvaliacao
        {
            get { return _areaRealUnidadeAvaliacao; }
            set { _areaRealUnidadeAvaliacao = value; }
        }

        public string EnderecoDemanda
        {
            get { return _enderecoDemanda; }
            set { _enderecoDemanda = value; }
        }

        public string Placa
        {
            get { return _placa; }
            set { _placa = value; }
        }

        public string Modelo
        {
            get { return _modelo; }
            set { _modelo = value; }
        }

        public string Renavam
        {
            get { return _renavam; }
            set { _renavam = value; }
        }

        public string NomeProprietario
        {
            get { return _nomeProprietario; }
            set { _nomeProprietario = value; }
        }

        public string NomeReq
        {
            get { return _nomeReq; }
            set { _nomeReq = value; }
        }
        
        public string EnderecoReq
        {
            get { return _enderecoReq; }
            set { _enderecoReq = value; }
        }

        public string TelefoneReq
        {
            get { return _telefoneReq; }
            set { _telefoneReq = value; }
        }
    }
}
