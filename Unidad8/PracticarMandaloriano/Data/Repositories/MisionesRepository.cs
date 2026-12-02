using System;
using System.Collections.Generic;
using System.Text;
using Data.DataSources;
using Domain.Entities;
using Domain.Interfaces.Repositories;

namespace Data.Repositories
{
    public class MisionesRepository: IMisionesRepository
    {
        private readonly MisionesDataSource _dataSource;

        public MisionesRepository(MisionesDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        public List<Mision> GetMisiones()
        {
            return _dataSource.GetMisiones();
        }

        public Mision? GetMisionById(int id)
        {
          return _dataSource.GetMisiones().FirstOrDefault(m => m.Id == id);
        }
    }
}
