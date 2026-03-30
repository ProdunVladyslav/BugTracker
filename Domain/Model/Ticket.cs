using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model
{
    public enum TicketStatus
    {
        Open,
        InProgress,
        Closed
    }

    public class Ticket
    {
        public Guid Id { get; private set; }
        public string? Theme { get; private set; }
        public string? Description { get; private set; }
        public string? ImageUrl { get; private set; }
        public TicketStatus Status { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public string? AIDescription { get; private set; }

        private Ticket() { }

        public static Ticket Create(string theme, string? description = null, string? imageUrl = null)
        {
            if (string.IsNullOrWhiteSpace(theme))
                throw new ArgumentException("Theme is required.", nameof(theme));

            return new Ticket
            {
                Id = Guid.NewGuid(),
                Theme = theme,
                Description = description,
                ImageUrl = imageUrl,
                Status = TicketStatus.Open,
                CreatedAt = DateTime.UtcNow
            };
        }

        // domain methods
        public void UpdateTheme(string theme)
        {
            if (string.IsNullOrWhiteSpace(theme))
                throw new ArgumentException("Theme cannot be empty.", nameof(theme));

            EnsureNotClosed();

            Theme = theme;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateDescription(string? description)
        {
            EnsureNotClosed();

            Description = description;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateImageUrl(string? imageUrl)
        {
            EnsureNotClosed();

            ImageUrl = imageUrl;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateAIDescription(string? aiDescription)
        {
            EnsureNotClosed();
            AIDescription = aiDescription;
            UpdatedAt = DateTime.UtcNow;
        }

        public void StartProgress()
        {
            if (Status != TicketStatus.Open)
                throw new InvalidOperationException(
                    $"Cannot start progress on a ticket that is '{Status}'.");

            Status = TicketStatus.InProgress;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Close()
        {
            if (Status == TicketStatus.Closed)
                throw new InvalidOperationException("Ticket is already closed.");

            Status = TicketStatus.Closed;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Reopen()
        {
            if (Status != TicketStatus.Closed)
                throw new InvalidOperationException("Only closed tickets can be reopened.");

            Status = TicketStatus.Open;
            UpdatedAt = DateTime.UtcNow;
        }

        private void EnsureNotClosed()
        {
            if (Status == TicketStatus.Closed)
                throw new InvalidOperationException("Cannot modify a closed ticket.");
        }
    }
}
