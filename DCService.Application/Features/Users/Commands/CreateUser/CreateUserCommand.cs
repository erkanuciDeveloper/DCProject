using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace DCService.Application.Features.Users.Commands.CreateUser
{
    /// <summary>
    /// Create user commnad
    /// </summary>
    public class CreateUserCommand : IRequest<Guid>
    {
        public string UserName { get; set; } = string.Empty;
        
        public string UserSurname { get; set; } = string.Empty;

        public string UserEmail { get; set; }= string.Empty;

        public string UserPassword { get; set; } = string.Empty;

        /// <summary>
        /// Create a new CreateUserCommand with the specified user details. 
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="userSurname"></param>
        /// <param name="userEmail"></param>
        /// <param name="userPassword"></param>
        public CreateUserCommand(string userName, string userSurname, string userEmail, string userPassword)
        {
            UserName = userName;
            UserSurname = userSurname;
            UserEmail = userEmail;
            UserPassword = userPassword;
        }

        /// <summary>
        /// Constructs a new CreateUserCommand with default values. This constructor is required for model binding and serialization purposes.
        /// </summary>
        public CreateUserCommand()
        {
                
        }
    }
}
