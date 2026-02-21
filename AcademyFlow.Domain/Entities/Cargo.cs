using System;

namespace AcademyFlow.Domain.Entities
{
    public class Cargo
    {
        protected Cargo() { }

        public Guid Id { get; private set; }
        public Guid? OrganizacaoId { get; private set; }
        public string Nome { get; private set; } = null!;
        public string? Permissoes { get; private set; }
        public bool Ativo { get; private set; }
        public DateTime DataCriacao { get; private set; }

        public Cargo(string nome, string? permissoes = null, Guid? organizacaoId = null)
        {
            Id = Guid.NewGuid();
            OrganizacaoId = organizacaoId;
            DefinirNome(nome);
            Permissoes = permissoes;
            Ativo = true;
            DataCriacao = DateTime.UtcNow;
        }

        public void DefinirNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do cargo é obrigatório.", nameof(nome));
            Nome = nome.Trim();
        }

        public void DefinirPermissoes(string? permissoes)
        {
            Permissoes = permissoes;
        }

        public void Ativar() => Ativo = true;
        public void Inativar() => Ativo = false;
    }
}
