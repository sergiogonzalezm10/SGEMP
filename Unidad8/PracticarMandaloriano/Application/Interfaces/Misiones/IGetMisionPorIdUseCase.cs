using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.Interfaces.Misiones
{
    public interface IGetMisionPorIdUseCase
    {
        Mision? Execute(int id);
    }
}
