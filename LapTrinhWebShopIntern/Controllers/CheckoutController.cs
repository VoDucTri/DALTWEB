using LapTrinhWebShopIntern.Models;
using LapTrinhWebShopIntern.Repository;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LapTrinhWebShopIntern.Controllers
{
    public class CheckoutController : Controller
    {
        private readonly DataContext _dataContext;

        public CheckoutController(DataContext context)
        {
            _dataContext = context;
        }

        public async Task<IActionResult> Checkout()
        {
            var userEmail = User.FindFirstValue(ClaimTypes.Email);
            if (userEmail == null)
            {
                return RedirectToAction("Login", "Account");
            }
            else
            {
                var ordercode = Guid.NewGuid().ToString();
                var orderItem = new OrderModel();
                orderItem.OrderCode = ordercode;
                orderItem.UserName = ordercode;
                orderItem.Status = 1;
                orderItem.CreatedDate = DateTime.Now;
                _dataContext.Add(orderItem);
                _dataContext.SaveChanges();
                List<CartItemModel> cartItems = HttpContext.Session.GetJson<List<CartItemModel>>("Cart") ?? new List<CartItemModel>();
                foreach (var cart in cartItems)
                {
                    var oderdetails = new OrderDetails();
                    oderdetails.UserName = userEmail;
                    oderdetails.OrderCode = ordercode;
                    oderdetails.ProductId = cart.ProductId;
                    oderdetails.Price = cart.Price;
                    oderdetails.Quantity = cart.Quantity;
                    _dataContext.Add(oderdetails);
                    _dataContext.SaveChanges();
                }
                HttpContext.Session.Remove("Cart");

                // Kiểm tra vai trò của người dùng và gán thông báo phù hợp
                if (User.IsInRole("Admin"))
                {
                    TempData["Success"] = "Checkout thành công, vui lòng chờ duyệt đơn hàng";
                }
                else
                {
                    TempData["Success"] = "Order thành công, vui lòng chờ duyệt đơn hàng";
                }

                return RedirectToAction("Index", "Cart"); // trở về trang index và cart
            }
            return View();
        }

    }
}

