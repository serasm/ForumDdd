using Forum.Api.Models;
using Forum.Application.Users.GetUserDetails;
using Forum.Application.Users.GetUsers;
using Forum.Application.Users.RegisterNewUser;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Forum.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IMediator _mediator;

        public UsersController(
            IMediator mediator
            )
        {
            this._mediator = mediator;
        }

        // GET: api/<UsersController>
        [HttpGet]
        public async Task<IEnumerable<UserDto>> Get()
        {
            return await _mediator.Send(new GetUsersQuery());
        }

        // GET api/<UsersController>/5
        [HttpGet("{id}")]
        public async Task<UserDetailsDto> Get(int id)
        {
            return await _mediator.Send(new GetUserDetailsQuery(id));
        }

        // POST api/<UsersController>
        [HttpPost]
        public async Task<RegisteredUserDataDto> Post([FromBody]UserRegistrationForm value)
        {
            return await _mediator.Send(new RegisterNewUserCommand(Guid.NewGuid(), value.Email, value.UserName));
        }

        // PUT api/<UsersController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }
    }
}
