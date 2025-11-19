namespace BankDepositConsoleApp.Models
{
    // partial – часть 1: защищённые поля и свойства
    public partial class DepositAccount : Account
    {
        // защищённые поля
        protected decimal annualRate;
        protected DateTime openedOn;

        // свойства доступа
        public decimal AnnualRate => annualRate;
        public DateTime OpenedOn => openedOn;

        // основной конструктор
        public DepositAccount(int id, string title, decimal initial, decimal annualRate, DateTime openedOn)
            : base(id, title, initial)
        {
            this.annualRate = annualRate;
            this.openedOn = openedOn;
        }
    }
}
