using LapTrinhWebShopIntern.Repository;
using Microsoft.AspNetCore.Mvc;

namespace LapTrinhWebShopIntern.Controllers
{
	public class ProductController : Controller
	{
		private readonly DataContext _dataContext;
		public ProductController(DataContext context)
		{
			_dataContext = context;
		}
		public IActionResult Index()
		{
			return View();
		}
		public  async Task<IActionResult> Details(int Id )
		{
			if( Id == null) return RedirectToAction("Index"); // nếu rỗng thì quay về trang index
			var productsById = _dataContext.Products.Where(p => p.Id == Id).FirstOrDefault(); //  Fis trả về một gía trị 
			return View(productsById);
		}
	}
}
