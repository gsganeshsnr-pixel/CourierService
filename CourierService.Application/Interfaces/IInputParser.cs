using CourierService.Application.Models;

namespace CourierService.Application.Interfaces;

public interface IInputParser
{
    ParsedInput Parse(string[] lines);
}

