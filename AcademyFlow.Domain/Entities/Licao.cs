using AcademyFlow.Domain.Enums;
using System;
using static AcademyFlow.Domain.Enums.Enums;

namespace AcademyFlow.Domain.Entities
{
    public class Licao
    {
        protected Licao() { }

        public Guid Id { get; private set; }
        public Guid ModuloId { get; private set; }
        public string Titulo { get; private set; } = null!;
        public int Ordem { get; private set; }
        public TipoConteudoLicao TipoConteudo { get; private set; }
        public string? TextoConteudo { get; private set; }
        public string? UrlConteudo { get; private set; }
        public DateTime DataCriacao { get; private set; }

        public Licao(Guid moduloId, string titulo, int ordem, TipoConteudoLicao tipoConteudo, string? textoConteudo = null, string? urlConteudo = null)
        {
            Id = Guid.NewGuid();
            ModuloId = moduloId;
            DefinirTitulo(titulo);
            Ordem = ordem;
            TipoConteudo = tipoConteudo;
            TextoConteudo = textoConteudo;
            UrlConteudo = urlConteudo;
            DataCriacao = DateTime.UtcNow;
        }

        public void DefinirTitulo(string titulo)
        {
            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("Título da aula é obrigatório.", nameof(titulo));

            Titulo = titulo.Trim();
        }
        public void DefinirConteudoTexto(string texto)
        {
            TipoConteudo = TipoConteudoLicao.Texto;
            TextoConteudo = texto;
            UrlConteudo = null;
        }
        public void DefinirConteudoLink(TipoConteudoLicao tipo, string url)
        {
            if (tipo != TipoConteudoLicao.Video && tipo != TipoConteudoLicao.Link)
                throw new ArgumentException("Tipo inválido para conteúdo baseado em URL.", nameof(tipo));

            TipoConteudo = tipo;
            UrlConteudo = url;
            TextoConteudo = null;
        }
    }
}
