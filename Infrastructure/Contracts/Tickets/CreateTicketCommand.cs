using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Contracts.Tickets
{
    public class CreateTicketCommand
    {
        [Required]
        [MaxLength(200)]
        public string Theme { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        public IFormFile? Screenshot { get; set; }
    }
}
