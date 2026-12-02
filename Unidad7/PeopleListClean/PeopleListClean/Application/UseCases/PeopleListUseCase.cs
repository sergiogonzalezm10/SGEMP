using System;
using System.Collections.Generic;
using System.Text;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.UseCases
{
    public class PeopleListUseCase : IPeopleListUseCase
    {
        private readonly IPeopleRepository _peopleListRepository;

        public PeopleListUseCase(IPeopleRepository peopleRepository)
        {
            _peopleListRepository = peopleRepository;
        }

        public List<Persona> getPeopleList()
        {
            return _peopleListRepository.getPeopleListRep();
        }
    }
}