using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IPeopleListUseCase
    {
        List<Persona> getPeopleList();
    }
}
