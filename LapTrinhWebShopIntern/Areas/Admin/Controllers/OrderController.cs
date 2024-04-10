using LapTrinhWebShopIntern.Repository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace LapTrinhWebShopIntern.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SD.Role_Admin)]

    public class OrderController : Controller
    {
		private readonly DataContext _dataContext;
		public OrderController(DataContext context)
		{
			_dataContext = context;
		}
		public async Task<IActionResult> Index()
		{
			return View(await _dataContext.Orders.OrderByDescending(p => p.Id).ToListAsync());
		}
        public async Task<IActionResult> ViewOrder( string ordercode)
        {
			var DetailsOrder = await _dataContext.OrderDetails.Include(od=>od.Product).Where(od=>od.OrderCode == ordercode).ToListAsync();
            return View(DetailsOrder);
        }
        public async Task<IActionResult> Delete(string ordercode)
        {
                var order = await _dataContext.Orders.FirstOrDefaultAsync(o => o.OrderCode == ordercode);
                if (order == null)
                {
                    return NotFound();
                }

                // Xóa tất cả các chi tiết đơn hàng liên quan
                var orderDetails = await _dataContext.OrderDetails.Where(od => od.OrderCode == ordercode).ToListAsync();
                foreach (var orderDetail in orderDetails)
                {
                    _dataContext.OrderDetails.Remove(orderDetail);
                }

                // Xóa đơn hàng chính
                _dataContext.Orders.Remove(order);

                await _dataContext.SaveChangesAsync();

                TempData["success"] = "Đơn hàng đã được xóa thành công";
                return RedirectToAction(nameof(Index));
        }


    }
}
