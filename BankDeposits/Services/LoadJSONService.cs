using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using BankDeposits.Models;

namespace BankDeposits.Services;

public class LoadJSONService : ILoadInterface
{
    public string FileExtension => ".json";
    public string FileFilter => "JSON files (*.json)|*.json";

    public async Task<(List<Client> clients, List<Vklad> vklads, List<Account> accounts)> LoadAsync(string filePath)
    {
        var json = await File.ReadAllTextAsync(filePath);
        var data = JsonSerializer.Deserialize<JsonData>(json);

        var clients = new List<Client>();
        var vklads = new List<Vklad>();
        var accounts = new List<Account>();

        if (data?.вклады != null)
        {
            foreach (var v in data.вклады)
            {
                vklads.Add(new Vklad
                {
                    Id = v.код,
                    Name = v.наименование,
                    TermMonths = v.срок_месяцев,
                    Rate = v.ставка
                });
            }
        }

        if (data?.клиенты != null)
        {
            foreach (var c in data.клиенты)
            {
                var parts = c.фио.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                clients.Add(new Client
                {
                    Id = c.код,
                    LastName = parts.Length > 0 ? parts[0] : "",
                    FirstName = parts.Length > 1 ? parts[1] : "",
                    MiddleName = parts.Length > 2 ? parts[2] : null,
                    Passport = c.паспорт,
                    Address = c.адрес,
                    Phone = c.телефон
                });
            }
        }

        if (data?.счета != null)
        {
            foreach (var a in data.счета)
            {
                accounts.Add(new Account
                {
                    Id = a.номер,
                    ClientId = a.код_клиента,
                    VkladId = a.код_вклада,
                    OpenDate = DateTime.Parse(a.дата_открытия),
                    CloseDate = string.IsNullOrEmpty(a.дата_закрытия) ? null : DateTime.Parse(a.дата_закрытия),
                    Amount = a.сумма
                });
            }
        }

        return (clients, vklads, accounts);
    }

    public async Task SaveAsync(string filePath, List<Client> clients, List<Vklad> vklads, List<Account> accounts)
    {
        var data = new JsonData
        {
            вклады = vklads.ConvertAll(v => new JsonVklad
            {
                код = v.Id,
                наименование = v.Name,
                срок_месяцев = v.TermMonths,
                ставка = v.Rate
            }),
            клиенты = clients.ConvertAll(c => new JsonClient
            {
                код = c.Id,
                фио = c.FullName,
                паспорт = c.Passport,
                адрес = c.Address,
                телефон = c.Phone
            }),
            счета = accounts.ConvertAll(a => new JsonAccount
            {
                номер = a.Id,
                код_клиента = a.ClientId,
                код_вклада = a.VkladId,
                дата_открытия = a.OpenDate.ToString("yyyy-MM-dd"),
                дата_закрытия = a.CloseDate?.ToString("yyyy-MM-dd"),
                сумма = a.Amount
            })
        };

        var json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(filePath, json);
    }

    private class JsonData
    {
        public List<JsonVklad> вклады { get; set; } = new();
        public List<JsonClient> клиенты { get; set; } = new();
        public List<JsonAccount> счета { get; set; } = new();
    }

    private class JsonVklad
    {
        public int код { get; set; }
        public string наименование { get; set; } = string.Empty;
        public int срок_месяцев { get; set; }
        public double ставка { get; set; }
    }

    private class JsonClient
    {
        public int код { get; set; }
        public string фио { get; set; } = string.Empty;
        public string паспорт { get; set; } = string.Empty;
        public string адрес { get; set; } = string.Empty;
        public string телефон { get; set; } = string.Empty;
    }

    private class JsonAccount
    {
        public int номер { get; set; }
        public int код_клиента { get; set; }
        public int код_вклада { get; set; }
        public string дата_открытия { get; set; } = string.Empty;
        public string? дата_закрытия { get; set; }
        public decimal сумма { get; set; }
    }
}
