using FEESC.Model.CDL.Cartografia.Consultas.Estabelecer;
using FEESC.Model.Interfaces.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace FEESC.Model.Commands.Input.CadastroPessoa
{
    public class CadastroPessoaCommand : ICommand
    {
        public string TipoPessoa { get; set; }
        public string Nome { get; set; }
        public string Email { get; set; }
        public string Telefone { get; set; }
        public string Fax { get; set; }
        public string Cpf { get; set; }
        public string NomeMae { get; set; }
        public string Rg { get; set; }
        public string OrgaoExpedidor { get; set; }
        public string Cnpj { get; set; }
        public string NomeFantasia{ get; set; }
        public string DescLogradouro { get; set; }
        public string DescEstado { get; set; }
        public string DescMunicipio { get; set; }
        public string Complemento { get; set; }
        
        
        public string Cep { get; set; }
        public string Numero { get; set; }
        public string DescBairro { get; set; }
        public string Ibge { get; set; }
        


        public bool Valido()
        {
            throw new NotImplementedException();
        }
    }
}