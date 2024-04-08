using LapTrinhWebShopIntern.Models;
using LapTrinhWebShopIntern.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LapTrinhWebShopIntern.Controllers
{
	public class BrandController: Controller
	{
		private readonly DataContext _dataContext;
		public BrandController(DataContext context)
		{
			_dataContext = context;
		}
		public async Task<IActionResult> Index(string Slug = "")
		{
			 BrandModel brand = _dataContext.Brands.Where(c => c.Slug == Slug).FirstOrDefault();
			if (brand == null) return RedirectToAction("Index"); // neu brand ( khong co ) bằng null thì sẽ trở về trang index
			var productsByBrand = _dataContext.Products.Where(p => p.BrandId == brand.Id);
			return View(await productsByBrand.OrderByDescending(p => p.Id).ToListAsync());  // oderby là sản phẩm thêm sau thì sẽ lên trang đầu 
		}
	}
}
