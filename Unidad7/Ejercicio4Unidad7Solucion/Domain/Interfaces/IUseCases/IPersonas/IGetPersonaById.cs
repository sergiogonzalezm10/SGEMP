using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.IUseCases.IPersonas
{
    public interface IGetPersonaById
    {
        clsPersona execute(int id);
    }
}
