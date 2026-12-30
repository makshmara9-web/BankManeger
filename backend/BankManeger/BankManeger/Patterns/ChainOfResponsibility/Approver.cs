using System.Threading.Tasks;

namespace BankManeger.Patterns.ChainOfResponsibility
{
      public abstract class Approver
        {
            private Approver next;
            public Approver Setnext(Approver next)
            {
                this.next = next;
                return next;
            }

            public  string Handle(decimal sum, AdditionalInfoClient infoClient)
            {
                if (!CanApprov(sum,infoClient))
                {
                    return $"Кредит не может быть выдан нарушение в {Name}";
                }
                else if (next != null)
                {
                    next.Handle(sum, infoClient);
                    return next.Handle(sum,infoClient);
                }

                return $"Кредит успешно одобрен";
            }

            protected abstract string Name { get; }
            protected abstract bool CanApprov(decimal sum, AdditionalInfoClient infoClient);
        }

    }
