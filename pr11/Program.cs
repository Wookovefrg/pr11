using System.Diagnostics;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

var account = new BankAccount(
	accountNumber: "40817810099900000001",
	accountType: AccountType.Checking,
	holder: "Иван Петров",
	currency: "RUB",
	balance: 10000m);

Console.WriteLine("=== Упражнение 10.1: BankAccount и BankTransaction (свойства) ===");
Console.WriteLine($"Номер счёта (только чтение): {account.AccountNumber}");
Console.WriteLine($"Тип счёта (только чтение): {account.AccountType}");
Console.WriteLine($"Держатель (чтение/запись): {account.Holder}");
Console.WriteLine($"Баланс: {account.Balance} {account.Currency}\n");

account.Holder = "Иван Иванов";
Console.WriteLine($"Новый держатель: {account.Holder}\n");

// Тест условного метода: будет вызван только если определён символ условной компиляции DEBUG_ACCOUNT
account.DumpToScreen();

// Демонстрация пользовательских атрибутов
var rational = new RationalNumber(1, 2);
Console.WriteLine($"Рациональное число: {rational}");

// Вспомогательный вывод информации об атрибутах через отражение
PrintDeveloperInfo(typeof(RationalNumber));
PrintAuthorInfo(typeof(BankAccount));

static void PrintDeveloperInfo(Type t)
{
	var devAttributes = (DeveloperInfoAttribute[])t.GetCustomAttributes(typeof(DeveloperInfoAttribute), inherit: false);
	if (devAttributes.Length == 0)
	{
		Console.WriteLine($"[{t.Name}] DeveloperInfoAttribute: отсутствует");
		return;
	}
	foreach (var a in devAttributes)
	{
		var datePart = a.DevelopmentDate.HasValue ? $", дата: {a.DevelopmentDate.Value:yyyy-MM-dd}" : string.Empty;
		Console.WriteLine($"[{t.Name}] разработчик: {a.DeveloperName}{datePart}");
	}
}

static void PrintAuthorInfo(Type t)
{
	var authorAttributes = (AuthorInfoAttribute[])t.GetCustomAttributes(typeof(AuthorInfoAttribute), inherit: false);
	if (authorAttributes.Length == 0)
	{
		Console.WriteLine($"[{t.Name}] AuthorInfoAttribute: отсутствует");
		return;
	}
	foreach (var a in authorAttributes)
	{
		Console.WriteLine($"[{t.Name}] автор: {a.DeveloperName}, организация: {a.Organization}");
	}
}

public enum AccountType
{
	Checking,
	Savings,
	Deposit
}

[DeveloperInfo("Шилин Игорь", "2025-09-30")]
public sealed class RationalNumber
{
	public int Numerator { get; }
	public int Denominator { get; }

	public RationalNumber(int numerator, int denominator)
	{
		if (denominator == 0) throw new DivideByZeroException("Знаменатель не может быть равен нулю.");
		var sign = Math.Sign(denominator);
		numerator *= sign;
		denominator *= sign;
		var gcd = Gcd(Math.Abs(numerator), Math.Abs(denominator));
		Numerator = numerator / gcd;
		Denominator = denominator / gcd;
	}

	public override string ToString() => $"{Numerator}/{Denominator}";

	private static int Gcd(int a, int b)
	{
		while (b != 0)
		{
			var t = b;
			b = a % b;
			a = t;
		}
		return a;
	}
}

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class DeveloperInfoAttribute : Attribute
{
	public string DeveloperName { get; }
	public DateTime? DevelopmentDate { get; }

	public DeveloperInfoAttribute(string developerName)
	{
		DeveloperName = developerName ?? throw new ArgumentNullException(nameof(developerName));
	}

	public DeveloperInfoAttribute(string developerName, string developmentDate)
	{
		DeveloperName = developerName ?? throw new ArgumentNullException(nameof(developerName));
		if (DateTime.TryParse(developmentDate, out var date))
		{
			DevelopmentDate = date;
		}
	}
}

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = false)]
public sealed class AuthorInfoAttribute : Attribute
{
	public string DeveloperName { get; }
	public string Organization { get; }

	public AuthorInfoAttribute(string developerName, string organization)
	{
		DeveloperName = developerName ?? throw new ArgumentNullException(nameof(developerName));
		Organization = organization ?? throw new ArgumentNullException(nameof(organization));
	}
}

[AuthorInfo("Шилин Игорь", "ИМСИТ")]
public sealed class BankTransaction
{
	public DateTime Timestamp { get; }
	public decimal Amount { get; }
	public string? Description { get; }

	public BankTransaction(decimal amount, string? description = null)
	{
		Timestamp = DateTime.Now;
		Amount = amount;
		Description = description;
	}
}

[AuthorInfo("Студент", "Учебная организация")]
public sealed class BankAccount : IEquatable<BankAccount>
{
	public string AccountNumber { get; }
	public AccountType AccountType { get; }
	public string Holder { get; set; }

	public string Currency { get; }
	public decimal Balance { get; private set; }

	private readonly List<BankTransaction> _transactions = new();

	public BankAccount(string accountNumber, AccountType accountType, string holder, string currency, decimal balance)
	{
		AccountNumber = accountNumber ?? throw new ArgumentNullException(nameof(accountNumber));
		AccountType = accountType;
		Holder = holder ?? throw new ArgumentNullException(nameof(holder));
		Currency = currency ?? throw new ArgumentNullException(nameof(currency));
		Balance = balance;
	}

	public BankTransaction this[int index]
	{
		get => _transactions[index];
	}

	public int TransactionsCount => _transactions.Count;

	public void AddTransaction(BankTransaction transaction)
	{
		if (transaction is null) throw new ArgumentNullException(nameof(transaction));
		_transactions.Add(transaction);
		Balance += transaction.Amount;
	}

	[Conditional("DEBUG_ACCOUNT")]
	public void DumpToScreen()
	{
		Console.WriteLine("=== DumpToScreen (DEBUG_ACCOUNT) ===");
		Console.WriteLine($"Счёт: {AccountNumber}");
		Console.WriteLine($"Тип: {AccountType}");
		Console.WriteLine($"Держатель: {Holder}");
		Console.WriteLine($"Баланс: {Balance} {Currency}");
		Console.WriteLine($"Транзакций: {TransactionsCount}");
	}

	public override string ToString()
	{
		return $"{Holder}, Account: {AccountNumber} ({AccountType}), Balance: {Balance} {Currency}";
	}

	public bool Equals(BankAccount? other)
	{
		if (ReferenceEquals(null, other)) return false;
		if (ReferenceEquals(this, other)) return true;

		return string.Equals(AccountNumber, other.AccountNumber, StringComparison.Ordinal)
			&& string.Equals(Holder, other.Holder, StringComparison.Ordinal)
			&& string.Equals(Currency, other.Currency, StringComparison.Ordinal)
			&& AccountType == other.AccountType
			&& Balance == other.Balance;
	}
}
