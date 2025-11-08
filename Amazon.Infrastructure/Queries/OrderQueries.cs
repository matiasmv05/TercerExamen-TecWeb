using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Amazon.Infrastructure.Queries
{
    public static class OrderQueries
    {
        public static string OrderQuerySqlServer = @"
            SELECT o.Id, o.UserId, o.TotalAmount, o.CreatedAt,
                   oi.Id AS OrderItemId, oi.OrderId, oi.ProductId, oi.Quantity, oi.UnitPrice,
                   p.Id AS ProductId, p.Name, p.Description, p.Price, p.Stock, p.Category, p.SellerId, p.ImageUrl, p.CreatedAt,
                   u.Id AS UserId, u.Name AS UserName, u.Email, u.Billetera, u.CreatedAt AS UserCreatedAt
            FROM [Order] o
            INNER JOIN Order_Item oi ON o.Id = oi.OrderId
            INNER JOIN Product p ON oi.ProductId = p.Id
            INNER JOIN [User] u ON o.UserId = u.Id
            WHERE o.Id = @OrderId
            OFFSET 0 ROWS FETCH NEXT @Limit ROWS ONLY;";
    }
}
