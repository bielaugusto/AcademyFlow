using System;
using AcademyFlow.Domain.Exceptions;
using static AcademyFlow.Domain.Enums.Enums;

namespace AcademyFlow.Domain.Entities
{
    public class Matricula
    {
        protected Matricula() { }

        public Guid Id { get; private set; }
        public Guid OrganizacaoId { get; private set; }
        public Guid UsuarioId { get; private set; }
        public Guid CursoId { get; private set; }
        public DateTime DataMatricula { get; private set; }
        public MatriculaStatus Status { get; private set; }

        public Matricula(Guid organizacaoId, Guid usuarioId, Guid cursoId)
        {
            Id = Guid.NewGuid();
            OrganizacaoId = organizacaoId;
            UsuarioId = usuarioId;
            CursoId = cursoId;
            DataMatricula = DateTime.UtcNow;
            Status = MatriculaStatus.Ativa;
        }
        public void Cancelar()
        {
            if (Status == MatriculaStatus.Concluida)
                throw new DominioException("Não é possível cancelar uma matrícula concluída.");

            Status = MatriculaStatus.Cancelada;
        }
        public void MarcarComoConcluida()
        {
            if (Status != MatriculaStatus.Ativa)
                throw new DominioException("Apenas matrículas ativas podem ser concluídas.");

            Status = MatriculaStatus.Concluida;
        }
    }
}