using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace APPGESTOR_CSHARP
{
    public class CredenciaisOperador
    {
        public string Operador {  get; set; }
        public string Senha { get; set; }


        public CredenciaisOperador(string NomeOperador, string SenhaOperador)
        {
            Operador = NomeOperador;

            Senha = SenhaOperador;
        }

        public bool VerificaCredenciais()
        {
            return Operador == "Nataí" && Senha == "1234";
        }


    }
}
