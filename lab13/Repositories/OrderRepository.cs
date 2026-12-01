using lab13.Models;

namespace lab13.Repositories
{
    public class OrderRepository
    {
        private readonly List<Order> _orders = new List<Order>();
        private int _nextId = 1;

        public List<Order> GetAll()
        {
            return _orders;
        }

        public Order? GetById(int id)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }

        public Order Add(Order order)
        {
            order.Id = _nextId++;

            order.PaymentId = order.Id;
            order.Payment.Id = order.PaymentId;
            order.Payment.OrderId = order.Id;

            _orders.Add(order);

            return order;
        }

        public bool Update(int id, Order order)
        {
            int index = _orders.FindIndex(o => o.Id == id);

            if (index == -1)
                return false;

            order.Id = id;
            order.PaymentId = _orders[index].PaymentId;
            order.Payment.Id = order.PaymentId;
            order.Payment.OrderId = id;

            _orders[index] = order;

            return true;
        }

        public bool Delete(int id)
        {
            var order = GetById(id);

            if (order == null)
                return false;

            _orders.Remove(order);

            return true;
        }
    }
}