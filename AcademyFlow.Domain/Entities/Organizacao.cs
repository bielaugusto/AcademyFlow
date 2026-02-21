using AcademyFlow.Domain.Enums;
using System;
using static AcademyFlow.Domain.Enums.Enums;

namespace AcademyFlow.Domain.Entities
{
    public class Organizacao
    {
        protected Organizacao() { }

        public Guid Id { get; private set; }
        public string Nome { get; private set; } = null!;
        public string? Plano { get; private set; }
        public OrganizacaoStatus Status { get; private set; }
        public DateTime DataCriacao { get; private set; }

        public Organizacao(string nome, string? plano = null)
        {
            Id = Guid.NewGuid();
            Nome = nome;
            Plano = plano;
            Status = OrganizacaoStatus.Ativa;
            DataCriacao = DateTime.UtcNow;
        }

        public void DefinirNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome da organização é obrigatório.", nameof(nome));

            Nome = nome.Trim();
        }

        public void AlterarPlano(string? plano)
        {
            Plano = plano;
        }

        public void Ativar() => Status = OrganizacaoStatus.Ativa;
        public void Inativar() => Status = OrganizacaoStatus.Inativa;
    }
}
