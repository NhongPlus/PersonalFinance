using System;
using System.IO;
namespace PersonalFinanceAPI.DTOs;

public class CreateWalletDto
{
    public string Name { get; set; } = string.Empty;
    public string Balance { get; set; } = string.Empty;
}