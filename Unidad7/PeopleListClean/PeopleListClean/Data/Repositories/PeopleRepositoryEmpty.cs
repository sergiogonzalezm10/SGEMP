using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Repositories
{
    public class PeopleRepositoryEmpty : IPeopleRepository
    {
        public List<Persona> getPeopleListRep()
        {
            return new List<Persona>();
        }
    }
}