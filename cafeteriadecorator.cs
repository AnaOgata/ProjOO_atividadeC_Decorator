using System;

abstract class Bebida
{
    public abstract string Descricao { get; }
    public abstract double Custo();

    public override string ToString() =>
        $"{Descricao} => R$ {Custo():F2}";
}

class CafeExpresso : Bebida
{
    public override string Descricao => "Café Expresso";
    public override double Custo()   => 5.00;
}

class Cappuccino : Bebida
{
    public override string Descricao => "Cappuccino";
    public override double Custo()   => 7.00;
}

class Cha : Bebida
{
    public override string Descricao => "Chá";
    public override double Custo()   => 4.00;
}

abstract class BebidaDecorator : Bebida
{
    protected readonly Bebida _bebida;

    protected BebidaDecorator(Bebida bebida)
    {
        _bebida = bebida;
    }
}

class Leite : BebidaDecorator
{
    public Leite(Bebida bebida) : base(bebida) { }

    public override string Descricao => _bebida.Descricao + " + Leite";
    public override double Custo()   => _bebida.Custo() + 1.50;
}

class Chantilly : BebidaDecorator
{
    public Chantilly(Bebida bebida) : base(bebida) { }

    public override string Descricao => _bebida.Descricao + " + Chantilly";
    public override double Custo()   => _bebida.Custo() + 2.00;
}

class Canela : BebidaDecorator
{
    public Canela(Bebida bebida) : base(bebida) { }

    public override string Descricao => _bebida.Descricao + " + Canela";
    public override double Custo()   => _bebida.Custo() + 0.50;
}

class CaldaChocolate : BebidaDecorator
{
    public CaldaChocolate(Bebida bebida) : base(bebida) { }

    public override string Descricao => _bebida.Descricao + " + Calda de Chocolate";
    public override double Custo()   => _bebida.Custo() + 2.50;
}

class Program
{
    static void Main()
    {
        Console.WriteLine("======================================");
        Console.WriteLine("   Bem-vindo à Cafeteria Decorator!  ");
        Console.WriteLine("======================================\n");

        Bebida pedido1 = new CafeExpresso();
        Console.WriteLine("Pedido 1: " + pedido1);

        Bebida pedido2 = new CafeExpresso();
        pedido2 = new Leite(pedido2);
        pedido2 = new Chantilly(pedido2);
        Console.WriteLine("Pedido 2: " + pedido2);

        Bebida pedido3 = new Cha();
        pedido3 = new Leite(pedido3);
        pedido3 = new Canela(pedido3);
        Console.WriteLine("Pedido 3: " + pedido3);

        Bebida pedido4 = new Cappuccino();
        pedido4 = new Chantilly(pedido4);
        pedido4 = new CaldaChocolate(pedido4);
        pedido4 = new Canela(pedido4);
        Console.WriteLine("Pedido 4: " + pedido4);

        Bebida pedido5 = new CafeExpresso();
        pedido5 = new Leite(pedido5);
        pedido5 = new Chantilly(pedido5);
        pedido5 = new Canela(pedido5);
        pedido5 = new CaldaChocolate(pedido5);
        Console.WriteLine("Pedido 5: " + pedido5);

        Console.WriteLine("\n======================================");
        Console.WriteLine("  Obrigado pela preferência! Volte sempre!");
        Console.WriteLine("======================================");
    }
}
