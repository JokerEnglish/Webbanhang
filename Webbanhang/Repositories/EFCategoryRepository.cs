using Microsoft.EntityFrameworkCore;
using Webbanhang.Models;

namespace Webbanhang.Repositories
{
	public class EFCategoryRepository : ICategoryRepository
	{
		private readonly ApplicationDbContext _context;

		public EFCategoryRepository(ApplicationDbContext context)
		{
			_context = context;
		}

		// 1. Lấy toàn bộ danh sách danh mục (Hàm này sẽ sửa được lỗi bạn đang gặp)
		public async Task<IEnumerable<Category>> GetAllAsync()
		{
			return await _context.Categories.ToListAsync();
		}

		// 2. Lấy chi tiết một danh mục theo Id
		public async Task<Category> GetByIdAsync(int id)
		{
			var category = await _context.Categories.FindAsync(id);
			if (category == null)
			{
				throw new KeyNotFoundException($"Không tìm thấy danh mục với Id = {id}");
			}
			return category;
		}

		// 3. Thêm mới một danh mục
		public async Task Add(Category category)
		{
			await _context.Categories.AddAsync(category);
			await _context.SaveChangesAsync();
		}

		// 4. Cập nhật thông tin danh mục
		public async Task Update(Category category)
		{
			_context.Categories.Update(category);
			await _context.SaveChangesAsync();
		}

		// 5. Xóa một danh mục theo Id
		public async Task Delete(int id)
		{
			var category = await _context.Categories.FindAsync(id);
			if (category != null)
			{
				_context.Categories.Remove(category);
				await _context.SaveChangesAsync();
			}
		}
	}
}