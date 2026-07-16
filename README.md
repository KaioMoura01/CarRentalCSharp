# CarRental

Aplicação de console em C# (.NET 10) para locação de veículos. Projeto de estudo
com foco em orientação a objetos: interfaces, injeção de dependência e
separação em camadas (entidades e serviços).

## Funcionalidades

- Registrar uma locação com modelo do veículo, data/hora de retirada e devolução.
- Calcular o pagamento básico por hora (locações de até 12h) ou por dia,
  sempre arredondando para cima.
- Calcular o imposto via `ITaxService` — a implementação `BrazilTaxServices`
  aplica 20% para valores até 100.00 e 15% acima disso.
- Gerar a fatura (`Invoice`) com pagamento básico, imposto e total.
- Validação de entrada (texto obrigatório, números e datas) com nova
  tentativa em caso de valor inválido.

## Estrutura

```
CarRental/
├── Program.cs                    # Fluxo do console: leitura de dados e exibição da fatura
├── Entities/
│   ├── Vehicle.cs                # Veículo (modelo)
│   ├── CarRental.cs              # Locação (datas, veículo, fatura)
│   └── Invoice.cs                # Fatura (pagamento básico, imposto, total)
├── Interfaces/
│   └── ITaxService.cs            # Contrato de cálculo de imposto
├── Services/
│   ├── RentalService.cs          # Cálculo do pagamento e geração da fatura
│   └── BrazilTaxServices.cs      # Regra de imposto do Brasil (20% / 15%)
└── Misc/
    └── Utils.cs                  # Leitura/validação de entrada e formatação de moeda
```

## Como executar

Requer o SDK do .NET 10.

```bash
dotnet run --project CarRental
```

## Exemplo de uso

```
Enter rental car
CarModel: Civic
Pickup (dd/MM/yyyy) hh:mm: 15/07/2026 10:00
Return (dd/MM/yyyy) hh:mm: 15/07/2026 14:30
Enter price per hour: 10.00
Enter price per day: 130.00

INVOICE:
BasicPayment: 50.00
Tax: 10.00
TotalPayment: 60.00
```
