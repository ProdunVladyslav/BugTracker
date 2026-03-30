using Application.Repositories.Interfaces;
using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Repositories.Implementation
{
    public class TicketRepository(AppDbContext context) : GenericRepository<Ticket>(context), ITicketRepository
    {
    }
}
