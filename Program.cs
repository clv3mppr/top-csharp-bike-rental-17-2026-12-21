using System;
using System.Text;
Console.OutputEncoding = Encoding.UTF8;
Rental bike = new Rental();
Rental electric = new ElectricRental();
Rental[] tariffs = { bike, electric, new ChildRental() };
int[] durations = { -1, 0, 1, 3 };
Console.WriteLine("Часы    Обычный    Со шлемом    Электро    Со шлемом    Детский    Со шлемом");
foreach (int hours in durations) {
    Console.Write($"{hours,5}");
    foreach (Rental tariff in tariffs) Console.Write($"{tariff.Cost(hours),11}{tariff.Cost(hours, true),12}");
    Console.WriteLine();
}
Console.WriteLine($"Два часа со шлемом: {bike.Cost(2,true)}");
Receipt a = new Receipt(bike.Cost(3,true));
Receipt b = new Receipt(electric.Cost(1));
Receipt sum = a+b;
Console.WriteLine($"Первый чек     {a.Amount}\nВторой чек     {b.Amount}\nОбщая сумма    {sum.Amount}");
class Rental {
    public const int HourRate = 120;
    public virtual int Cost(int hours) { if(hours<=0)return 0; return checked(hours*HourRate); }
    public int Cost(int hours,bool helmet) {
        if(hours<=0)return 0;
        // Виртуальный вызов подхватывает тариф потомка; шлем начисляется один раз на заказ.
        return checked(Cost(hours)+(helmet?50:0));
    }
}
class ElectricRental:Rental {
    public override int Cost(int hours) { if(hours<=0)return 0;return checked(base.Cost(hours)+hours*40); }
}
class ChildRental:Rental {
    public override int Cost(int hours) { if(hours<=0)return 0;return checked(90+(hours-1)*60); }
}
class Receipt {
    public int Amount {get;}
    public Receipt(int amount) { Amount=amount; }
    // Новый объект: исходные чеки сохраняют суммы 410 и 160.
    public static Receipt operator +(Receipt a,Receipt b) { return new Receipt(checked(a.Amount+b.Amount)); }
}
