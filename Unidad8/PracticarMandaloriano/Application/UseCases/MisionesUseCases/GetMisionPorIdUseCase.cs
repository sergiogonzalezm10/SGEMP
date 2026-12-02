using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces.Misiones;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.MisionesUseCases
{
    public class GetMisionPorIdUseCase : IGetMisionPorIdUseCase
    {
        private readonly IMisionesRepository _repositorio;
        public GetMisionPorIdUseCase(IMisionesRepository repositorio)
        {
            _repositorio = repositorio;
        }
        public Mision? Execute(int id)
        {
            if ( DateTime.Now.Hour < 8)
            {
                return null;
            }

            return _repositorio.GetMisionById(id);
        }
    }
}
