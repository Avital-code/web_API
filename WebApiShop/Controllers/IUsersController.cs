using Enteties;
using Microsoft.AspNetCore.Mvc;

namespace WebApiShop
{
    public interface IUsersController
    {
        void Delete(int id);
        IEnumerable<string> Get();
        string Get(int id);
        Task<ActionResult<User>> Post([FromBody] User value);
        Task<ActionResult<User>> login([FromBody] UpdateUser value);
        Task<IActionResult> UpdateUser(int id, [FromBody] User userToUpdate);
    }
}