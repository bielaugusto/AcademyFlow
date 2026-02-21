using System;
using AcademyFlow.Domain.Exceptions;
using static AcademyFlow.Domain.Enums.Enums;

namespace AcademyFlow.Domain.Entities
{
    public class Modulo
    {
        private readonly List<Licao> _licoes = new();

        protected Modulo() { }

        public Guid Id { get; private set; }
        public Guid CursoId { get; private set; }
        public string Titulo { get; private set; } = null!;
        public int Ordem { get; private set; }
        public DateTime DataCriacao { get; private set; }

        public IReadOnlyCollection<Licao> Licoes => _licoes.AsReadOnly();

        public Modulo(Guid cursoId, string titulo, int ordem)
        {
            Id = Guid.NewGuid();
            CursoId = cursoId;
            DefinirTitulo(titulo);
            Ordem = ordem;
            DataCriacao = DateTime.UtcNow;
        }
        public void DefinirTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("Título do módulo é obrigatório.", nameof(titulo));
            Titulo = titulo.Trim();
        }

        public Licao AdicionarAula(string titulo, int ordem, TipoConteudoLicao tipo, string? textoConteudo = null, string? urlConteudo = null)
        {
            if (_licoes.Any(a => a.Ordem == ordem))
                throw new DominioException("Já existe uma lição com essa ordem neste módulo.");

            var licao = new Licao(Id, titulo, ordem, tipo, textoConteudo, urlConteudo);
            _licoes.Add(licao);
            return licao;
        }
    }
}
