interface IOrder
{
	void ProcessOrder();
	void CalculateTotal();
	void GenerateInvoice();
}




class PhysicalOrder : IOrder
{
	public void ProcessOrder() { Console.WriteLine("отправляем физический товар"); }
	public void CalculateTotal() { Console.WriteLine("цена + доставка  5000 тг"); }


	public void GenerateInvoice() { Console.WriteLine("счёт физический товар"); }
}

class DigitalOrder : IOrder
{


	public void ProcessOrder() { Console.WriteLine("отправ ссылку на скачивание"); }
	public void CalculateTotal() { Console.WriteLine("цена 1000 тг"); }
	public void GenerateInvoice() { Console.WriteLine("счет  цифровой товар"); }
}

class SubscriptionOrder : IOrder
{
	public void ProcessOrder() { Console.WriteLine("Активируем подписку"); }
	public void CalculateTotal() { Console.WriteLine("Подписка = 500 тг/месяц"); }
	public void GenerateInvoice() { Console.WriteLine("Счёт: подписка"); }
}

class OrderFactory
{
	public static IOrder CreateOrder(string type)
	{
		if (type == "physic") return new PhysicalOrder();
		if (type == "digital") return new DigitalOrder();
		if (type == "subscribe") return new SubscriptionOrder();
		
	}
}

class Program
{
	static void Main()
	{
		string[] types = { "physic", "digital", "subscribe" };

		foreach (var type in types)
		{
			Console.WriteLine($"\n Заказ: {type}");
			IOrder order = OrderFactory.CreateOrder(type);
			order.ProcessOrder();
			order.CalculateTotal();
			order.GenerateInvoice();
		}
	}
}


