using Application.Repositories.Interfaces;
using Domain.Model;
using Infrastructure.Contracts.Tickets;
using Infrastructure.Services;
using Microsoft.ApplicationInsights;

namespace Infrastructure.UseCases.Tickets
{
    public class CreateTicketUseCase(
       ITicketRepository _tickets,
       IUnitOfWork _uow,
       BlobStorageService _blobStorageService,
       OpenAIVisionService _computerVisionService,
       TelemetryClient _telemetry)
    {
        public async Task<CreateTicketResult> Execute(CreateTicketCommand command)
        {
            string sasLink = "";
            string? imageDescription = null;

            if (command.Screenshot != null)
            {
                try
                {
                    sasLink = await _blobStorageService.UploadFileAsync(command.Screenshot);
                    imageDescription = await _computerVisionService.DescribeScreenshotFromUrlAsync(sasLink);
                }
                catch (Exception ex)
                {
                    // log error
                    _telemetry.TrackException(ex, new Dictionary<string, string>
                    {
                        { "Operation",  "BlobUpload"              },
                        { "FileName",   command.Screenshot.FileName },
                        { "FileSize",   command.Screenshot.Length.ToString() },
                        { "TicketTheme", command.Theme             }
                    });
                }
            }

            var newTicket = Ticket.Create(command.Theme, command.Description, sasLink);

            if (!string.IsNullOrEmpty(imageDescription))
                newTicket.UpdateAIDescription(imageDescription);

            await _tickets.AddAsync(newTicket);
            await _uow.SaveChangesAsync();

            // custom event
            _telemetry.TrackEvent("TicketCreated", new Dictionary<string, string>
            {
                { "TicketId",    newTicket.Id.ToString()          },
                { "Theme",       newTicket.Theme ?? ""             },
                { "HasImage",    (!string.IsNullOrEmpty(sasLink)).ToString() },
                { "HasAIDesc",   (!string.IsNullOrEmpty(imageDescription)).ToString() },
                { "Status",      newTicket.Status.ToString()       },
                { "CreatedAt",   newTicket.CreatedAt.ToString("O") }
            });

            return new CreateTicketResult
            {
                Id = newTicket.Id,
                Theme = newTicket.Theme ?? "",
                Description = newTicket.Description,
                AIDescription = newTicket.AIDescription,
                ImageUrl = newTicket.ImageUrl,
                Status = newTicket.Status.ToString(),
                CreatedAt = newTicket.CreatedAt
            };
        }
    }
}
