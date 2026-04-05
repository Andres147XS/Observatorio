using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using ObservatorioITM.API.DTOs.Request;
using ObservatorioITM.API.DTOs.Response;
using ObservatorioITM.Domain.Entities;
using ObservatorioITM.Domain.Interfaces.Services;

namespace ObservatorioITM.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly IMapper _mapper;
    private readonly ILogger<UserController> _logger;

    public UserController(
        IUserService userService,
        IMapper mapper,
        ILogger<UserController> logger)
    {
        _userService = userService;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Obtener todos los usuarios (solo administradores)
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<UserResponseDTO>>> GetAll()
    {
        var users = await _userService.GetAllUsersAsync();
        var usersDto = _mapper.Map<IEnumerable<UserResponseDTO>>(users);
        return Ok(usersDto);
    }

    /// <summary>
    /// Obtener usuario por ID
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<UserResponseDTO>> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);

        if (user == null)
            return NotFound(new { message = $"Usuario Con ID {id} No Encontrado" });

        var userDto = _mapper.Map<UserResponseDTO>(user);
        return Ok(userDto);
    }

    /// <summary>
    /// Registrar un nuevo usuario
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDTO>> Register(UserRequestDTO dto)
    {
        try
        {
            var user = _mapper.Map<User>(dto);
            var created = await _userService.CreateUserAsync(user, dto.Password);
            var responseDto = _mapper.Map<UserResponseDTO>(created);

            return CreatedAtAction(nameof(GetById), new { id = responseDto.Id }, responseDto);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Autenticar usuario (login)
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<object>> Login(LoginRequestDTO dto)
    {
        var user = await _userService.AuthenticateAsync(dto.Email, dto.Password);

        if (user == null)
            return Unauthorized(new { message = "Email O Contraseña Incorrectos" });

        var userDto = _mapper.Map<UserResponseDTO>(user);

        return Ok(new
        {
            user = userDto,
            message = $"Bienvenido {user.FullName}",
            role = user.Role.ToString()
        });
    }

    /// <summary>
    /// Actualizar usuario
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult> Update(int id, UserRequestDTO dto)
    {
        try
        {
            var user = _mapper.Map<User>(dto);
            await _userService.UpdateUserAsync(id, user);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Cambiar rol de usuario (solo administradores)
    /// </summary>
    [HttpPatch("{id}/role")]
    public async Task<ActionResult> ChangeRole(int id, [FromBody] string role)
    {
        try
        {
            if (!Enum.TryParse<Domain.Enums.UserRole>(role, true, out var newRole))
                return BadRequest(new { message = "Rol Inválido. Valores: Estudiante, Semillerista, Docente, Admin" });

            await _userService.ChangeUserRoleAsync(id, newRole);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// Eliminar usuario
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        try
        {
            await _userService.DeleteUserAsync(id);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}