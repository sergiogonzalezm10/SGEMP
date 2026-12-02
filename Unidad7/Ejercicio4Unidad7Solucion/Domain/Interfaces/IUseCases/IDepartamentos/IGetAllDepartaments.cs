using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces.IUseCases.IDepartamentos
{
    public interface IGetAllDepartaments
    {
        List<clsDepartamento> execute();
    }
}