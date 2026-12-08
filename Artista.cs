using System;

namespace Exercicio3
{
    public class Artista
    {
        // Atributos privados
        private int id;
        private string nome;
        private string nacionalidade;

        // Construtor
        public Artista(int id, string nome, string nacionalidade)
        {
            this.id = id;
            this.nome = nome;
            this.nacionalidade = nacionalidade;
        }

        // Propriedades
        public int Id
        {
            get { return id; }
        }

        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }

        public string Nacionalidade
        {
            get { return nacionalidade; }
            set { nacionalidade = value; }
        }

        // Método
        public void Apresentar()
        {
            Console.WriteLine("ID: " + id);
            Console.WriteLine("Nome: " + nome);
            Console.WriteLine("Nacionalidade: " + nacionalidade);
        }
    }
}
