using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.IRepositories
{
    public interface IPersonRepository
    {
        clsPersona GetPersonaById(int id);

        List<clsDepartamento> GetAllDepartaments();

        int addPersona(clsPersona persona);
        int updatePersona(clsPersona persona);

        int deletePersona(int id);
    }
}
