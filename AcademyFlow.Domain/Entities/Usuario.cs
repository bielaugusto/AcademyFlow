using System;

namespace AcademyFlow.Domain.Entities
{
    public class Usuario
    {
        protected Usuario() { }
        public Guid Id { get; private set; }
        public Guid OrganizacaoId { get; private set; }
        public Guid CargoId { get; private set; }
        public string Nome { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public string SenhaHash { get; private set; } = null!;
        public bool Ativo { get; private set; }
        public DateTime DataCriacao { get; private set; }
        public Usuario(Guid organizacaoId, Guid cargoId, string nome, string email, string senhaHash)
        {
            Id = Guid.NewGuid();
            OrganizacaoId = organizacaoId;
            CargoId = cargoId;

            DefinirNome(nome);
            DefinirEmail(email);
            DefinirSenhaHash(senhaHash);

            Ativo = true;
            DataCriacao = DateTime.UtcNow;
        }
        public void DefinirNome(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome do usuário é obrigatório.", nameof(nome));
            Nome = nome.Trim();
        }
        public void DefinirEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email do usuário é obrigatório.", nameof(email));
            Email = email.Trim();
            // Validações de formato podem ser adicionadas depois
        }
        public void DefinirSenhaHash(string senhaHash)
        {
            if (string.IsNullOrWhiteSpace(senhaHash))
                throw new ArgumentException("Hash de senha é obrigatório.", nameof(senhaHash));

            SenhaHash = senhaHash;
        }

        public void AlterarCargo(Guid novoCargoId)
        {
            CargoId = novoCargoId;
        }

        public void Ativar() => Ativo = true;
        public void Inativar() => Ativo = false;
    }
}
