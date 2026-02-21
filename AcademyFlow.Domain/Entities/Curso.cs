using AcademyFlow.Domain.Enums;
using AcademyFlow.Domain.Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using static AcademyFlow.Domain.Enums.Enums;

namespace AcademyFlow.Domain.Entities
{
    public class Curso
    {
        private readonly List<Modulo> _modulos = new();
        
        protected Curso() { }

        public Guid Id { get; private set; }
        public Guid OrganizacaoId { get; private set; }
        public string Nome { get; private set; } = null!;
        public string? Descricao { get; private set; }
        public string? Categoria { get; private set; }
        public CursoStatus Status { get; private set; }
        public DateTime DataCriacao { get; private set; }

        public IReadOnlyCollection<Modulo> Modulos => _modulos.AsReadOnly();

        public Curso(Guid organizacaoId, string nome, string? descricao = null, string? categoria = null)
        {
            Id = Guid.NewGuid();
            OrganizacaoId = organizacaoId;
            DefinirNome(nome);
            Descricao = descricao;
            Categoria = categoria;
            Status = CursoStatus.Rascunho;
            DataCriacao = DateTime.UtcNow;
        }
        public void DefinirNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do curso é obrigatório.", nameof(nome));
            Nome = nome.Trim();
        }

        public void DefinirDescricao(string? descricao)
        {
            Descricao = descricao;
        }
        public void DefinirCategoria(string? categoria)
        {
            Categoria = categoria;
        }
        public Modulo AdicionarModulo(string titulo, int ordem)
        {
            if (_modulos.Any(m => m.Titulo.Equals(titulo, StringComparison.OrdinalIgnoreCase)))
                throw new DominioException($"Já existe um módulo com o título '{titulo}' neste curso.");

            var modulo = new Modulo(this.Id, titulo, ordem);
            _modulos.Add(modulo);
            return modulo;
        }
        public void Publicar()
        {
            if (!_modulos.Any() || _modulos.Any(m => !m.Licoes.Any()))
                throw new DominioException("Não é possível publicar o curso sem módulos e aulas. Certifique-se de que ele possui módulos e aulas.");

            Status = CursoStatus.Publicado;
        }
        public void Inativar()
        {
            Status = CursoStatus.Inativo;
        }
    }
}
