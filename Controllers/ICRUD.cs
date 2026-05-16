using mcv_project2024.DO;
using Microsoft.AspNetCore.Mvc;
namespace mcv_project2024.Controllers
{
  public interface ICRUD<T>
  {
    //  Task<IActionResult> Create(T item);
    Task<IActionResult> GET(int id); 
    Task<IActionResult> GET();
    Task<IActionResult> PUT(T item);
    Task<IActionResult> PUT(int id, T item);
    Task<IActionResult> DELETE(int id);
  }
}

