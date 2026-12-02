using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces.Misiones;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Application.UseCases.MisionesUseCases
{
    public class GetMisionesUseCase: IGetMisionesUseCase
    {
        private readonly IMisionesRepository _repositorio;

        public GetMisionesUseCase(IMisionesRepository repositorio)
        {
            _repositorio = repositorio;
        }

        public List<Mision> Execute()
        {
            if (DateTime.Now.Hour < 8)
            {
                return new List<Mision>();
            }

            return _repositorio.GetMisiones();
        }
    }
}
