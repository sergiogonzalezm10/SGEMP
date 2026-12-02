using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entities;
using Domain.Interfaces;

namespace Data.Repositories
{
    public class PeopleRepository100 : IPeopleRepository
    {
        public List<Persona> getPeopleListRep()
        {
            var lista = new List<Persona>();
            for (int i = 1; i <= 100; i++)
            {
                lista.Add(new Persona(i, $"Nombre {i}", $"Apellido {i}", new DateTime(1990, 1, 1), $"Calle Falsa {i}", $"600000{i:D3}"));
            }
            return lista;
        }
    }
}