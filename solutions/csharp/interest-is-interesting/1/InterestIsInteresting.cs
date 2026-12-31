static class SavingsAccount
{
    private const decimal _taxaSaldoNegativo = 3.213m;
    private const decimal _taxaSaldoPositivoMenor1000 = 0.5m;
    private const decimal _taxaSaldoPositivoMaior1000Menor5000 = 1.621m;
    private const decimal _taxaSaldoPositivoMaior5000 = 2.475m;

    private static decimal InterestRatePercent(decimal balance) => balance switch
    {
        < 0 => _taxaSaldoNegativo / 100,
        >= 0 and < 1000 => _taxaSaldoPositivoMenor1000 / 100,
        >= 1000 and < 5000 => _taxaSaldoPositivoMaior1000Menor5000 / 100,
        _ => _taxaSaldoPositivoMaior5000 / 100,
    };

    public static float InterestRate(decimal balance) => balance switch
    {
        < 0 => (float)_taxaSaldoNegativo,
        >= 0 and < 1000 => (float)_taxaSaldoPositivoMenor1000,
        >= 1000 and < 5000 => (float)_taxaSaldoPositivoMaior1000Menor5000,
        _ => (float)_taxaSaldoPositivoMaior5000,
    };

    public static decimal Interest(decimal balance) => balance * InterestRatePercent(balance);

    public static decimal AnnualBalanceUpdate(decimal balance)
    {
        return balance + Interest(balance);
    }

    public static int YearsBeforeDesiredBalance(decimal balance, decimal targetBalance)
    {
        var years = 0;

        while (balance < targetBalance)
        {
            balance = AnnualBalanceUpdate(balance);
            years++;
        }

        return years;
    }
}
