using DarbarAndCo.Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace DarbarAndCo.API.Repositories
{
    public interface ICategoryRepository
    {
        Task AddAsync(Category category);
    }
}
