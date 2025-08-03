using ShardingAPI.Entities;
using ShardingAPI.Repository.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ShardingAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAll(CancellationToken token)
    {
        var users = await _userRepository.GetAllAsync(token);
        return Ok(users);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<User>> Get(Guid id, CancellationToken token)
    {
        var user = await _userRepository.GetAsync(id, token);
        if (user is null)
            return NotFound();

        return Ok(user);
    }

    [HttpPost]
    public async Task<ActionResult<User>> Create(User user, CancellationToken token)
    {
        var createdUser = await _userRepository.CreateAsync(user, token);
        for (int i = 100 - 1; i >= 0; i--)
        {
            createdUser = await _userRepository.CreateAsync(user, token);
        }
        return CreatedAtAction(nameof(Get), new { id = createdUser.Uuid }, createdUser);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<User>> Update(Guid id, User user, CancellationToken token)
    {
        if (id != user.Uuid)
            return BadRequest("Mismatched user ID.");

        var updatedUser = await _userRepository.UpdateAsync(user, token);
        return Ok(updatedUser);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken token)
    {
        await _userRepository.DeleteAsync(id, token);
        return NoContent();
    }
}