using DictionaryService.Contracts.Locations.UpdateLocation;
using Shared.Core.Abstractions;

namespace DictionaryService.Application.Locations.Commands.UpdateLocation;

public record UpdateLocationCommand(Guid Id, UpdateLocationRequest Request) : ICommand;
