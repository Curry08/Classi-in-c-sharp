using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classi1
{
    class Persona //pascal case (NomeClasse)
    {
        //_camel case (_nomeVariabile)
        private string _nome;
        private string _cognome;
        private int _eta;

        public Persona(/*es: string n, string c, int e (N.B.:I parametri non obligatori)*/)
        {
            //_nome = n;
            //_cognome = c;
            //_eta = e;
        }

        //Pascal Case per i nomi delle proprietà (NomeProprieta)
        public string Nome
        {
            get { return _nome; }
            set
            {
                if (value.Length == 0)
                {
                    throw new Exception("Il nome non può essere vuoto");
                }
                else { _nome = value; }
            }
        }
        public string Cognome
        {
            get { return _cognome; }
            set 
            {
                if(value.Length == 0)
                {
                    throw new Exception("Il cognome non può essere vuoto");
                }
                else { _cognome = value; }
            }
        }
        public int Eta
        {
            get { return _eta; }
            set 
            {
                if (value < 0)
                {
                    throw new Exception("L'età non può essere negativa");
                }
                else { _eta = value; }  
            }

        }

        override public string ToString()
        {
            return $"Ciao, mi chiamo {_nome} {_cognome} e ho {_eta} anni.\n";
        }

        //pascal case per i nomi dei metodi (NomeMetodo)
        //camel case per i nomi dei parametri (nomeParametro)
        public void BuonCompleanno()
        {
            _eta++;
            Console.WriteLine($"Tanti auguri {_nome} {_cognome}, ora hai {_eta} anni!\n");
        }
        public static Persona Parse(string s)
        {
            string[] parti = s.Split(',');
            if (parti.Length != 3)
            {
                throw new Exception("Stringa non valida");
            }
            else
            {
                Persona p = new Persona();
                p.Nome = parti[0];
                p.Cognome = parti[1];
                p.Eta = int.Parse(parti[2]);
                return p;
            }
        }
    }

    
}
