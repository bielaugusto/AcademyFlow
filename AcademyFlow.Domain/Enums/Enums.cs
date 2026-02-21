using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademyFlow.Domain.Enums
{
    public class Enums
    {
        public enum OrganizacaoStatus : byte
        {
            Inativa = 0,
            Ativa = 1
        }
        public enum CursoStatus : byte
        {
            Rascunho = 0,
            Publicado = 1,
            Inativo = 2
        }
        public enum MatriculaStatus : byte
        {
            Ativa = 0,
            Cancelada = 1,
            Concluida = 2
        }
        public enum TipoConteudoLicao : byte
        {
            Texto = 0,
            Video = 1,
            Link = 2
            // Futuro: Pdf = 3, Quiz = 4, etc.
        }
    }
}
